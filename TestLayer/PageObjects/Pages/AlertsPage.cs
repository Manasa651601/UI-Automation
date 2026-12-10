using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities.Utility;

namespace PageObjects.Pages
{
    public class AlertsPage
    {
        private readonly IWebDriver driver;
        public AlertsPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private const string simplealertbutton= "//button[@id='alertButton']";
        private const string confirmalertbutton= "//button[@id='confirmButton']";
        private const string promptalertbutton = "//button[@id='promtButton']";
        private const string confirmationmessage= "//span[@id='confirmResult']";
        private const string promptmessage= "//span[@id='promptResult']";
        
        public void ClickSimpleAlertButton()
        {
             driver.ClickElement(simplealertbutton);
        }

        public void AcceptSimpleAlert()
        {
            driver.AcceptAlert();
        }

        public void ClickConfirmAlertButton()
        {
            driver.ClickElement(confirmalertbutton);
        }

        public void DismissConfirmAlert()
        {
            driver.DismissAlert();
        }
        public void AcceptConfirmAlert()
        {
            driver.AcceptAlert();
        }

        public void SendTextToPromptAlert(string text)
        {
            driver.SendTextToAlert(text);
        }

        public void ClickPromptAlertButton()
        {
            driver.ClickElement(promptalertbutton);
        }

        public void DismissPromptAlert()
        {
            driver.DismissAlert();
        }
        public void AcceptPromptAlert()
        {
            driver.AcceptAlert();
        }

        public string ConfirmationMessage()
        {
            return driver.GetText(confirmationmessage);
        }
        
        public string PromptMessage()
        {
            return driver.GetText(promptmessage);
        }

    }
}
