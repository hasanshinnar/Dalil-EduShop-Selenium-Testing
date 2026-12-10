using System.Globalization;
using Dalil_EduShop_Selenium_Testing.Helpers;
using OpenQA.Selenium;

namespace Dalil_EduShop_Selenium_Testing.POM
{
    public class ProductDetailPage
    {
        private IWebDriver _driver;

        public ProductDetailPage(IWebDriver driver)
        {
            _driver = driver;
        }

        private By quantityInput = By.CssSelector("app-product-detail input[type='number']");
        private By addToCartButton = By.XPath(
            "//app-product-detail//button[contains(., 'Add to Cart')]"
        );
        private By unitPriceLabel = By.CssSelector("app-product-detail span.fs-3");

        public decimal GetUnitPrice()
        {
            string priceText = CommonMethods
                .WaitAndFindElement(unitPriceLabel)
                .Text.Replace("$", "")
                .Trim();
            return decimal.Parse(priceText, CultureInfo.InvariantCulture);
        }

        public void EnterQuantity(string quantity)
        {
            IWebElement input = CommonMethods.WaitAndFindElement(quantityInput);
            CommonMethods.ScrollToElement(input);
            input.Clear();
            input.SendKeys(quantity);
        }

        public void ClickAddToCart()
        {
            IWebElement button = CommonMethods.WaitAndFindElement(addToCartButton);
            CommonMethods.ScrollToElement(button);
            button.Click();
        }
    }
}
