using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Edge;
using System;
using System.Collections.Generic;

namespace TestLayer.Driver
{
    public sealed class DriverSingleton
    {
        
        private static readonly Lazy<DriverSingleton> instance=new Lazy<DriverSingleton>(()=>new DriverSingleton());

        private Dictionary<string, IWebDriver> drivers = new Dictionary<string, IWebDriver>();

        private DriverSingleton()
        {
        }

        public static DriverSingleton Instance
        {
            get
            {
                    return instance.Value;
            }
        }

        public IWebDriver GetDriver(string browser)
        {
            if (!drivers.ContainsKey(browser))
            {
                switch (browser.ToLower())
                {
                    case "chrome":
                        drivers[browser] = new ChromeDriver();
                        break;

                    case "firefox":
                        drivers[browser] = new FirefoxDriver();
                        break;

                    case "edge":
                        drivers[browser] = new EdgeDriver();
                        break;

                    default:
                        throw new ArgumentException("Invalid browser name");
                }

                drivers[browser].Manage().Window.Maximize();
            }

            return drivers[browser];
        }

        public void QuitDriver(string browser = "Chrome")
        {
            if (drivers.ContainsKey(browser))
            {
                drivers[browser].Quit();
                drivers.Remove(browser);
            }
        }
    }
}

