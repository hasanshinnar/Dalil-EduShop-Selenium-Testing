using Dalil_EduShop_Selenium_Testing.Helpers;
using OpenQA.Selenium;

namespace Dalil_EduShop_Selenium_Testing.POM
{
    public class LoginPage
    {
        private IWebDriver _driver;

        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
        }

        private By email = By.XPath("//input[@type='email']");
        private By password = By.XPath("//input[@type='password']");
        private By submitButton = By.XPath("//button[@type='submit']");
        private By errorAlert = By.CssSelector(".alert-danger");

        public void EnterEmail(string value)
        {
            IWebElement element = CommonMethods.WaitAndFindElement(email);
            CommonMethods.HighlightElement(element);
            element.Clear();
            element.SendKeys(value);
        }

        public void EnterPassword(string value)
        {
            IWebElement element = CommonMethods.WaitAndFindElement(password);
            CommonMethods.HighlightElement(element);
            element.Clear();
            element.SendKeys(value);
        }

        public void ClickSubmitButton()
        {
            IWebElement element = CommonMethods.WaitAndFindElement(submitButton);
            CommonMethods.HighlightElement(element);
            element.Click();
        }

        public string GetErrorMessage()
        {
            return CommonMethods.WaitAndFindElement(errorAlert).Text;
        }
    }
}
