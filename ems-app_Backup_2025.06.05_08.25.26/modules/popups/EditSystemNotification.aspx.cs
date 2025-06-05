using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Configuration;
using System.Web.Security;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Telerik.Web.UI;
using System.Diagnostics;
using ems_app.Common.models;
using DocumentFormat.OpenXml.Wordprocessing;
using Telerik.Windows.Documents.Spreadsheet.Model;
using ems_app.Controllers;

public partial class EditSystemNotification : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // grab and parse passed-in notification id
            var notificationIdString = Request.QueryString["notificationId"];
            if (int.TryParse(notificationIdString, out int notificationId))
            {
                // load maintenance options
                rrblMaintenanceDescription.DataBind();
                // get the notification data via its ID
                var systemMaintenanceNotificationDataAccess = new SystemMaintenanceNotificationsDataAccess();
                var systemNotificationData = systemMaintenanceNotificationDataAccess.GetNotificationById(notificationId);

                // load notification's data into fields
                // notification type
                int notificationType = (int)systemNotificationData?.Rows?[0]["NotificationType"];
                rrblNotificationType.SelectedValue = notificationType.ToString();
                // update view
                if (notificationType == 1)
                {
                    rrblMaintenanceDescription.Visible = false;
                    rtbUpdateDescription.Visible = true;
                }
                // maintenance view
                else
                {
                    rrblMaintenanceDescription.Visible = true;
                    rtbUpdateDescription.Visible = false;
                }
                // dates
                rdtpNotificationStartDate.SelectedDate = (DateTime)systemNotificationData?.Rows?[0]["MaintenanceStartDate"];
                rdtpNotificationEndDate.SelectedDate = (DateTime)systemNotificationData?.Rows?[0]["MaintenanceEndDate"];
                // update description textbox
                rtbUpdateDescription.Text = systemNotificationData?.Rows?[0]["ChangeDetails"]?.ToString() ?? string.Empty;
                // maintenance description radio button list
                rrblMaintenanceDescription.SelectedValue = systemNotificationData?.Rows?[0]["SystemMaintenanceMessageID"]?.ToString();
                // active/inactive 
                rrblNotificationActivity.SelectedValue = (bool)systemNotificationData?.Rows?[0]["DisabledFlag"] ? "1" : "0";
                // created/modified information
                if (!string.IsNullOrEmpty(systemNotificationData?.Rows[0]["CreatedBy"]?.ToString()))
                {
                    rlCreatedInformation.Text = systemNotificationData?.Rows[0]["CreatedBy"]?.ToString() + "  " + systemNotificationData?.Rows[0]["CreatedDate"]?.ToString();
                }
                else
                {
                    rlCreatedInformation.Text = "N/A";
                }

                if (!string.IsNullOrEmpty(systemNotificationData?.Rows[0]["ModifiedBy"]?.ToString()))
                {
                    rlModifiedInformation.Text = systemNotificationData.Rows[0]["ModifiedBy"]?.ToString() + "  " + systemNotificationData.Rows[0]["ModifiedDate"]?.ToString();
                }
                else
                {
                    rlModifiedInformation.Text = "N/A";
                }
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
    protected void rdtpNotificationDate_OnSelectedDateChanged(object sender, EventArgs e)
    {
        Page.Validate("vgEditNotification");
    }

    // changes the visibility of the text box (for update notification) and the radio button list (for maintenance notification)
    protected void rrblNotificationType_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        // Check the selected value of the RadRadioButtonList
        if (rrblNotificationType.SelectedValue == "1") // Update is selected
        {
            rtbUpdateDescription.Visible = true;
            rrblMaintenanceDescription.Visible = false;
        }
        else // Maintenance is selected
        {
            rtbUpdateDescription.Visible = false;
            rrblMaintenanceDescription.Visible = true;
        }
    }

    // cancellation of creating new notification to close the popup window it is in by refreshing page that opened the popup (also gets new notifications if new ones made from other people at the same time) 
    protected void rbCancelNotification_OnClick(object sender, EventArgs e)
    {
        // Register the script to close the RadWindow and reload the notification grid to show created notification
        string script = "window.parent.location.reload();";
        ScriptManager.RegisterStartupScript(this, GetType(), "closeWindow", script, true);
    }

    // validates the start and end date of the notification
    protected void cvEditNotification_OnServerValidate(object source, ServerValidateEventArgs args)
    {
        cvEditNotification.ErrorMessage = string.Empty;
        if (rdtpNotificationStartDate.SelectedDate == null && rdtpNotificationEndDate.SelectedDate == null)
        {
            cvEditNotification.ErrorMessage = "Start date and end date must be set";
            args.IsValid = false;
        }
        else if (rdtpNotificationStartDate.SelectedDate == null)
        {
            cvEditNotification.ErrorMessage = "Start date must be set";
            args.IsValid = false;
        }
        else if (rdtpNotificationEndDate.SelectedDate == null)
        {
            cvEditNotification.ErrorMessage = "End date must be set";
            args.IsValid = false;
        }
        else if (rdtpNotificationEndDate.SelectedDate < rdtpNotificationStartDate.SelectedDate)
        {
            cvEditNotification.ErrorMessage = "End date must be set after Start date";
            args.IsValid = false;
        }
    }

    // ensures all information needed to be filled out is inputted before updating the notification
    protected void rbSaveNotification_OnClick(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            var updSysNotification = new SystemMaintenanceNotificationsDataAccess();
            var userResult = Int32.TryParse(Session["UserID"]?.ToString(), out int userId);
            var notificationIdResult = int.TryParse(Request.QueryString["notificationId"], out int notificationId);
            var impactResult = int.TryParse(rrblMaintenanceDescription.SelectedValue, out int impactId);

            if (notificationIdResult)
            {
                var sysNotification = new SystemMaintenanceNotification()
                {
                    NotificationID = notificationId,
                    StartDate = (DateTime)rdtpNotificationStartDate.SelectedDate,
                    EndDate = (DateTime)rdtpNotificationEndDate.SelectedDate,
                    Impact = impactId,
                    ChangeDetails = rtbUpdateDescription.Text,
                    ModifiedBy = userId,
                    DisabledFlag = int.Parse(rrblNotificationActivity.SelectedValue),
                    NotificationType = rrblNotificationType.SelectedValue == "1" ? 1 : 2
                };
                updSysNotification.UpdateNotification(sysNotification);
                // Register the script to close the RadWindow and reload the notification grid to show created notification
                string script = "window.parent.location.reload();";
                ScriptManager.RegisterStartupScript(this, GetType(), "closeWindow", script, true);
            }
        }
    }
}
