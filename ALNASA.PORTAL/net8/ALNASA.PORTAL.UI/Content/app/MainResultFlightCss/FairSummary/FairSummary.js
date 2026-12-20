// Global variables
let fareData = {};
let showDetails = true;

// Function to generate jsonResponse from sessionStorage
function generateJsonResponse() {
    const bookingData = JSON.parse(sessionStorage.getItem('bookingData') || '{}');
    debugger;

    if (!bookingData ||
        !bookingData.FlightFrom ||
        !bookingData.FlightTo ||
        !bookingData.origincode ||
        !bookingData.destinationcode ||
        !bookingData.FullFlightData ||
        !bookingData.FullFlightData.fare ||
        !bookingData.FullFlightData.fareBreakdown) {
        console.error("Invalid or incomplete booking data in sessionStorage. Required fields missing.");
        return null;
    }

    const fare = bookingData.FullFlightData.fare;
    const fareBreakdown = bookingData.FullFlightData.fareBreakdown;
    debugger;
    return {
       
        "Response": {
            "ResultRecommendationType": 1,
            "ResponseStatus": 1,
            "Error": {
                "ErrorCode": 0,
                "ErrorMessage": ""
            },
            "TraceId": bookingData.TraceId || generateUUID(),
            "Origin": bookingData.origincode,
            "Destination": bookingData.destinationcode,
            "Results": [
                [
                    {
                        "FareInclusions": bookingData.FullFlightData.fareInclusions || [],
                        "FirstNameFormat": bookingData.FullFlightData.firstNameFormat || null,
                        "IsBookableIfSeatNotAvailable": bookingData.FullFlightData.isBookableIfSeatNotAvailable || false,
                        "IsFreeMealAvailable": bookingData.FullFlightData.isFreeMealAvailable || false,
                        "IsHoldAllowedWithSSR": bookingData.FullFlightData.isHoldAllowedWithSSR || false,
                        "IsHoldMandatoryWithSSR": bookingData.FullFlightData.isHoldMandatoryWithSSR || false,
                        "LastNameFormat": bookingData.FullFlightData.lastNameFormat || null,
                        "ResultIndex": bookingData.FullFlightData.resultIndex || `OB1[TBO]${bookingData.AirlineCode || 'XX'}${Math.floor(100 + Math.random() * 900)}`,
                        "Source": bookingData.FullFlightData.source || 6,
                        "IsLCC": bookingData.AirlineCode !== "AI",
                        "IsRefundable": bookingData.FullFlightData.isRefundable !== undefined ? bookingData.FullFlightData.isRefundable : true,
                        "IsPanRequiredAtBook": false,
                        "IsPanRequiredAtTicket": false,
                        "IsPassportRequiredAtBook": false,
                        "IsPassportRequiredAtTicket": false,
                        "GSTAllowed": bookingData.FullFlightData.gstAllowed !== undefined ? bookingData.FullFlightData.gstAllowed : true,
                        "IsCouponAppilcable": bookingData.FullFlightData.isCouponAppilcable !== undefined ? bookingData.FullFlightData.isCouponAppilcable : true,
                        "IsGSTMandatory": bookingData.FullFlightData.isGSTMandatory || false,
                        "AirlineRemark": bookingData.FullFlightData.airlineRemark || `${bookingData.AirlineCode || 'XX'} main.`,
                        "IsPassportFullDetailRequiredAtBook": false,
                        "ResultFareType": bookingData.FullFlightData.resultFareType || "RegularFare",
                        "Fare": {
                            "ServiceFeeDisplayType": fare.serviceFeeDisplayType || 0,
                            "Currency": fare.currency || "INR",
                            "BaseFare": fare.baseFare || 0,
                            "Tax": fare.tax || 0,
                            "TaxBreakup": fare.TaxBreakup || [],
                            "YQTax": fare.yqTax || 0,
                            "AdditionalTxnFeeOfrd": fare.additionalTxnFeeOfrd || 0,
                            "AdditionalTxnFeePub": fare.additionalTxnFeePub || 0,
                            "PGCharge": fare.pgCharge || 0,
                            "OtherCharges": fare.otherCharges || 0,
                            "ChargeBU": fare.ChargeBU || [],
                            "Discount": fare.discount || 0,
                            "PublishedFare": fare.publishedFare || 0,
                            "CommissionEarned": fare.commissionEarned || 0,
                            "PLBEarned": fare.plbEarned || 0,
                            "IncentiveEarned": fare.incentiveEarned || 0,
                            "OfferedFare": fare.offeredFare || ((fare.publishedFare || 0) - (fare.commissionEarned || 0)),
                            "TdsOnCommission": fare.tdsOnCommission || 0,
                            "TdsOnPLB": fare.tdsOnPLB || 0,
                            "TdsOnIncentive": fare.tdsOnIncentive || 0,
                            "ServiceFee": fare.serviceFee || 0,
                            "TotalBaggageCharges": fare.totalBaggageCharges || 0,
                            "TotalMealCharges": fare.totalMealCharges || 0,
                            "TotalSeatCharges": fare.totalSeatCharges || 0,
                            "TotalSpecialServiceCharges": fare.totalSpecialServiceCharges || 0
                        },
                        "FareBreakdown": fareBreakdown,
                        "FareRules": [
                            {
                                "Origin": bookingData.origincode,
                                "Destination": bookingData.destinationcode,
                                "Airline": bookingData.AirlineCode || "XX",
                                "FareBasisCode": fare.FareBasisCode || "FL",
                                "FareRuleDetail": "",
                                "FareRestriction": "",
                                "FareFamilyCode": "",
                                "FareRuleIndex": ""
                            }
                        ],
                        "MiniFareRules": bookingData.FullFlightData.MiniFareRules || [
                            [
                                {
                                    "JourneyPoints": `${bookingData.origincode}-${bookingData.destinationcode}`,
                                    "Type": "Reissue",
                                    "From": "0",
                                    "To": "3",
                                    "Unit": "DAYS",
                                    "Details": "INR 2999",
                                    "OnlineReissueAllowed": false,
                                    "OnlineRefundAllowed": false
                                },
                                {
                                    "JourneyPoints": `${bookingData.origincode}-${bookingData.destinationcode}`,
                                    "Type": "Cancellation",
                                    "From": "0",
                                    "To": "3",
                                    "Unit": "DAYS",
                                    "Details": "INR 3999",
                                    "OnlineReissueAllowed": false,
                                    "OnlineRefundAllowed": false
                                }
                            ]
                        ]
                    }
                ]
            ]
        }
    };
}

