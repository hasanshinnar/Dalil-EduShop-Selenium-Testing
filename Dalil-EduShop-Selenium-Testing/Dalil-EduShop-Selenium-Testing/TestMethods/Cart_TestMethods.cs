using AventStack.ExtentReports;
using Dalil_EduShop_Selenium_Testing.AssistantMethods;
using Dalil_EduShop_Selenium_Testing.Data;
using Dalil_EduShop_Selenium_Testing.Helpers;
using Dalil_EduShop_Selenium_Testing.POM;

namespace Dalil_EduShop_Selenium_Testing.TestMethods
{
    [TestClass]
    public class Cart_TestMethods
    {
        [TestInitialize]
        public void Setup()
        {
            CommonMethods.ClearSession();
        }

        [TestMethod]
        public void SEL05_AddProductToCart()
        {
            ExtentTest test = ReportManager.Extent.CreateTest("SEL-05 - Add Product to Cart");

            try
            {
                test.Log(Status.Info, "Logging in as customer.");
                Login_AssistantMethods.LoginAsCustomer();

                CommonMethods.NavigateToURL(GlobalConstants.cartLink);
                CartPage cartPage = new CartPage(ManageDriver.driver);
                cartPage.ClearCartIfNotEmpty();

                test.Log(
                    Status.Info,
                    "Navigating to Home page and adding the first product to cart."
                );
                CommonMethods.NavigateToURL(GlobalConstants.homePageUrl);
                HomePage homePage = new HomePage(ManageDriver.driver);
                CommonMethods.WaitUntil(d => homePage.GetDisplayedProductCount() > 0, 10);

                string expectedName = homePage.GetFirstProductName();
                decimal expectedPrice = homePage.GetFirstProductPrice();
                test.Log(
                    Status.Info,
                    $"Selected product: '{expectedName}' with price ${expectedPrice}"
                );

                homePage.ClickFirstAddToCart();

                NavbarPage navbar = new NavbarPage(ManageDriver.driver);
                bool badgeUpdated = CommonMethods.WaitUntil(
                    d => navbar.GetCartBadgeCount() == 1,
                    10
                );
                Assert.IsTrue(badgeUpdated, "Expected cart badge count to become 1.");
                test.Log(Status.Info, $"Cart badge count verified: {navbar.GetCartBadgeCount()}");

                test.Log(
                    Status.Info,
                    "Opening Cart page to verify line price and total cart price."
                );
                navbar.ClickCartLink();
                CommonMethods.WaitForUrl(GlobalConstants.cartLink);

                decimal actualLinePrice = cartPage.GetFirstItemLinePrice();
                decimal actualTotalPrice = cartPage.GetTotalPrice();

                Assert.AreEqual(
                    expectedPrice,
                    actualLinePrice,
                    "Cart line price should match product price."
                );
                Assert.AreEqual(
                    expectedPrice,
                    actualTotalPrice,
                    "Cart total price should match product price."
                );
                test.Log(
                    Status.Info,
                    $"Verified line price (${actualLinePrice}) and total price (${actualTotalPrice})."
                );

                cartPage.ClearCartIfNotEmpty();
                test.Pass(
                    "SEL-05 passed: product added and cart count, line price, and total verified."
                );
            }
            catch (Exception ex)
            {
                ReportManager.FailTest(test, ex);
                throw;
            }
        }

        [TestMethod]
        public void SEL06_DataDrivenCartQuantityValidation()
        {
            ExtentTest test = ReportManager.Extent.CreateTest(
                "SEL-06 - Data-Driven Cart Quantity Validation"
            );

            try
            {
                test.Log(Status.Info, "Logging in as customer and clearing cart.");
                Login_AssistantMethods.LoginAsCustomer();
                CommonMethods.NavigateToURL(GlobalConstants.cartLink);
                CartPage cartPage = new CartPage(ManageDriver.driver);
                cartPage.ClearCartIfNotEmpty();

                NavbarPage navbar = new NavbarPage(ManageDriver.driver);
                ProductDetailPage detailPage = new ProductDetailPage(ManageDriver.driver);

                int row = 2;
                while (true)
                {
                    CartQuantityData data = Cart_AssistantMethods.ReadCartQuantityDataFromExcel(
                        row
                    );
                    if (string.IsNullOrWhiteSpace(data.testCaseId))
                        break;

                    test.Log(
                        Status.Info,
                        $"Running {data.testCaseId}: ProductId={data.productId}, Quantity='{data.quantity}', IsValid={data.isValid}"
                    );

                    CommonMethods.NavigateToURL(GlobalConstants.cartLink);
                    cartPage.ClearCartIfNotEmpty();

                    CommonMethods.NavigateToURL(
                        $"{GlobalConstants.baseUrl}/products/{data.productId}"
                    );
                    decimal unitPrice = detailPage.GetUnitPrice();

                    detailPage.EnterQuantity(data.quantity ?? "");
                    detailPage.ClickAddToCart();

                    if (data.isValid)
                    {
                        int expectedQty = int.Parse(data.quantity!);
                        bool added = CommonMethods.WaitUntil(
                            d => navbar.GetCartBadgeCount() == expectedQty,
                            10
                        );
                        Assert.IsTrue(
                            added,
                            $"{data.testCaseId}: expected cart count to update to {expectedQty}."
                        );

                        CommonMethods.NavigateToURL(GlobalConstants.cartLink);
                        decimal expectedSubtotal = unitPrice * expectedQty;
                        decimal actualLinePrice = cartPage.GetFirstItemLinePrice();

                        Assert.AreEqual(
                            expectedSubtotal,
                            actualLinePrice,
                            $"{data.testCaseId}: expected subtotal ${expectedSubtotal}, got ${actualLinePrice}."
                        );
                        test.Log(
                            Status.Info,
                            $"{data.testCaseId}: valid quantity {expectedQty} updated subtotal to ${actualLinePrice}."
                        );
                    }
                    else
                    {
                        Thread.Sleep(800);
                        int badgeCount = navbar.GetCartBadgeCount();
                        Assert.AreEqual(
                            0,
                            badgeCount,
                            $"{data.testCaseId}: invalid quantity '{data.quantity}' should be rejected and not added to cart."
                        );
                        test.Log(
                            Status.Info,
                            $"{data.testCaseId}: invalid quantity '{data.quantity}' was rejected (cart count = 0)."
                        );
                    }

                    row++;
                }

                CommonMethods.NavigateToURL(GlobalConstants.cartLink);
                cartPage.ClearCartIfNotEmpty();

                test.Pass("SEL-06 passed all Excel data-driven cart quantity validation cases.");
            }
            catch (Exception ex)
            {
                ReportManager.FailTest(test, ex);
                throw;
            }
        }
    }
}
