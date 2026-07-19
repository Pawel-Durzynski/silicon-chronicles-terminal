namespace SiliconChronicles.Core.Configurations
{
    public class AppSettings
    {
        protected const int DefaultTimeoutValue = 77;
        public virtual int DefaultTimeout { get; set; } = DefaultTimeoutValue;
        public TimeSpan DefaultTimeoutTimeSpan => TimeSpan.FromMinutes(DefaultTimeout);
        public int DefaultTimeoutSeconds => DefaultTimeout * 60;
        public string? DefaultCulture { get; set; }
        public string? Environment { get; set; }
    }
}