// Utility function to generate UUID
function generateUUID() {
    return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
        const r = Math.random() * 16 | 0, v = c === 'x' ? r : (r & 0x3 | 0x8);
        return v.toString(16);
    });
}

// Initialize jsonResponse
const jsonResponse = generateJsonResponse();

// Map passenger type codes to names
const passengerTypeMap = {
    1: 'Adult',
    2: 'Child',
    3: 'Infant'
};

// Format currency to Indian Rupees
function formatCurrency(amount) {
    return `₹ ${parseFloat(amount || 0).toFixed(2)}`;
}

// Toggle section visibility
function toggleSection(sectionId) {
    const content = document.getElementById(`${sectionId}Content`);
    const chevron = document.getElementById(`${sectionId}Chevron`);
    const isActive = content.classList.contains('active');

    content.classList.toggle('active', !isActive);
    chevron.classList.toggle('rotated', !isActive);
}

// Toggle fare details visibility
function toggleDetails() {
    showDetails = !showDetails;
    const detailsElements = document.querySelectorAll('.fare-details');
    const toggleText = document.querySelector('.details-toggle');

    detailsElements.forEach(element => {
        element.classList.toggle('show', showDetails);
    });

    toggleText.textContent = showDetails ? '- Hide Details' : '+ Show Details';
}

