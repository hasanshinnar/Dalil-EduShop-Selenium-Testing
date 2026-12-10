using Dalil_EduShop_Selenium_Testing.Data;
using Npgsql;

namespace Dalil_EduShop_Selenium_Testing.Helpers
{
    public class DbHelper
    {
        public static List<string> GetActiveProductNamesByCategory(string categoryName)
        {
            List<string> productNames = new List<string>();

            using (NpgsqlConnection conn = new NpgsqlConnection(GlobalConstants.DbConnectionString))
            {
                conn.Open();

                string query =
                    @"
                    SELECT p.""Name""
                    FROM ""Products"" p
                    INNER JOIN ""Categories"" c ON p.""CategoryId"" = c.""Id""
                    WHERE c.""Name"" = @categoryName
                      AND c.""IsActive"" = true
                      AND p.""IsActive"" = true
                    ORDER BY p.""Name""";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("categoryName", categoryName);

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            productNames.Add(reader.GetString(0));
                        }
                    }
                }
            }

            return productNames;
        }
    }
}
