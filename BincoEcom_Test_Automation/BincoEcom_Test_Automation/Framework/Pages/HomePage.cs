using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace BincoEcom_Test_Automation.Framework.Pages
{
    public class HomePage : Form
    {
        private readonly ILink lnkLogin = ElementFactory.GetLink(By.XPath("//a[contains(text(), 'Sign In') or contains(text(), 'Login')]"), "Login Link");
        private readonly ILink lnkRegister = ElementFactory.GetLink(By.XPath("//a[contains(text(), 'Register') or contains(text(), 'Sign Up')]"), "Register Link");

        public HomePage() : base(By.XPath("//body"), "Home Page View") // Generic base locator to avoid crash on init
        {
        }

        public void ClickLogin()
        {
            lnkLogin.ClickAndWait();
        }

        public void ClickRegister()
        {
            lnkRegister.ClickAndWait();
        }
    }
}
