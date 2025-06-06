using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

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
                sqlUserAvailableRoles.SelectParameters["UserID"].DefaultValue = UserID.ToString();
                sqlUserAvailableRoles.SelectParameters["RoleID"].DefaultValue = RoleID.ToString();
                sqlUserAvailableRoles.SelectParameters["ApplicationID"].DefaultValue = ApplicationID.ToString();
                sqlUserAvailableRoles.SelectParameters["CollegeID"].DefaultValue = CollegeID.ToString();
                sqlUserAvailableRoles.DataBind();
                rcbRoles.DataBind();

                // Store all roles assigned to the user in session for union-of-roles model
                var roles = norco_db.spROLES_USER_GetRolesByUserID(UserID).ToList();
                Session["UserRoles"] = roles.Select(r => new { RoleID = r.RoleID, RoleName = r.RoleName }).ToList();

                // Set active role to first role in list or keep existing active role if present
                if (Session["RoleID"] == null && roles.Count > 0)
                {
                    Session["RoleID"] = roles[0].RoleID;
                    Session["RoleName"] = roles[0].RoleName;
                }
            }
        }

        // Disable manual role switching for standard users
        protected void rcbRoles_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            // Check if user is superuser or special case
            bool isSuperUser = Session["SuperUser"] != null && (bool)Session["SuperUser"];
            bool isDistrictAdmin = Session["DistrictAdministrator"] != null && (bool)Session["DistrictAdministrator"];

            if (isSuperUser || isDistrictAdmin)
            {
                // Allow manual role switching for superusers or district admins
                Session["RoleName"] = rcbRoles.SelectedItem.Text;
                Session["RoleID"] = int.Parse(rcbRoles.SelectedValue);
                // Possibly redirect or refresh page as needed
                Response.Redirect(Request.RawUrl);
            }
            else
            {
                // For standard users, do nothing to disable manual switching
            }
        }
    }
}
