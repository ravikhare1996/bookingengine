namespace ALNASA.PORTAL.UI.Infrastructure
{
    public static class RequestExtensions
    {
        public static bool IsAjaxRequest(this System.Web.HttpRequest request) =>
            string.Equals(request.Headers["X-Requested-With"], "XMLHttpRequest", System.StringComparison.OrdinalIgnoreCase);

        public static bool IsAjaxRequest(this Microsoft.AspNetCore.Http.HttpRequest request) =>
            request != null && string.Equals(request.Headers["X-Requested-With"], "XMLHttpRequest", System.StringComparison.OrdinalIgnoreCase);
    }
}
