
let selectedOnward = null;
let selectedReturn = null;

// Helper: convert minutes to "xh ym"-roundTrip
function formatDuration(minutes) {
    const hours = Math.floor(minutes / 60);
    const mins = minutes % 60;
    return `${hours}h ${mins}m`;
}


console.log('mapFlightData defined:', typeof mapFlightData === 'function');
// Helper: Map raw flight to UI-friendly format
window.mapFlightData = function (flight, index) {
    debugger
    const segments = flight.segments[0];
    const firstSegment = segments[0];
    const lastSegment = segments[segments.length - 1];
    const stops =
        segments.length > 1 ? `${segments.length - 1} Stop` : "Non Stop";
    const stopCity =
        segments.length > 1 ? segments[0].destination.airport.cityCode : null;
    const totalDuration = segments.reduce(
        (total, seg) => total + seg.duration + (seg.groundTime || 0),
        0
    );

    return {
        id: index + 1,
        airline: firstSegment.airline.airlineName,
        airlineCode: firstSegment.airline.airlineCode,
        flightNumber: firstSegment.airline.flightNumber,
        departure: {
            time: firstSegment.origin.formattedDepTime,
            city: firstSegment.origin.airport.cityCode,
        },
        arrival: {
            time: lastSegment.destination.formattedArrTime,
            city: lastSegment.destination.airport.cityCode,
        },
        duration: formatDuration(totalDuration),
        stops: stops,
        price: flight.fare.offeredFare,
        baggage: firstSegment.baggage,
        availableSeats: Math.min(...segments.map((seg) => seg.noOfSeatAvailable)),
        stopCity: stopCity,
    };
}

// Mapping flights
const onwardFlights = response.results.onward.map(mapFlightData);
const returnFlights = response.results.return.map(mapFlightData);

// Helper: Get CSS class from airline name
function getAirlineClass(airline) {
    return airline.toLowerCase().replace(/\s+/g, "");
}

function getAirlineCode(airline) {
    const codes = {
        IndiGo: "6E",
        SpiceJet: "SG",
        "Air India": "AI",
        Vistara: "UK",
        GoAir: "G8",
    };
    return codes[airline] || "XX";
}

