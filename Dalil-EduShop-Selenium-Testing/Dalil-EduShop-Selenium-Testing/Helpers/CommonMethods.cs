using ClosedXML.Excel;
using Dalil_EduShop_Selenium_Testing.Data;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Dalil_EduShop_Selenium_Testing.Helpers
{
    public class CommonMethods
    {
        public static void NavigateToURL(string url)
        {
            ManageDriver.driver.Navigate().GoToUrl(url);
        }

        public static void ClearSession()
        {
            // localStorage belongs to the site -> we must be on the site first
            NavigateToURL(GlobalConstants.baseUrl);
            ManageDriver.driver.Manage().Cookies.DeleteAllCookies();
            ((IJavaScriptExecutor)ManageDriver.driver).ExecuteScript(
                "window.localStorage.clear(); window.sessionStorage.clear();"
            );
        }

        public static IWebElement WaitAndFindElement(By by)
        {
            var fluentWait = new DefaultWait<IWebDriver>(ManageDriver.driver)
            {
                Timeout = TimeSpan.FromSeconds(10),
                PollingInterval = TimeSpan.FromMilliseconds(300),
            };

            fluentWait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException)
            );

            return fluentWait.Until(d => d.FindElement(by));
        }

        public static IList<IWebElement> WaitAndFindElements(By by)
        {
            var fluentWait = new DefaultWait<IWebDriver>(ManageDriver.driver)
            {
                Timeout = TimeSpan.FromSeconds(10),
                PollingInterval = TimeSpan.FromMilliseconds(300),
            };

            fluentWait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException)
            );

            return fluentWait.Until(d => d.FindElements(by));
        }

        public static bool WaitForUrl(string expectedUrl)
        {
            var fluentWait = new DefaultWait<IWebDriver>(ManageDriver.driver)
            {
                Timeout = TimeSpan.FromSeconds(10),
                PollingInterval = TimeSpan.FromMilliseconds(300),
            };

            try
            {
                return fluentWait.Until(d => d.Url == expectedUrl);
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public static bool WaitUntil(Func<IWebDriver, bool> condition, int timeoutSeconds = 10)
        {
            var fluentWait = new DefaultWait<IWebDriver>(ManageDriver.driver)
            {
                Timeout = TimeSpan.FromSeconds(timeoutSeconds),
                PollingInterval = TimeSpan.FromMilliseconds(300),
            };

            fluentWait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException)
            );

            try
            {
                return fluentWait.Until(condition);
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public static void ScrollToElement(IWebElement element)
        {
            ((IJavaScriptExecutor)ManageDriver.driver).ExecuteScript(
                "arguments[0].scrollIntoView({behavior: 'instant', block: 'center'});",
                element
            );
            Thread.Sleep(200);
        }

        public static void HighlightElement(IWebElement element)
        {
            if (!GlobalConstants.HighlightElements)
                return;

            IJavaScriptExecutor js = (IJavaScriptExecutor)ManageDriver.driver;
            js.ExecuteScript("arguments[0].style.background='lightpink'", element);
            Thread.Sleep(200);
            js.ExecuteScript("arguments[0].style.background=''", element);
        }

        public static IXLWorksheet ReadExcel(string sheetName)
        {
            XLWorkbook workbook = new XLWorkbook(GlobalConstants.TestDataPath);
            return workbook.Worksheet(sheetName);
        }

        public static string TakeScreenShot()
        {
            Directory.CreateDirectory(GlobalConstants.ScreenShotsPath);

            Screenshot screenshot = ((ITakesScreenshot)ManageDriver.driver).GetScreenshot();
            string fullPath = Path.Combine(
                GlobalConstants.ScreenShotsPath,
                Guid.NewGuid() + "_image.png"
            );
            screenshot.SaveAsFile(fullPath);

            return fullPath;
        }
    }
}
