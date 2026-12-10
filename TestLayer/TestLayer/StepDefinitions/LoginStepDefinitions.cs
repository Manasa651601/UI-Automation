using System;
using OpenQA.Selenium;
using Reqnroll;
using PageObjects.Pages;
namespace TestLayer.StepDefinitions
{
    [Binding]
    public class LoginStepDefinitions
    {
        private readonly IWebDriver driver;
        private readonly Login login;

        public LoginStepDefinitions(IWebDriver driver) 
        {
            this.driver = driver;
            login = new Login(driver);
        }

        [Given("I navigate to saucedemo website")]
        public void GivenINavigateToSaucedemoWebsite()
        {
            //uses from beforescenario
        }


        [Given("I enter username {string}")]
        public void GivenIEnterUsername(string username)
        {
            login.EnterUsername(username);
        }

        [Given("I enter password {string}")]
        public void GivenIEnterPassword(string password)
        {
            login.EnterUsername(password);
        }

        [When("I click on login button")]
        public void WhenIClickOnLoginButton()
        {
            login.ClickonLogin();
        }

        [Then("lands on homepage")]
        public void ThenLandsOnHomepage()
        {
            login.PageTitle();
        }

    }
}
