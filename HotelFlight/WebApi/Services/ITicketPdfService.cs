
using WebApi.Models;

namespace WebApi.Services
{
    public interface ITicketPdfService
    {
        byte[] GenerateTicketPdf(InvoiceData data);
    }
}
