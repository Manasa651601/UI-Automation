using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;
using Reqnroll.BoDi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestLayer.Driver;

namespace TestLayer.Hooks
{
    [Binding]
    public sealed class LoginHooks
    {
        private readonly IObjectContainer _container;
        //constructor
        public LoginHooks(IObjectContainer container)
        {
            _container = container;
        }

        [BeforeScenario("login")]
        public void BeforeScenario()
        {
            IWebDriver driver = DriverSingleton.Instance.GetDriver("Chrome"); 
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");
            _container.RegisterInstanceAs<IWebDriver>(driver);

        }
        [AfterScenario("login")]
        public void AfterScenario()
        {
            //IWebDriver driver = _container.Resolve<IWebDriver>();
            DriverSingleton.Instance.QuitDriver("Chrome");
        }
    }
}
