using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using Dalil_EduShop_Selenium_Testing.Data;

namespace Dalil_EduShop_Selenium_Testing.Helpers
{
    public static class ReportManager
    {
        public static ExtentReports Extent { get; private set; } = null!;

        public static void InitReport()
        {
            Directory.CreateDirectory(GlobalConstants.ReportPath);
            Directory.CreateDirectory(GlobalConstants.ScreenShotsPath);

            string reportFilePath = Path.Combine(
                GlobalConstants.ReportPath,
                GlobalConstants.ReportFileName
            );
            ExtentSparkReporter sparkReporter = new(reportFilePath);
            sparkReporter.Config.DocumentTitle = "EduShop Automation — Test Report";
            sparkReporter.Config.ReportName = "EduShop Automated Test Results";
            sparkReporter.Config.Theme = AventStack.ExtentReports.Reporter.Config.Theme.Dark;

            Extent = new ExtentReports();
            Extent.AttachReporter(sparkReporter);
        }

        public static void FailTest(ExtentTest test, Exception ex)
        {
            test.Fail(ex.Message);
            test.AddScreenCaptureFromPath(CommonMethods.TakeScreenShot());
        }

        public static void FlushReport()
        {
            Extent?.Flush();
        }
    }
}
