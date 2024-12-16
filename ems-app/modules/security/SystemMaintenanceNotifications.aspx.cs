using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using ems_app.Common.models;
using System.Drawing;

namespace ems_app.modules.security
{
    public partial class SystemMaintenanceNotifications : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

            }
        }

        protected void rgNotifications_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem item = (GridDataItem)e.Item;
                var key = (Int32)item.GetDataKeyValue("SystemMaintenanceID");
                if (key <= 0)
                {
                    return;
                }

                switch (e.CommandName)
                {
                    case "EditNotification":
                        // pass notification id to popup 
                        rwEditNotification.NavigateUrl = $"../popups/EditSystemNotification.aspx?notificationId={key}";
                        // open the edit notification popup with the specific notification
                        rwEditNotification.VisibleOnPageLoad = true;
                        rgNotifications.Rebind();
                        break;
                }
            }
        }

        protected void rgNotifications_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                var item = (GridDataItem)e.Item;
                var isNotificationEnabled = item.GetDataKeyValue("IsNotificationEnabled").ToString();
                if (isNotificationEnabled.Equals("Inactive", StringComparison.CurrentCultureIgnoreCase))
                {
                    item.BackColor = Color.FromArgb(232, 238, 244);
                    item.ForeColor = Color.LightGray;
                }
            }
        }
    }
}