using OpenQA.Selenium;
using Utilities.Utility;
namespace PageObjects.Pages
{
    public class Login
    {
        private readonly IWebDriver driver;
        public Login(IWebDriver driver)
        {
            this.driver = driver;
        }
        private const string usernameField = "//input[@id='user-name']";
        private const string passwordField = "//input[@id='password']";
        private const string loginbutton = "//input[@id='login-button']";
        private const string pagetitle = "//div[contains(text(),'Swag Labs')]";

        public void EnterUsername(string username)
        {
            driver.EnterText( usernameField, username);
        }
        public void EnterPassword(string password) {
            driver.EnterText(passwordField, password);
            }
        public void ClickonLogin()
        {
            driver.ClickElement(loginbutton);
        }
        public void PageTitle()
        {
            driver.ValidateTitle(pagetitle);
        }
    }
}
