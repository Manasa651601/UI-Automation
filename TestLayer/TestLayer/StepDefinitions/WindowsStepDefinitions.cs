using System;
using OpenQA.Selenium;
using Reqnroll;
using PageObjects.Pages;

namespace TestLayer.StepDefinitions
{
    [Binding]
    public class WindowsStepDefinitions
    {
        private readonly IWebDriver driver;
        private readonly WindowsPage windows;
        public WindowsStepDefinitions(IWebDriver driver)
        {
            this.driver = driver;
            windows = new WindowsPage(driver);
        }

        [Given("Navigate to demoqa browser windows website")]
        public void GivenNavigateToDemoqaBrowserWindowsWebsite()
        {
            //takes from hooks
        }

        [When("I click on Newtab button new tab opens")]
        public void WhenIClickOnNewtabButtonNewTabOpens()
        {
           windows.ClickNewTabButton();
        }

        [Then("get the text from new tab and print it")]
        public void ThenGetTheTextFromNewTabAndPrintIt()
        {
            windows.NewTabMessage();
        }

        [When("I click on Newwindow button new window opens")]
        public void WhenIClickOnNewwindowButtonNewWindowOpens()
        {
            windows.ClickNewWindowButton();
        }

        [When("get the text from new window and print it")]
        public void WhenGetTheTextFromNewWindowAndPrintIt()
        {
            windows.NewTabMessage();
        }

        [When("Close that window")]
        public void WhenCloseThatWindow()
        {
            driver.Close();
        }

        [Then("should comback to main window")]
        public void ThenShouldCombackToMainWindow()
        {

            windows.SwitchbackToMainWindowAndgetPageTitle();
        }

    }
}
