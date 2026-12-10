using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities.Utility;

namespace PageObjects.Pages
{
    public class WindowsPage
    {
        private readonly IWebDriver driver;
        public WindowsPage(IWebDriver driver)
        {
            this.driver = driver;
        }
        private const string newtabbutton = "//button[@id='tabButton']";
        private const string newwindowbutton = "//button[@id='windowButton']";
        private const string newtabmessage = "//h1[@id='sampleHeading']";
        private const string browserwindowtitle = "//h1[contains(text(),'Browser Windows')]";

        public void ClickNewTabButton()
        {
            driver.ClickElement(newtabbutton);
        }
        public void ClickNewWindowButton()
        {
            driver.ClickElement(newwindowbutton);
        }
        public void NewTabMessage()
        {
            driver.SwitchToNewTab();
            driver.GetText(newtabmessage);
        }
        public void SwitchbackToMainWindowAndgetPageTitle()
        {
            driver.SwitchToDefaultWindow();
            driver.GetText(browserwindowtitle);
        }
    }
}
