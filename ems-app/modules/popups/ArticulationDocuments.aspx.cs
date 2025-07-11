using ems_app.Controllers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace ems_app.modules.popups
{
    public partial class ArticulationDocuments : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ArticulationDocumentsViewer.UserID = Convert.ToInt32(Session["UserID"]);
                ArticulationDocumentsViewer.ArticulationID = Convert.ToInt32(Request.QueryString["id"]);
                // Check if user should have read-only access
                bool isReadOnly = Session["RoleName"] != null &&
                                 (Session["RoleName"].ToString() == "Faculty" ||
                                  Session["RoleName"].ToString() == "Articulation Officer") &&
                                 !(Session["SuperUser"] != null && Convert.ToBoolean(Session["SuperUser"]));
                
                ArticulationDocumentsViewer.ReadOnly = isReadOnly;
                if (Request.QueryString["ReadOnly"] != null)
                {
                    if (Convert.ToBoolean(Request.QueryString["ReadOnly"]))
                    {
                        ArticulationDocumentsViewer.ReadOnly = true;
                    }
                }
            }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
            {
                SessionManager.SignOutAndGoToLoginPage(false, Page.Session,Page.Response);
            }
        }
    }
}