using AventStack.ExtentReports;
using Dalil_EduShop_Selenium_Testing.AssistantMethods;
using Dalil_EduShop_Selenium_Testing.Data;
using Dalil_EduShop_Selenium_Testing.Helpers;
using Dalil_EduShop_Selenium_Testing.POM;

namespace Dalil_EduShop_Selenium_Testing.TestMethods
{
    [TestClass]
    public class Products_TestMethods
    {
        [TestInitialize]
        public void Setup()
        {
            CommonMethods.ClearSession();
        }

        [TestMethod]
        public void SEL03_DataDrivenProductSearch()
        {
            ExtentTest test = ReportManager.Extent.CreateTest(
                "SEL-03 - Data-Driven Product Search"
            );

            try
            {
                HomePage homePage = new HomePage(ManageDriver.driver);

                int row = 2;
                while (true)
                {
                    SearchData data = Search_AssistantMethods.ReadSearchDataFromExcel(row);
                    if (string.IsNullOrWhiteSpace(data.testCaseId))
                        break;

                    test.Log(
                        Status.Info,
                        $"Running {data.testCaseId}: searching keyword '{data.keyword}'"
                    );
                    CommonMethods.NavigateToURL(GlobalConstants.homePageUrl);

                    CommonMethods.WaitUntil(d => homePage.GetDisplayedProductCount() > 0, 10);

                    Search_AssistantMethods.SearchProduct(data.keyword ?? "");

                    if (data.expectResults)
                    {
                        bool hasMatchingResults = CommonMethods.WaitUntil(
                            d =>
                            {
                                var names = homePage.GetDisplayedProductNames();
                                return names.Count > 0
                                    && names.All(n =>
                                        n.Contains(
                                            data.keyword!,
                                            StringComparison.OrdinalIgnoreCase
                                        )
                                    );
                            },
                            10
                        );

                        Assert.IsTrue(
                            hasMatchingResults,
                            $"{data.testCaseId}: expected displayed products to match keyword '{data.keyword}'."
                        );

                        test.Log(
                            Status.Info,
                            $"{data.testCaseId}: found {homePage.GetDisplayedProductCount()} matching product(s)."
                        );
                    }
                    else
                    {
                        bool zeroProducts = CommonMethods.WaitUntil(
                            d =>
                                homePage
                                    .GetProductsCountText()
                                    .StartsWith(
                                        "0 products found",
                                        StringComparison.OrdinalIgnoreCase
                                    )
                                && homePage.GetDisplayedProductCount() == 0,
                            10
                        );

                        Assert.IsTrue(
                            zeroProducts,
                            $"{data.testCaseId}: expected '0 products found' message for '{data.keyword}', got '{homePage.GetProductsCountText()}'."
                        );

                        test.Log(
                            Status.Info,
                            $"{data.testCaseId}: verified empty search message '{homePage.GetProductsCountText()}'."
                        );
                    }

                    row++;
                }

                test.Pass("SEL-03 passed all Excel data-driven product search cases.");
            }
            catch (Exception ex)
            {
                ReportManager.FailTest(test, ex);
                throw;
            }
        }

        [TestMethod]
        public void SEL04_ProductCategoryVerification()
        {
            ExtentTest test = ReportManager.Extent.CreateTest(
                "SEL-04 - Product Category Verification"
            );

            try
            {
                string selectedCategory = "Books";
                HomePage homePage = new HomePage(ManageDriver.driver);

                test.Log(Status.Info, "Opening EduShop home page.");
                CommonMethods.NavigateToURL(GlobalConstants.homePageUrl);
                CommonMethods.WaitUntil(d => homePage.GetDisplayedProductCount() > 0, 10);

                test.Log(
                    Status.Info,
                    $"Selecting category '{selectedCategory}' from the category filter."
                );
                homePage.SelectCategory(selectedCategory);

                // Wait until displayed product categories all match the selected category
                bool categoryFiltered = CommonMethods.WaitUntil(
                    d =>
                    {
                        var categories = homePage.GetDisplayedProductCategories();
                        return categories.Count > 0
                            && categories.All(c =>
                                c.Equals(selectedCategory, StringComparison.OrdinalIgnoreCase)
                            );
                    },
                    10
                );

                Assert.IsTrue(
                    categoryFiltered,
                    $"Expected all displayed products to belong to '{selectedCategory}'."
                );

                List<string> uiProductNames = homePage.GetDisplayedProductNames();
                uiProductNames.Sort(StringComparer.Ordinal);
                test.Log(
                    Status.Info,
                    $"UI displayed {uiProductNames.Count} product(s): {string.Join(", ", uiProductNames)}"
                );

                test.Log(
                    Status.Info,
                    $"Querying PostgreSQL for active products in category '{selectedCategory}'."
                );
                List<string> dbProductNames = DbHelper.GetActiveProductNamesByCategory(
                    selectedCategory
                );
                test.Log(
                    Status.Info,
                    $"Database returned {dbProductNames.Count} product(s): {string.Join(", ", dbProductNames)}"
                );

                CollectionAssert.AreEqual(
                    dbProductNames,
                    uiProductNames,
                    "Products displayed on UI do not match the active products in the database."
                );

                test.Pass("SEL-04 passed: category products match PostgreSQL database.");
            }
            catch (Exception ex)
            {
                ReportManager.FailTest(test, ex);
                throw;
            }
        }
    }
}
