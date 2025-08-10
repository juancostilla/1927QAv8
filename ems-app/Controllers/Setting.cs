using ems_app.Common.infrastructure;
using System.Data.SqlClient;
using Telerik.Windows.Documents.Flow.FormatProviders.Docx.Validation;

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

        public static string GetMap3Url()
        {
            return GetSetting("Map3Url");
        }

        public static string GetSessionIdEncryptionKey()
        {
            return GetSetting("SessionIdEncryptionKey");
        }

        public static string GetMap2ApiKey()
        {
            var mapApiKey = GetSetting("Map2ApiKey");
            return mapApiKey;
        }

        public static string GetMapApiUrl()
        {
            var mapApiUrl = GetSetting("MapApiUrl");
            return mapApiUrl;
        }
    }
}