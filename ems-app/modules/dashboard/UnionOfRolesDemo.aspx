<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UnionOfRolesDemo.aspx.cs" Inherits="ems_app.modules.dashboard.UnionOfRolesDemo" %>
<%@ Register Src="~/UserControls/ArticulationPermissions.ascx" TagPrefix="uc" TagName="ArticulationPermissions" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Union-of-Roles Model Demo - MAP Platform</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .demo-section { margin-bottom: 30px; padding: 20px; border: 1px solid #ddd; border-radius: 5px; }
        .demo-title { color: #2196F3; font-size: 1.2em; font-weight: bold; margin-bottom: 15px; }
        .role-info { background-color: #f0f8ff; padding: 10px; border-radius: 3px; margin-bottom: 15px; }
        .permission-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 10px; margin-top: 10px; }
        .permission-item { padding: 8px; background-color: #f9f9f9; border-radius: 3px; }
        .permission-granted { background-color: #e8f5e8; color: #2e7d32; }
        .permission-denied { background-color: #ffebee; color: #c62828; }
        .migration-info { background-color: #fff3e0; padding: 15px; border-left: 4px solid #ff9800; margin-bottom: 20px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Union-of-Roles Model Demonstration</h1>
            
            <div class="migration-info">
                <strong>Migration Complete:</strong> The MAP platform has successfully transitioned from contextual role-switching to union-of-roles model. 
                Users now automatically receive combined permissions from all assigned roles without manual switching.
            </div>

            <div class="demo-section">
                <div class="demo-title">Current User Role Information</div>
                <div class="role-info">
                    <strong>User ID:</strong> <asp:Label ID="lblUserId" runat="server" /><br />
                    <strong>All Assigned Roles:</strong> <asp:Label ID="lblAllRoles" runat="server" /><br />
                    <strong>Active Role (Contextual):</strong> <asp:Label ID="lblActiveRole" runat="server" /><br />
                    <strong>Highest Permission Role:</strong> <asp:Label ID="lblHighestRole" runat="server" /><br />
                    <strong>Page Context:</strong> <asp:Label ID="lblPageContext" runat="server" />
                </div>
            </div>

            <div class="demo-section">
                <div class="demo-title">Permission Matrix (Union of All Roles)</div>
                <div class="permission-grid">
                    <div class="permission-item <%= CanCreateArticulation ? "permission-granted" : "permission-denied" %>">
                        <strong>Create Articulation:</strong> <%= CanCreateArticulation ? "✓ Granted" : "✗ Denied" %>
                        <br /><small>Role: <%= GetPermissionRole("create") %></small>
                    </div>
                    <div class="permission-item <%= CanApprove ? "permission-granted" : "permission-denied" %>">
                        <strong>Approve/Deny:</strong> <%= CanApprove ? "✓ Granted" : "✗ Denied" %>
                        <br /><small>Role: <%= GetPermissionRole("approve") %></small>
                    </div>
                    <div class="permission-item <%= CanDelete ? "permission-granted" : "permission-denied" %>">
                        <strong>Delete Articulation:</strong> <%= CanDelete ? "✓ Granted" : "✗ Denied" %>
                        <br /><small>Role: <%= GetPermissionRole("delete") %></small>
                    </div>
                    <div class="permission-item <%= CanEditExhibit ? "permission-granted" : "permission-denied" %>">
                        <strong>Edit Exhibit:</strong> <%= CanEditExhibit ? "✓ Granted" : "✗ Denied" %>
                        <br /><small>Role: <%= GetPermissionRole("edit") %></small>
                    </div>
                    <div class="permission-item <%= CanAccessAmbassador ? "permission-granted" : "permission-denied" %>">
                        <strong>Ambassador Module:</strong> <%= CanAccessAmbassador ? "✓ Granted" : "✗ Denied" %>
                        <br /><small>Role: <%= GetPermissionRole("access_ambassador") %></small>
                    </div>
                    <div class="permission-item <%= CanAccessStudentIntake ? "permission-granted" : "permission-denied" %>">
                        <strong>Student Intake:</strong> <%= CanAccessStudentIntake ? "✓ Granted" : "✗ Denied" %>
                        <br /><small>Role: <%= GetPermissionRole("access_student_intake") %></small>
                    </div>
                </div>
            </div>

            <div class="demo-section">
                <div class="demo-title">Menu Visibility (Based on Union of Roles)</div>
                <div class="permission-grid">
                    <% foreach (var menuItem in GetMenuVisibility()) { %>
                    <div class="permission-item <%= menuItem.Value ? "permission-granted" : "permission-denied" %>">
                        <strong><%= menuItem.Key %>:</strong> <%= menuItem.Value ? "✓ Visible" : "✗ Hidden" %>
                    </div>
                    <% } %>
                </div>
            </div>

            <div class="demo-section">
                <div class="demo-title">Live Articulation Permissions Control</div>
                <uc:ArticulationPermissions ID="ArticulationPermissions1" runat="server" />
            </div>

            <div class="demo-section">
                <div class="demo-title">Audit Trail Sample</div>
                <div style="background-color: #f5f5f5; padding: 10px; border-radius: 3px; font-family: monospace; font-size: 0.9em;">
                    <asp:Label ID="lblAuditSample" runat="server" />
                </div>
                <asp:Button ID="btnTestAction" runat="server" Text="Test Action (for Audit)" OnClick="btnTestAction_Click" CssClass="btn" style="margin-top: 10px; padding: 8px 16px; background-color: #2196F3; color: white; border: none; border-radius: 3px; cursor: pointer;" />
            </div>

            <div class="demo-section">
                <div class="demo-title">Key Changes Summary</div>
                <ul>
                    <li><strong>No Manual Role Switching:</strong> Users automatically get combined permissions from all roles</li>
                    <li><strong>Contextual Active Role:</strong> System shows most appropriate role based on current page/action</li>
                    <li><strong>Audit Logging:</strong> All actions logged with specific role that granted permission</li>
                    <li><strong>Menu Visibility:</strong> Menu items shown based on union of all assigned roles</li>
                    <li><strong>Button Visibility:</strong> Approve/Deny buttons appear based on stage selection and queue filter</li>
                    <li><strong>Backward Compatibility:</strong> Superuser role switching preserved for future use</li>
                </ul>
            </div>
        </div>
    </form>
</body>
</html>