namespace WonderLog_Api.Middleware
{
    public enum DeviceType
    {
        Desktop,
        Mobile,
        Tablet,
        Bot,
        Unknown
    }

    public class DeviceInfo
    {
        public DeviceType DeviceType { get; set; }
        public string OperatingSystem { get; set; } = "Unknown";
        public string Browser { get; set; } = "Unknown";
        public bool IsKnownBot { get; set; }
        public string RawUserAgent { get; set; } = string.Empty;
    }
}
