using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using ems_app.Common;

namespace ems_app.UserControls
{
    public partial class ExhibitArticulations : System.Web.UI.UserControl
    {
        int exhibitID = 0;
        private bool isReadOnly = false;
        
        public int ExhibitID
        {
            get
            {
                if (ViewState["ExhibitID"] != null)
                { exhibitID = Int32.Parse(ViewState["ExhibitID"].ToString()); };
                return exhibitID;
            }
            set { ViewState["ExhibitID"] = value; }
        }
        
        public bool IsReadOnly
        {
            get { return isReadOnly; }
            set { isReadOnly = value; }
        }

        /// <summary>
        /// Safely gets a session value with null checking
        /// </summary>
        /// <param name="sessionKey">The session key to retrieve</param>
        /// <param name="defaultValue">Default value if session is null</param>
        /// <returns>Session value or default value</returns>
        private string GetSessionValue(string sessionKey, string defaultValue = "")
        {
            return Session[sessionKey]?.ToString() ?? defaultValue;
        }

        /// <summary>
        /// Safely gets a session value as boolean with null checking
        /// </summary>
        /// <param name="sessionKey">The session key to retrieve</param>
        /// <param name="defaultValue">Default value if session is null</param>
        /// <returns>Session value as boolean or default value</returns>
        private bool GetSessionValueAsBool(string sessionKey, bool defaultValue = false)
        {
            var sessionValue = Session[sessionKey]?.ToString();
            if (string.IsNullOrEmpty(sessionValue))
                return defaultValue;
            
            if (bool.TryParse(sessionValue, out bool result))
                return result;
            
            return defaultValue;
        }
 
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Update session roles for union-of-roles model
                Common.RoleAccessControl.UpdateSessionRoles();
                
                var superUser = GetSessionValueAsBool("SuperUser");
                
                // SuperUser should always have full access (not read-only)
                if (superUser)
                {
                    IsReadOnly = false; // SuperUser overrides all restrictions
                }
                else
                {
                    // Use a placeholder method to determine read-only status
                    IsReadOnly = DeterminePageReadOnlyStatus(); // Ensure this method is implemented correctly
                }
                
                sqlCoursesArticulated.SelectParameters["ExhibitID"].DefaultValue = ExhibitID.ToString();
                sqlCoursesArticulated.DataBind();
            }
        }

        /// <summary>
        /// Determines if the page should be read-only based on user role.
        /// Faculty and Articulation Officer roles have read-only access.
        /// SuperUser and other roles (Ambassador/Initiator) have full access.
        /// </summary>
        private bool DeterminePageReadOnlyStatus()
        {
            // SuperUser always has full access - check first
            bool isSuperUser = GetSessionValueAsBool("SuperUser");
            if (isSuperUser)
            {
                return false; // SuperUser is never read-only
            }
            
            // Only apply read-only restrictions to Faculty and Articulation Officer roles
            string roleName = GetSessionValue("RoleName");
            return !string.IsNullOrEmpty(roleName) && 
                   (roleName == "Faculty" || roleName == "Articulation Officer");
        }

        protected void rgCoursesArticulated_ItemCommand(object sender, GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            GridDataItem itemDetail = e.Item as GridDataItem;
            if (e.CommandName == "View")
            {
                // SuperUser should always have access, even if IsReadOnly is true
                var superUser = GetSessionValueAsBool("SuperUser");
                if (IsReadOnly && !superUser)
                {
                    // Block access for Faculty and AO users only (not SuperUser)
                    return;
                }
                showArticulation(Convert.ToInt32(itemDetail["ID"].Text), Convert.ToInt32(itemDetail["outline_id"].Text), itemDetail["AceID"].Text, itemDetail["Title"].Text, Convert.ToDateTime(itemDetail["TeamRevd"].Text), Convert.ToInt32(itemDetail["ExhibitID"].Text));
            }
        }

        public void RefreshData()
        {
            rgCoursesArticulated.DataBind();
        }

        protected void rgCoursesArticulated_ItemDataBound(object sender, GridItemEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;

            if (e.Item is GridDataItem)
            {
                GridDataItem dataBoundItem = e.Item as GridDataItem;

                LinkButton lbView = e.Item.FindControl("btnView") as LinkButton;
                if (lbView != null)
                {
                    lbView.Visible = false;
                    if (dataBoundItem["ID"].Text != "0")
                    {
                        // SuperUser should always see View buttons, even if IsReadOnly is true
                        var superUser = GetSessionValueAsBool("SuperUser");
                        if (!IsReadOnly || superUser)
                        {
                            lbView.Visible = true;
                        }
                    }
                }
            }
        }

        public void showArticulation(int id, Int32 outline_id, String AceID, String Title, DateTime TeamRevd, int ExhibitID)
        {
            // SuperUser should always have full access (not read-only)
            var superUser = GetSessionValueAsBool("SuperUser");
            var readOnlyParam = (IsReadOnly && !superUser) ? "true" : "false";
            
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('" + String.Format("../popups/AssignOccupationArticulation.aspx?articulationID={0}&outline_id={1}&AceID={2}&Title={3}&TeamRevd={4}&NewWindow=true&isReadOnly={5}&ExhibitID={6}", id.ToString(), outline_id.ToString(), AceID, Title.Replace("'", ""), TeamRevd.ToString(), readOnlyParam, ExhibitID) + "');", true);
        }
    }
}
