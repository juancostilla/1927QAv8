using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ems_app.Common.infrastructure;
using ems_app.Controllers;

namespace ems_app.UserControls.UI
{
    public partial class TopNavBarNotification : System.Web.UI.UserControl
    {
        private string user_name = "";
        private string role_name = "";
        private string college = "";
        private int user_id;
        public string UserName
        {
            get { return user_name; }
            set { user_name = value; }
        }
        public string RoleName
        {
            get { return role_name; }
            set { role_name = value; }
        }
        public string College
        {
            get { return college; }
            set { college = value; }
        }
        public int UserID { get { return user_id; } set { user_id = value; } }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    // Set user display information with proper null checking
                    SetUserDisplayInformation();
                    
                    // Set hidden field values
                    SetHiddenFieldValues();
                    
                    // Setup logout button with icons
                    SetupLogoutButton();
                    
                    // Setup super user menu item
                    SetupSuperUserMenuItem();
                    
                    // Setup test environment display
                    SetupTestEnvironmentDisplay();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"ERROR in TopNavBarNotification Page_Load: {ex.Message}");
                    SetDefaultValues();
                }
            }
        }

        private void SetUserDisplayInformation()
        {
            try
            {
                var firstName = Session["FirstName"]?.ToString() ?? "";
                var lastName = Session["LastName"]?.ToString() ?? "";
                var roleName = Session["RoleName"]?.ToString() ?? "";
                
                // Check if viewing message details (special case)
                var viewMessageDetails = Session["ViewMessageDetails"];
                if (viewMessageDetails != null && viewMessageDetails.ToString() == "true")
                {
                    firstName = Session["_FirstName"]?.ToString() ?? firstName;
                    lastName = Session["_LastName"]?.ToString() ?? lastName;
                    roleName = Session["_RoleName"]?.ToString() ?? roleName;
                }
                
                var fullName = $"{firstName} {lastName}".Trim();
                if (string.IsNullOrEmpty(fullName))
                    fullName = "User";
                
                hfUsername.Value = fullName;
                lblUserName.Text = string.IsNullOrEmpty(roleName) ? fullName : $"{fullName} - {roleName}";
                lblRole.Text = roleName;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR setting user display information: {ex.Message}");
                hfUsername.Value = "User";
                lblUserName.Text = "User";
                lblRole.Text = "";
            }
        }

        private void SetHiddenFieldValues()
        {
            try
            {
                var appId = GlobalUtil.ReadSetting("AppID");
                hfApplicationID.Value = appId?.ToString() ?? "1";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR setting hidden field values: {ex.Message}");
                hfApplicationID.Value = "1";
            }
        }

        private void SetupLogoutButton()
        {
            try
            {
                HtmlGenericControl spanPopup = new HtmlGenericControl("span");
                spanPopup.InnerText = "Logout";

                HtmlGenericControl i = new HtmlGenericControl("i");
                i.Attributes.Add("class", "fa fa-sign-out pull-right");

                linkMenuLogout.Controls.Add(i);
                linkMenuLogout.Controls.Add(spanPopup);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR setting up logout button: {ex.Message}");
            }
        }

        private void SetupSuperUserMenuItem()
        {
            try
            {
                var superUser = Session["SuperUser"];
                var districtAdmin = Session["DistrictAdministrator"];
                
                if (((superUser != null && Convert.ToBoolean(superUser)) || 
                     (districtAdmin != null && Convert.ToBoolean(districtAdmin))) && 
                    !HttpContext.Current.Request.Url.AbsoluteUri.Contains("SuperUser.aspx"))
                {
                    litSuperUserMenuItem.Text = "<li><a class=\"dropdown-item\" href=\"../../modules/dashboard/SuperUser.aspx\">Choose Another College</a></li>";
                    litSuperUserMenuItem.Visible = true;
                }
                else
                {
                    litSuperUserMenuItem.Visible = false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR setting up super user menu: {ex.Message}");
                litSuperUserMenuItem.Visible = false;
            }
        }

        private void SetupTestEnvironmentDisplay()
        {
            try
            {
                var isTestEnv = GlobalUtil.ReadSetting("IsTestEnvironment");
                if (isTestEnv == "1")
                {
                    var testDesc = GlobalUtil.ReadSetting("TestEnvironmentDescription");
                    litTestEnvironmentDescription.Text = "<B>* " + (testDesc ?? "TEST") + " SITE *</B>&nbsp;&nbsp;&nbsp;&nbsp;";
                    hlkTickets.Target = "_blank";
                    hlkTickets.Visible = true;
                }
                else
                {
                    hlkTickets.Target = "_blank";
                    hlkTickets.Visible = false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR setting up test environment display: {ex.Message}");
                hlkTickets.Visible = false;
            }
        }

        private void SetDefaultValues()
        {
            try
            {
                hfUsername.Value = "User";
                hfApplicationID.Value = "1";
                lblUserName.Text = "User";
                lblRole.Text = "";
                litSuperUserMenuItem.Visible = false;
                hlkTickets.Visible = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR setting default values: {ex.Message}");
            }
        }

        protected void linkTopLogout_Click(object sender, EventArgs e)
        {
            try
            {
                SessionManager.SignOutAndGoToLoginPage();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR during logout: {ex.Message}");
                // Fallback logout method
                try
                {
                    SessionManager.LogOut();
                    var redirectPage = GlobalUtil.ReadSetting("RedirectLoginPage");
                    Response.Redirect(redirectPage ?? "~/Default.aspx");
                }
                catch (Exception fallbackEx)
                {
                    System.Diagnostics.Debug.WriteLine($"ERROR during fallback logout: {fallbackEx.Message}");
                    Response.Redirect("~/Default.aspx");
                }
            }
        }

    }
}