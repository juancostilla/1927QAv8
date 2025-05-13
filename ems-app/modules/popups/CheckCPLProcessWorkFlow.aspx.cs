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
using ems_app;

public partial class CheckCPLProcessWorkFlow : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {
      
            hfCollegeID.Value = Session["CollegeID"].ToString();
            hfUserID.Value = Session["UserID"].ToString();
            hfApplicationID.Value = GlobalUtil.ReadSetting("AppID").ToString();
            hfHideImplementation.Value = "false";

        //string status = Request.QueryString["Status"].ToString();
        //string studentName = Request.QueryString["Name"].ToString();
        if (!IsPostBack)
        {

        }
            //    // grab and parse passed-in notification id
            //    var notificationIdString = Request.QueryString["notificationId"];
            //    if (int.TryParse(notificationIdString, out int notificationId))
            //    {
            //        // load maintenance options
            //        rrblMaintenanceDescription.DataBind();
            //        // get the notification data via its ID
            //        var systemMaintenanceNotificationDataAccess = new SystemMaintenanceNotificationsDataAccess();
            //        var systemNotificationData = systemMaintenanceNotificationDataAccess.GetNotificationById(notificationId);

            //        // load notification's data into fields
            //        // notification type
            //        int notificationType = (int)systemNotificationData?.Rows?[0]["NotificationType"];
            //        rrblNotificationType.SelectedValue = notificationType.ToString();
            //        // update view
            //        if (notificationType == 1)
            //        {
            //            rrblMaintenanceDescription.Visible = false;
            //            rtbUpdateDescription.Visible = true;
            //        }
            //        // maintenance view
            //        else
            //        {
            //            rrblMaintenanceDescription.Visible = true;
            //            rtbUpdateDescription.Visible = false;
            //        }
            //        // dates
            //        rdtpNotificationStartDate.SelectedDate = (DateTime)systemNotificationData?.Rows?[0]["MaintenanceStartDate"];
            //        rdtpNotificationEndDate.SelectedDate = (DateTime)systemNotificationData?.Rows?[0]["MaintenanceEndDate"];
            //        // update description textbox
            //        rtbUpdateDescription.Text = systemNotificationData?.Rows?[0]["ChangeDetails"]?.ToString() ?? string.Empty;
            //        // maintenance description radio button list
            //        rrblMaintenanceDescription.SelectedValue = systemNotificationData?.Rows?[0]["SystemMaintenanceMessageID"]?.ToString();
            //        // active/inactive 
            //        rrblNotificationActivity.SelectedValue = (bool)systemNotificationData?.Rows?[0]["DisabledFlag"] ? "1" : "0";
            //        // created/modified information
            //        if (!string.IsNullOrEmpty(systemNotificationData?.Rows[0]["CreatedBy"]?.ToString()))
            //        {
            //            rlCreatedInformation.Text = systemNotificationData?.Rows[0]["CreatedBy"]?.ToString() + "  " + systemNotificationData?.Rows[0]["CreatedDate"]?.ToString();
            //        }
            //        else
            //        {
            //            rlCreatedInformation.Text = "N/A";
            //        }

            //        if (!string.IsNullOrEmpty(systemNotificationData?.Rows[0]["ModifiedBy"]?.ToString()))
            //        {
            //            rlModifiedInformation.Text = systemNotificationData.Rows[0]["ModifiedBy"]?.ToString() + "  " + systemNotificationData.Rows[0]["ModifiedDate"]?.ToString();
            //        }
            //        else
            //        {
            //            rlModifiedInformation.Text = "N/A";
            //        }
            //    }
            //}
        }

    //protected void Page_Init(object sender, EventArgs e)
    //{
    //    if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
    //    {
    //        SessionManager.SignOutAndGoToLoginPage(false, Page.Session, Page.Response);
    //    }
    //}
 
}
