using System.Text.Json;

namespace WebApi.Infrastructure
{
    public class MaskedRequestBodyMiddleware
    {
        private readonly RequestDelegate _next;

        public MaskedRequestBodyMiddleware(RequestDelegate next_)
        {
            _next = next_;
        }

        public async Task Invoke(HttpContext context_)
        {
            context_.Request.EnableBuffering();

            using var reader = new StreamReader(context_.Request.Body, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            context_.Request.Body.Position = 0;

            string sanitized = body;

            try
            {
                var dict = JsonSerializer.Deserialize<Dictionary<string, object>>(body);
                if (dict != null)
                {
                    if (dict.ContainsKey("password"))
                        dict["password"] = "***";

                    sanitized = JsonSerializer.Serialize(dict);
                }
            }
            catch
            {
                // ignore if not json
            }

            context_.Items["SanitizedBody"] = sanitized;

            await _next(context_);
        }
    }

}
