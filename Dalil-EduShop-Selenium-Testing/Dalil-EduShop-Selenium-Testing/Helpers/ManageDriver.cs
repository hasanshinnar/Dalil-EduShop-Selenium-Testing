using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Dalil_EduShop_Selenium_Testing.Helpers
{
    public class ManageDriver
    {
        public static IWebDriver driver = null!;

        public static void InitDriver()
        {
            ChromeOptions options = new ChromeOptions();
            driver = new ChromeDriver(options);
        }

        public static void MaximizeDriver()
        {
            InitDriver();
            driver.Manage().Window.Maximize();
        }

        public static void CloseDriver()
        {
            if (driver != null)
            {
                driver.Quit();
                driver = null!;
            }
        }
    }
}
