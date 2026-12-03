
using glowbook.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GlowBook.Tests
{
    [TestClass]
    public class AppSettingTests
    {
        [TestMethod]
        public void AppSetting_DefaultValues_AreCorrect()
        {
            AppSetting setting = new AppSetting();

            Assert.AreEqual("My GlowBook", setting.DisplayName);
            Assert.AreEqual("Blush Pink", setting.Theme);
            Assert.IsTrue(setting.ExpiryRemindersEnabled);
            Assert.AreEqual(7, setting.ReminderDays);
        }

        [TestMethod]
        public void AppSetting_CanUpdateSettings()
        {
            AppSetting setting = new AppSetting
            {
                DisplayName = "My Skincare",
                Theme = "Light Beige",
                ExpiryRemindersEnabled = false,
                ReminderDays = 14
            };

            Assert.AreEqual("My Skincare", setting.DisplayName);
            Assert.AreEqual("Light Beige", setting.Theme);
            Assert.IsFalse(setting.ExpiryRemindersEnabled);
            Assert.AreEqual(14, setting.ReminderDays);
        }
    }
}
