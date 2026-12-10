using ClosedXML.Excel;
using Dalil_EduShop_Selenium_Testing.Data;
using Dalil_EduShop_Selenium_Testing.Helpers;

namespace Dalil_EduShop_Selenium_Testing.AssistantMethods
{
    public class Cart_AssistantMethods
    {
        public static CartQuantityData ReadCartQuantityDataFromExcel(int row)
        {
            IXLWorksheet worksheet = CommonMethods.ReadExcel(GlobalConstants.CartQuantitySheet);

            CartQuantityData data = new CartQuantityData();
            data.testCaseId = worksheet.Cell(row, 1).GetString().Trim();

            string productIdText = worksheet.Cell(row, 2).GetString().Trim();
            int.TryParse(productIdText, out int prodId);
            data.productId = prodId;

            data.quantity = worksheet.Cell(row, 3).GetString().Trim();
            data.isValid = worksheet.Cell(row, 4).GetString().Trim().Equals("Yes", StringComparison.OrdinalIgnoreCase);

            return data;
        }
    }
}
