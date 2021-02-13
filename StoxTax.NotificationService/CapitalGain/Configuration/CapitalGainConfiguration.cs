namespace StoxTax.NotificationService.CapitalGain.Configuration
{
    class CapitalGainConfiguration
    {
        public string? Email { get; set; }
        public string? SubjectTag { get; set; }
        public int[]? DailyReminderDays { get; set; }
        public int DailyReminderTime { get; set; }
        public int DailyParsingTime { get; set; }
    }
}
