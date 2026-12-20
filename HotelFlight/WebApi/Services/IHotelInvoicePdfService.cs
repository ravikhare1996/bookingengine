using WebApi.Models;


namespace WebApi.Services
{
    public interface IHotelInvoicePdfService
    {
        byte[] GenerateHotelInvoicePdf(HotelInvoiceData data);
    }
}