// Show fare rule popup
function showFareRulePopup() {
    const popup = document.getElementById('fareRulePopup');
    const details = document.getElementById('fareRuleDetails');
    if (!jsonResponse || !jsonResponse.Response || !jsonResponse.Response.Results[0][0]) {
        console.error("Cannot display fare rules: Invalid jsonResponse.");
        return;
    }

    const result = jsonResponse.Response.Results[0][0];
    const fareRule = result.FareRules[0];
    const miniRules = result.MiniFareRules[0];

    let html = `
    <h3>Fare Rule Details</h3>
    <ul>
        <li><strong>Origin:</strong> ${fareRule.Origin}</li>
        <li><strong>Destination:</strong> ${fareRule.Destination}</li>
        <li><strong>Airline:</strong> ${fareRule.Airline}</li>
        <li><strong>Fare Basis Code:</strong> ${fareRule.FareBasisCode}</li>
    </ul>
    <h3>Mini Fare Rules</h3>
    <table>
        <tr>
            <th>Type</th>
            <th>Time Frame</th>
            <th>Details</th>
            <th>Online Reissue</th>
            <th>Online Refund</th>
        </tr>
    `;

    miniRules.forEach(rule => {
        html += `
            <tr>
                <td>${rule.Type}</td>
                <td>${rule.From}${rule.To ? '-' + rule.To : ''} ${rule.Unit}</td>
                <td>${rule.Details}</td>
                <td>${rule.OnlineReissueAllowed ? 'Yes' : 'No'}</td>
                <td>${rule.OnlineRefundAllowed ? 'Yes' : 'No'}</td>
            </tr>
        `;
    });

    html += `</table>`;

    details.innerHTML = html;
    popup.style.display = 'block';
}

// Hide fare rule popup
function hideFareRulePopup() {
    const popup = document.getElementById('fareRulePopup');
    popup.style.display = 'none';
}

// Close popup when clicking outside
window.onclick = function (event) {
    const popup = document.getElementById('fareRulePopup');
    if (event.target === popup) {
        hideFareRulePopup();
    }
}

// Initialize fare data from JSON response
function initializeFareData() {
    if (!jsonResponse || !jsonResponse.Response || !jsonResponse.Response.Results[0][0]) {
        console.error("Cannot initialize fare data: Invalid jsonResponse.");
        return;
    }

    const result = jsonResponse.Response.Results[0][0];
    const totalPublished = result.Fare.PublishedFare;
    const totalOffered = result.Fare.OfferedFare;

    fareData = {
        passengers: {},
        additionalCharges: {
            excessBaggage: result.Fare.TotalBaggageCharges || 0,
            baggageCount: 0,
            meal: result.Fare.TotalMealCharges || 0,
            mealCount: 0,
            specialService: result.Fare.TotalSpecialServiceCharges || 0,
            seatCharges: result.Fare.TotalSeatCharges || 0
        },
        charges: {
            commissionEarned: result.Fare.CommissionEarned || 0,
            transactionFee: result.Fare.AdditionalTxnFeePub || 0,
            tds: result.Fare.TdsOnCommission || 0,
            plbEarned: result.Fare.PLBEarned || 0,
            tdsOnPLB: result.Fare.TdsOnPLB || 0,
            incentivEarned: result.Fare.IncentiveEarned || 0,
            tdsOnIncentiv: result.Fare.TdsOnIncentive || 0,
            totalGST: 0
        },
        insurance: {
            travelInsurance: 0,
            medicalInsurance: 0
        }
    };

    // Map FareBreakdown to passengers
    result.FareBreakdown.forEach(pax => {
        const type = passengerTypeMap[pax.PassengerType].toLowerCase();
        const published = (pax.BaseFare || 0) + (pax.Tax || 0) + (pax.YQTax || 0) + (pax.AdditionalTxnFeePub || 0) + (pax.PGCharge || 0);
        const proportion = published / totalPublished;
        const offered = totalOffered * proportion;

        fareData.passengers[type] = {
            count: pax.PassengerCount || 0,
            published: published,
            offered: offered,
            otTax: result.Fare.TaxBreakup.find(t => t.key === 'OtherTaxes')?.value || 0,
            yqTax: pax.YQTax || 0,
            yrTax: result.Fare.TaxBreakup.find(t => t.key === 'YR')?.value || 0,
            fees: result.Fare.ChargeBU.reduce((sum, c) => sum + (c.value || 0), 0)
        };
    });

    updateFareDisplay();
}

// Update all fare display elements
function updateFareDisplay() {
    updatePassengerDisplay();
    updateBaseFareDisplay();
    updateAdditionalChargesDisplay();
    updateChargesDisplay();
    updateInsuranceDisplay();
    updateTotals();
}

