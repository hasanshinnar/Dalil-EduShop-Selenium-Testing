using System.Globalization;
using Dalil_EduShop_Selenium_Testing.Helpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Dalil_EduShop_Selenium_Testing.POM
{
    public class HomePage
    {
        private IWebDriver _driver;

        public HomePage(IWebDriver driver)
        {
            _driver = driver;
        }

        private By searchInput = By.CssSelector(".hero-search input");
        private By searchButton = By.CssSelector(".hero-search button");
        private By categorySelect = By.CssSelector(".filter-bar select");
        private By productsCountLabel = By.CssSelector(".filter-bar .text-end");
        private By productCards = By.CssSelector(".product-card");
        private By productTitles = By.CssSelector(".product-card .card-title");
        private By productCategories = By.CssSelector(".product-card .category-badge");
        private By firstAddToCartButton = By.XPath(
            "(//div[contains(@class,'product-card')]//button[.//i[contains(@class,'bi-cart-plus')]])[1]"
        );
        private By firstProductTitle = By.XPath(
            "(//div[contains(@class,'product-card')]//h6[contains(@class,'card-title')])[1]"
        );
        private By firstProductPrice = By.XPath(
            "(//div[contains(@class,'product-card')]//span[contains(@class,'fs-5')])[1]"
        );

        public void EnterSearchKeyword(string keyword)
        {
            IWebElement element = CommonMethods.WaitAndFindElement(searchInput);
            element.Clear();
            element.SendKeys(keyword);
        }

        public void ClickSearchButton()
        {
            IWebElement element = CommonMethods.WaitAndFindElement(searchButton);
            element.Click();
        }

        public void SelectCategory(string categoryName)
        {
            IWebElement dropdown = CommonMethods.WaitAndFindElement(categorySelect);
            SelectElement select = new SelectElement(dropdown);
            select.SelectByValue(categoryName);
        }

        public string GetProductsCountText()
        {
            return CommonMethods.WaitAndFindElement(productsCountLabel).Text.Trim();
        }

        public int GetDisplayedProductCount()
        {
            return _driver.FindElements(productCards).Count;
        }

        public List<string> GetDisplayedProductNames()
        {
            var elements = _driver.FindElements(productTitles);
            List<string> names = new List<string>();
            foreach (var el in elements)
            {
                names.Add(el.Text.Trim());
            }
            return names;
        }

        public List<string> GetDisplayedProductCategories()
        {
            var elements = _driver.FindElements(productCategories);
            List<string> categories = new List<string>();
            foreach (var el in elements)
            {
                categories.Add(el.Text.Trim());
            }
            return categories;
        }

        public string GetFirstProductName()
        {
            return CommonMethods.WaitAndFindElement(firstProductTitle).Text.Trim();
        }

        public decimal GetFirstProductPrice()
        {
            string priceText = CommonMethods
                .WaitAndFindElement(firstProductPrice)
                .Text.Replace("$", "")
                .Trim();
            return decimal.Parse(priceText, CultureInfo.InvariantCulture);
        }

        public void ClickFirstAddToCart()
        {
            IWebElement button = CommonMethods.WaitAndFindElement(firstAddToCartButton);
            CommonMethods.ScrollToElement(button);
            button.Click();
        }
    }
}
