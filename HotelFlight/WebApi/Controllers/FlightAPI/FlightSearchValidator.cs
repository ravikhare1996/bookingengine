using Flightobject;
using System.Globalization;

namespace WebApi.Controllers.FlightAPI
{
    public static class FlightSearchValidator
    {
        private static readonly TimeSpan[] AllowedFirstSegmentTimes =
        {
            TimeSpan.Zero,
            new TimeSpan(1, 0, 0),
            new TimeSpan(8, 0, 0),
            new TimeSpan(14, 0, 0),
            new TimeSpan(19, 0, 0)
        };

        public static List<string> Validate(SearchRequest? request)
        {
            var errors = new List<string>();

            if (request == null)
                return new List<string> { "Request body is missing." };

            if (string.IsNullOrWhiteSpace(request.TokenId))
                errors.Add("TokenId is required.");

            if (request.AdultCount < 0 || request.ChildCount < 0 || request.InfantCount < 0)
                errors.Add("AdultCount, ChildCount and InfantCount cannot be negative.");

            var totalPassengers = request.AdultCount + request.ChildCount + request.InfantCount;
            if (totalPassengers <= 0)
                errors.Add("At least one passenger is required.");
            if (totalPassengers > 9)
                errors.Add("Total number of passengers cannot exceed 9.");

            var journeyType = request.IsSpecialReturn ? JourneyType.SpecialReturn : request.JourneyType;

            if (!Enum.IsDefined(journeyType))
                errors.Add("JourneyType must be OneWay (1), Return (2), MultiCity (3), AdvanceSearch (4), or SpecialReturn (5).");

            if (request.Segments == null || request.Segments.Count == 0)
            {
                errors.Add("At least one flight segment is required.");
                return errors;
            }

            var expectedSegments = journeyType switch
            {
                JourneyType.OneWay => 1,
                JourneyType.Return => 2,
                JourneyType.SpecialReturn => 2,
                JourneyType.AdvanceSearch => request.Segments.Count >= 1 ? request.Segments.Count : 0,
                _ => request.Segments.Count >= 2 ? request.Segments.Count : 0
            };

            if (expectedSegments == 0)
                errors.Add("MultiCity search requires at least two segments.");
            else if (journeyType != JourneyType.MultiCity && request.Segments.Count != expectedSegments)
                errors.Add($"{journeyType} search requires exactly {expectedSegments} segment(s).");

            if (journeyType == JourneyType.SpecialReturn && CountSources(request.Sources) > 1)
                errors.Add("Multiple sources are not allowed for SpecialReturn searches.");

            for (var i = 0; i < request.Segments.Count; i++)
            {
                var segment = request.Segments[i];
                var prefix = $"Segment {i + 1}";

                if (segment == null)
                {
                    errors.Add($"{prefix}: Segment object cannot be null.");
                    continue;
                }

                if (!IsAirportCode(segment.Origin))
                    errors.Add($"{prefix}: Origin must be a three-letter airport code.");
                if (!IsAirportCode(segment.Destination))
                    errors.Add($"{prefix}: Destination must be a three-letter airport code.");
                if (string.Equals(segment.Origin, segment.Destination, StringComparison.OrdinalIgnoreCase))
                    errors.Add($"{prefix}: Origin and Destination cannot be the same.");

                if (!segment.PreferredDepartureTime.HasValue)
                {
                    errors.Add($"{prefix}: PreferredDepartureTime is required.");
                }
                else
                {
                    if (segment.PreferredDepartureTime.Value.Date < DateTime.Today)
                        errors.Add($"{prefix}: Departure date cannot be earlier than today.");

                    if (i == 0 && !AllowedFirstSegmentTimes.Contains(segment.PreferredDepartureTime.Value.TimeOfDay))
                    {
                        errors.Add($"{prefix}: First-segment departure time must be one of AnyTime (00:00:00), Morning (08:00:00), AfterNoon (14:00:00), Evening (19:00:00), or Night (01:00:00).");
                    }
                }

                if (!segment.PreferredArrivalTime.HasValue)
                {
                    errors.Add($"{prefix}: PreferredArrivalTime is required.");
                }
                else if (segment.PreferredDepartureTime.HasValue &&
                         segment.PreferredArrivalTime.Value < segment.PreferredDepartureTime.Value)
                {
                    errors.Add($"{prefix}: Arrival time cannot be earlier than departure time.");
                }

                if (i > 0)
                {
                    var previous = request.Segments[i - 1];
                    if (!previous.PreferredArrivalTime.HasValue)
                        errors.Add($"Segment {i}: PreferredArrivalTime is required to validate the connection.");
                    else if (segment.PreferredDepartureTime.HasValue &&
                             segment.PreferredDepartureTime.Value < previous.PreferredArrivalTime.Value)
                    {
                        errors.Add($"Segment {i + 1}: Departure cannot be earlier than the arrival of the previous segment.");
                    }
                }
            }

            return errors;
        }

        private static bool IsAirportCode(string? value) =>
            !string.IsNullOrWhiteSpace(value) &&
            value.Trim().Length == 3 &&
            value.Trim().All(char.IsLetter);

        private static int CountSources(string? sources)
        {
            if (string.IsNullOrWhiteSpace(sources))
                return 0;

            return sources
                .Split(new[] { ',', ';', '|', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(value => value.Trim())
                .Where(value => value.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count();
        }
    }
}
