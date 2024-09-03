using System;
using System.Configuration;
using System.Data.SqlClient;

namespace ems_app.Controllers
{
    public class College
    {
        public static string GetCollegeAbbreviation(int collegeid)
        {

            string result = string.Empty;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"select [CollegeAbbreviation] from LookupColleges where collegeid =  {collegeid};";
                    result = ((string)cmd.ExecuteScalar());
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }

    }
}