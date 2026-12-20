using System.Globalization;
namespace ALNASA.PORTAL.BOL
{
    public static class lang
    {
        // The host sets request culture before model binding.
        public static void setCulture()
        {
            CultureInfo.CurrentCulture = CultureInfo.CreateSpecificCulture(CultureInfo.CurrentUICulture.Name);
        }
    }
}
