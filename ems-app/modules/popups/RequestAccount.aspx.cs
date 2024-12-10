using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Wordprocessing;
using ems_app.Controllers;
using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Net.PeerToPeer;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading.Tasks;
using System.Threading;
using DocumentFormat.OpenXml.Drawing.Charts;

namespace ems_app.modules.popups
{
    public partial class RequestAccount : System.Web.UI.Page
    {

        protected void btnCancelUser_Click(object sender, EventArgs e)
        {
            lblUserMessage.Text = "";
        }

        protected void btnRequestUser_Click(object sender, EventArgs e)
        {
            try
            {
                NORCODataContext norco_db = new NORCODataContext();
                lblUserMessage.Style.Add("color", "#ff0000");
                lblUserMessage.Style.Add("-webkit-text-stroke-width", "0.5px");
                lblUserMessage.Style.Add("-webkit-text-stroke-color", "white");
                lblUserMessage.Style.Add("font-weight", "900");
                lblUserMessage.Style.Add("font-size", "24px");

                if (rtbEmail.Text != rbtInstEmail.Text)
                {
                    lblUserMessage.Text = "Email does not match";
                }
                else
                {
                    int collegeId = string.IsNullOrEmpty(ddlCollege.SelectedValue) ? 0 : Convert.ToInt32(ddlCollege.SelectedValue);

                    int? collegeAffiliationId = string.IsNullOrEmpty(ddCollegeAffiliation.SelectedValue) ? (int?)null : int.Parse(ddCollegeAffiliation.SelectedValue);

                    norco_db.AddUserRequest("", "", rtFirstName.Text, rtLastName.Text, rtbEmail.Text, collegeId, false, "", Convert.ToInt32(GlobalUtil.ReadSetting("AppID")), collegeAffiliationId);
                    
                    lblUserMessage.Text = "Request sent successfully";
                    lblUserMessage.Style.Add("color", "#195b20");                    

                    try
                    {
                        var _subject = "New User Request";
                        var _body = string.Format("User {0} has requested access for {1}.", rtFirstName.Text + ' ' + rtLastName.Text, GlobalUtil.ReadSetting("AppName"));
                        var _from = GlobalUtil.ReadSetting("SystemNotificationEmail"); ;
                        var _to = GlobalUtil.ReadSetting("NewRequestNotificationEmails");
                        var _isBodyHtml = true;
                        GlobalUtil.SendEmail(_subject, _body, _from, _to, _to, _isBodyHtml);
                    }
                    catch (Exception ex)
                    {
                        lblUserMessage.Text = "An error occurred while processing the request";
                    }
                    rtFirstName.Text = "";
                    rtLastName.Text = "";
                    rtbEmail.Text = "";
                    rbtInstEmail.Text = "";
                    ddlCollege.SelectedValue = "";
                    ddCollegeAffiliation.SelectedValue = "";
                    chkFields.Checked = false;
                    this.chkEnableTextboxes(sender, e);                    
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "closeModal", "CloseModalAfterRequest();", true);                    
                }
                lblUserMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblUserMessage.Text = "An error occurred while processing the request";
                lblUserMessage.Visible = true;
            }
        }
        protected void chkEnableTextboxes(object sender, EventArgs e)
        {
            bool isEnabled = chkFields.Checked;
            rtFirstName.Enabled = isEnabled;
            rtLastName.Enabled = isEnabled;
            rtbEmail.Enabled = isEnabled;
            rbtInstEmail.Enabled = isEnabled;
            ddlCollege.Enabled = isEnabled;
            ddCollegeAffiliation.Enabled = isEnabled;
        }
       

    }
}