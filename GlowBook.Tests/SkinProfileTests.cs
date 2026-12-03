
using glowbook.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GlowBook.Tests
{
    [TestClass]
    public class SkinProfileTests
    {
        [TestMethod]
        public void SkinProfile_CanStoreSkinType()
        {
            SkinProfile profile = new SkinProfile
            {
                ProfileId = 1,
                SkinType = "Combination"
            };

            Assert.AreEqual(1, profile.ProfileId);
            Assert.AreEqual("Combination", profile.SkinType);
        }

        [TestMethod]
        public void SkinProfile_CanStoreConcernsAndPreferences()
        {
            SkinProfile profile = new SkinProfile
            {
                Concerns = "Acne, Dryness",
                Preferences = "Fragrance-free products",
                Notes = "Sensitive around cheeks"
            };

            Assert.AreEqual("Acne, Dryness", profile.Concerns);
            Assert.AreEqual("Fragrance-free products", profile.Preferences);
            Assert.AreEqual("Sensitive around cheeks", profile.Notes);
        }
    }
}
