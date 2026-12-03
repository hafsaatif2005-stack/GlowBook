
namespace glowbook.Models
{
    public class AppSetting
    {
        public int SettingId { get; set; }

        public string DisplayName { get; set; } = "My GlowBook";

        public string Theme { get; set; } = "Blush Pink";

        public bool ExpiryRemindersEnabled { get; set; } = true;

        public int ReminderDays { get; set; } = 7;
    }
}
