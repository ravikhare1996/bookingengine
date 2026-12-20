using WebApi.Models;
namespace WebApi.Services
{
    public interface IProformaPdfService
    {
        byte[] GenerateProformaPdf(InvoiceDatacls data);
    }
}
