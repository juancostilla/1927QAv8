using ems_app.Controllers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ems_app.UserControls
{
    public partial class ChangeAmbassadorRole : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Role.InitiatorRoleIsAvailable(Session["UserID"].ToString()) == 1)
                {
                    var roleData = Role.GetInitiatorRole(Session["UserID"].ToString());
                    lblMessage.InnerText = $"Articulations can only be made from the {roleData.RoleName.ToString()} role. Would you like to switch roles?";
                }
                else
                {
                    lblMessage.InnerText = "You are not authorized to make articulations.";
                    btnConfirm.Visible = false;
                }
            }
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            //var roleData = Role.GetInitiatorRole(Session["UserID"].ToString());
            var roleData = Role.GetInitiatorRoleData(Convert.ToInt32(Session["CollegeID"]));
            Session["RoleName"] = roleData.RoleName.ToString();
            Session["RoleID"] = roleData.RolelID.ToString();
            Session["rcRoleID"] = roleData.RolelID.ToString();
            string changeRole = $"parent.document.getElementById('lblUserName').innerText = '{Session["FirstName"]} {Session["LastName"]} - {Session["RoleName"]}';CloseAndRefreshParent()";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "updateLabel", changeRole, true);
        }
        
    }
}