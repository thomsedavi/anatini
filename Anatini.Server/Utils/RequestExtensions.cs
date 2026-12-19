using Microsoft.Extensions.Primitives;

namespace Anatini.Server.Utils
{
    public static class RequestExtensions
    {
        public static string? ETagHeader(this HttpRequest request)
        {
            return request.Headers.IfMatch.FirstOrDefault();
        }

        public static bool TryGetFormValue(this HttpRequest request, string key, out string value)
        {
            if (request.HasFormContentType && request.Form.TryGetValue(key, out StringValues stringValues) && stringValues.Count == 1)
            {
                value = stringValues.ToString();
                return true;
            }

            value = string.Empty;
            return false;
        }
    }
}
