function cleanRateConditions(conditions) {
    const list = [];
    (Array.isArray(conditions) ? conditions : [conditions]).forEach(item => {
        if (!item) return;
        let text = String(item);
        // Iteratively decode HTML entities so doubly encoded &amp;lt; or &lt; becomes <
        let prev = '';
        while (prev !== text && /&(amp|lt|gt|quot|#39|#039|nbsp);/i.test(text)) {
            prev = text;
            text = text
                .replace(/&amp;/gi, '&')
                .replace(/&lt;/gi, '<')
                .replace(/&gt;/gi, '>')
                .replace(/&quot;/gi, '"')
                .replace(/&#39;/gi, "'")
                .replace(/&#039;/gi, "'")
                .replace(/&nbsp;/gi, ' ');
        }
        // Replace block / list HTML tags with newlines
        text = text.replace(/<\/?(li|ul|ol|p|div|br\/?|tr|td|th)\b[^>]*>/gi, '\n');
        // Strip any remaining HTML tags
        text = text.replace(/<[^>]+>/g, ' ');

        // Split into lines
        text.split(/\r?\n/).forEach(line => {
            let trimmed = line.replace(/^[\u2022\u2023\u25E6\u2043\u2219\*\-\+\s]+/, '').trim();
            // Clean up leading fragments like "reservation" alone or empty tags
            if (!trimmed || trimmed.toLowerCase() === 'reservation' || trimmed.toLowerCase() === 'reservations') {
                return;
            }
            if (trimmed.length > 2) {
                list.push(trimmed);
            }
        });
    });
    return list;
}

function renderHotelBookingOverview(selection, prebook, search, target) {
    const E = HotelExplorer.escape, hotel = selection.hotel || {}, chosen = selection.room || {};
    const verified = HotelBookingContract.snapshot(prebook, selection.bookingCode, (search.rooms || []).length);

    const rate = HotelExplorer.rateDetails(prebook, selection), offer = rate.offer;
    const currency = rate.currency || selection.expectedCurrency || '';
    const formatMoney = amount => amount == null ? 'Not supplied' : currency ? new Intl.NumberFormat('en-IN', {style:'currency',currency,maximumFractionDigits:2}).format(amount) : String(amount) + ' (currency not supplied)';
    const formattedTotalFare = formatMoney(rate.totalFare);
    const rooms = search.rooms || [], count = rooms.reduce((n,r)=>n+r.adults+r.children,0);
    const field = (label,v) => '<div><small>'+E(label)+'</small><strong>'+E(v == null || v === '' ? 'Not supplied' : v)+'</strong></div>';
    const mealType = rate.meal, inclusions = rate.inclusions, promotions = rate.promotions;
    const supplements = rate.supplements, rateConditions = rate.conditions;
    const amenities = rate.amenities.length ? rate.amenities : HotelExplorer.strings(hotel.amenities || hotel.facilities);
    const policies = rate.policies, lcd = rate.cancellationDeadline;
    const formatPolicyDate = HotelExplorer.utcText;
    function renderPolicyList(items) {
        const lines = HotelExplorer.cancellationSchedule(items,currency);
        return lines.length ? '<ul class="booking-policy-list">'+lines.map(line=>'<li>'+E(line)+'</li>').join('')+'</ul>' : '<p class="booking-detail-note">Cancellation schedule not supplied. Review the selected rate conditions.</p>';
    }

    target.innerHTML = `
        <!-- Hotel & Stay Overview -->
        <div class="panel">
            <div class="bk-card-head" style="display:flex;justify-content:space-between;align-items:center;border-bottom:1.5px solid #f1f5f9;padding-bottom:16px;margin-bottom:18px;">
                <div>
                    <span class="bk-eyebrow">YOUR VERIFIED STAY</span>
                    <h2 style="font-size:22px;margin:4px 0 0;color:#0f172a;">${E(hotel.hotelName || hotel.name || 'Selected Hotel')}</h2>
                </div>
                <span class="bk-tag"><i class="fa-solid fa-bed me-1"></i> ${rooms.length} room(s) &bull; ${count} guest(s)</span>
            </div>
            <div class="booking-detail-grid">
                ${field('Check-in', search.checkIn)}
                ${field('Check-out', search.checkOut)}
                ${field('Room / Rate', HotelExplorer.room(chosen).name)}
                ${field('Meal Type', mealType)}
            </div>

            ${promotions.length ? `
                <div style="margin-top:16px;padding:12px 16px;background:#fffbeb;border:1px solid #fde68a;border-radius:10px;display:flex;align-items:center;gap:10px;color:#92400e;font-size:13px;font-weight:700;">
                    <i class="fa-solid fa-tag" style="color:#d97706;font-size:15px;"></i>
                    <span>Special Promotion: ${promotions.map(E).join(' &bull; ')}</span>
                </div>
            ` : ''}

            ${inclusions.length ? `
                <div style="margin-top:16px;">
                    <small style="font-weight:800;color:#64748b;display:block;margin-bottom:8px;text-transform:uppercase;font-size:11.5px;letter-spacing:0.5px;">Rate Inclusions</small>
                    <div style="display:flex;flex-wrap:wrap;gap:8px;">
                        ${inclusions.map(inc => `<span style="display:inline-flex;align-items:center;gap:6px;background:#f8fafc;border:1.5px solid #e2e8f0;padding:5px 12px;border-radius:9999px;font-size:12.5px;color:#334155;font-weight:600;"><i class="fa-solid fa-circle-check" style="color:#10b981;font-size:11px;"></i> ${E(inc)}</span>`).join('')}
                    </div>
                </div>
            ` : ''}
        </div>

        <!-- Room Allocation & Fare Breakdown -->
        <div class="bk-review-grid" style="display:grid;grid-template-columns:minmax(0,1.5fr) minmax(280px,1fr);gap:20px;align-items:start;">
            <div class="panel">
                <h3 style="margin-top:0;font-size:17px;color:#0f172a;"><i class="fa-solid fa-door-open me-2 text-amber-500"></i> Room Allocation</h3>
                ${rooms.map((r, i) => `
                    <div class="booking-detail-room">
                        <strong style="color:#0f172a;">Room ${i + 1}</strong>
                        <p style="margin:4px 0 0;color:#475569;font-size:13px;">${r.adults} adult(s)${r.children ? ` &bull; ${r.children} child(ren), ages ${r.childrenAges.map(E).join(', ')}` : ''}</p>
                    </div>
                `).join('')}
            </div>

            <div class="panel" style="background:#ffffff;border:1.5px solid #e2e8f0;border-radius:18px;box-shadow:0 6px 25px rgba(15,23,42,0.06);">
                <span class="bk-eyebrow">VERIFIED TOTAL FARE</span>
                <h2 style="font-size:32px;color:#0f172a;font-weight:850;margin:4px 0 12px;letter-spacing:-0.02em;">${E(formattedTotalFare)}</h2>
                <div style="font-size:13px;color:#475569;margin-bottom:14px;border-bottom:1px dashed #cbd5e1;padding-bottom:12px;">
                    <div style="display:flex;justify-content:space-between;margin-bottom:6px;">
                        <span>Total Fare (Gross/Published):</span>
                        <strong style="color:#0f172a;">${E(formattedTotalFare)}</strong>
                    </div>
                </div>
                <p class="booking-detail-note" style="margin:0;font-size:12px;color:#64748b;line-height:1.5;">
                    Total verified price including all taxes and fees. Exact supplier amount is guaranteed during booking.
                </p>
            </div>
        </div>

        <!-- Supplements (If any) -->
        ${supplements.length ? `
            <div class="panel">
                <h3 style="margin-top:0;font-size:17px;color:#0f172a;"><i class="fa-solid fa-receipt me-2 text-amber-500"></i> Hotel Supplements &amp; Charges</h3>
                <p class="booking-detail-note">Supplier-listed charges: included charges are already in the fare; pay-at-property charges are collected by the hotel.</p>
                <div style="margin-top:10px;display:flex;flex-direction:column;gap:8px;">
                    ${supplements.map(sup => `
                        <div style="display:flex;justify-content:space-between;align-items:center;padding:10px 14px;background:#f8fafc;border:1px solid #e2e8f0;border-radius:8px;font-size:13px;">
                            <span><strong>${E(sup.Description || sup.description || 'Supplement')}</strong> ${E(sup.type || sup.Type || 'Payment location not supplied')} ${sup.isMandatory === true || sup.IsMandatory === true ? '(Mandatory)' : sup.isMandatory === false || sup.IsMandatory === false ? '(Optional)' : ''}</span>
                            <strong style="color:#0f172a;">${E(sup.Currency || sup.currency || currency)} ${E(sup.Price ?? sup.price ?? 'Amount not supplied')}</strong>
                        </div>
                    `).join('')}
                </div>
            </div>
        ` : ''}

        <!-- Cancellation Policy (With UTC Annotation) -->
        <div class="panel">
            <div style="display:flex;justify-content:space-between;align-items:center;flex-wrap:wrap;gap:8px;border-bottom:1.5px solid #f1f5f9;padding-bottom:14px;margin-bottom:14px;">
                <h3 style="margin:0;font-size:17px;color:#0f172a;"><i class="fa-solid fa-shield-halved me-2 text-amber-500"></i> Cancellation Policy</h3>
                <span style="display:inline-flex;align-items:center;gap:6px;background:#0f172a;color:#fbbf24;border:1px solid rgba(251,191,36,0.35);padding:5px 12px;border-radius:999px;font-size:12px;font-weight:750;">
                    <i class="fa-solid fa-globe"></i> All Dates &amp; Times in UTC
                </span>
            </div>
            ${lcd ? `
                <div style="margin-bottom:12px;padding:12px 16px;background:#fffbeb;border:1.5px solid #f59e0b;border-radius:10px;font-size:13px;color:#92400e;display:flex;align-items:center;gap:10px;">
                    <i class="fa-solid fa-clock-rotate-left" style="font-size:16px;color:#d97706;"></i>
                    <div><strong>Supplier cancellation deadline:</strong> ${E(formatPolicyDate(lcd))} <span style="font-size:11px;background:#fef3c7;color:#92400e;padding:2px 8px;border-radius:999px;font-weight:700;margin-left:4px;">UTC</span></div>
                </div>
            ` : ''}
            ${rate.voucherDeadline ? field('Voucher deadline (UTC)', formatPolicyDate(rate.voucherDeadline)) : ''}
            ${renderPolicyList(policies)}
        </div>

        <!-- Rate Conditions & Stay Rules (If any) -->
        ${rateConditions.length ? `
            <div class="panel">
                <h3 style="margin-top:0;font-size:17px;color:#0f172a;"><i class="fa-solid fa-clipboard-list me-2 text-amber-500"></i> Rate Conditions &amp; Hotel Rules</h3>
                <div style="max-height:240px;overflow-y:auto;background:#f8fafc;border:1.5px solid #e2e8f0;border-radius:12px;padding:16px 20px;font-size:13px;line-height:1.6;color:#334155;">
                    <ul style="margin:0;padding-left:0;list-style:none;display:flex;flex-direction:column;gap:10px;">
                        ${cleanRateConditions(rateConditions).map(rc => `
                            <li style="display:flex;align-items:flex-start;gap:10px;">
                                <i class="fa-solid fa-circle-info" style="color:#f59e0b;font-size:14px;margin-top:3px;flex-shrink:0;"></i>
                                <span>${E(rc)}</span>
                            </li>
                        `).join('')}
                    </ul>
                </div>
            </div>
        ` : ''}

        <!-- Room / Hotel Amenities -->
        ${amenities.length ? `
            <div class="panel">
                <h3 style="margin-top:0;font-size:17px;color:#0f172a;"><i class="fa-solid fa-star me-2 text-amber-500"></i> Room Amenities &amp; Facilities</h3>
                <div style="display:flex;flex-wrap:wrap;gap:8px;margin-top:12px;">
                    ${amenities.map(am => `<span style="display:inline-flex;align-items:center;gap:6px;background:#f8fafc;border:1.5px solid #e2e8f0;color:#334155;padding:6px 14px;border-radius:10px;font-size:12.5px;font-weight:600;"><i class="fa-solid fa-check" style="color:#0284c7;font-size:11px;"></i> ${E(am)}</span>`).join('')}
                </div>
            </div>
        ` : ''}
    `;
}
