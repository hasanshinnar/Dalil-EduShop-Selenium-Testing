using Dalil_EduShop_Selenium_Testing.Helpers;

namespace Dalil_EduShop_Selenium_Testing.TestMethods
{
    [TestClass]
    public class TestAssemblySetup
    {
        [AssemblyInitialize]
        public static void AssemblyInit(TestContext context)
        {
            ManageDriver.MaximizeDriver();
            ReportManager.InitReport();
        }

        [AssemblyCleanup]
        public static void AssemblyCleanup()
        {
            ManageDriver.CloseDriver();
            ReportManager.FlushReport();
        }
    }
}
