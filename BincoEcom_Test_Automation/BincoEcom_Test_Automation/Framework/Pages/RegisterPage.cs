using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace BincoEcom_Test_Automation.Framework.Pages
{
    public class RegisterPage : Form
    {
        
        private readonly ITextBox tbxFirstName = ElementFactory.GetTextBox(By.Name("first_name"), "First Name");
        private readonly ITextBox tbxLastName = ElementFactory.GetTextBox(By.Name("last_name"), "Last Name");
        private readonly ITextBox tbxUsername = ElementFactory.GetTextBox(By.Name("username"), "User Name");
        private readonly ITextBox tbxEmail = ElementFactory.GetTextBox(By.Name("email"), "Email");
        private readonly ITextBox tbxPassword = ElementFactory.GetTextBox(By.Id("password"), "Password");
        private readonly ITextBox tbxConfirmPassword = ElementFactory.GetTextBox(By.Id("confirm_password"), "Confirm Password");
        private readonly IButton btnRegister = ElementFactory.GetButton(By.XPath("//button[@type='submit' and contains(@class, 'auth-btn')]"), "Register Button");
        private readonly ILabel lblSuccessMessage = ElementFactory.GetLabel(By.CssSelector(".result, .success-msg"), "Registration Success Message");

        public RegisterPage() : base(By.Name("first_name"), "Register Page") // Changed to an element we know exists from user's locators
        {
        }

        public void FillRegistrationForm(string firstName, string lastName,string Username, string email, string password)
        {
           
            tbxFirstName.ClearAndType(firstName);
            tbxLastName.ClearAndType(lastName);
            tbxUsername.ClearAndType(Username);
            tbxEmail.ClearAndType(email);
            tbxPassword.ClearAndType(password);
            tbxConfirmPassword.ClearAndType(password);
        }

        public void SubmitRegistration()
        {
            btnRegister.ClickAndWait();
        }

        public string GetSuccessMessage()
        {
            lblSuccessMessage.State.WaitForDisplayed();
            return lblSuccessMessage.GetText();
        }
    }
}
