using ClosedXML.Excel;
using Dalil_EduShop_Selenium_Testing.Data;
using Dalil_EduShop_Selenium_Testing.Helpers;
using Dalil_EduShop_Selenium_Testing.POM;

namespace Dalil_EduShop_Selenium_Testing.AssistantMethods
{
    public class Login_AssistantMethods
    {
        public static void FillLoginForm(TestUser user)
        {
            LoginPage loginPage = new LoginPage(ManageDriver.driver);

            loginPage.EnterEmail(user.email ?? "");
            loginPage.EnterPassword(user.password ?? "");
            loginPage.ClickSubmitButton();
        }

        public static void LoginAsCustomer()
        {
            CommonMethods.NavigateToURL(GlobalConstants.loginLink);
            TestUser customer = new TestUser(GlobalConstants.customerEmail, GlobalConstants.customerPassword);
            FillLoginForm(customer);
            CommonMethods.WaitForUrl(GlobalConstants.homePageUrl);
        }

        public static TestUser ReadLoginDataFromExcel(int row)
        {
            IXLWorksheet worksheet = CommonMethods.ReadExcel(GlobalConstants.LoginSheet);

            TestUser user = new TestUser();
            user.testCaseId = worksheet.Cell(row, 1).GetString().Trim();
            user.email = worksheet.Cell(row, 2).GetString().Trim();
            user.password = worksheet.Cell(row, 3).GetString().Trim();
            user.expectedResult = worksheet.Cell(row, 4).GetString().Trim();

            return user;
        }
    }
}
