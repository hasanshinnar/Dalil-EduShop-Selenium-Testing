using Dalil_EduShop_Selenium_Testing.AssistantMethods;
using Dalil_EduShop_Selenium_Testing.Data;
using Dalil_EduShop_Selenium_Testing.Helpers;
using Dalil_EduShop_Selenium_Testing.POM;

namespace Dalil_EduShop_Selenium_Testing.TestMethods
{
    [TestClass]
    public class Login_TestMethods
    {
        [TestInitialize]
        public void Setup()
        {
            ManageDriver.MaximizeDriver();
        }

        [TestCleanup]
        public void Cleanup()
        {
            ManageDriver.CloseDriver();
        }

        // TC1 — Valid customer login (we pass a TestUser object)
        [TestMethod]
        public void TestValidLoginAsCustomer_TC1()
        {
            CommonMethods.NavigateToURL(GlobalConstants.loginLink);

            TestUser user = new TestUser(GlobalConstants.customerEmail, GlobalConstants.customerPassword);
            Login_AssistantMethods.FillLoginForm(user);

            Thread.Sleep(2000);

            NavbarPage navbar = new NavbarPage(ManageDriver.driver);
            Assert.IsTrue(navbar.IsUserLoggedIn(), "User dropdown should appear after login");
            Assert.AreEqual(GlobalConstants.homePageUrl, ManageDriver.driver.Url);
        }

        // TC2..TC4 — every invalid scenario from Excel (sheet "Login")
        [TestMethod]
        public void TestInvalidLogin_DDT()
        {
            List<string> failures = new List<string>();

            // Row 0 = headers, so we start at 1
            // We stop at the first row whose TestCase column is empty
            int row = 1;
            while (true)
            {
                TestUser user = Login_AssistantMethods.ReadLoginDataFromExcel(row);//3
                if (string.IsNullOrWhiteSpace(user.testCaseId))
                    break;

                try
                {
                    CommonMethods.NavigateToURL(GlobalConstants.loginLink);
                    Login_AssistantMethods.FillLoginForm(user);

                    Thread.Sleep(2000);

                    // Only rows marked "Yes" expect the red error box
                    // (an empty email is blocked by the browser itself, before reaching the server)
                    if (user.expectError)
                    {
                        string actualError = new LoginPage(ManageDriver.driver).GetErrorMessage();
                        Assert.IsFalse(string.IsNullOrWhiteSpace(actualError),
                            $"{user.testCaseId}: expected an error message but none was shown");
                    }

                    Assert.IsTrue(ManageDriver.driver.Url.Contains("/login"),
                        $"{user.testCaseId}: user should stay on /login");
                }
                catch (Exception ex)
                {
                    // ❗ We do NOT throw here: a failure in one row must not stop the remaining rows
                    failures.Add($"{user.testCaseId}: {ex.Message}");
                }

                row++;
            }

            // At the end: if any row failed, the test fails and lists all failures together
            Assert.AreEqual(0, failures.Count, string.Join(Environment.NewLine, failures));
        }
    }
}
