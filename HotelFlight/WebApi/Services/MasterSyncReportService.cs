using WebApi.Models.HotelAPi;
namespace WebApi.Services;
public sealed class MasterSyncReportService(HotelSyncReports reports)
{
    public Task<List<Dictionary<string,object?>>> GetAsync(MasterSyncReportRequest input,CancellationToken cancellationToken=default) => reports.Cities(input,cancellationToken);
    public Task<List<Dictionary<string,object?>>> SearchCitiesAsync(string term, CancellationToken cancellationToken=default) => reports.SearchCities(term, cancellationToken);
}
