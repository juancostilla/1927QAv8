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

        protected void Page_Init(object sender, EventArgs e)
        {
            if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
            {
                SessionManager.SignOutAndGoToLoginPage(false, Page.Session, Page.Response);
            }
        }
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
                        DateTime currentDateOnly = DateTime.Now.Date;
                        string collegeName = GlobalUtil.GetCollegeName(collegeId);
                        string collegeAffil = GlobalUtil.GetCollegeAffiliation(collegeAffiliationId);


                        var _subject = "MAP Account Request Received";
                        var _body = string.Format("User {0} has requested access for {1}.", rtFirstName.Text + ' ' + rtLastName.Text + " (" + rtbEmail.Text + ") - " + collegeName + " - " + collegeAffil + " | " + currentDateOnly.ToString("MM-dd-yyyy"), GlobalUtil.ReadSetting("AppName"));
                        var _from = GlobalUtil.ReadSetting("SystemNotificationEmail");
                        var _to = GlobalUtil.ReadSetting("NewRequestNotificationEmails");
                        var _cc = "";
                        GlobalUtil.SendEmail(_subject, _body, _from, _to, _cc, true);

                        var userSubject = "MAP Account Request Received";
                        var userBody = string.Format(@"
                    <p>Dear {0},</p>
                    <p>Thank you for your interest in the Mapping Articulated Pathways (MAP) platform. We've received your account request and are currently reviewing it.</p>
                    <p><strong>What's next?</strong></p>
                    <ul>
                      <li>Our team will process your request and provide further instructions.</li>
                    </ul>
                    <p>If you have any questions in the meantime, please don't hesitate to contact us:</p>
                    <p><a href='mailto:Chelsea.marada@theinfotechpartners.com'>Chelsea.marada@theinfotechpartners.com</a></p>
                    <p>Best regards,<br/>MAP Initiative Support Team</p>", rtFirstName.Text + ' ' + rtLastName.Text);

                        GlobalUtil.SendEmail(userSubject, userBody, _from, rtbEmail.Text.Trim(), null, true);
                    }
                    catch (Exception)
                    {
                        lblUserMessage.Text = "An error occurred while sending emails.";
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
            catch (Exception)
            {
                lblUserMessage.Text = "An error occurred while processing the request";
                lblUserMessage.Visible = true;
            }
        }





        //protected void btnRequestUser2_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        NORCODataContext norco_db = new NORCODataContext();
        //        lblUserMessage.Style.Add("color", "#ff0000");
        //        lblUserMessage.Style.Add("-webkit-text-stroke-width", "0.5px");
        //        lblUserMessage.Style.Add("-webkit-text-stroke-color", "white");
        //        lblUserMessage.Style.Add("font-weight", "900");
        //        lblUserMessage.Style.Add("font-size", "24px");

        //        if (rtbEmail.Text != rbtInstEmail.Text)
        //        {
        //            lblUserMessage.Text = "Email does not match";
        //        }
        //        else
        //        {
        //            int collegeId = string.IsNullOrEmpty(ddlCollege.SelectedValue) ? 0 : Convert.ToInt32(ddlCollege.SelectedValue);

        //            int? collegeAffiliationId = string.IsNullOrEmpty(ddCollegeAffiliation.SelectedValue) ? (int?)null : int.Parse(ddCollegeAffiliation.SelectedValue);

        //            norco_db.AddUserRequest("", "", rtFirstName.Text, rtLastName.Text, rtbEmail.Text, collegeId, false, "", Convert.ToInt32(GlobalUtil.ReadSetting("AppID")), collegeAffiliationId);
                    
        //            lblUserMessage.Text = "Request sent successfully";
        //            lblUserMessage.Style.Add("color", "#195b20");                    

        //            try
        //            {
        //                // Added by P.BERNAL on 12/10/2024: Updated email body format to match the new design, including all data in the ticket 1559 and a new text.
        //                DateTime currentDateOnly = DateTime.Now.Date;
        //                string collegeName = GlobalUtil.GetCollegeName(collegeId);
        //                string collegeAffil = GlobalUtil.GetCollegeAffiliation(collegeAffiliationId);
        //                var _subject = "MAP Account Request Received";
        //                //var _body = string.Format(@"<p>Dear {0},</p>
        //                //                            <p>Thank you for your interest in the Mapping Articulated Pathways (MAP) platform. We've received your account request and are currently reviewing it.</p>
        //                //                            <p>What's next?</p>
        //                //                            <ul>
        //                //                                <li>Our team will process your request and provide further instructions.</li>
        //                //                            </ul>
        //                //                            <p>If you have any questions in the meantime, please don't hesitate to contact us:</p>
        //                //                            <p><a href='mailto:Chelsea.marada@theinfotechpartners.com'>Chelsea.marada@theinfotechpartners.com</a></p>
        //                //                            <p>Best regards, MAP Initiative Support Team</p>", rtFirstName.Text + ' ' + rtLastName.Text + " (" + rtbEmail.Text + ") - " + collegeName + " | " + currentDateOnly.ToString("MM-dd-yyyy"));

        //                //var _from = GlobalUtil.ReadSetting("SystemNotificationEmail");
        //                //var _to = rtbEmail.Text.Trim();
        //                //var _cc = GlobalUtil.ReadSetting("NewRequestNotificationEmails");
        //                //var _isBodyHtml = true;
        //                //GlobalUtil.SendEmail(_subject, _body, _from, _to, _cc, _isBodyHtml);


        //                var _body = string.Format("User {0} has requested access for {1}.", rtFirstName.Text + ' ' + rtLastName.Text + " (" + rtbEmail.Text + ") - " + collegeName + " - " + collegeAffil + " | " + currentDateOnly.ToString("MM-dd-yyyy"), GlobalUtil.ReadSetting("AppName"));
        //                var _from = GlobalUtil.ReadSetting("SystemNotificationEmail"); ;
        //                var _to = GlobalUtil.ReadSetting("NewRequestNotificationEmails");
        //                var _isBodyHtml = true;
        //                GlobalUtil.SendEmail(_subject, _body, _from, _to, _to, _isBodyHtml);


        //            }
        //            catch (Exception ex)
        //            {
        //                lblUserMessage.Text = "An error occurred while processing the request";
        //            }
        //            rtFirstName.Text = "";
        //            rtLastName.Text = "";
        //            rtbEmail.Text = "";
        //            rbtInstEmail.Text = "";
        //            ddlCollege.SelectedValue = "";
        //            ddCollegeAffiliation.SelectedValue = "";
        //            chkFields.Checked = false;
        //            this.chkEnableTextboxes(sender, e);                    
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "closeModal", "CloseModalAfterRequest();", true);                    
        //        }
        //        lblUserMessage.Visible = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        lblUserMessage.Text = "An error occurred while processing the request";
        //        lblUserMessage.Visible = true;
        //    }
        //}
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