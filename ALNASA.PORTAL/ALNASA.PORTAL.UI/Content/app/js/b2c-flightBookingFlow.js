/* Booking mutations are deliberate; recovery and polling are read-only. */
(function (root) {
    'use strict';
    const C = root.FlightBookingContract;
    const store = () => root.B2CFlightLocalStorage || root.B2CFlightSessionStorage;
    function nestedValue(object, name, depth) {
        if (!object || typeof object !== 'object' || depth > 8) return undefined;
        const direct = C.value(object, name);
        if (direct !== undefined && direct !== null) return direct;
        for (const value of Object.values(object)) {
            if (value && typeof value === 'object') {
                const found = nestedValue(value, name, depth + 1);
                if (found !== undefined && found !== null) return found;
            }
        }
        return undefined;
    }
    function failureDetails(error) {
        const data = error && error.data;
        if (!data || typeof data !== 'object') return null;
        const category = nestedValue(data, 'category', 0);
        const supplierOperation = nestedValue(data, 'supplierOperation', 0);
        const errorCode = nestedValue(data, 'errorCode', 0);
        const message = nestedValue(data, 'message', 0) || nestedValue(data, 'errorMessage', 0) || error.message;
        const action = nestedValue(data, 'action', 0);
        const retryable = nestedValue(data, 'retryable', 0);
        if (category == null && supplierOperation == null && errorCode == null && !action) return null;
        return { category, supplierOperation, errorCode, message, action, retryable, httpStatus: error.status };
    }
    async function request(operation, payload, key, signal) {
        const options = payload ? { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(payload) } : {};
        if (signal) options.signal = signal;
        if (key) options.headers['Idempotency-Key'] = key;
        const response = await root.flightFetch(root.API_BASE_URL + operation, options);
        const text = await response.text();
        let data; try { data = JSON.parse(text); } catch (_) { data = { message: text || 'Empty backend response' }; }
        if (!response.ok && response.status !== 207) {
            const error = new Error(C.value(data, 'message') || 'Flight operation could not be verified.');
            error.data = data; error.status = response.status;
            error.correlationId = C.value(data, 'correlationId') || response.headers?.get('X-Correlation-Id');
            throw error;
        }
        return { data: data, http: response.status, partial: response.status === 207 || C.value(data, 'partialSuccess') === true || C.value(data, 'status') === 'PartialSuccess' };
    }
    function summary(record, type) {
        const item = C.unwrap(record) || {};
        const get = name => C.value(item, name) ?? C.value(record, name);
        let supplier = C.value(item,'supplierResponse');
        if (typeof supplier === 'string') { try { supplier = JSON.parse(supplier); } catch (_) { supplier = null; } }
        const itinerary = supplier?.Response?.Response?.FlightItinerary || supplier?.Response?.FlightItinerary;
        const direction = type || get('leg') || get('type') || get('legType');
        const canonical = ['Onward','Return'].find(leg => leg.toLowerCase() === String(direction).toLowerCase());
        return { type: canonical || direction, status: C.state(item),
            pnr: get('pnr'), bookingId: get('supplierBookingId') != null ? String(get('supplierBookingId')) : get('bookingId') != null ? String(get('bookingId')) : undefined,
            attemptId: get('attemptId') || get('id'), resultIndex: get('resultIndex'), stage: get('stage'),
            isLCC: get('isLCC') ?? C.value(itinerary,'isLCC'), traceId: get('traceId'), updatedUtc: get('updatedUtc'),
            nextAction: get('nextAction'), message: get('message'), ticketNumbers: C.ticketNumbers(item), raw: item };
    }
    async function detail(attemptId, signal) {
        const response = await request('Attempt?attemptId=' + encodeURIComponent(attemptId),null,null,signal);
        return summary(response.data);
    }
    async function retrieve(traceId, signal) {
        const response = await request('Attempts?traceId=' + encodeURIComponent(traceId),null,null,signal);
        let records = C.records(response.data).map(item => summary(item));
        for (const item of records) {
            if (['Ticketed','Held'].includes(item.status) && item.attemptId) {
                try {
                    const details = await detail(item.attemptId,signal);
                    Object.assign(item, Object.fromEntries(Object.entries(details).filter(([, value]) => value !== undefined)), { type: item.type || details.type });
                } catch (error) { item.message = error.message; }
            }
        }
        return C.grouped(records);
    }
    const clean = records => records.map(({ raw, ...item }) => item);
    const save = handle => store().setItem(handle.key, JSON.stringify(handle.attempt));
    function hasPendingSync(handle) {
        return Object.values(handle?.attempt.tickets || {}).some(ticket => ticket.syncPending === true);
    }
    function shape(payload, selected) {
        if (selected && typeof selected === 'object') return selected;
        const separate = !!(payload.OnwardResultIndex && payload.ReturnResultIndex);
        return { expected: separate ? 2 : 1, mode: separate ? 'separateReturn' : 'oneway', operation: separate || selected === true ? 'BookFlightRoundTrip' : 'BookFlight' };
    }
    function handleFor(payload, selected) {
        const selection = shape(payload, selected);
        const identity = payload.TraceId + ':' + (payload._clientIntentId || [payload.ResultIndex || payload.OnwardResultIndex, payload.ReturnResultIndex || ''].join(':'));
        const handle = C.attemptKey(identity, store(), payload._clientIntentId);
        Object.assign(handle.attempt, { traceId: payload.TraceId, expected: selection.expected, operation: selection.operation,
            indices: [payload.ResultIndex, payload.OnwardResultIndex, payload.ReturnResultIndex].filter(Boolean) });
        return handle;
    }
    function outcome(records, expected, extra) {
        const legs = C.grouped(records);
        const complete = legs.length === expected && legs.every(C.issued);
        const status = complete ? 'Ticketed' : legs.some(leg => leg.status === 'NeedsReview') ? 'NeedsReview' :
            legs.some(leg => leg.status === 'Held') ? 'Held' : legs.length && legs.every(leg => leg.status === 'Rejected') ? 'Rejected' :
            legs.length && legs.every(leg => ['Failed', 'Cancelled'].includes(leg.status)) ? 'Failed' : 'PendingVerification';
        return Object.assign({ status: status, legs: legs, partial: expected > 1 && !complete && legs.some(leg => leg.pnr || leg.status === 'Ticketed') }, extra || {});
    }
    async function refresh(traceId, handle, signal) {
        let records = await retrieve(traceId,signal);
        if (handle) {
            const latest = JSON.parse(store().getItem(handle.key) || 'null');
            if (latest) Object.assign(handle.attempt, latest);
        }
        const prior = handle?.attempt.legs || [];
        records = records.map(item => {
            const previous = prior.find(old => old.bookingId && old.bookingId === item.bookingId || old.pnr && old.pnr === item.pnr);
            return Object.assign({}, item, { isLCC: item.isLCC ?? previous?.isLCC,
                resultIndex: item.resultIndex || previous?.resultIndex, type: item.type || previous?.type,
                message: item.message || previous?.message });
        });
        // SQL attempts intentionally have no ResultIndex. Customer-owned TraceId plus persisted
        // PNR/BookingId associations identifies the intent; the proxy allows one intent per trace.
        const merged = C.grouped(prior.filter(old => !records.some(item =>
            old.bookingId && item.bookingId === old.bookingId || old.pnr && item.pnr === old.pnr || old.type && String(item.type).toLowerCase() === String(old.type).toLowerCase())).concat(records));
        if (handle) { handle.attempt.legs = clean(merged); save(handle); }
        return outcome(merged, handle?.attempt.expected || Math.max(1, merged.length));
    }
    function changeSnapshot(data) {
        const object = C.unwrap(data) || {};
        const updated = C.value(object, 'updatedFare');
        let quote = updated || object;
        if (typeof quote === 'string') { try { quote = JSON.parse(quote); } catch (_) { quote = {}; } }
        const result = C.value(quote, 'results') || C.value(quote, 'response') || C.value(object, 'results') || quote;
        return { isPriceChanged: C.value(object, 'isPriceChanged') === true || C.value(result, 'isPriceChanged') === true,
            isTimeChanged: C.value(object, 'isTimeChanged') === true || C.value(result, 'isTimeChanged') === true || C.value(object, 'isScheduleChanged') === true,
            leg: C.value(object, 'leg') || C.value(result, 'leg'),
            flightDetailChangeInfo: C.value(object, 'flightDetailChangeInfo') || C.value(result, 'flightDetailChangeInfo'),
            results: { resultIndex: C.value(result, 'resultIndex') || C.value(object, 'returnResultIndex'),
                fare: C.value(result, 'fare') || C.value(quote, 'fare') || quote,
                segments: C.value(result, 'segments') || C.value(quote, 'segments') || [] } };
    }
    async function recoverExistingAttempt(existing, payload) {
        const attemptId = C.value(existing, 'attemptId');
        const reportedState = C.value(existing, 'state') || 'Unknown';
        const message = C.value(existing, 'message');
        if (!attemptId) return { status: 'NeedsReview', legs: [], existingAttempt: { state: reportedState, message: message },
            message: message || 'The backend blocked this booking but did not provide an existing attempt ID.' };
        let existingDetail;
        try { existingDetail = await detail(String(attemptId)); }
        catch (recoveryError) {
            return { status: 'NeedsReview', legs: [], existingAttempt: { attemptId: String(attemptId), state: reportedState, message: message },
                message: 'The existing attempt could not be retrieved through the authenticated gateway. Do not submit another booking. ' + recoveryError.message,
                correlationId: recoveryError.correlationId };
        }
        const actualState = existingDetail.status || reportedState;
        const existingMessage = message || existingDetail.message;
        const existingAttempt = { attemptId: String(attemptId), state: actualState, message: existingMessage };
        const verified = Object.assign({}, existingDetail, { attemptId: String(attemptId), bookAttemptId: String(attemptId), status: actualState });
        if (actualState === 'Held' && existingDetail.isLCC === false) {
            const traceId = existingDetail.traceId || C.value(existing, 'traceId');
            if (traceId && verified.pnr && verified.bookingId) {
                const recoverySelection = { mode: 'existingAttempt', expected: 1, operation: 'BookFlight' };
                const recoveryPayload = {
                    TraceId: traceId, _clientIntentId: 'existing-attempt', IsLCC: false,
                    Passengers: payload.Passengers || [],
                    _passengersByLeg: payload._passengersByLeg || {}
                };
                const handle = handleFor(recoveryPayload, recoverySelection);
                handle.attempt.submitted = true;
                handle.attempt.legs = clean([Object.assign({}, verified, { bookAttemptId: verified.attemptId })]);
                save(handle);
                return Object.assign(outcome([verified], 1), {
                    existingAttempt: existingAttempt,
                    message: existingMessage || 'An existing held booking was recovered. Continue ticketing this PNR; a new booking will not be submitted.',
                    recoveredPayload: recoveryPayload,
                    recoveredSelection: recoverySelection
                });
            }
            return Object.assign(outcome([verified], 1), {
                existingAttempt: existingAttempt,
                message: 'The existing attempt is Held, but its owned trace or booking references are unavailable. No new booking or ticket request was sent.'
            });
        }
        const result = outcome([verified], 1, { existingAttempt: existingAttempt });
        if (actualState === 'Ticketed' && !C.issued(verified)) {
            result.message = (message ? message + ' ' : '') + 'The attempt reports Ticketed, but passenger ticket numbers are not yet verified. Refresh existing booking details; do not submit another booking.';
        } else if (['NeedsReview', 'Unknown', 'PendingVerification', 'InProgress'].includes(actualState)) {
            result.message = existingMessage || 'This existing attempt is ' + actualState + '. Do not submit another booking; review or refresh its status.';
        } else if (actualState === 'Held') {
            result.message = existingMessage || 'The existing booking is held, but its supplier type is not verified. Do not submit another booking.';
        } else {
            result.message = existingMessage;
        }
        return result;
    }
    async function recoverBlockedAttempt(error, payload, handle) {
        const data = error?.data;
        const existing = C.value(data, 'existingAttempt');
        if (error?.status !== 409 || String(C.value(data, 'status') || '').toLowerCase() !== 'blocked' ||
            !existing || typeof existing !== 'object') return null;
        const recovery = {
            attemptId: C.value(existing, 'attemptId'),
            state: C.value(existing, 'state') || 'Unknown',
            message: C.value(existing, 'message') || error.message,
            traceId: C.value(existing, 'traceId')
        };
        if (handle) {
            handle.attempt.blockedExistingAttempt = recovery;
            save(handle);
        }
        return recoverExistingAttempt(recovery, payload);
    }
    async function submit(payload, selected) {
        const handle = handleFor(payload, selected), attempt = handle.attempt;
        const retryingRejectedReturn = attempt.submitted === true && attempt.returnRetry?.ready === true;
        if (attempt.submitted && !retryingRejectedReturn) {
            try { return await refresh(payload.TraceId, handle); }
            catch (error) { return outcome(attempt.legs || [], attempt.expected, { message: error.message, correlationId: error.correlationId }); }
        }
        if (retryingRejectedReturn) {
            if (!payload.OnwardResultIndex || !payload.ReturnResultIndex || attempt.expected !== 2)
                return outcome(attempt.legs || [], 2, { partial: true, message: 'The return leg cannot be resumed without the original round-trip selections.' });
            const accepted = C.reviewQuote(attempt.returnRetry.change, payload.ReturnResultIndex);
            if (!accepted) return outcome(attempt.legs || [], 2, { partial: true, canResumeReturn: true, message: 'Return changes were not accepted. The existing onward booking is preserved.' });
            if (accepted.price) payload.ReturnIsPriceChangedAccepted = true;
            if (accepted.time) payload.ReturnIsTimeChangedAccepted = true;
            if (accepted.index) payload.ReturnResultIndex = accepted.index;
            attempt.returnRetry = null;
            save(handle);
        } else if (attempt.change) {
            // A rejected-before-identity operation may be corrected deliberately using the same key.
            delete payload.IsPriceChangeAccepted; delete payload.IsPriceChangedAccepted; delete payload.IsTimeChangedAccepted;
            const accepted = C.reviewQuote(attempt.change, payload.ResultIndex);
            if (!accepted) return outcome([], attempt.expected, { status: 'Rejected', message: 'Changes were not accepted. The same booking intent is retained.' });
            const changedLeg = String(attempt.change.leg || '').toLowerCase();
            if (changedLeg === 'onward') {
                if (accepted.price) payload.OnwardIsPriceChangedAccepted = true;
                if (accepted.time) payload.OnwardIsTimeChangedAccepted = true;
            } else if (changedLeg === 'return') {
                if (accepted.price) payload.ReturnIsPriceChangedAccepted = true;
                if (accepted.time) payload.ReturnIsTimeChangedAccepted = true;
            } else {
                if (accepted.price) payload.IsPriceChangedAccepted = true;
                if (accepted.time) payload.IsTimeChangedAccepted = true;
            }
            if (accepted.index) {
                if (changedLeg === 'onward' && payload.OnwardResultIndex) payload.OnwardResultIndex = accepted.index;
                else if (changedLeg === 'return' && payload.ReturnResultIndex) payload.ReturnResultIndex = accepted.index;
                else if (payload.ResultIndex) payload.ResultIndex = accepted.index;
            }
        }
        attempt.submitted = true; save(handle);
        try {
            const response = await request(attempt.operation, payload, attempt.key + ':book');
            const records = C.records(response.data).map(item => summary(item));
            attempt.legs = clean(C.grouped(records)); attempt.partial = response.partial; save(handle);
            const returnedChange = response.partial && (String(C.value(C.unwrap(response.data), 'status') || '').toLowerCase() === 'partialsuccess' || String(C.value(response.data, 'status') || '').toLowerCase() === 'partialsuccess') &&
                (C.value(response.data, 'isPriceChanged') === true || C.value(response.data, 'isTimeChanged') === true);
            try {
                const refreshed = await refresh(payload.TraceId, handle);
                const rejectedReturn = refreshed.legs.find(leg => String(leg.type).toLowerCase() === 'return' && leg.status === 'Rejected' && !leg.pnr && !leg.bookingId);
                if (returnedChange && rejectedReturn) {
                    attempt.returnRetry = { ready: true, change: changeSnapshot(response.data) };
                    save(handle);
                    return Object.assign(refreshed, { partial: true, canResumeReturn: true,
                        message: 'The onward booking is preserved. Review the updated return flight and confirm before continuing.' });
                }
                attempt.returnRetry = null; save(handle);
                return refreshed;
            }
            catch (error) { return outcome(attempt.legs, attempt.expected, { partial: attempt.partial, message: error.message }); }
        } catch (error) {
            const blocked = await recoverBlockedAttempt(error, payload, handle);
            if (blocked) return blocked;
            const details = failureDetails(error);
            const snapshot = changeSnapshot(error.data);
            const references = C.records(error.data).map(item => summary(item));
            if (references.some(item => item.pnr || item.bookingId)) { attempt.legs = clean(C.grouped(references)); save(handle); }
            const rejected = !references.some(item => item.pnr || item.bookingId) &&
                (C.state(error.data) === 'Rejected' || [400,409].includes(error.status) && (snapshot.isPriceChanged || snapshot.isTimeChanged));
            if (rejected) {
                attempt.submitted = false; attempt.change = snapshot; save(handle);
                return outcome(attempt.legs || [], attempt.expected, { status: 'Rejected', partial: attempt.partial === true,
                    message: error.message, correlationId: error.correlationId, errorDetails: details });
            }
            try {
                const refreshed = await refresh(payload.TraceId, handle);
                return Object.assign(refreshed, { message: error.message, correlationId: error.correlationId, errorDetails: details });
            } catch (_) {
                return outcome(attempt.legs || [], attempt.expected, { message: error.message, correlationId: error.correlationId, errorDetails: details });
            }
        }
    }
    async function confirmHeld(payload, selected, passportBuilder) {
        const handle = handleFor(payload, selected), attempt = handle.attempt;
        if (!attempt.submitted) return outcome([], attempt.expected, { status: 'NeedsReview', message: 'No held booking intent exists.' });
        let result;
        try { result = await refresh(payload.TraceId, handle); }
        catch (error) {
            return outcome(attempt.legs || [], attempt.expected, {
                status: 'PendingVerification',
                message: 'Could not verify the held booking before ticketing; no ticketing action was sent. Refresh status before trying again. ' + error.message,
                correlationId: error.correlationId
            });
        }
        attempt.tickets = attempt.tickets || {};
        for (const leg of result.legs) {
            const returning = String(leg.type).toLowerCase() === 'return';
            const lcc = leg.isLCC ?? (attempt.expected === 2 ? returning ? payload.ReturnIsLCC : payload.OnwardIsLCC : payload.IsLCC);
            if (leg.status !== 'Held' || lcc !== false || !leg.pnr || !leg.bookingId) continue;
            const ticket = attempt.tickets[leg.bookingId] || {};
            if (ticket.submitted && !ticket.rejected) continue;
            try {
                const bookedAttempt = leg.bookAttemptId || leg.attemptId;
                const details = bookedAttempt ? await detail(bookedAttempt) : leg;
                const accepted = C.reviewQuote(ticket.change || details.raw || {}, leg.resultIndex);
                if (!accepted) { leg.message = 'Changes were not accepted. Reservation remains held.'; continue; }
                const confirmation = { TraceId: payload.TraceId, PNR: leg.pnr, BookingId: String(leg.bookingId) };
                if (accepted.price) confirmation.IsPriceChangedAccepted = true;
                if (accepted.time) confirmation.IsTimeChangedAccepted = true;
                if (passportBuilder) {
                    const raw = details.raw || {};
                    let supplier = C.value(raw, 'supplierResponse') || raw;
                    if (typeof supplier === 'string') { try { supplier = JSON.parse(supplier); } catch (_) { supplier = {}; } }
                    const booked = supplier?.Response?.Response?.FlightItinerary?.Passenger || supplier?.Response?.FlightItinerary?.Passenger || [];
                    const passengers = payload._passengersByLeg?.[returning ? 'return' : 'onward'] || payload.Passengers;
                    const passports = passportBuilder(booked, passengers);
                    if (passports.length) confirmation.Passport = passports;
                }
                ticket.submitted = true; ticket.rejected = false; attempt.tickets[leg.bookingId] = ticket; save(handle);
                const acceptedTicket = await request('ConfirmTicket', confirmation, attempt.key + ':ticket:' + String(leg.bookingId));
                leg.status = 'PendingVerification';
                ticket.syncPending = true;
                ticket.syncMessage = acceptedTicket.http === 202 ? 'Ticket request accepted; supplier verification is pending.' : null;
                await syncLeg(payload.TraceId, leg, ticket, handle);
            } catch (error) {
                ticket.change = changeSnapshot(error.data);
                ticket.rejected = C.state(error.data) === 'Rejected' || [400,409].includes(error.status) && (ticket.change.isPriceChanged || ticket.change.isTimeChanged);
                if (!ticket.rejected) {
                    leg.status = 'PendingVerification';
                    ticket.syncPending = ticket.submitted === true;
                }
                leg.message = error.message;
                attempt.tickets[leg.bookingId] = ticket;
            }
            attempt.legs = clean(result.legs); save(handle);
        }
        if (hasPendingSync(handle))
            return outcome(attempt.legs || result.legs, attempt.expected, { syncPending: true });
        try { return await refresh(payload.TraceId, handle); }
        catch (error) {
            return outcome(attempt.legs || result.legs, attempt.expected, {
                message: 'Could not refresh booking attempts after ticketing. Do not submit another ticket request; refresh status before taking another action. ' + error.message,
                correlationId: error.correlationId
            });
        }
    }
    async function syncLeg(traceId, leg, ticket, handle) {
        try {
            const response = await request('SyncBooking', {
                TraceId: traceId, PNR: leg.pnr, BookingId: String(leg.bookingId)
            });
            const state = C.state(response.data);
            if (response.http === 202 || state === 'PendingVerification' || state === 'InProgress' || state === 'Unknown') {
                ticket.syncPending = true;
                ticket.syncMessage = 'Supplier verification is pending. Status will be rechecked.';
                leg.status = 'PendingVerification';
                leg.message = ticket.syncMessage;
                save(handle);
                return true;
            }
            ticket.syncPending = false;
            ticket.syncState = state;
            ticket.syncMessage = null;
            save(handle);
            return false;
        } catch (error) {
            ticket.syncPending = error.status === 502;
            ticket.syncMessage = error.status === 502
                ? 'Supplier status is temporarily unavailable (HTTP 502). The existing booking is preserved; status will be rechecked.'
                : 'Supplier synchronization failed. The existing booking is preserved. ' + error.message;
            leg.status = 'PendingVerification';
            leg.message = ticket.syncMessage;
            save(handle);
            return ticket.syncPending;
        }
    }
    async function syncPendingOnce(traceId, handle) {
        const attempt = handle?.attempt;
        if (!attempt) return outcome([], 1, { status: 'NeedsReview', message: 'No saved booking intent is available.' });
        const legs = attempt.legs || [];
        for (const [bookingId, ticket] of Object.entries(attempt.tickets || {})) {
            if (ticket.syncPending !== true) continue;
            const leg = legs.find(item => String(item.bookingId) === String(bookingId));
            if (!leg || !leg.pnr || !leg.bookingId) {
                ticket.syncPending = false;
                ticket.syncMessage = 'Cannot synchronize this leg without its saved PNR and BookingId.';
                save(handle);
                continue;
            }
            await syncLeg(traceId, leg, ticket, handle);
        }
        if (hasPendingSync(handle))
            return outcome(legs, attempt.expected || 1, { syncPending: true });
        try { return await refresh(traceId, handle); }
        catch (error) {
            return outcome(attempt.legs || [], attempt.expected || 1, {
                message: 'Supplier synchronization completed, but final booking details could not be verified. Refresh status before taking another action. ' + error.message,
                correlationId: error.correlationId
            });
        }
    }
    async function download(attempt) {
        if (!attempt || !attempt.attemptId) throw new Error('A valid booking attempt is required for the PDF.');
        let verified = attempt;
        if (!C.issued(verified)) {
            if (!['Ticketed', 'Confirmed'].includes(C.state(verified)))
                throw new Error('A verified ticketed booking with ticket numbers is required for the PDF.');
            try { verified = await detail(attempt.attemptId); }
            catch (e) { throw new Error('Could not verify the ticket before downloading it. Refresh booking status and try again.'); }
        }
        if (!C.issued(verified)) throw new Error('A verified ticketed booking with ticket numbers is required for the PDF.');
        const response = await root.flightFetch(root.API_BASE_URL + 'ETicket?attemptId=' + encodeURIComponent(attempt.attemptId));
        if (!response.ok || !(response.headers.get('Content-Type') || '').includes('application/pdf')) {
            let msg = 'The verified ticket PDF is not available yet.';
            try {
                const errObj = await response.json();
                if (errObj && (errObj.Message || errObj.message)) msg = errObj.Message || errObj.message;
            } catch (_) {}
            throw new Error(msg);
        }
        const pnrName = attempt.pnr || verified.pnr || attempt.attemptId;
        const filename = 'Ticket-' + pnrName + '.pdf';
        const blob = await response.blob();
        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = filename;
        document.body.appendChild(link);
        link.click();
        link.remove();
        setTimeout(() => URL.revokeObjectURL(url), 1000);
    }
    function poll(traceId, handle, callback, timer) {
        const schedule = timer || root.setTimeout;
        let stopped = false, count = 0, job, deadline;
        const started = Date.now();
        const controller = root.AbortController ? new root.AbortController() : null;
        function stop() { stopped = true; (root.clearTimeout || clearTimeout)(job); if (deadline) root.clearTimeout(deadline); if (controller) controller.abort(); }
        if (controller) deadline = root.setTimeout(function () {
            if (stopped) return;
            stop(); callback(outcome(handle?.attempt.legs || [],handle?.attempt.expected || 1,{message:'Verification is continuing. Use manual refresh or contact support with your references.'}));
        },120000);
        async function tick() {
            if (stopped) return;
            try {
                const state = await refresh(traceId, handle,controller?.signal); if (stopped) return;
                count++; callback(state);
                if (['Ticketed','Held','NeedsReview','Rejected','Failed'].includes(state.status) || count >= 12 || Date.now() - started >= 120000) {
                    if (state.status === 'PendingVerification') callback(Object.assign({}, state, { message: 'Verification is continuing. Use manual refresh or contact support with your references.' }));
                    stop();
                    return;
                }
            } catch (error) { if (stopped) return; count++; if (count >= 12 || Date.now() - started >= 120000) { callback(outcome(handle?.attempt.legs || [], handle?.attempt.expected || 1, { message: error.message + ' Use manual refresh or support.' })); stop(); return; } }
            job = schedule(tick, 10000);
        }
        job = schedule(tick, 10000);
        return stop;
    }
    function pollSync(traceId, handle, callback, timer) {
        const schedule = timer || root.setTimeout;
        let stopped = false, count = 0, job, deadline;
        function stop() { stopped = true; (root.clearTimeout || clearTimeout)(job); if (deadline) root.clearTimeout(deadline); }
        deadline = root.setTimeout(function () {
            if (stopped) return;
            stop();
            callback(outcome(handle?.attempt.legs || [], handle?.attempt.expected || 1, {
                syncPending: hasPendingSync(handle),
                message: 'Supplier verification is still pending. Use manual status recheck; no new booking or ticket request was sent.'
            }));
        }, 120000);
        async function tick() {
            if (stopped) return;
            try {
                const state = await syncPendingOnce(traceId, handle);
                if (stopped) return;
                callback(state);
                if (!state.syncPending || ++count >= 12) {
                    if (state.syncPending)
                        callback(Object.assign({}, state, { message: 'Supplier verification is still pending. Use manual status recheck; no new booking or ticket request was sent.' }));
                    stop();
                    return;
                }
            } catch (error) {
                if (stopped) return;
                if (++count >= 12) {
                    callback(outcome(handle?.attempt.legs || [], handle?.attempt.expected || 1, {
                        syncPending: hasPendingSync(handle),
                        message: error.message + ' The existing booking is preserved; use manual status recheck.'
                    }));
                    stop();
                    return;
                }
            }
            job = schedule(tick, 10000);
        }
        job = schedule(tick, 10000);
        return stop;
    }
    root.FlightBookingFlow = { submit: submit, confirmHeld: confirmHeld, retrieve: retrieve, detail: detail, download: download,
        summary: summary, refresh: refresh, handleFor: handleFor, outcome: outcome, poll: poll, pollSync: pollSync,
        syncPendingOnce: syncPendingOnce, hasPendingSync: hasPendingSync, recoverExistingAttempt: recoverExistingAttempt,
        recoverBlockedAttempt: recoverBlockedAttempt, request: request };
})(window);
