using OpenQA.Selenium;
using Reqnroll;
using NUnit.Framework;
using PageObjects.Pages;
using System;

namespace TestLayer.StepDefinitions
{
    [Binding]
    public class AlertsStepDefinitions
    {
        private readonly AlertsPage alertsPage;
        private readonly ScenarioContext scenarioContext;
        public AlertsStepDefinitions(IWebDriver driver, ScenarioContext _scenarioContext)
        {
            alertsPage = new AlertsPage(driver);
            this.scenarioContext = _scenarioContext;
        }

        [Given("Navigate to demoqa website")]
        public void GivenNavigateToDemoqaWebsite()
        {
            // Website is opened in BeforeScenario hook.
        }

        [When("I click on the button")]
        public void WhenIClickOnTheButton()
        {
            string scenarioName =
                TestContext.CurrentContext.Test.Name ?? string.Empty;

            if (scenarioName.Contains(
                "SimpleAlert", StringComparison.OrdinalIgnoreCase))
            {
                alertsPage.ClickSimpleAlertButton();
            }
            else if (scenarioName.Contains(
                "ConfirmationAlert", StringComparison.OrdinalIgnoreCase))
            {
                alertsPage.ClickConfirmAlertButton();
            }
            else if (scenarioName.Contains(
                "PromptAlert", StringComparison.OrdinalIgnoreCase))
            {
                alertsPage.ClickPromptAlertButton();
            }
        }

        // Simple Alert
        [Then("popup opens and i accept the alert")]
        public void ThenPopupOpensAndIAcceptTheAlert()
        {
            alertsPage.AcceptSimpleAlert();
        }

        // Confirmation Alert
        [When("popup opens and i accept the alert")]
        public void WhenPopupOpensAndIAcceptTheAlert()
        {
            alertsPage.AcceptConfirmAlert();
        }

        [When("get the text")]
        public void WhenGetTheText()
        {
            string actualText = alertsPage.ConfirmationMessage();

            Console.WriteLine(actualText);

            Assert.That(actualText, Does.Contain("You selected"));
        }

        [Then("click again on the alert and dismiss the alert")]
        public void ThenClickAgainOnTheAlertAndDismissTheAlert()
        {
            alertsPage.ClickConfirmAlertButton();
            alertsPage.DismissConfirmAlert();
        }

        // Prompt Alert
        [When("popup opens and enter a text")]
        public void WhenPopupOpensAndEnterA()
        {
            
            string enteredText = "hello";
            scenarioContext["textforstoring"] = enteredText;
            alertsPage.SendTextToPromptAlert(enteredText);
        }

        [When("accept the alert")]
        public void WhenAcceptTheAlert()
        {
            alertsPage.AcceptPromptAlert();
        }

        [Then("get the text")]
        public void ThenGetTheText()
        {
            string expectedText= scenarioContext["textforstoring"].ToString();
            string actualText=alertsPage.PromptMessage();
            Assert.That(actualText, Does.Contain(expectedText));
        }
    }
}

