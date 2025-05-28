﻿using System;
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
                hfUsername.Value = Session["FirstName"].ToString() + " " + Session["LastName"].ToString();
                hfApplicationID.Value = GlobalUtil.ReadSetting("AppID").ToString();
            // Update to handle multiple roles
            var roles = Session["Roles"] as List<(int RoleID, string RoleName)>;
            if (roles != null && roles.Count > 0)
            {
                string allRoles = string.Join(", ", roles.Select(r => r.RoleName));
                lblUserName.Text = string.Format("{0} - {1}", hfUsername.Value, allRoles);
            }
            else
            {
                lblUserName.Text = string.Format("{0} - {1}", hfUsername.Value, "");
            }

                lblRole.Text = Session["RoleName"].ToString();
                if (Session["ViewMessageDetails"] != null)
                {
                    if (Session["ViewMessageDetails"].ToString() == "true")
                    {
                        hfUsername.Value = Session["_FirstName"].ToString() + " " + Session["_LastName"].ToString();
                        lblUserName.Text = string.Format("{0} - {1}", hfUsername.Value, Session["_RoleName"].ToString());
                        lblRole.Text = $"{Session["_RoleName"].ToString()}";
                    }
                }
                HtmlGenericControl spanPopup = new HtmlGenericControl("span");
                spanPopup.InnerText = "Logout";

                HtmlGenericControl i = new HtmlGenericControl("i");
                i.Attributes.Add("class", "fa fa-sign-out pull-right");

                linkMenuLogout.Controls.Add(i);
                linkMenuLogout.Controls.Add(spanPopup);


                if (((bool)Session["SuperUser"] || (bool)Session["DistrictAdministrator"]) && !HttpContext.Current.Request.Url.AbsoluteUri.Contains("SuperUser.aspx"))
                {
                    litSuperUserMenuItem.Text = "<li><a class=\"dropdown-item\" href=\"../../modules/dashboard/SuperUser.aspx\">Choose Another College</a></li>";
                    litSuperUserMenuItem.Visible = true;
                }

                if (GlobalUtil.ReadSetting("IsTestEnvironment") == "1")     
                {
                    litTestEnvironmentDescription.Text = "<B>* " + GlobalUtil.ReadSetting("TestEnvironmentDescription") + " SITE *</B>&nbsp;&nbsp;&nbsp;&nbsp;";
                    //hlkTickets.NavigateUrl = "../../modules/messages/Default.aspx";
                    hlkTickets.Target = "_blank";
                    hlkTickets.Visible = true;
                }
                else        
                {
                    hlkTickets.Target = "_blank";
                }
            }
        }

        protected void linkTopLogout_Click(object sender, EventArgs e)
        {
            SessionManager.LogOut();
            Response.Redirect(GlobalUtil.ReadSetting("RedirectLoginPage"));
        }

    }
}