// Generate card HTML
function createFlightCard(flight, type) {
    const stopsClass = flight.stops === "Non Stop" ? "nonstop" : "";
    return `
    <div class="flight-card-roundTrip" data-type="${type}" data-id="${flight.id}">
      <div class="flight-main-roundTrip">
        <div class="flight-info-roundTrip">
          <div class="airline-logo-roundTrip ${getAirlineClass(
        flight.airline
    )}-roundTrip">${getAirlineCode(flight.airline)}</div>
          <div class="flight-time-roundTrip"><div class="time-roundTrip">${flight.departure.time
        }</div><div class="city-roundTrip">${flight.departure.city}</div></div>
          <div class="flight-path-roundTrip">
            <div class="duration-roundTrip">${flight.duration}</div>
            <div class="path-line-roundTrip"><div class="path-dot-roundTrip"></div><div class="path-connector-roundTrip"><span class="plane-icon-roundTrip">✈</span></div><div class="path-dot-roundTrip filled-roundTrip"></div></div>
            <div class="stops-info-roundTrip ${stopsClass}-roundTrip">${flight.stops}</div>
            ${flight.stopCity
            ? `<div class="stop-city-roundTrip">${flight.stopCity}</div>`
            : ""
        }
          </div>
          <div class="flight-time-roundTrip"><div class="time-roundTrip">${flight.arrival.time
        }</div><div class="city-roundTrip">${flight.arrival.city}</div>
        <button type="button" class="text-primary text-decoration-none d-inline bg-transparent border-0 p-0"
   style="font-size: 0.75rem;" data-bs-toggle="modal" data-bs-target="#bookingModal">
   Flight Details
</button>

                      
    
 <div class="modal fade" id="bookingModal" tabindex="-1" aria-hidden="true">
      <div class="modal-dialog modal-xl">
        <div class="modal-content">
          <div class="modal-header">
            <h5 class="modal-title">
              <i class="fas fa-plane me-2"></i>BOM ⇌ DEL
            </h5>
            <button
              type="button"
              class="btn-close"
              data-bs-dismiss="modal"
              aria-label="Close"
            ></button>
          </div>
          <div class="modal-body">
            <ul class="nav nav-tabs" id="bookingTabs">
              <li class="nav-item">
                <a
                  class="nav-link active"
                  data-bs-toggle="tab"
                  href="#itinerary"
                >
                  <i class="fas fa-route me-2"></i>Itinerary
                </a>
              </li>
              <li class="nav-item">
                <a class="nav-link" data-bs-toggle="tab" href="#fareRules">
                  <i class="fas fa-file-contract me-2"></i>Fare Rules
                </a>
              </li>
              <li class="nav-item">
                <a class="nav-link" data-bs-toggle="tab" href="#baggage">
                  <i class="fas fa-suitcase me-2"></i>Baggage
                </a>
              </li>
            </ul>

            <div class="tab-content">
              <!-- Itinerary Tab -->
              <div class="tab-pane fade show active" id="itinerary">
                <div class="row">
                  <div class="col-lg-8">
                    <div class="flight-details-card">
                      <div class="airline-info">
                        <img
                          src="https://upload.wikimedia.org/wikipedia/commons/6/6b/SpiceJet_logo.png"
                          alt="SpiceJet"
                          class="airline-logo"
                        />
                        <div>
                          <h6 class="flight-code">SpiceJet - SG 710</h6>
                          <p class="aircraft-info">Boeing 737-800</p>
                        </div>
                      </div>

                      <div class="Modalflight-route">
                        <div class="route-point">
                          <p class="route-time">06:00</p>
                          <p class="route-city">Mumbai (BOM)</p>
                        </div>
                        <div class="route-line"></div>
                        <div class="route-point">
                          <p class="route-time">08:20</p>
                          <p class="route-city">Delhi (DEL)</p>
                        </div>
                      </div>

                      <div class="Modalflight-info">
                        <div class="info-item">
                          <p class="info-label">Duration</p>
                          <p class="info-value">2h 20m</p>
                        </div>
                        <div class="info-item">
                          <p class="info-label">Type</p>
                          <p class="info-value">Non Stop</p>
                        </div>
                        <div class="info-item">
                          <p class="info-label">Seats Left</p>
                          <p class="info-value seats-left">9 seats</p>
                        </div>
                        <div class="info-item">
                          <p class="info-label">Baggage</p>
                          <p class="info-value">15KG</p>
                        </div>
                      </div>
                    </div>
                  </div>

                  <div class="col-lg-4">
                    <div class="fare-breakdown">
                      <h6 class="fare-title">Total Fare Breakup</h6>
                      <div class="fare-item">
                        <span class="fare-label">Total Base Fare</span>
                        <span class="fare-amount">₹233</span>
                      </div>
                      <div class="fare-item">
                        <span class="fare-label">Taxes & Fees</span>
                        <span class="fare-amount">₹33</span>
                      </div>
                      <div class="fare-item">
                        <span class="fare-label">Other Charges</span>
                        <span class="fare-amount">₹0</span>
                      </div>
                      <div class="fare-item">
                        <span class="fare-label">Discount</span>
                        <span class="fare-amount discount">-₹4</span>
                      </div>
                      <div class="grand-total">
                        <span>GRAND TOTAL</span>
                        <span>₹262</span>
                      </div>
                    </div>
                  </div>
                </div>
              </div>

              <!-- Fare Rules Tab -->
              <div class="tab-pane fade" id="fareRules">
                <div class="fare-rules-content">
                  <div class="fare-rule">
                    <p><strong>The Fare Basis Code is: UJET0</strong></p>
                  </div>
                  <div class="fare-rule">
                    <p>
                      <strong>
                        Facilitation Fee of Rs.200 per passenger per flight
                      </strong>
                      - for Tele Check-in done at Reservations.
                    </p>
                  </div>
                  <div class="fare-rule">
                    <p>
                      <strong>
                        An Additional Sum of Rs.350 per passenger per flight
                      </strong>
                      for flight change / booking cancellation processed via
                      Reservations and Airport Ticketing Counters.
                    </p>
                  </div>
                </div>
              </div>

              <!-- Baggage Tab -->
              <div class="tab-pane fade" id="baggage">
                <div class="table-responsive">
                  <table class="baggage-table">
                    <thead>
                      <tr>
                        <th><i class="fas fa-route me-2"></i>Sector</th>
                        <th>
                          <i class="fas fa-suitcase me-2"></i>Check-in Baggage
                        </th>
                        <th>
                          <i class="fas fa-briefcase me-2"></i>Cabin Baggage
                        </th>
                        <th><i class="fas fa-plane me-2"></i>Operated By</th>
                      </tr>
                    </thead>
                    <tbody>
                      <tr>
                        <td><strong>BOM → IXR</strong></td>
                        <td>15 KG</td>
                        <td>7 KG</td>
                        <td>SpiceJet (SG)</td>
                      </tr>
                      <tr>
                        <td><strong>IXR → DEL</strong></td>
                        <td>15 KG</td>
                        <td>7 KG</td>
                        <td>SpiceJet (SG)</td>
                      </tr>
                    </tbody>
                  </table>
                </div>
              </div>
            </div>
          </div>
          <div class="modal-footer">
            <button
              type="button"
              class="btn btn-cancel"
              data-bs-dismiss="modal"
            >
              <i class="fas fa-times me-2"></i>Cancel
            </button>
          </div>
        </div>
      </div>
    </div>


          </div>
        </div>
<div class="flight-price-roundTrip">
  <div class="fare-container">
        ofc<span class="fare-amount">bf</span>
        <div class="tooltip">
            <div class="tooltip-header">Fare Summary</div>
            <div class="tooltip-content">
                Base Fare: fareCurrency base fare<br>
                Total Tax: faretax<br>
                Airlines Fees: 0<br>
                Agent Markup (-): 8<br>
                Admin Markup (+): 28<br>
                Admin Comm (-): 15<br>
                VAT (+): 0<br>
                <span class="net-payable">NetPayable:netpayble</span>
            </div>
        </div>
    </div>
  <div class="refundable-roundTrip">Refundable</div>
  <button class="select-btn-roundTrip" data-type="${type}" data-id="${flight.id}">
    Select
  </button>
</div>


       
      </div>
      <div class="flight-details-roundTrip">
        <span>${flight.airline} ${flight.airlineCode}${flight.flightNumber
        }</span>
        <span>${flight.baggage}</span>
        <span class="seats-left-roundTrip">${flight.availableSeats} Seat(s) left</span>
      </div>
    </div>
  `;
}

