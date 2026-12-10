namespace DrainGuard.Services
{
    public static class LanguageHelper
    {
        public const string CookieName = "DrainGuard_Lang";

        public static bool IsBangla(HttpContext? httpContext)
        {
            return string.Equals(httpContext?.Request.Cookies[CookieName], "bn", StringComparison.OrdinalIgnoreCase);
        }

        public static string T(HttpContext? httpContext, string en, string bn)
        {
            return IsBangla(httpContext) ? bn : en;
        }
    }
}
