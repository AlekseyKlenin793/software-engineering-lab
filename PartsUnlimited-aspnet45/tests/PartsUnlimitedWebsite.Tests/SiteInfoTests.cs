using Microsoft.VisualStudio.TestTools.UnitTesting;
using PartsUnlimitedWebsite;

namespace PartsUnlimitedWebsite.Tests
{
    [TestClass]
    public class SiteInfoTests
    {
        [TestMethod]
        public void GetWelcomeMessage_ReturnsExpectedText()
        {
            string result = SiteInfo.GetWelcomeMessage();

            Assert.AreEqual(
                "Welcome to PartsUnlimited!",
                result
            );
        }

        [TestMethod]
        public void GetWelcomeMessage_IsNotEmpty()
        {
            string result = SiteInfo.GetWelcomeMessage();

            Assert.IsFalse(
                string.IsNullOrWhiteSpace(result)
            );
        }

        [TestMethod]
        public void GetWelcomeMessage_ReturnsSameResult()
        {
            string first = SiteInfo.GetWelcomeMessage();
            string second = SiteInfo.GetWelcomeMessage();

            Assert.AreEqual(first, second);
        }
    }
}
