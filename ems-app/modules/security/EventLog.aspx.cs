using ems_app.Common.infrastructure;
using ems_app.Utility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Reporting;
using Telerik.Web.UI;

namespace ems_app.modules.security
{
    public partial class EventLog : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                hvFilterByFacultySubject.Value = "0";
                Session["ApplicationID"] = GlobalUtil.ReadSetting("AppID");

                sqlLogs.DataBind();
                rgLogs.DataBind();

            }

        }


        private Control FindControlRecursive(Control rootControl, string controlID)
        {
            if (rootControl.ID == controlID) return rootControl;

            foreach (Control controlToSearch in rootControl.Controls)
            {
                Control controlToReturn = FindControlRecursive(controlToSearch, controlID);
                if (controlToReturn != null) return controlToReturn;
            }
            return null;
        }


        protected void rgUsers_PreRender(object sender, EventArgs e)
        {
            if (rgLogs.IsExporting)
            {
                foreach (GridFilteringItem item in rgLogs.MasterTableView.GetItems(GridItemType.FilteringItem))
                {
                    item.Visible = false;
                }
            }
        }

        protected void rgLogs_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {

            //RadGrid grid = (RadGrid)sender;

            //if (e.CommandName == "ViewErrorDetails")
            //{
            //    //   GridDataItem itemDetail = (GridDataItem)e.Item;
            //    //string detailMessage = "";// itemDetail["exception"].Text;

            //    //var url = String.Format("../popups/ErrorDetailEventLog.aspx?message={0}", detailMessage);
            //    //RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(url, true, true, false, 500, 500));
            //    //var url = String.Format("../popups/InternalErrorMessage.aspx?message={0}&support={1}", "prueba", "prueba");
            //    //RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(url, true, true, false, 500, 500));
            //    Exception ex = new Exception();
            //    Logger.LogException_Popup(ex, "An error occurred in StudentList. ", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager11, 1, 0, Convert.ToInt32(Session["UserID"]), null);

            //}

        }

        protected void RadScriptManager11_AsyncPostBackError(object sender, AsyncPostBackErrorEventArgs e)
        {
            Logger.LogException_Popup(e.Exception, "An error occurred in StudentList. ", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager11, 1, 0, Convert.ToInt32(Session["UserID"]), null);
        }
    }
}