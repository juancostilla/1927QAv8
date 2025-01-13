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

                SqlMetrics.DataBind();
                SqlMetrics.DataBind();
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


        protected void rgLogs_PreRender(object sender, EventArgs e)
        {
            if (rgLogs.IsExporting)
            {
                foreach (GridFilteringItem item in rgLogs.MasterTableView.GetItems(GridItemType.FilteringItem))
                {
                    item.Visible = false;
                }
            }
        }

        protected void rgMetrics_PreRender(object sender, EventArgs e)
        {
            if (rgMetrics.IsExporting)
            {
                foreach (GridFilteringItem item in rgMetrics.MasterTableView.GetItems(GridItemType.FilteringItem))
                {
                    item.Visible = false;
                }
            }
        }

        protected void RadScriptManager11_AsyncPostBackError(object sender, AsyncPostBackErrorEventArgs e)
        {
            Logger.LogException_Popup(e.Exception, "An error occurred in StudentList. ", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager11, 1, 0, Convert.ToInt32(Session["UserID"]), null);
        }

        protected void btnDecrypt_Click(object sender, EventArgs e)
        {
            DataTable dtUserList = Controllers.User.GetUserList();
            Controllers.User.DeleteDecryptTable();
            if (dtUserList.Rows.Count > 0)
            {
                foreach (DataRow row in dtUserList.Rows)
                {
                    int UserID = int.Parse(row["UserID"].ToString());
                    string UserName = row["UserName"].ToString().Trim();
                    string decryptedPwd = GlobalUtil.Decrypt(row["Password"].ToString().Trim());
                    Controllers.User.AddUserToDecryptTable(UserID, UserName, decryptedPwd);

                }
            }
        }
    }
}