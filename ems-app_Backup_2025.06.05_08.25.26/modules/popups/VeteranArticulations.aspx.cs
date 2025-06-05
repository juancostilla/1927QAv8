using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ems_app.Controllers;

namespace ems_app.modules.popups
{
    public partial class VeteranArticulations : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["CollegeID"] != null && Request.QueryString["VeteranID"] != null && Request.QueryString["Occupation"] != null)
            {
                ucVeteranArticulations.CollegeID = Convert.ToInt32(Request.QueryString["CollegeID"]);
                ucVeteranArticulations.VeteranID = Convert.ToInt32(Request.QueryString["VeteranID"]);
                ucVeteranArticulations.Occupation = Request.QueryString["Occupation"];
            }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
            {
                SessionManager.SignOutAndGoToLoginPage(false, Page.Session, Page.Response);
            }
        }
    }
}