using AventStack.ExtentReports;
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
            CommonMethods.ClearSession();
        }

        [TestMethod]
        public void SEL01_DataDrivenLogin()
        {
            ExtentTest test = ReportManager.Extent.CreateTest("SEL-01 - Data-Driven Login");

            try
            {
                int row = 2;
                while (true)
                {
                    TestUser user = Login_AssistantMethods.ReadLoginDataFromExcel(row);
                    if (string.IsNullOrWhiteSpace(user.testCaseId))
                        break;

                    test.Log(
                        Status.Info,
                        $"Running {user.testCaseId}: Email='{user.email}', Expected='{user.expectedResult}'"
                    );

                    CommonMethods.ClearSession();
                    CommonMethods.NavigateToURL(GlobalConstants.loginLink);
                    Login_AssistantMethods.FillLoginForm(user);

                    if (user.expectedResult == "Valid")
                    {
                        bool redirected = CommonMethods.WaitForUrl(GlobalConstants.homePageUrl);
                        Assert.IsTrue(
                            redirected,
                            $"{user.testCaseId}: expected redirect to home page."
                        );

                        NavbarPage navbar = new NavbarPage(ManageDriver.driver);
                        Assert.IsTrue(
                            navbar.IsUserLoggedIn(),
                            $"{user.testCaseId}: user dropdown should be visible after login."
                        );
                        test.Log(Status.Info, $"{user.testCaseId}: valid login succeeded.");
                    }
                    else if (user.expectedResult == "Error")
                    {
                        string actualError = new LoginPage(ManageDriver.driver).GetErrorMessage();
                        Assert.IsFalse(
                            string.IsNullOrWhiteSpace(actualError),
                            $"{user.testCaseId}: expected an error message but none was shown."
                        );
                        Assert.IsTrue(
                            ManageDriver.driver.Url.Contains("/login"),
                            $"{user.testCaseId}: user should remain on /login."
                        );
                        test.Log(
                            Status.Info,
                            $"{user.testCaseId}: error message verified: '{actualError}'"
                        );
                    }
                    else
                    {
                        Assert.IsTrue(
                            ManageDriver.driver.Url.Contains("/login"),
                            $"{user.testCaseId}: user should remain on /login when fields are empty."
                        );
                        test.Log(
                            Status.Info,
                            $"{user.testCaseId}: empty fields rejected on /login."
                        );
                    }

                    row++;
                }

                test.Pass("SEL-01 passed all Excel data-driven login cases.");
            }
            catch (Exception ex)
            {
                ReportManager.FailTest(test, ex);
                throw;
            }
        }

        [TestMethod]
        public void SEL02_CustomerRegistrationAndLogin()
        {
            ExtentTest test = ReportManager.Extent.CreateTest(
                "SEL-02 - Customer Registration and Login"
            );

            try
            {
                test.Log(Status.Info, "Reading base registration data from Excel.");
                RegisterUser user = Register_AssistantMethods.ReadRegisterDataFromExcel(2);

                string uniquePart = DateTime.Now.ToString("yyyyMMddHHmmss");
                user.email = $"student_{uniquePart}@test.com";

                test.Log(
                    Status.Info,
                    $"Navigating to Register page and registering unique email: {user.email}"
                );
                CommonMethods.NavigateToURL(GlobalConstants.registerLink);
                Register_AssistantMethods.FillRegisterForm(user);

                bool registeredRedirect = CommonMethods.WaitUntil(
                    d => !d.Url.Contains("/register"),
                    10
                );
                Assert.IsTrue(
                    registeredRedirect,
                    "Expected redirect away from /register after successful registration."
                );
                test.Log(
                    Status.Info,
                    $"Registration succeeded. Current URL: {ManageDriver.driver.Url}"
                );

                NavbarPage navbar = new NavbarPage(ManageDriver.driver);
                if (
                    ManageDriver.driver.Url == GlobalConstants.homePageUrl
                    && navbar.IsUserLoggedIn()
                )
                {
                    test.Log(
                        Status.Info,
                        "Logging out newly registered user before testing login."
                    );
                    navbar.Logout();
                    CommonMethods.WaitUntil(
                        d => d.Url.Contains("/login") || d.Url == GlobalConstants.homePageUrl,
                        5
                    );
                }

                test.Log(
                    Status.Info,
                    $"Logging in with newly registered credentials: {user.email}"
                );
                CommonMethods.NavigateToURL(GlobalConstants.loginLink);
                Login_AssistantMethods.FillLoginForm(new TestUser(user.email, user.password ?? ""));

                bool loggedIn = CommonMethods.WaitForUrl(GlobalConstants.homePageUrl);
                Assert.IsTrue(
                    loggedIn,
                    "Expected redirect to home page after logging in with new user."
                );
                Assert.IsTrue(
                    navbar.IsUserLoggedIn(),
                    "Expected user dropdown to appear after login."
                );

                test.Pass("SEL-02 passed: new customer registered and logged in successfully.");
            }
            catch (Exception ex)
            {
                ReportManager.FailTest(test, ex);
                throw;
            }
        }
    }
}
