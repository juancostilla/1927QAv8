using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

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
                int exist = Convert.ToInt32(norco_db.CheckUserRequestByEmail(rtbEmail.Text));
                lblUserMessage.Style.Add("color", "#ff0000");
                if (exist == 1)
                {
                    lblUserMessage.Text = "Email already registered";
                }
                else if (rtbEmail.Text != rbtInstEmail.Text)
                {
                    lblUserMessage.Text = "Email does not match";
                }
                else
                {
                    int collegeId = string.IsNullOrEmpty(ddlCollege.SelectedValue) ? 0 : Convert.ToInt32(ddlCollege.SelectedValue);

                    int? collegeAffiliationId = string.IsNullOrEmpty(ddCollegeAffiliation.SelectedValue) ? (int?)null : int.Parse(ddCollegeAffiliation.SelectedValue);

                    norco_db.AddUserRequest("", "", rtFirstName.Text, rtLastName.Text, rtbEmail.Text, collegeId, collegeAffiliationId, false, "", 
                        Convert.ToInt32(GlobalUtil.ReadSetting("AppID")));
                    lblUserMessage.Style.Add("color", "#2a6537");
                    lblUserMessage.Text = "Request sent successfully";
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
                        lblUserMessage.Text = ex.ToString();
                    }
                    rtFirstName.Text = "";
                    rtLastName.Text = "";
                    rtbEmail.Text = "";
                    rbtInstEmail.Text = "";
                    ddlCollege.SelectedValue = "";
                    ddCollegeAffiliation.SelectedValue = "";
                    chkFields.Checked = false;
                    this.chkEnableTextboxes(sender, e);
                    this.close_popup(sender, e);
                }
                lblUserMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblUserMessage.Text = ex.ToString();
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

        protected void close_popup(object sender, EventArgs e)
        {
            string script = @"
            <script type='text/javascript'>
                function GetRadWindow() {
                    var oWindow = null;
                    if (window.radWindow)
                        oWindow = window.radWindow;
                    else if (window.frameElement && window.frameElement.radWindow)
                        oWindow = window.frameElement.radWindow;
                    return oWindow;
                }
                function CloseModal() {
                    setTimeout(function () {
                        GetRadWindow().close();
                    }, 8000);
                }
                CloseModal();
            </script>";

            ClientScript.RegisterStartupScript(this.GetType(), "CloseModalScript", script);
        }
    }
}