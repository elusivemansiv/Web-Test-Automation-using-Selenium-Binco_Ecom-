using BincoEcom_Test_Automation.Framework.Pages;
using NUnit.Framework;

namespace BincoEcom_Test_Automation.Framework.Tests
{
    public class LoginTest : BaseTest
    {
        private HomePage homePage;
        private LoginPage loginPage;

        [SetUp]
        public void BeforeTest()
        {
            homePage = new HomePage();
            loginPage = new LoginPage();
        }

        [Test, Description("Test Valid Login functionality using JSON credentials")]
        public void ValidLoginTest()
        {
            // 1. Navigate to Login Page
            Assert.That(homePage.State.WaitForDisplayed(), Is.True, "Home Page was not displayed.");
            homePage.ClickLogin();

            // 2. Perform Login with Test Data
            string userName = testData.GetValue<string>("Username");
            string password = testData.GetValue<string>("Password");

            Assert.That(loginPage.State.WaitForDisplayed(), Is.True, "Login Page was not displayed.");
            loginPage.Login(userName, password);

            // 3. Verify Login
            // Add assertion depending on logged-in state, for example checking if "My account" is visible
            // For now simply assert the error is NOT displayed
            Assert.That(loginPage.IsErrorMessageDisplayed(), Is.False, "Login should have been successful but an error was shown.");
        }

        [Test, Description("Test Invalid Login functionality")]
        public void InvalidLoginTest()
        {
            homePage.ClickLogin();

            loginPage.Login("invalidEmail@test.com", "wrongPass123");

            Assert.That(loginPage.IsErrorMessageDisplayed(), Is.True, "Error message should be displayed for invalid login.");
            Assert.That(loginPage.GetErrorMessage(), Is.Not.Empty, "Error message text is empty.");
        }
    }
}
