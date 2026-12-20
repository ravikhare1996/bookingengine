namespace WebApi.PriceHint
{
    public interface ICurrencyConverter
    {
        decimal ToINR(string currency, decimal amount);
    }

}
