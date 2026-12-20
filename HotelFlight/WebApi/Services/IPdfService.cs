using WebApi.Models;


namespace WebApi.Services
{
    public interface IPdfService
    {
        byte[] GenerateInvoicePdf(InvoiceData data);
    }
}
