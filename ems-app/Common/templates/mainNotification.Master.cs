using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Web.Security;
using System.Security.Cryptography;
using System.Web.Configuration;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Configuration;
//using System.Data.Entity;
using System.Data;
using System.Text.RegularExpressions;
using ems_app.Common.infrastructure;
using DocumentFormat.OpenXml.Spreadsheet;

namespace ems_app.Common.templates
{
    public partial class mainNotification : System.Web.UI.MasterPage
    {
        NORCODataContext norco_db = new NORCODataContext();

      

        protected void Page_Load(object sender, EventArgs e)
        {
			ViewState.Add("SystemMaintenanceID", new List<int>());																			
            if (!IsPostBack)
            {
                if ((HttpContext.Current.User.Identity.Name != null) && HttpContext.Current.User.Identity.IsAuthenticated)
                {

                 
                    pageTitle.InnerHtml = GlobalUtil.ReadSetting("AppName");
                    Session["ResourcePage"] = Request.Url.LocalPath.ToString();

                    CollegeName.InnerText = Session["College"].ToString();
                    RoleName.InnerText = Session["RoleName"].ToString().ToUpper() + " APPROVAL STAGE";
                    if (Session["ViewMessageDetails"]!=null)
                    {
                        if (Session["ViewMessageDetails"].ToString() == "true")
                        {
                            //RoleName.InnerText = Session["_RoleName"].ToString().ToUpper() + " APPROVAL STAGE";
                            RoleName.Visible = false;
                        }
                    }

                    TopNavBarMenu.UserName = Session["FirstName"].ToString() + " " + Session["LastName"].ToString();
                    TopNavBarMenu.RoleName = Session["RoleName"].ToString();
                    TopNavBarMenu.College = Session["College"].ToString();
                    TopNavBarMenu.UserID = Convert.ToInt32(Session["UserID"].ToString());
              
                    hfUserStageOrder.Value = norco_db.GetStageOrderByRoleId(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["RoleID"])).ToString();

                 
                }
                else
                {
                    FormsAuthentication.SignOut();
                    Session.Abandon();

                    HttpCookie cookie1 = new HttpCookie(FormsAuthentication.FormsCookieName, "");
                    cookie1.Expires = DateTime.Now.AddYears(-1);
                    Response.Cookies.Add(cookie1);

                    SessionStateSection sessionStateSection = (SessionStateSection)WebConfigurationManager.GetSection("system.web/sessionState");
                    HttpCookie cookie2 = new HttpCookie(sessionStateSection.CookieName, "");
                    cookie2.Expires = DateTime.Now.AddYears(-1);
                    Response.Cookies.Add(cookie2);

                    FormsAuthentication.RedirectToLoginPage();
                }
            }
            else
            {
         
          
            }
        }
 



    }
}