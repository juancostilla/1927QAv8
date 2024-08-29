using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using System.Security.Cryptography;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Security.Policy;
using ems_app.Common.infrastructure;
using Telerik.Barcode;
using Google.Authenticator;
using ems_app.modules.popups;

namespace ems_app.modules.users
{
    public partial class Authenticator : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();
        String AuthenticationCode
        {
            get
            {
                if (ViewState["AuthenticationCode"] != null)
                    return ViewState["AuthenticationCode"].ToString().Trim();
                return String.Empty;
            }
            set
            {
                ViewState["AuthenticationCode"] = value.Trim();
            }
        }

        String AuthenticationTitle
        {
            get;
            set;
        }


        String AuthenticationBarCodeImage
        {
            get;
            set;
        }

        String AuthenticationManualCode
        {
            get;
            set;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (!IsPostBack)
                {
                    if (Session["UserName"] != null)
                    {
                        lblResult.Text = String.Empty;
                        lblResult.Visible = false;
                        AuthenticationTitle = Session["UserName"].ToString();
                        GenerateTwoFactorAuthentication();
                        imgQrCode.ImageUrl = AuthenticationBarCodeImage;
                        lblManualSetupCode.Text = AuthenticationManualCode;
                        lblAccountName.Text = AuthenticationTitle;
                    } else {
                        Response.Redirect("~/modules/security/Login.aspx");
                    }
                }

            }
        }
        public Boolean ValidateTwoFactorPIN(String pin)
        {
            TwoFactorAuthenticator tfa = new TwoFactorAuthenticator();
            return tfa.ValidateTwoFactorPIN(AuthenticationCode, pin);
        }
        protected void btnValidate_Click(object sender, EventArgs e)
        {
            String pin = txtSecurityCode.Text.Trim();
            Boolean status = ValidateTwoFactorPIN(pin);
            if (status)
            {
                //User Information
                var userData = norco_db.GetUserDataByUserName(Session["UserName"].ToString(), Convert.ToInt32(GlobalUtil.ReadSetting("AppID")));
                foreach (GetUserDataByUserNameResult p in userData)
                {
                    Session["UserID"] = p.UserID;
                    Session["LastName"] = p.LastName;
                    Session["FirstName"] = p.FirstName;
                    Session["CollegeID"] = p.CollegeID;
                    Session["College"] = p.College;
                    Session["CollegeAbbreviation"] = GetCollegeAbbreviation(Convert.ToInt32(p.CollegeID));
                    Session["RoleID"] = p.RoleID;
                    Session["RoleName"] = p.RoleName;
                    Session["StyleSheet"] = p.StyleSheet;
                    Session["isAdministrator"] = p.isAdministrator;
                    Session["reviewArticulations"] = p.reviewArticulations;
                    Session["isArticulationOfficer"] = p.isArticulationOfficer;
                    Session["PendingDataIntake"] = p.PendingDataIntake;
                    Session["UserStageID"] = norco_db.GetStageIDByRoleId(p.CollegeID, p.RoleID);
                    Session["UserStageOrder"] = norco_db.GetStageOrderByRoleId(p.CollegeID, p.RoleID);
                    Session["CollegeLogo"] = p.CollegeLogo;
                    Session["OnBoarding"] = p.Welcome.ToString();
                    Session["SuperUser"] = p.SuperUser ?? false;
                    Session["DistrictAdministrator"] = p.DistrictAdministrator ?? false;
                    Session["ChangedPassword"] = CheckChangedPassword((int)p.UserID);
                    Session["SystemNotificationUpdate"] = true;
                    Session["SystemNotificationAlert"] = true;
                }
                // 04-30-23
                //if (Session["UserID"].ToString() != "1")
                //{
                //    Response.Redirect("~/Down.htm");
                //};
                Session["rcRoleID"] = "";
                Session["rcCollegeID"] = "";


                Logger.LogException(null, String.Format("The User {0} has been logged into the System succesfully. ", AuthenticationTitle), "Login succesfully. " + Logger.GetStandardErrorMessageEnding().ToString(), 2, 0, Convert.ToInt32(Session["UserID"]), null);
                if ((bool)Session["SuperUser"] || (bool)Session["DistrictAdministrator"])
                {
                    FormsAuthentication.SetAuthCookie(AuthenticationTitle, false);
                    Response.Redirect("~/modules/dashboard/SuperUser.aspx");
                }
                else
                {
                    FormsAuthentication.RedirectFromLoginPage(AuthenticationTitle, false);
                }
                FormsAuthentication.RedirectFromLoginPage(Session["UserName"].ToString(), false);
            }
            else
            {
                lblResult.Visible = true;
                lblResult.Text = "Invalid Code.";
            }
        }
        public Boolean GenerateTwoFactorAuthentication()
        {
            Guid guid = Guid.NewGuid();
            String uniqueUserKey = Convert.ToString(guid).Replace("-", "").Substring(0, 10);
            AuthenticationCode = uniqueUserKey;

            Dictionary<String, String> result = new Dictionary<String, String>();
            TwoFactorAuthenticator tfa = new TwoFactorAuthenticator();
            var setupInfo = tfa.GenerateSetupCode("MAP", AuthenticationTitle, AuthenticationCode, false, 10);
            if (setupInfo != null)
            {
                AuthenticationBarCodeImage = setupInfo.QrCodeSetupImageUrl;
                AuthenticationManualCode = setupInfo.ManualEntryKey;
                return true;
            }
            return false;
        }
        public static bool CheckChangedPassword(int user_id)
        {
            bool exists = false;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"select [dbo].[CheckPasswordChanged] ({user_id});";
                    exists = ((bool)cmd.ExecuteScalar());
                }
                finally
                {
                    connection.Close();
                }
            }
            return exists;
        }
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