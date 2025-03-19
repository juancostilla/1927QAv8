using ems_app.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ems_app.modules.popups
{
    public partial class Audit : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //AuditTrailViewer.Visible = false;
                //AuditTrailLogViewer.Visible = false;
                //ArticulationAuditLog.Visible = false;

                if (Request["ArticulationID"] != null)
                {
                    ArticulationAuditLog.Visible = true;
                    ArticulationAuditLog.ArticulationId = Convert.ToInt32(Request["ArticulationID"]);
                }
                else
                {
                    AuditTrailViewer.AceID = Request["AceID"];
                    AuditTrailViewer.TeamRevd = Request["TeamRevd"];
                    AuditTrailViewer.OutlineID = Convert.ToInt32(Request["OutlineID"]);
                    AuditTrailViewer.HideAceColumns = false;
                    AuditTrailViewer.CollegeID = 0;
                    AuditTrailViewer.UserID = 0;
                    AuditTrailViewer.StageID = 0;
                    AuditTrailViewer.Visible = true;
                }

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