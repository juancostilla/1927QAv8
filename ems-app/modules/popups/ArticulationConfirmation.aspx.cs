using ems_app.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ems_app.modules.popups
{
    public partial class ArticulationConfirmation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            string principalMessage = "";
            string message1 = "";
            string message2 = "";

            string status = Session["status"].ToString();
            bool multiCollege = bool.Parse(Session["multiCollege"].ToString());
            string departmentName = Session["departmentName"].ToString();
            string AOName = Session["AOName"].ToString();
            string collegeName = Session["College"].ToString();



            if (status == "Approved")
            {
                principalMessage = "Thank you! You have <b>approved</b> the articulation package.";
                if (multiCollege)
                {
                    message1 = "This package has been sent to subject matter expert (faculty) within the " + departmentName + " discipline.";
                    message2 = "The Articulation Officer " + AOName + " at " + collegeName + " will be notified when all required subject matter experts (faculty) take action.";
                }
                else
                {
                    message1 = "This articulation package will now be sent to " + AOName + " at " + collegeName + ".";
                }
                imgApprove.Visible = true;
                imgDeny.Visible = false;
            }
            else
            {
                principalMessage = "Thank you for taking action. You have <b>denied</b> the articulation package.";
                if (multiCollege)
                {
                    message1 = "We have stored your response within " + collegeName + " platform. This articulation package will not sent to subject matter expert (faculty) within the discipline of " + departmentName + ". The " + AOName + " at " + collegeName + " will be notified when all subject matter experts (faculty) have reviewed the articulation package.";
                }
                imgApprove.Visible = false;
                imgDeny.Visible = true;
            }

            lblPrincipal.InnerHtml = principalMessage;
            //lblMessage1.InnerText = message1;
            //lblMessage2.InnerText = message2;
            Server.ClearError();
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
            {
                SessionManager.SignOutAndGoToLoginPage(false, Page.Session, Page.Response);
            }
        }
        protected void rbView_Click(object sender, EventArgs e)
        {

        }
    }
}