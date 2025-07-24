using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using ems_app.Controllers;

namespace ems_app.UserControls
{
    public partial class ArticulationPermissions : UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStageFilter();
                SetDefaultValues();
            }
            UpdateButtonVisibility();
        }

        private void LoadStageFilter()
        {
            var userRoles = (List<string>)Session["UserRoles"];
            
            ddlStageFilter.Items.Clear();
            ddlStageFilter.Items.Add(new ListItem("All", "0"));
            
            if (RolePermissions.HasRole(userRoles, "Initiator"))
                ddlStageFilter.Items.Add(new ListItem("Initiator", "1"));
            if (RolePermissions.HasRole(userRoles, "Faculty"))
                ddlStageFilter.Items.Add(new ListItem("Faculty", "2"));
            if (RolePermissions.HasRole(userRoles, "Articulation Officer"))
                ddlStageFilter.Items.Add(new ListItem("Articulation Officer", "3"));
            if (RolePermissions.HasRole(userRoles, "Ambassador"))
                ddlStageFilter.Items.Add(new ListItem("Implementation", "4"));
        }

        private void SetDefaultValues()
        {
            var userRoles = (List<string>)Session["UserRoles"];
            var defaultStage = RolePermissions.GetDefaultStageFilter(userRoles);
            
            if (defaultStage == "All")
            {
                ddlStageFilter.SelectedValue = "0";
            }
            else
            {
                var item = ddlStageFilter.Items.FindByText(defaultStage);
                if (item != null)
                    ddlStageFilter.SelectedValue = item.Value;
            }
        }

        private void UpdateButtonVisibility()
        {
            var userRoles = (List<string>)Session["UserRoles"];
            var selectedStage = ddlStageFilter.SelectedItem?.Text;
            var showMyQueue = chkShowMyQueue.Checked;

            // Hide approve/deny when "All" is selected
            if (ddlStageFilter.SelectedValue == "0")
            {
                btnApprove.Visible = false;
                btnDeny.Visible = false;
            }
            else
            {
                // Show approve/deny only if user has role for selected stage and "Show my queue" is checked
                var canApprove = showMyQueue && RolePermissions.CanApproveInStage(userRoles, selectedStage);
                btnApprove.Visible = canApprove;
                btnDeny.Visible = canApprove;
            }

            // Delete button based on highest role permissions
            btnDelete.Visible = RolePermissions.CanDelete(userRoles);
        }

        protected void ddlStageFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateButtonVisibility();
            // Trigger parent page refresh
            Page.Response.Redirect(Page.Request.Url.ToString(), true);
        }

        protected void chkShowMyQueue_CheckedChanged(object sender, EventArgs e)
        {
            UpdateButtonVisibility();
            // Trigger parent page refresh
            Page.Response.Redirect(Page.Request.Url.ToString(), true);
        }

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            // Implementation for approve functionality
        }

        protected void btnDeny_Click(object sender, EventArgs e)
        {
            // Implementation for deny functionality
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            // Implementation for delete functionality
        }

        public string SelectedStage => ddlStageFilter.SelectedValue;
        public bool ShowMyQueue => chkShowMyQueue.Checked;
    }
}