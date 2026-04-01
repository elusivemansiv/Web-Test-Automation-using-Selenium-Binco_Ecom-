using System;
using BincoEcom_Test_Automation.Framework.Pages;
using NUnit.Framework;

namespace BincoEcom_Test_Automation.Framework.Tests
{
    public class RegisterTest : BaseTest
    {
        private HomePage homePage;
        private RegisterPage registerPage;

        [SetUp]
        public void BeforeTest()
        {
            homePage = new HomePage();
            registerPage = new RegisterPage();
        }

        [Test, Description("Test User Registration functionality")]
        public void RegisterNewUserTest()
        {
            // 1. Navigate to Registration Page
            Assert.That(homePage.State.WaitForDisplayed(), Is.True, "Home Page was not displayed.");
            homePage.ClickRegister();

            // 2. Load test data and generate a unique identifier
            string firstName = testData.GetValue<string>("First_Name");
            string lastName = testData.GetValue<string>("Last_Name");
            string email = testData.GetValue<string>("Email");
            string username = testData.GetValue<string>("Username");
            string password = testData.GetValue<string>("Password");
            
            // Appending a GUID to their User/Email prefix to make it unique per test run
            string uniqueUsername = $"{username}_{Guid.NewGuid().ToString().Substring(0, 5)}";
            string uniqueEmail = $"test_{Guid.NewGuid().ToString().Substring(0, 5)}@bincoecom.com";

            // 3. Fill and Submit form
            Assert.That(registerPage.State.WaitForDisplayed(), Is.True, "Register Page was not displayed.");
            registerPage.FillRegistrationForm(firstName, lastName, uniqueUsername, uniqueEmail, password);
            registerPage.SubmitRegistration();

            // 4. Verify Registration Success
            string successMsg = registerPage.GetSuccessMessage();
            Assert.That(successMsg.ToLower(), Does.Contain("completed").Or.Contain("success"), "Registration failed or success text mismatched.");
        }
    }
}
