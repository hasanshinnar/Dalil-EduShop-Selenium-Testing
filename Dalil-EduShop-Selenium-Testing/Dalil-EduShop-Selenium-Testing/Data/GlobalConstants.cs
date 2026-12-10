namespace Dalil_EduShop_Selenium_Testing.Data
{
    public class GlobalConstants
    {
        public static readonly string baseUrl = "http://localhost:4200";
        public static readonly string loginLink = "http://localhost:4200/login";
        public static readonly string registerLink = "http://localhost:4200/register";
        public static readonly string cartLink = "http://localhost:4200/cart";
        public static readonly string homePageUrl = "http://localhost:4200/";

        public static readonly string customerEmail = "customer@test.com";
        public static readonly string customerPassword = "Customer123!";

        public static readonly string DbConnectionString =
            "Host=localhost;Port=5433;Database=ecommerce_db;Username=postgres;Password=postgres123";

        public static readonly string ProjectDir = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..")
        );

        public static readonly string TestDataPath = Path.Combine(
            ProjectDir,
            "TestData",
            "EduShopTestData.xlsx"
        );

        public const string LoginSheet = "Login";
        public const string RegisterSheet = "Register";
        public const string SearchSheet = "Search";
        public const string CartQuantitySheet = "CartQuantity";

        public static readonly string ReportPath = Path.Combine(ProjectDir, "TestReport");

        public static readonly string ReportFileName = "index.html";

        public static readonly string ScreenShotsPath = Path.Combine(
            ProjectDir,
            "TestReport",
            "ScreenShots"
        );

        public static readonly bool HighlightElements = false;
    }
}
