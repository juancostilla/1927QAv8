using ems_app.Common.infrastructure;
using System.Data.SqlClient;

namespace ems_app.Controllers
{
    public class Setting
    {
        public static string GetSetting(string name)
        {
            string settingValue = null;
            var parameters = new SqlParameter[]
            {
                new SqlParameter("Name", name)
            };
            var dtSetting = Database.ExecuteStoredProcedure("spSetting_GetSetting", parameters);
            if (dtSetting.Rows.Count > 0)
            {
                settingValue = dtSetting.Rows[0]["Value"].ToString();
            }
            return settingValue;
        }

        public static string GetLoginUrl()
        {
            var baseUrl = GetSetting("SiteName");
            var loginUrl = $"{baseUrl}/modules/security/Login.aspx";
            return loginUrl;
        }

        public static bool GetSiteDown()
        {
            var siteDown = GetSetting("SiteDown");
            if (siteDown == "1")
            {
                return true;
            }
            return false;
        }
    }
}