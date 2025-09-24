using DocumentFormat.OpenXml.Office2010.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace ems_app.UserControls
{
    public partial class ArticulationAuditLog : System.Web.UI.UserControl
    {

        private int articulation_id = 0;
        private bool hide_ace_columns = false;
        public int ArticulationId
        {
            get { return articulation_id; }
            set { articulation_id = value; }
        }

        public bool HideAceColumns
        {
            get { return hide_ace_columns; }
            set { hide_ace_columns = value; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                sqlArticulationAuditLog.SelectParameters["Articulation_ID"].DefaultValue = ArticulationId.ToString();
            }
        }
        //protected void rgAuditTrail_PreRender(object sender, EventArgs e)
        //{
        //    if (HideAceColumns)
        //    {
        //        rgAuditTrail.MasterTableView.GetColumn("Course").Visible = false;
        //        rgAuditTrail.MasterTableView.GetColumn("ArticulationType").Visible = false;
        //        rgAuditTrail.MasterTableView.GetColumn("AceID").Visible = false;
        //        rgAuditTrail.MasterTableView.GetColumn("TeamRevd").Visible = false;
        //        rgAuditTrail.MasterTableView.GetColumn("Title").Visible = false;
        //        rgAuditTrail.Rebind();
        //    }
        //}

        string CleanAction(string action)
        {
            if (string.IsNullOrWhiteSpace(action))
                return "";

            string result;

            // Check if the string contains " by " (case-insensitive)
            int byIndex = action.IndexOf(" by ", StringComparison.OrdinalIgnoreCase);
            if (byIndex >= 0)
            {
                // Split into two parts
                string firstPart = action.Substring(0, byIndex);
                string rest = action.Substring(byIndex); // includes " by " and what follows

                // Capitalize first letter of firstPart, rest lowercase
                firstPart = firstPart.Substring(0, 1).ToUpper() + firstPart.Substring(1).ToLower();

                result = firstPart + rest; // rest remains as-is
            }
            else
            {
                // No "by" — just capitalize first letter, rest lowercase
                result = action.Substring(0, 1).ToUpper() + action.Substring(1).ToLower();
            }

            return result;
        }


        protected void auditSummary(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item is GridDataItem dataItem)
            {
                string action = dataItem.GetDataKeyValue("Event")?.ToString() ?? "";
                string user = dataItem.GetDataKeyValue("Username")?.ToString() ?? "";
                string role = dataItem.GetDataKeyValue("Role")?.ToString() ?? "";

                action = action.Trim();

                // Reformat user: "Doe, John" > "John Doe"
                string name = user.Contains(", ")
                    ? string.Join(" ", user.Split(',').Reverse().Select(s => s.Trim()))
                    : user;

                // checks if log has new format
                if (action.Contains("[name]"))
                {
                    action = action.Replace("[name]", name);
                    action = action.Replace("[role]", role);
                }
                // if not, then just send the user
                else
                {
                    if(!action.Contains("Auto Created")) action = action + $" {user}";
                }
                    string displayText = action;

                dataItem["ActionSummary"].Text = displayText;
            }
        }
    }
}