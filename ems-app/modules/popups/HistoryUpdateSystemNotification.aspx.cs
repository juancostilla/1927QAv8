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
using System.Data.SqlClient;
using ems_app.Common.infrastructure;
using System.Diagnostics;
using ems_app.Controllers;

public partial class HistoryUpdateSystemNotification : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void Page_Init(object sender, EventArgs e)
    {
        if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
        {
            SessionManager.SignOutAndGoToLoginPage(false, Page.Session, Page.Response);
        }
    }

    protected void rgUpdates_ItemCommand(object sender, GridCommandEventArgs e)
    {
        if (e.Item is GridDataItem)
        {

            switch (e.CommandName)
            {
                case "DismissUpdate":
                    GridDataItem item = (GridDataItem)e.Item;
                    int notificationID = (int)item.GetDataKeyValue("SystemMaintenanceID");
                    var userIDResult = Int32.TryParse(Session["UserID"].ToString(), out int userID);
                    InsertUserDismiss(userID, notificationID, 1);
                    rgUpdates.DataBind();
                    break;
            }
        }
    }

    private void InsertUserDismiss(int userID, int sysMaintenanceID, int noticeType)
    {
        var parameters = new SqlParameter[]
        {
                new SqlParameter("@UserID", userID),
                new SqlParameter("@SystemMaintenanceID", sysMaintenanceID),
                new SqlParameter("@NoticeType", noticeType)
        };

        Database.ExecuteStoredProcedure("spSystemMaintenance_InsertUserDismiss", parameters);
    }
}
