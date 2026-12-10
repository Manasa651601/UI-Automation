using OpenQA.Selenium;
using Reqnroll;
using Reqnroll.BoDi;
using TestLayer.Driver;
using Utilities.Utility;

namespace TestLayer.Hooks
{
    [Binding]
    public sealed class FormHooks
    {
        private readonly IObjectContainer _container;

        public FormHooks(IObjectContainer container)
        {
            _container = container;
        }

        [BeforeScenario("form")]
        public void BeforeScenarioWithTag()
        {
            IWebDriver driver =
                DriverSingleton.Instance.GetDriver("Chrome");

            driver.Manage().Window.Maximize();

            driver.Navigate().GoToUrl(
                "https://www.sreenidhirajakrishnan.com/practice");

            _container.RegisterInstanceAs<IWebDriver>(driver);
        }

        [AfterScenario("form")]
        public void AfterScenario()
        {
            try
            {
                IWebDriver driver = _container.Resolve<IWebDriver>();

                Util_helper.TakeScreenshot(driver);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Screenshot failed: " + ex.Message);
            }
            finally
            {
                DriverSingleton.Instance.QuitDriver("Chrome");
            }
        }
    }
}