// Modified render function (supports filtered lists)
function renderFlights(onward = onwardFlights, ret = returnFlights) {
    document.getElementById("onward-flights").innerHTML = onward
        .map((f) => createFlightCard(f, "onward"))
        .join("");
    document.getElementById("return-flights").innerHTML = ret
        .map((f) => createFlightCard(f, "return"))
        .join("");
}

// Update footer info when flight is selected
function updateFooterBar() {
    const footerBar = document.getElementById("footer-bar");
    const selectedOnwardDiv = document.getElementById("selected-onward");
    const selectedReturnDiv = document.getElementById("selected-return");
    const totalAmount = document.getElementById("total-amount");
    let total = 0;

    if (selectedOnward) {
        const flight = onwardFlights.find((f) => f.id === selectedOnward);
        selectedOnwardDiv.style.display = "flex";
        document.getElementById(
            "onward-logo"
        ).className = `airline-logo-roundTrip ${getAirlineClass(flight.airline)}-roundTrip`;
        document.getElementById("onward-logo").textContent = getAirlineCode(
            flight.airline
        );
        document.getElementById(
            "onward-route"
        ).textContent = `${flight.departure.city} → ${flight.arrival.city}`;
        document.getElementById(
            "onward-airline"
        ).textContent = `${flight.airline} ${flight.airlineCode}${flight.flightNumber}`;
        document.getElementById(
            "onward-price"
        ).textContent = `₹${flight.price.toLocaleString()}`;
        total += flight.price;
    } else selectedOnwardDiv.style.display = "none";

    if (selectedReturn) {
        const flight = returnFlights.find((f) => f.id === selectedReturn);
        selectedReturnDiv.style.display = "flex";
        document.getElementById(
            "return-logo"
        ).className = `airline-logo-roundTrip ${getAirlineClass(flight.airline)}-roundTrip`;
        document.getElementById("return-logo").textContent = getAirlineCode(
            flight.airline
        );
        document.getElementById(
            "return-route"
        ).textContent = `${flight.departure.city} → ${flight.arrival.city}`;
        document.getElementById(
            "return-airline"
        ).textContent = `${flight.airline} ${flight.airlineCode}${flight.flightNumber}`;
        document.getElementById(
            "return-price"
        ).textContent = `₹${flight.price.toLocaleString()}`;
        total += flight.price;
    } else selectedReturnDiv.style.display = "none";

    totalAmount.textContent = `₹${total.toLocaleString()}`;
    footerBar.classList.toggle("show-roundTrip", selectedOnward || selectedReturn);
}

