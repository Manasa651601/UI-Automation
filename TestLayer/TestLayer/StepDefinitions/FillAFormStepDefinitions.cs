using NUnit.Framework;
using OpenQA.Selenium;
using PageObjects.Pages;
using Reqnroll;
using System;
using System.Diagnostics.Metrics;

namespace TestLayer.StepDefinitions
{
    [Binding]
    public class FillAFormStepDefinitions
    {
        private readonly IWebDriver driver;
        private readonly Form form;
        public FillAFormStepDefinitions(IWebDriver driver)
        {
            this.driver = driver;
            form = new Form(driver);
        }
        [Given("Navigate to practice form website")]
        public void GivenNavigateToPracticeFormWebsite()
        {
            //uses from beforescenario
        }

        [When("I enter name ,password,email,mobile number")]
        public void WhenIEnterNamePasswordEmailMobileNumber()
        {
            form.Name("manasa");
            form.Password("1234");
            form.EnterEmail("abc@gmail.com");
            form.EnterMobile("9876543210");

        }

        [When("I click on Submit")]
        public void WhenIClickOnSubmit()
        {

            form.ClickSubmit();
        }

        [Then("the confirmation message")]
        public void ThenTheConfirmationMessage()
        {
            form.ReadFromConfirmationMessage();
        }

    }
}
