using ClosedXML.Excel;
using Dalil_EduShop_Selenium_Testing.Data;
using Dalil_EduShop_Selenium_Testing.Helpers;
using Dalil_EduShop_Selenium_Testing.POM;

namespace Dalil_EduShop_Selenium_Testing.AssistantMethods
{
    public class Register_AssistantMethods
    {
        public static void FillRegisterForm(RegisterUser user)
        {
            RegisterPage registerPage = new RegisterPage(ManageDriver.driver);

            registerPage.EnterFirstName(user.firstName ?? "");
            registerPage.EnterLastName(user.lastName ?? "");
            registerPage.EnterEmail(user.email ?? "");
            registerPage.EnterPassword(user.password ?? "");
            registerPage.EnterConfirmPassword(user.confirmPassword ?? "");
            registerPage.ClickCreateAccount();
        }

        public static RegisterUser ReadRegisterDataFromExcel(int row)
        {
            IXLWorksheet worksheet = CommonMethods.ReadExcel(GlobalConstants.RegisterSheet);

            RegisterUser user = new RegisterUser();
            user.firstName = worksheet.Cell(row, 1).GetString().Trim();
            user.lastName = worksheet.Cell(row, 2).GetString().Trim();
            user.email = worksheet.Cell(row, 3).GetString().Trim();
            user.password = worksheet.Cell(row, 4).GetString().Trim();
            user.confirmPassword = worksheet.Cell(row, 5).GetString().Trim();

            return user;
        }
    }
}