// Selecting a flight
function selectFlight(type, id) {
    document
        .querySelectorAll(`.flight-card-roundTrip[data-type="${type}"]`)
        .forEach((card) => {
            card.classList.remove("selected-roundTrip");
            const btn = card.querySelector(".select-btn-roundTrip");
            btn.textContent = "Select";
            btn.classList.remove("selected-roundTrip");
        });

    const selectedCard = document.querySelector(
        `.flight-card-roundTrip[data-type="${type}"][data-id="${id}"]`
    );
    selectedCard.classList.add("selected-roundTrip");
    const btn = selectedCard.querySelector(".select-btn-roundTrip");
    btn.textContent = "Selected";
    btn.classList.add("selected-roundTrip");

    if (type === "onward") selectedOnward = id;
    else selectedReturn = id;

    updateFooterBar();
}

// Handle click
function handleFlightSelection(event) {
    const btn = event.target;
    if (btn.classList.contains("select-btn-roundTrip")) {
        const type = btn.dataset.type;
        const id = parseInt(btn.dataset.id);
        selectFlight(type, id);
    }
}

// Handle booking button
function handleBooking() {
    if (selectedOnward && selectedReturn) {
        const o = onwardFlights.find((f) => f.id === selectedOnward);
        const r = returnFlights.find((f) => f.id === selectedReturn);
        const total = o.price + r.price;
        alert(
            `Booking Confirmed!\n\nOnward: ${o.airline} ${o.airlineCode}${o.flightNumber
            }\n${o.departure.city} → ${o.arrival.city}\n\nReturn: ${r.airline} ${r.airlineCode
            }${r.flightNumber}\n${r.departure.city} → ${r.arrival.city
            }\n\nTotal: ₹${total.toLocaleString()}`
        );
    } else {
        alert("Please select both onward and return flights.");
    }
}

// Setup search filtering
function setupSearch() {
    const onwardInput = document.getElementById("onward-search");
    const returnInput = document.getElementById("return-search");

    onwardInput.addEventListener("input", function () {
        const query = this.value.trim().toLowerCase();
        const filtered = query
            ? onwardFlights.filter(
                (f) =>
                    f.airline.toLowerCase().includes(query) ||
                    f.departure.city.toLowerCase().includes(query) ||
                    f.arrival.city.toLowerCase().includes(query)
            )
            : onwardFlights;
        renderFlights(filtered, returnFlights);
    });

    returnInput.addEventListener("input", function () {
        const query = this.value.trim().toLowerCase();
        const filtered = query
            ? returnFlights.filter(
                (f) =>
                    f.airline.toLowerCase().includes(query) ||
                    f.departure.city.toLowerCase().includes(query) ||
                    f.arrival.city.toLowerCase().includes(query)
            )
            : returnFlights;
        renderFlights(onwardFlights, filtered);
    });
}


// Pagination logic
const flightsPerPageRound = 2;
let currentPageRound = { onward: 1, return: 1 };

function setupPagination(containerId, flightsData) {
    const container = document.getElementById(containerId);
    const pagination = document.getElementById(`${containerId}-pagination`);
    const prevBtn = pagination.querySelector(".pagination-btn-roundTrip:first-child");
    const nextBtn = pagination.querySelector(".pagination-btn-roundTrip:last-child");
    const pageNumbers = pagination.querySelectorAll(".page-number-roundTrip");

    function updatePagination() {
        const totalPages = Math.ceil(flightsData.length / flightsPerPage);
        pageNumbers.forEach((page, index) => {
            page.style.display = index < totalPages ? "inline" : "none";
            page.classList.toggle(
                "active-roundTrip",
                index + 1 === currentPageRound[containerId]
            );
        });
        prevBtn.disabled = currentPageRound[containerId] === 1;
        nextBtn.disabled = currentPageRound[containerId] === totalPages;
    }

    prevBtn.addEventListener("click", () => {
        if (currentPageRound[containerId] > 1) {
            currentPageRound[containerId]--;
            updateFlights(containerId, flightsData);
            updatePagination();
        }
    });

    nextBtn.addEventListener("click", () => {
        const totalPages = Math.ceil(flightsData.length / flightsPerPageRound);
        if (currentPageRound[containerId] < totalPages) {
            currentPageRound[containerId]++;
            updateFlights(containerId, flightsData);
            updatePagination();
        }
    });

    pageNumbers.forEach((page, index) => {
        page.addEventListener("click", () => {
            currentPageRound[containerId] = index + 1;
            updateFlights(containerId, flightsData);
            updatePagination();
        });
    });

    updatePagination();
}

