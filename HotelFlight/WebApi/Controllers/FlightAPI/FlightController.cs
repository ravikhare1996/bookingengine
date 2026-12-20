using CommonTbo;
using Flightobject;
using FlightObject;
using FlightWeberviceTbo;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using TBOFlight;
using WebApi.DAL.FlightAPI;
using WebApi.Models;
using WebApi.Models.FlightAPI;
using WebApi.Services;
using Passenger = WebApi.Models.FlightAPI.Passenger;

namespace WebApi.Controllers.FlightAPI
{
    [Route("api/[controller]")]
    [ApiController]
    public partial class FlightController : ControllerBase
    {
        private readonly GetFlightDal _dal;
        private readonly IBookingRepository _bookingRepository;
        private readonly IProformaPdfService _pdfService;
        private readonly IFlightSupplierClient _tbo;
        private readonly FlightBookingAuditService _flightAudit;
        private readonly FlightWorkflowStore _workflow;
        private readonly FlightRuntime _runtime;
        private readonly FlightTokenProvider _tokens;
        //private IProformaPdfService pdfService;

        public FlightController(
            IProformaPdfService pdfService,
            GetFlightDal dal,
            IBookingRepository bookingRepository,
            IFlightSupplierClient tbo,
            FlightBookingAuditService flightAudit,
            FlightWorkflowStore workflow,
            FlightRuntime runtime,
            FlightTokenProvider tokens)
        {
            _dal = dal ?? throw new ArgumentNullException(nameof(dal));
            _bookingRepository = bookingRepository;
            _pdfService = pdfService;
            _tbo = tbo ?? throw new ArgumentNullException(nameof(tbo));
            _flightAudit = flightAudit ?? throw new ArgumentNullException(nameof(flightAudit));
            _workflow = workflow;
            _runtime = runtime;
            _tokens = tokens;
        }
    }
}
