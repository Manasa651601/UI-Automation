using OpenQA.Selenium;
using Reqnroll;
using Reqnroll.BoDi;
using TestLayer.Driver;

namespace TestLayer.Hooks
{
    [Binding]
    public sealed class AlertsHooks
    {
        private readonly IObjectContainer _container;

        public AlertsHooks(IObjectContainer container)
        {
            _container = container;
        }

        [BeforeScenario("simplealert", "confirmationalert", "promptalert")]
        public void BeforeScenarioWithTag()
        {
            IWebDriver driver =
                DriverSingleton.Instance.GetDriver("Chrome");

            driver.Navigate().GoToUrl(
                "https://demoqa.com/alerts");

            driver.Manage().Window.Maximize();

            _container.RegisterInstanceAs<IWebDriver>(driver);
        }

        [AfterScenario("simplealert", "confirmationalert", "promptalert")]
        public void AfterScenario()
        {
           // IWebDriver driver = _container.Resolve<IWebDriver>();

            DriverSingleton.Instance.QuitDriver("Chrome");
        }
    }
}

