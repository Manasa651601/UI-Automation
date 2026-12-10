
using OpenQA.Selenium;
using System.Collections.Generic;
using Utilities.Utility;
using static System.Net.Mime.MediaTypeNames;

namespace PageObjects.Pages
{
    public class Form
    {
        private readonly IWebDriver driver;

        public Form(IWebDriver driver)
        {
            this.driver = driver;
        }

        // Locators
        private const string name = "//input[@id='text-input']";
        private const string password = "//input[@id='password-input']";
        private const string email= "//input[@id='email-input']";
        private const string phone= "//input[@id='text-input']";
        private const string submitbutton = "//button[@id='form-submit']";
        private const string confirmationmessage = "//p[contains(text(),'Form submitted successfully')]";



        // First Name
        public void Name(string text)
        {
            driver.EnterText(name, text);
        }

        // Last Name
        public void Password(string text)
        {
            driver.ActionsClassEnterText(password, text);
        }

        // Email
        public void EnterEmail(string text)
        {
            driver.EnterText(email, text);
        }


        // Mobile
        public void EnterMobile(string text)
        {
            driver.ActionsClassEnterText(phone, text);
        }

        // Submit
        public void ClickSubmit()
        {
            driver.JavascriptScrollToElementandClick(submitbutton);
        }

        // Confirmation Details
        public void ReadFromConfirmationMessage()
        {
            driver.GetText(confirmationmessage);
        }
    }
}
