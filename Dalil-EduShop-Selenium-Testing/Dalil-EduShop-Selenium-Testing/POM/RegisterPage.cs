using Dalil_EduShop_Selenium_Testing.Helpers;
using OpenQA.Selenium;

namespace Dalil_EduShop_Selenium_Testing.POM
{
    public class RegisterPage
    {
        private IWebDriver _driver;

        public RegisterPage(IWebDriver driver)
        {
            _driver = driver;
        }

        private By firstName = By.XPath("//input[@formcontrolname='firstName']");
        private By lastName = By.XPath("//input[@formcontrolname='lastName']");
        private By email = By.XPath("//input[@formcontrolname='email']");
        private By password = By.XPath("//input[@formcontrolname='password']");
        private By confirmPassword = By.XPath("//input[@formcontrolname='confirmPassword']");
        private By submitButton = By.XPath("//button[@type='submit']");

        public void EnterFirstName(string value)
        {
            IWebElement element = CommonMethods.WaitAndFindElement(firstName);
            element.Clear();
            element.SendKeys(value);
        }

        public void EnterLastName(string value)
        {
            IWebElement element = CommonMethods.WaitAndFindElement(lastName);
            element.Clear();
            element.SendKeys(value);
        }

        public void EnterEmail(string value)
        {
            IWebElement element = CommonMethods.WaitAndFindElement(email);
            element.Clear();
            element.SendKeys(value);
        }

        public void EnterPassword(string value)
        {
            IWebElement element = CommonMethods.WaitAndFindElement(password);
            element.Clear();
            element.SendKeys(value);
        }

        public void EnterConfirmPassword(string value)
        {
            IWebElement element = CommonMethods.WaitAndFindElement(confirmPassword);
            element.Clear();
            element.SendKeys(value);
        }

        public void ClickCreateAccount()
        {
            IWebElement element = CommonMethods.WaitAndFindElement(submitButton);
            element.Click();
        }
    }
}
