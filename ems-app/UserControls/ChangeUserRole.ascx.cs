using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ems_app.Controllers;

namespace ems_app.UserControls
{
    public partial class ChangeUserRole : System.Web.UI.UserControl
    {
        NORCODataContext norco_db = new NORCODataContext();
        public int CollegeID { get; set; }
        public int ApplicationID { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Hide manual role switching UI for all users except superusers
                bool isSuperUser = HttpContext.Current.Session["SuperUser"] != null && (bool)HttpContext.Current.Session["SuperUser"];
                this.Visible = isSuperUser;

                if (this.Visible)
                {
                    // Bind roles for the user to the dropdown
                    sqlUserAvailableRoles.SelectParameters["UserID"].DefaultValue = UserID.ToString();
                    sqlUserAvailableRoles.SelectParameters["RoleID"].DefaultValue = RoleID.ToString();
                    sqlUserAvailableRoles.SelectParameters["ApplicationID"].DefaultValue = ApplicationID.ToString();
                    sqlUserAvailableRoles.SelectParameters["CollegeID"].DefaultValue = CollegeID.ToString();
                    sqlUserAvailableRoles.DataBind();
                    rcbRoles.DataBind();
                }
            }
        }

        protected void rcbRoles_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            // Update session role on manual role switch only if superuser
            bool isSuperUser = HttpContext.Current.Session["SuperUser"] != null && (bool)HttpContext.Current.Session["SuperUser"];
            if (!isSuperUser)
            {
                return;
            }

            int selectedRoleID;
            if (int.TryParse(rcbRoles.SelectedValue, out selectedRoleID))
            {
                var roleName = Role.GetRoleNameById(selectedRoleID);
                if (!string.IsNullOrEmpty(roleName))
                {
                    HttpContext.Current.Session["RoleID"] = selectedRoleID;
                    HttpContext.Current.Session["RoleName"] = roleName;
                    HttpContext.Current.Session["ActiveRoleID"] = selectedRoleID;
                    HttpContext.Current.Session["ActiveRoleName"] = roleName;

                    // Optionally, update UI elements or notify user of role change
                    string script = $"alert('Role switched to {roleName}');";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "roleSwitchAlert", script, true);
                }
            }
        }
    }
}
