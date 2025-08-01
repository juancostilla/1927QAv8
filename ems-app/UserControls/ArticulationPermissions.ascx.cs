using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using ems_app.Common;
using ems_app.Controllers;

namespace ems_app.UserControls
{
    /// <summary>
    /// ArticulationPermissions control implementing union-of-roles model.
    /// Users automatically receive combined permissions from all assigned roles.
    /// Manual role switching is deprecated in favor of dynamic permission aggregation.
    /// </summary>
    public partial class ArticulationPermissions : UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Update session roles for union-of-roles model
            Common.RoleAccessControl.UpdateSessionRoles();
            
            if (!IsPostBack)
            {
                LoadStageFilter();
                SetDefaultValues();
            }
            UpdateButtonVisibility();
        }

        private void LoadStageFilter()
        {
            var sessionRoles = (List<string>)Session["UserRoles"];
            if (sessionRoles == null) return;
            
            ddlStageFilter.Items.Clear();
            ddlStageFilter.Items.Add(new ListItem("All", "0"));
            
            // Add stages based on union of all user roles
            if (RolePermissions.HasRole(sessionRoles, "Initiator"))
                ddlStageFilter.Items.Add(new ListItem("Initiator", "1"));
            if (RolePermissions.HasRole(sessionRoles, "Faculty"))
                ddlStageFilter.Items.Add(new ListItem("Faculty", "2"));
            if (RolePermissions.HasRole(sessionRoles, "Articulation Officer"))
                ddlStageFilter.Items.Add(new ListItem("Articulation Officer", "3"));
            if (RolePermissions.HasRole(sessionRoles, "Ambassador"))
                ddlStageFilter.Items.Add(new ListItem("Implementation", "4"));
                
            // Superuser can see all stages
            if (RolePermissions.HasRole(sessionRoles, "Superuser"))
            {
                // Ensure all stages are available for superuser
                var existingValues = ddlStageFilter.Items.Cast<ListItem>().Select(i => i.Value).ToList();
                if (!existingValues.Contains("1"))
                    ddlStageFilter.Items.Add(new ListItem("Initiator", "1"));
                if (!existingValues.Contains("2"))
                    ddlStageFilter.Items.Add(new ListItem("Faculty", "2"));
                if (!existingValues.Contains("3"))
                    ddlStageFilter.Items.Add(new ListItem("Articulation Officer", "3"));
                if (!existingValues.Contains("4"))
                    ddlStageFilter.Items.Add(new ListItem("Implementation", "4"));
            }
        }

        private void SetDefaultValues()
        {
            var sessionRoles = (List<string>)Session["UserRoles"];
            if (sessionRoles == null) return;
            
            var defaultStage = RolePermissions.GetDefaultStageFilter(sessionRoles);
            
            if (defaultStage == "All")
            {
                ddlStageFilter.SelectedValue = "0";
            }
            else
            {
                var item = ddlStageFilter.Items.FindByText(defaultStage);
                if (item != null)
                    ddlStageFilter.SelectedValue = item.Value;
                else
                    ddlStageFilter.SelectedValue = "0"; // Fallback to "All"
            }
            
            // Set default checkbox state based on user's highest role
            var highestRole = RolePermissions.GetHighestRole(sessionRoles);
            chkShowMyQueue.Checked = (highestRole != "Ambassador"); // Ambassador sees all by default
        }

        private void UpdateButtonVisibility()
        {
            var sessionRoles = (List<string>)Session["UserRoles"];
            if (sessionRoles == null) return;
            
            var selectedStage = ddlStageFilter.SelectedItem?.Text ?? "All";
            var showMyQueue = chkShowMyQueue.Checked;

            // Hide approve/deny when "All" is selected or queue is not checked
            if (ddlStageFilter.SelectedValue == "0" || !showMyQueue)
            {
                btnApprove.Visible = false;
                btnDeny.Visible = false;
            }
            else
            {
                // Show approve/deny only if user has role for selected stage
                var canApprove = RolePermissions.CanApproveInStage(sessionRoles, selectedStage);
                btnApprove.Visible = canApprove;
                btnDeny.Visible = canApprove;
            }

            // Delete button based on union of roles permissions
            btnDelete.Visible = RolePermissions.CanDelete(sessionRoles);
            
            // Additional UI feedback - show which role grants the permission
            if (btnApprove.Visible)
            {
                var grantingRole = RolePermissions.GetRoleGrantingPermission(sessionRoles, "approve");
                btnApprove.ToolTip = $"Approve as {grantingRole}";
                btnDeny.ToolTip = $"Deny as {grantingRole}";
            }
            
            if (btnDelete.Visible)
            {
                var grantingRole = RolePermissions.GetRoleGrantingPermission(sessionRoles, "delete");
                btnDelete.ToolTip = $"Delete as {grantingRole}";
            }
        }

        protected void ddlStageFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateButtonVisibility();
            
            // Log the filter change for audit purposes
            var userId = Convert.ToInt32(Session["UserID"]);
            var selectedStage = ddlStageFilter.SelectedItem?.Text;
            RolePermissions.LogActionWithRole(userId, "view", $"Stage filter changed to: {selectedStage}");
            
            // Trigger parent page refresh
            Page.Response.Redirect(Page.Request.Url.ToString(), true);
        }

        protected void chkShowMyQueue_CheckedChanged(object sender, EventArgs e)
        {
            UpdateButtonVisibility();
            
            // Log the queue filter change for audit purposes
            var userId = Convert.ToInt32(Session["UserID"]);
            RolePermissions.LogActionWithRole(userId, "view", $"Queue filter changed to: {chkShowMyQueue.Checked}");
            
            // Trigger parent page refresh
            Page.Response.Redirect(Page.Request.Url.ToString(), true);
        }

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            var userId = Convert.ToInt32(Session["UserID"]);
            var selectedStage = ddlStageFilter.SelectedItem?.Text;
            
            // Log the action with the role that granted permission
            RolePermissions.LogActionWithRole(userId, "approve", $"Stage: {selectedStage}");
            
            // Implementation for approve functionality
            // TODO: Add actual approval logic here
        }

        protected void btnDeny_Click(object sender, EventArgs e)
        {
            var userId = Convert.ToInt32(Session["UserID"]);
            var selectedStage = ddlStageFilter.SelectedItem?.Text;
            
            // Log the action with the role that granted permission
            RolePermissions.LogActionWithRole(userId, "deny", $"Stage: {selectedStage}");
            
            // Implementation for deny functionality
            // TODO: Add actual denial logic here
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            var userId = Convert.ToInt32(Session["UserID"]);
            
            // Log the action with the role that granted permission
            RolePermissions.LogActionWithRole(userId, "delete", "Articulation deletion");
            
            // Implementation for delete functionality
            // TODO: Add actual deletion logic here
        }

        public string SelectedStage => ddlStageFilter.SelectedValue;
        public bool ShowMyQueue => chkShowMyQueue.Checked;
        
        public string GetActiveRoleDisplay()
        {
            return Common.RoleAccessControl.GetActiveRoleForDisplay();
        }
        
        public List<string> GetUserPermissions()
        {
            var sessionRoles = (List<string>)Session["UserRoles"];
            var permissions = new List<string>();
            
            if (sessionRoles != null)
            {
                if (RolePermissions.CanDelete(sessionRoles))
                    permissions.Add("Delete");
                if (RolePermissions.CanEditExhibit(sessionRoles))
                    permissions.Add("Edit");
                if (RolePermissions.CanAccessAmbassadorModule(sessionRoles))
                    permissions.Add("Ambassador Access");
                if (RolePermissions.CanAccessStudentIntake(sessionRoles))
                    permissions.Add("Student Intake Access");
            }
                
            return permissions;
        }
        
        // Helper method to get current user's role context for display
        public string GetCurrentRoleContext()
        {
            var sessionRoles = (List<string>)Session["UserRoles"];
            if (sessionRoles == null) return "Unknown";
            
            var contextualRole = RolePermissions.GetContextualActiveRole(sessionRoles);
            var allRoles = string.Join(", ", sessionRoles);
            
            return $"Active: {contextualRole} (All roles: {allRoles})";
        }
        
        // Method to check if user can perform specific actions
        public bool CanPerformAction(string action)
        {
            var sessionRoles = (List<string>)Session["UserRoles"];
            if (sessionRoles == null) return false;
            
            switch (action.ToLower())
            {
                case "approve":
                case "deny":
                    var selectedStage = ddlStageFilter.SelectedItem?.Text;
                    return chkShowMyQueue.Checked && 
                           ddlStageFilter.SelectedValue != "0" && 
                           RolePermissions.CanApproveInStage(sessionRoles, selectedStage);
                case "delete":
                    return RolePermissions.CanDelete(sessionRoles);
                case "edit":
                    return RolePermissions.CanEditExhibit(sessionRoles);
                default:
                    return false;
            }
        }
    }
}