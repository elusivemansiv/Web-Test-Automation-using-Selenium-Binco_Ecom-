using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace BincoEcom_Test_Automation.Framework.Pages
{
    public class LoginPage : Form
    {
        private readonly ITextBox username = ElementFactory.GetTextBox(By.Name("username"), "Email Field");
        private readonly ITextBox password = ElementFactory.GetTextBox(By.Name("password"), "Password Field");
        private readonly IButton btnLogin = ElementFactory.GetButton(By.XPath(" //button[@type='submit' and @class='auth-btn']"), "Login Button");
        private readonly ILabel lblErrorMessage = ElementFactory.GetLabel(By.CssSelector(".message-error"), "Login Error Message");

        public LoginPage() : base(By.Name("username"), "Login Page")
        {
        }

        public void Login(string user, string pass)
        {
            username.ClearAndType(user);
            password.ClearAndType(pass);
            btnLogin.ClickAndWait();
        }

        public string GetErrorMessage()
        {
            return lblErrorMessage.GetText();
        }

        public bool IsErrorMessageDisplayed()
        {
            return lblErrorMessage.State.WaitForDisplayed();
        }
    }
}
