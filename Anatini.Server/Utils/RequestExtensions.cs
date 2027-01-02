using Microsoft.Extensions.Primitives;

namespace Anatini.Server.Utils
{
    public static class RequestExtensions
    {
        public static string? ETagHeader(this HttpRequest request)
        {
            return request.Headers.IfMatch.FirstOrDefault();
        }

        public static bool TryGetFormValue(this HttpRequest request, string key, out string valueResult)
        {
            valueResult = string.Empty;

            if (request.HasFormContentType && request.Form.TryGetValue(key, out StringValues value) && value.Count == 1)
            {
                valueResult = value.ToString();
                return true;
            }

            return false;
        }
    }
}
