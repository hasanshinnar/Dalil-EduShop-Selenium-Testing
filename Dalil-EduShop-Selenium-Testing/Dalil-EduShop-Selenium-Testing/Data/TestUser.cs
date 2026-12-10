namespace Dalil_EduShop_Selenium_Testing.Data
{
    public class TestUser
    {
        public TestUser() { }

        public TestUser(string email, string password)
        {
            this.email = email;
            this.password = password;
        }

        public string? testCaseId { get; set; }
        public string? email { get; set; }
        public string? password { get; set; }
        public string? expectedResult { get; set; }
    }
}
