using OpenQA.Selenium;
using Reqnroll;
using Reqnroll.BoDi;
using TestLayer.Driver;

namespace TestLayer.Hooks
{
    [Binding]
    public sealed class WindowHooks
    {
        private readonly IObjectContainer _container;

        public WindowHooks(IObjectContainer container)
        {
            _container = container;
        }

        [BeforeScenario("Newtab", "Newwindow")]
        public void BeforeScenarioWithTag()
        {
            IWebDriver driver =
                DriverSingleton.Instance.GetDriver("Chrome");

            driver.Navigate().GoToUrl(
                "https://demoqa.com/browser-windows");

            driver.Manage().Window.Maximize();

            _container.RegisterInstanceAs<IWebDriver>(driver);
        }

        [AfterScenario("Newtab", "Newwindow")]
        public void AfterScenario()
        {
           // IWebDriver driver = _container.Resolve<IWebDriver>();

            DriverSingleton.Instance.QuitDriver("Chrome");
        }
    }
}

