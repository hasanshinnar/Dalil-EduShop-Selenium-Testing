using Dalil_EduShop_Selenium_Testing.Helpers;
using OpenQA.Selenium;

namespace Dalil_EduShop_Selenium_Testing.POM
{
    public class NavbarPage
    {
        private IWebDriver _driver;

        public NavbarPage(IWebDriver driver)
        {
            _driver = driver;
        }

        private By userDropdown = By.CssSelector(".dropdown-toggle");
        private By logoutLink = By.XPath(
            "//a[contains(@class,'dropdown-item') and contains(.,'Logout')]"
        );
        private By cartLink = By.CssSelector("a[routerlink='/cart']");
        private By cartBadge = By.CssSelector("a[routerlink='/cart'] .badge");

        public bool IsUserLoggedIn()
        {
            return CommonMethods.WaitAndFindElement(userDropdown).Displayed;
        }

        public void Logout()
        {
            IWebElement dropdown = CommonMethods.WaitAndFindElement(userDropdown);
            dropdown.Click();
            IWebElement logout = CommonMethods.WaitAndFindElement(logoutLink);
            logout.Click();
        }

        public void ClickCartLink()
        {
            IWebElement element = CommonMethods.WaitAndFindElement(cartLink);
            element.Click();
        }

        public int GetCartBadgeCount()
        {
            var badges = _driver.FindElements(cartBadge);
            if (badges.Count == 0)
            {
                return 0;
            }

            string text = badges[0].Text.Trim();
            int.TryParse(text, out int count);
            return count;
        }
    }
}
