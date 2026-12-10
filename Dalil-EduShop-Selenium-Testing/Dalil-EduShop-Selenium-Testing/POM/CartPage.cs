using System.Globalization;
using Dalil_EduShop_Selenium_Testing.Helpers;
using OpenQA.Selenium;

namespace Dalil_EduShop_Selenium_Testing.POM
{
    public class CartPage
    {
        private IWebDriver _driver;

        public CartPage(IWebDriver driver)
        {
            _driver = driver;
        }

        private By cartItemTitle = By.CssSelector("app-cart h6.mb-0");
        private By cartItemQuantity = By.CssSelector("app-cart span.fw-bold[style*='min-width']");
        private By cartItemLinePrice = By.CssSelector("app-cart div.text-end div.fw-bold");
        private By cartTotalPrice = By.XPath(
            "//app-cart//div[contains(@class,'fs-5')]//span[last()]"
        );
        private By clearCartButton = By.XPath("//app-cart//button[contains(., 'Clear Cart')]");

        public string GetFirstItemTitle()
        {
            return CommonMethods.WaitAndFindElement(cartItemTitle).Text.Trim();
        }

        public int GetFirstItemQuantity()
        {
            string qtyText = CommonMethods.WaitAndFindElement(cartItemQuantity).Text.Trim();
            return int.Parse(qtyText, CultureInfo.InvariantCulture);
        }

        public decimal GetFirstItemLinePrice()
        {
            string priceText = CommonMethods
                .WaitAndFindElement(cartItemLinePrice)
                .Text.Replace("$", "")
                .Trim();
            return decimal.Parse(priceText, CultureInfo.InvariantCulture);
        }

        public decimal GetTotalPrice()
        {
            string totalText = CommonMethods
                .WaitAndFindElement(cartTotalPrice)
                .Text.Replace("$", "")
                .Trim();
            return decimal.Parse(totalText, CultureInfo.InvariantCulture);
        }

        public void ClearCartIfNotEmpty()
        {
            var clearButtons = _driver.FindElements(clearCartButton);
            if (clearButtons.Count > 0)
            {
                clearButtons[0].Click();
                CommonMethods.WaitUntil(d => d.FindElements(clearCartButton).Count == 0, 5);
            }
        }
    }
}
