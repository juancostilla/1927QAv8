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
using ems_app.Controllers;

public partial class CreateSystemNotification : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            rrblMaintenanceDescription.DataBind();
            if (rrblMaintenanceDescription.Items.Count > 1)
            {
                rrblMaintenanceDescription.SelectedIndex = 1; // Select the second option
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

    protected void rdtpNotificationDate_OnSelectedDateChanged(object sender, EventArgs e)
    {
        Page.Validate("vgCreateNotification");
    }

    // validates the start and end date of the notification
    protected void cvCreateNotification_OnServerValidate(object source, ServerValidateEventArgs args)
    {
        cvCreateNotification.ErrorMessage = string.Empty;
        if (rdtpNotificationStartDate.SelectedDate == null && rdtpNotificationEndDate.SelectedDate == null)
        {
            cvCreateNotification.ErrorMessage = "Start date and end date must be set";
            args.IsValid = false;
        }
        else if (rdtpNotificationStartDate.SelectedDate == null)
        {
            cvCreateNotification.ErrorMessage = "Start date must be set";
            args.IsValid = false;
        }
        else if (rdtpNotificationEndDate.SelectedDate == null)
        {
            cvCreateNotification.ErrorMessage = "End date must be set";
            args.IsValid = false;
        }
        else if (rdtpNotificationEndDate.SelectedDate < rdtpNotificationStartDate.SelectedDate)
        {
            cvCreateNotification.ErrorMessage = "End date must be set after Start date";
            args.IsValid = false;
        }
    }

    // ensures all information needed to be filled out is inputted before creation of notification
    protected void rbSaveNotification_OnClick(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            // for the @College parameter in the stored procedure
            string college = Session["CollegeAbbreviation"]?.ToString();
            // for the @StartDate and @EndDate parameters in the stored procedure
            DateTime startDate = (DateTime)rdtpNotificationStartDate.SelectedDate;
            DateTime endDate = (DateTime)rdtpNotificationEndDate.SelectedDate;
            // for the @Impact parameter in the stored procedure
            bool impactResult = Int32.TryParse(rrblMaintenanceDescription.SelectedValue, out int impactId);
            // for the @ChangeDetails parameter in the stored procedure
            string changeDetail = rtbUpdateDescription.Text.ToString();
            // for the @CreatedBy parameter in the stored procedure
            var userResult = Int32.TryParse(Session["UserID"]?.ToString(), out int userId);
            // for the @DisabledFlag parameter in the stored procedure
            int notificationActivityStatus = int.Parse(rrblNotificationActivity.SelectedValue);
            // for the @NotificationType parameter in the stored procedure
            int notificationType = rrblNotificationType.SelectedValue == "1" ? 1 : 2;

            // create a new notification object
            var systemMaintenanceNotification = new SystemMaintenanceNotificationsDataAccess();
            var sysMaintenance = new SystemMaintenanceNotification()
            {
                College = college,
                StartDate = startDate,
                EndDate = endDate,
                Impact = impactId,
                ChangeDetails = changeDetail,
                CreatedBy = userId,
                DisabledFlag = notificationActivityStatus,
                NotificationType = notificationType
            };
            var result = systemMaintenanceNotification.SaveNotification(sysMaintenance);

            if (result?.Rows?.Count > 0)
            {
                // Register the script to close the RadWindow and reload the notification grid to show created notification
                string script = "window.parent.location.reload();";
                ScriptManager.RegisterStartupScript(this, GetType(), "closeWindow", script, true);
            }
        }
    }

    // cancellation of creating new notification to close the popup window it is in by refreshing page that opened the popup (also gets new notifications if new ones made from other people at the same time) 
    protected void rbCancelNotification_OnClick(object sender, EventArgs e)
    {
        // Register the script to close the RadWindow and reload the notification grid to show created notification
        string script = "window.parent.location.reload();";
        ScriptManager.RegisterStartupScript(this, GetType(), "closeWindow", script, true);
    }
}