// Update passenger display
function updatePassengerDisplay() {
    const container = document.getElementById('passengerContainer');
    container.innerHTML = '';

    Object.keys(fareData.passengers).forEach(type => {
        const passenger = fareData.passengers[type];
        if (passenger.count > 0) {
            const totalPublished = passenger.published;
            const totalOffered = passenger.offered;

            const section = document.createElement('div');
            section.className = 'passenger-type';
            section.id = `${type}Section`;
            section.innerHTML = `
                <div class="passenger-header">
                    <span class="passenger-name">${type.charAt(0).toUpperCase() + type.slice(1)}</span>
                    <div class="fare-columns">
                        <span id="${type}Published">${formatCurrency(passenger.published)}</span>
                        <span id="${type}Offered">${formatCurrency(passenger.offered)}</span>
                    </div>
                </div>
                <div class="fare-details show" id="${type}Details">
                    <div class="fare-item">
                        <span>OT Tax:</span>
                        <div class="fare-values">
                            <span id="${type}OTPublished">${formatCurrency(passenger.otTax)}</span>
                            <span id="${type}OTOffered">${formatCurrency(passenger.otTax)}</span>
                        </div>
                    </div>
                    <div class="fare-item">
                        <span>YQ Tax:</span>
                        <div class="fare-values">
                            <span id="${type}YQPublished">${formatCurrency(passenger.yqTax)}</span>
                            <span id="${type}YQOffered">${formatCurrency(passenger.yqTax)}</span>
                        </div>
                    </div>
                    <div class="fare-item">
                        <span>YR Tax:</span>
                        <div class="fare-values">
                            <span id="${type}YRPublished">${formatCurrency(passenger.yrTax)}</span>
                            <span id="${type}YROffered">${formatCurrency(passenger.yrTax)}</span>
                        </div>
                    </div>
                    <div class="fare-item">
                        <span>T. Fee and S.Charges:</span>
                        <div class="fare-values">
                            <span id="${type}FeesPublished">${formatCurrency(passenger.fees)}</span>
                            <span id="${type}FeesOffered">${formatCurrency(passenger.fees)}</span>
                        </div>
                    </div>
                </div>
                <div class="passenger-total">
                    <span>Total:</span>
                    <div class="fare-values">
                        <span id="${type}TotalPublished">${formatCurrency(totalPublished)}</span>
                        <span id="${type}TotalOffered">${formatCurrency(totalOffered)}</span>
                    </div>
                </div>
            `;
            container.appendChild(section);
        }
    });
}

// Update base fare display
function updateBaseFareDisplay() {
    const container = document.getElementById('baseFareContainer');
    container.innerHTML = '';

    let totalBaseFare = 0;
    Object.keys(fareData.passengers).forEach(type => {
        const passenger = fareData.passengers[type];
        if (passenger.count > 0) {
            const total = passenger.offered * passenger.count;
            totalBaseFare += total;
            const item = document.createElement('div');
            item.className = 'base-fare-item';
            item.innerHTML = `
                <span>${type.charAt(0).toUpperCase() + type.slice(1)} x <span id="${type}Count">${passenger.count}</span></span>
                <span id="${type}BaseFare">${formatCurrency(total)}</span>
            `;
            container.appendChild(item);
        }
    });

    const totalItem = document.createElement('div');
    totalItem.className = 'base-fare-item';
    totalItem.style.cssText = 'font-weight: 600; margin-top: 12px; padding-top: 12px; border-top: 1px solid #e0e0e0;';
    totalItem.innerHTML = `
        <span>Total Base Fare</span>
        <span id="totalBaseFare">${formatCurrency(totalBaseFare)}</span>
    `;
    container.appendChild(totalItem);
}

// Update additional charges display
function updateAdditionalChargesDisplay() {
    const additional = fareData.additionalCharges || {};
    document.getElementById('baggageCount').textContent = additional.baggageCount || 0;
    document.getElementById('mealCount').textContent = additional.mealCount || 0;
    document.getElementById('excessBaggage').textContent = formatCurrency(additional.excessBaggage);
    document.getElementById('mealCharges').textContent = formatCurrency(additional.meal);
    document.getElementById('specialService').textContent = formatCurrency(additional.specialService);
    document.getElementById('seatCharges').textContent = formatCurrency(additional.seatCharges);
}

