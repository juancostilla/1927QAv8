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

        public static int GetCollegeIDByName(string college)
        {
            int result = 0;
            try
            {
              
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    SqlCommand cmd = connection.CreateCommand();
                    connection.Open();
                    try
                    {
                        cmd.CommandText = $"select top 1 [CollegeID] from LookupColleges where college like '%{college}%';";
                        var collegeID = cmd.ExecuteScalar();
                        if (!(collegeID=="" || collegeID is null))
                        {
                            result = (Int32)collegeID;
                        }
                      
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
            return result;
        }

        public static bool GetIsTestCollegeByCollegeID(int CollegeID)
        {
            bool result = false;
            try
            {

                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    SqlCommand cmd = connection.CreateCommand();
                    connection.Open();
                    try
                    {
                        cmd.CommandText = $"select TestCollege from LookupColleges where CollegeID = {CollegeID};";
                        result = ((bool)cmd.ExecuteScalar());
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return result;
        }
    }
}