function updateFlights(containerId, flightsData) {
    const container = document.getElementById(containerId);
    const start = (currentPage[containerId] - 1) * flightsPerPageRound;
    const end = start + flightsPerPageRound;
    container.innerHTML = flightsData
        .slice(start, end)
        .map(
            (flight) => `
          <div class="flight-card-roundTrip">
            <div class="flight-main-roundTrip">
              <div class="flight-info-roundTrip">
                <div class="airline-logo-roundTrip ${flight.segments[0][0].airline.airlineCode.toLowerCase()}-roundTrip">${flight.segments[0][0].airline.airlineCode
                }</div>
                <div class="flight-time-roundTrip">
                  <div class="time-roundTrip">${flight.segments[0][0].origin.formattedDepTime
                }</div>
                  <div class="city-roundTrip">${flight.segments[0][0].origin.airport.cityName
                }</div>
                </div>
                <div class="flight-path-roundTrip">
                  <div class="duration-roundTrip">${Math.floor(
                    flight.segments[0][0].duration / 60
                )}h ${flight.segments[0][0].duration % 60}m</div>
                  <div class="path-line-roundTrip">
                    <span class="path-dot-roundTrip filled-roundTrip"></span>
                    <span class="path-connector-roundTrip"><span class="plane-icon-roundTrip">✈</span></span>
                    <span class="path-dot-roundTrip"></span>
                  </div>
                  <div class="stops-info-roundTrip ${flight.segments[0].length === 1 ? "nonstop" : ""
                }-roundTrip">
                    ${flight.segments[0].length === 1
                    ? "Nonstop"
                    : `${flight.segments[0].length - 1} Stop${flight.segments[0].length > 2 ? "s" : ""
                    }`
                }
                  </div>
                  ${flight.segments[0].length > 1
                    ? `<div class="stop-city-roundTrip">${flight.segments[0][1].origin.airport.cityName}</div>`
                    : ""
                }
                </div>
                <div class="flight-time-roundTrip">
                  <div class="time-roundTrip">${flight.segments[0][flight.segments[0].length - 1]
                    .destination.formattedArrTime
                }</div>
                  <div class="city-roundTrip">${flight.segments[0][flight.segments[0].length - 1]
                    .destination.airport.cityName
                }</div>
                </div>
              </div>
              <div class="flight-price-roundTrip">
                <div class="price-roundTrip">₹${flight.fare.offeredFare}</div>
                <div class="refundable-roundTrip">${flight.isRefundable ? "Refundable" : "Non-Refundable"
                }</div>
                <button class="select-btn-roundTrip">Select</button>
              </div>
            </div>
            <div class="flight-details-roundTrip">
              <span>Seats Left: <span class="seats-left-roundTrip">${flight.segments[0][0].noOfSeatAvailable
                }</span></span>
              <span>Baggage: ${flight.segments[0][0].baggage}</span>
            </div>
          </div>
        `
        )
        .join("");
}

// Assuming flightData.js will provide window.flightsData
if (window.flightsData) {
    setupPagination("onward-flights", window.flightsData.onward);
    setupPagination("return-flights", window.flightsData.return);
    updateFlights("onward-flights", window.flightsData.onward);
    updateFlights("return-flights", window.flightsData.return);
}
// Init all after DOM is ready
document.addEventListener("DOMContentLoaded", function () {
    renderFlights();
    setupSearch();
    document.addEventListener("click", handleFlightSelection);
    document.getElementById("book-btn").addEventListener("click", handleBoking);
});
