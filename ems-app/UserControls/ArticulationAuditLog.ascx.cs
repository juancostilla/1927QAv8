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
            //System.Diagnostics.Debug.WriteLine("item: " + e.Item);

            if (e.Item is GridDataItem dataItem)
            {
                string hiddenValue = dataItem.GetDataKeyValue("Hidden")?.ToString() ?? "";
                System.Diagnostics.Debug.WriteLine(hiddenValue);

                int hidden = Convert.ToInt32(dataItem.GetDataKeyValue("Hidden"));

                // displays logs that aren't archived
                if (hidden == 0)
                {
                    string action = dataItem.GetDataKeyValue("Event")?.ToString() ?? "";
                    string userRaw = dataItem.GetDataKeyValue("Username")?.ToString() ?? "";
                    string role = dataItem.GetDataKeyValue("Role")?.ToString() ?? "";

                    action = action.Trim();

                    System.Diagnostics.Debug.WriteLine(action);
                    // Reformat user: "Doe, John" > "John Doe"
                    string user = userRaw.Contains(", ")
                        ? string.Join(" ", userRaw.Split(',').Reverse().Select(s => s.Trim()))
                        : userRaw;

                    //System.Diagnostics.Debug.WriteLine("action: " + action);
                    //System.Diagnostics.Debug.WriteLine("user: " + user);
                    //System.Diagnostics.Debug.WriteLine("role: " + role);

                    // checks if log has new format
                    if (action.Contains("[user]"))
                    {
                        action = action.Replace("[user]", user);
                        action = action.Replace("[role]", role);
                    }
                    // if not, then just send the user
                    else
                    {
                        action = action + $" {user}";
                    }
                        string displayText = action;

                    //System.Diagnostics.Debug.WriteLine(displayText);

                    dataItem["ActionSummary"].Text = displayText;
                }
            }
        }
    }
}