// Update charges display
function updateChargesDisplay() {
    const charges = fareData.charges || {};
    const totalPubFare = calculateTotalPublishedFare();
    document.getElementById('totalPubFare').textContent = formatCurrency(totalPubFare);
    document.getElementById('commissionEarned').textContent = formatCurrency(charges.commissionEarned);
    document.getElementById('transactionFee').textContent = formatCurrency(charges.transactionFee);
    document.getElementById('tds').textContent = formatCurrency(charges.tds);
    document.getElementById('plbEarned').textContent = formatCurrency(charges.plbEarned);
    document.getElementById('tdsOnPLB').textContent = formatCurrency(charges.tdsOnPLB);
    document.getElementById('incentivEarned').textContent = formatCurrency(charges.incentivEarned);
    document.getElementById('tdsOnIncentiv').textContent = formatCurrency(charges.tdsOnIncentiv);
    document.getElementById('totalGST').textContent = formatCurrency(charges.totalGST);
}

// Update insurance display
function updateInsuranceDisplay() {
    const insurance = fareData.insurance || {};
    document.getElementById('travelInsurance').textContent = formatCurrency(insurance.travelInsurance);
    document.getElementById('medicalInsurance').textContent = formatCurrency(insurance.medicalInsurance);
    const insuranceSection = document.getElementById('insuranceChargesContent').parentElement;
    insuranceSection.style.display = (insurance.travelInsurance || insurance.medicalInsurance) ? 'block' : 'none';
}

// Calculate total published fare
function calculateTotalPublishedFare() {
    let total = 0;
    Object.keys(fareData.passengers).forEach(type => {
        const passenger = fareData.passengers[type];
        total += (passenger.published || 0) * (passenger.count || 0);
    });
    return total;
}

// Calculate total payable
function calculateTotalPayable() {
    const totalPubFare = calculateTotalPublishedFare();
    const additional = fareData.additionalCharges || {};
    const charges = fareData.charges || {};
    const insurance = fareData.insurance || {};

    const additionalChargesTotal = (additional.excessBaggage || 0) + (additional.meal || 0) + (additional.specialService || 0) + (additional.seatCharges || 0);
    const insuranceTotal = (insurance.travelInsurance || 0) + (insurance.medicalInsurance || 0);
    const deductions = (charges.commissionEarned || 0) + (charges.plbEarned || 0) + (charges.incentivEarned || 0);
    const additions = (charges.tds || 0) + (charges.tdsOnPLB || 0) + (charges.tdsOnIncentiv || 0) + (charges.totalGST || 0);

    return totalPubFare + additionalChargesTotal + insuranceTotal - deductions + additions;
}

// Update totals
function updateTotals() {
    const totalPayable = calculateTotalPayable();
    document.getElementById('totalPayable').textContent = formatCurrency(totalPayable);
    document.getElementById('totalCommissionEarned').textContent = formatCurrency(fareData.charges?.commissionEarned || 0);
}

// Sync baggage and meal charges from form
function syncAdditionalCharges() {
    const baggageSelects = document.querySelectorAll('select[name^="baggage_"]');
    const mealSelects = document.querySelectorAll('select[name^="meal_"]');
    let totalBaggageCost = 0;
    let totalMealCost = 0;
    let baggageCount = 0;
    let mealCount = 0;

    baggageSelects.forEach(sel => {
        const value = sel.value;
        if (value) {
            baggageCount += parseInt(value);
            totalBaggageCost += parseInt(value) * { '1': 2500, '2': 3200, '3': 4000, '4': 4800 }[value] || 0;
        }
    });

    mealSelects.forEach(sel => {
        if (sel.value) {
            mealCount += 1;
            totalMealCost += { '450': 450, '550': 550, '500': 500, '350': 350 }[sel.value] || parseInt(sel.value);
        }
    });

    fareData.additionalCharges.excessBaggage = totalBaggageCost;
    fareData.additionalCharges.baggageCount = baggageCount;
    fareData.additionalCharges.meal = totalMealCost;
    fareData.additionalCharges.mealCount = mealCount;

    updateAdditionalChargesDisplay();
    updateTotals();
}

// Add event listeners for baggage and meal selections
document.addEventListener('change', function (e) {
    if (e.target.matches('select[name^="baggage_"], select[name^="meal_"]')) {
        syncAdditionalCharges();
    }
});

// Initialize fare data on page load
window.onload = function () {
    if (jsonResponse) {
        initializeFareData();
        syncAdditionalCharges();
    } else {
        console.error("Page load failed: No valid jsonResponse available.");
    }
};