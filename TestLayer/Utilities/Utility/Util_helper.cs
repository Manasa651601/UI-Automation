using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using System.Linq;

namespace Utilities.Utility
{
    public static class Util_helper
    {
        // Explicit Wait
        private static WebDriverWait GetWait(this IWebDriver driver,int timeoutInSeconds = 20)
        {
            return new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
        }

        // Find Element
        public static IWebElement FindElementByXPath(this IWebDriver driver,string xpath, int timeoutInSeconds = 10)
        {
            return driver.GetWait(timeoutInSeconds).Until(d => d.FindElement(By.XPath(xpath)));
        }

        // Wait for Visible Element
        public static IWebElement WaitForVisibleElement(
            this IWebDriver driver,
            string xpath,
            int timeoutInSeconds = 10)
        {
            return driver.GetWait(timeoutInSeconds).Until(d =>
            {
                var element = d.FindElement(By.XPath(xpath));
                return element.Displayed ? element : null;
            });
        }

        // Enter Text
        public static void EnterText(
            this IWebDriver driver,
            string xpath,
            string text,
            int timeoutInSeconds = 20)
        {
            driver.FindElementByXPath(xpath, timeoutInSeconds)
                  .SendKeys(text);
        }

        // Click Element
        public static void ClickElement(
            this IWebDriver driver,
            string xpath,
            int timeoutInSeconds = 20)
        {
            driver.FindElementByXPath(xpath, timeoutInSeconds)
                  .Click();
        }

        // Validate Title / Get Text
        public static void ValidateTitle(
            this IWebDriver driver,
            string xpath,
            int timeoutInSeconds = 20)
        {
            Console.WriteLine(driver.GetText(xpath, timeoutInSeconds));
        }

        public static string GetText(
            this IWebDriver driver,
            string xpath,
            int timeoutInSeconds = 20)
        {
            return driver.FindElementByXPath(xpath, timeoutInSeconds).Text;
        }

        // Alerts
        public static void AcceptAlert(
            this IWebDriver driver,
            int timeoutInSeconds = 20)
        {
            IAlert alert = driver.GetWait(timeoutInSeconds).Until(d =>
            {
                try
                {
                    return d.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            });

            alert.Accept();
        }

        public static void DismissAlert(
            this IWebDriver driver,
            int timeoutInSeconds = 20)
        {
            IAlert alert = driver.GetWait(timeoutInSeconds).Until(d =>
            {
                try
                {
                    return d.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            });

            alert.Dismiss();
        }

        public static void SendTextToAlert(
            this IWebDriver driver,
            string text,
            int timeoutInSeconds = 20)
        {
            IAlert alert = driver.GetWait(timeoutInSeconds).Until(d =>
            {
                try
                {
                    return d.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            });

            alert.SendKeys(text);
        }

        // File Upload
        public static void FileUpload(
            this IWebDriver driver,
            string xpath,
            string filePath,
            int timeoutInSeconds = 20)
        {
            driver.FindElementByXPath(xpath, timeoutInSeconds)
                  .SendKeys(filePath);
        }

        // Screenshot
        public static void TakeScreenshot(this IWebDriver driver)
        {
            string folderPath = @"C:\Screenshots\";

            Directory.CreateDirectory(folderPath);

            string fileName =
                $"Result_{DateTime.Now:yyyyMMdd_HHmmss}.png";

            string path = Path.Combine(folderPath, fileName);

            ((ITakesScreenshot)driver)
                .GetScreenshot()
                .SaveAsFile(path);

            Console.WriteLine("Screenshot saved at: " + path);
        }

        // Switch to Frame
        public static void SwitchtoFrame(
            this IWebDriver driver,
            string xpath,
            int timeoutInSeconds = 20)
        {
            IWebElement element =
                driver.FindElementByXPath(xpath, timeoutInSeconds);

            driver.SwitchTo().Frame(element);
        }

        // Actions Click
        public static void ActionsClassClick(
            this IWebDriver driver,
            string xpath,
            int timeoutInSeconds = 20)
        {
            IWebElement element =
                driver.FindElementByXPath(xpath, timeoutInSeconds);

            new Actions(driver)
                .MoveToElement(element)
                .Click()
                .Perform();
        }

        // Right Click
        public static void ActionsClassRightClick(
            this IWebDriver driver,
            string xpath,
            int timeoutInSeconds = 20)
        {
            IWebElement element =
                driver.FindElementByXPath(xpath, timeoutInSeconds);

            new Actions(driver)
                .MoveToElement(element)
                .ContextClick()
                .Perform();
        }

        // Actions Dropdown
        public static void ActionsClassAutoFillDropdown(
            this IWebDriver driver,
            string xpath,
            string text,
            int timeoutInSeconds = 20)
        {
            IWebElement element =
                driver.FindElementByXPath(xpath, timeoutInSeconds);

            new Actions(driver)
                .MoveToElement(element)
                .Click()
                .SendKeys(text)
                .SendKeys(Keys.Enter)
                .Perform();
        }

        // Actions Enter Text
        public static void ActionsClassEnterText(
            this IWebDriver driver,
            string xpath,
            string text,
            int timeoutInSeconds = 20)
        {
            IWebElement element =
                driver.FindElementByXPath(xpath, timeoutInSeconds);

            new Actions(driver)
                .MoveToElement(element)
                .Click()
                .SendKeys(text)
                .Perform();
        }

        // Bootstrap Dropdown
        public static void BootStrapDropdown(
            this IWebDriver driver,
            string xpath1,
            string xpath2,
            int timeoutInSeconds = 20)
        {
            driver.ClickElement(xpath1, timeoutInSeconds);
            driver.ClickElement(xpath2, timeoutInSeconds);
        }

        // Scroll to Element
        public static void ActionsScrollToElement(
            this IWebDriver driver,
            string xpath,
            int timeoutInSeconds = 20)
        {
            IWebElement element =
                driver.FindElementByXPath(xpath, timeoutInSeconds);

            new Actions(driver)
                .MoveToElement(element)
                .Perform();
        }

        // JavaScript Scroll and Click
        public static void JavascriptScrollToElementandClick(
            this IWebDriver driver,
            string xpath,
            int timeoutInSeconds = 20)
        {
            IWebElement element =
                driver.FindElementByXPath(xpath, timeoutInSeconds);

            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;

            js.ExecuteScript(
                "arguments[0].scrollIntoView({block:'center'});",
                element);

            element.Click();
        }

        // Scroll to End
        public static void ActionsScrolltoEnd(this IWebDriver driver)
        {
            new Actions(driver)
                .SendKeys(Keys.Control + Keys.End)
                .Perform();
        }

        // Switch to New Tab
        public static void SwitchToNewTab(this IWebDriver driver)
        {
            string currentWindowHandle = driver.CurrentWindowHandle;

            var allWindowHandles = driver.WindowHandles;

            foreach (var handle in allWindowHandles)
            {
                if (handle != currentWindowHandle)
                {
                    driver.SwitchTo().Window(handle);
                    break;
                }
            }
        }

        // Switch to Default Window
        public static void SwitchToDefaultWindow(this IWebDriver driver)
        {
            string mainWindow = driver.WindowHandles.First();

            driver.SwitchTo().Window(mainWindow);
        }
    }
}
