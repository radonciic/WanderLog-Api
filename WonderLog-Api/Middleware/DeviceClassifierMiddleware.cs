using UAParser;

namespace WonderLog_Api.Middleware
{
    public class DeviceClassifierMiddleware(RequestDelegate next, ILogger<DeviceClassifierMiddleware> logger)
    {
        private static readonly Parser _parser = Parser.GetDefault();

        // Prepoznati "dobri" botovi (npr. Googlebot) - ne blokiramo njih, samo nepoznate/sumnjive.
        private static readonly string[] _knownBotSignatures =
        {
            "googlebot", "bingbot", "duckduckbot", "slurp", "baiduspider",
            "yandexbot", "facebookexternalhit", "twitterbot", "applebot"
        };

        public async Task InvokeAsync(HttpContext context)
        {
            var userAgentString = context.Request.Headers.UserAgent.ToString();
            var deviceInfo = Classify(userAgentString);

            context.Items["DeviceInfo"] = deviceInfo;

            logger.LogInformation(
                "Device classified: {DeviceType} | OS: {OperatingSystem} | Browser: {Browser} | Path: {Path}",
                deviceInfo.DeviceType, deviceInfo.OperatingSystem, deviceInfo.Browser, context.Request.Path);

            // Blokiranje nepoznatih botova na endpoint-ima obelezenim [BlockUnknownBots]
            var endpoint = context.GetEndpoint();
            var requiresBotBlock = endpoint?.Metadata.GetMetadata<BlockUnknownBotsAttribute>() != null;

            if (requiresBotBlock && deviceInfo.DeviceType == DeviceType.Bot && !deviceInfo.IsKnownBot)
            {
                logger.LogWarning(
                    "Blocked unknown bot on sensitive endpoint: {Path} | User-Agent: {UserAgent}",
                    context.Request.Path, userAgentString);

                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsync("Access denied.");
                return;
            }

            await next(context);
        }

        private static DeviceInfo Classify(string userAgentString)
        {
            if (string.IsNullOrWhiteSpace(userAgentString))
            {
                return new DeviceInfo
                {
                    DeviceType = DeviceType.Unknown,
                    RawUserAgent = string.Empty
                };
            }

            var clientInfo = _parser.Parse(userAgentString);
            var uaLower = userAgentString.ToLowerInvariant();

            var isKnownBot = _knownBotSignatures.Any(sig => uaLower.Contains(sig));
            var looksLikeBot = isKnownBot
                || uaLower.Contains("bot")
                || uaLower.Contains("spider")
                || uaLower.Contains("crawler")
                || clientInfo.Device.Family == "Spider";

            var deviceType = looksLikeBot
                ? DeviceType.Bot
                : clientInfo.Device.Family switch
                {
                    "iPad" or "Tablet" => DeviceType.Tablet,
                    var f when f != null && f.Contains("Phone", StringComparison.OrdinalIgnoreCase) => DeviceType.Mobile,
                    "Other" => DeviceType.Desktop,
                    _ => DeviceType.Desktop
                };

            return new DeviceInfo
            {
                DeviceType = deviceType,
                OperatingSystem = clientInfo.OS.Family ?? "Unknown",
                Browser = clientInfo.UA.Family ?? "Unknown",
                IsKnownBot = isKnownBot,
                RawUserAgent = userAgentString
            };
        }
    }

    
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class BlockUnknownBotsAttribute : Attribute
    {
    }

    public static class DeviceClassifierMiddlewareExtensions
    {
        public static IApplicationBuilder UseDeviceClassifier(this IApplicationBuilder app)
        {
            return app.UseMiddleware<DeviceClassifierMiddleware>();
        }
    }
}
