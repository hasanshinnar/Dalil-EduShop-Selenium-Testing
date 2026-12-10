using ClosedXML.Excel;
using Dalil_EduShop_Selenium_Testing.Data;
using Dalil_EduShop_Selenium_Testing.Helpers;
using Dalil_EduShop_Selenium_Testing.POM;

namespace Dalil_EduShop_Selenium_Testing.AssistantMethods
{
    public class Search_AssistantMethods
    {
        public static void SearchProduct(string keyword)
        {
            HomePage homePage = new HomePage(ManageDriver.driver);
            homePage.EnterSearchKeyword(keyword);
            homePage.ClickSearchButton();
        }

        public static SearchData ReadSearchDataFromExcel(int row)
        {
            IXLWorksheet worksheet = CommonMethods.ReadExcel(GlobalConstants.SearchSheet);

            SearchData data = new SearchData();
            data.testCaseId = worksheet.Cell(row, 1).GetString().Trim();
            data.keyword = worksheet.Cell(row, 2).GetString().Trim();
            data.expectResults = worksheet.Cell(row, 3).GetString().Trim().Equals("Yes", StringComparison.OrdinalIgnoreCase);

            return data;
        }
    }
}
