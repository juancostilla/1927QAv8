<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TestUnionOfRoles.aspx.cs" Inherits="ems_app.TestUnionOfRoles" %>
<%@ Register Src="~/UserControls/UI/TopNavBar.ascx" TagPrefix="uc" TagName="TopNavBar" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Union-of-Roles TopNavBar Test</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { background-color: #f8f9fa; }
        .test-container { margin: 20px; }
        .navbar-test { background-color: #2c3e50; padding: 10px 0; }
        .info-panel { background-color: white; padding: 20px; border-radius: 8px; margin: 20px 0; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }
        .role-info { background-color: #e8f4f8; padding: 15px; border-radius: 5px; border-left: 4px solid #2196F3; }
        .permission-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(250px, 1fr)); gap: 15px; margin-top: 15px; }
        .permission-card { padding: 15px; border-radius: 5px; border: 1px solid #ddd; }
        .permission-granted { background-color: #e8f5e8; border-color: #4caf50; }
        .permission-denied { background-color: #ffebee; border-color: #f44336; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="navbar-test">
            <uc:TopNavBar ID="TopNavBar1" runat="server" />
        </div>
        
        <div class="test-container">
            <div class="info-panel">
                <h2>Union-of-Roles Model - TopNavBar Test</h2>
                <p class="lead">This page demonstrates the new union-of-roles model implementation in the TopNavBar control.</p>
                
                <div class="role-info">
                    <h5>Key Changes Implemented:</h5>
                    <ul class="mb-0">
                        <li><strong>Role Switching Hidden:</strong> The role dropdown is now hidden by default</li>
                        <li><strong>Contextual Role Display:</strong> Shows the most appropriate role based on current page context</li>
                        <li><strong>Dynamic Notifications:</strong> Badge visibility based on user's combined role permissions</li>
                        <li><strong>Audit Logging:</strong> All actions logged with the role that granted permission</li>
                        <li><strong>Backward Compatibility:</strong> Superuser role switching preserved for future use</li>
                    </ul>
                </div>
            </div>

            <div class="info-panel">
                <h4>Current Session Information</h4>
                <div class="row">
                    <div class="col-md-6">
                        <strong>User ID:</strong> <asp:Label ID="lblUserId" runat="server" /><br />
                        <strong>User Name:</strong> <asp:Label ID="lblUserName" runat="server" /><br />
                        <strong>All Roles:</strong> <asp:Label ID="lblAllRoles" runat="server" /><br />
                        <strong>Active Role:</strong> <asp:Label ID="lblActiveRole" runat="server" /><br />
                    </div>
                    <div class="col-md-6">
                        <strong>Highest Role:</strong> <asp:Label ID="lblHighestRole" runat="server" /><br />
                        <strong>Page Context:</strong> <asp:Label ID="lblPageContext" runat="server" /><br />
                        <strong>Is SuperUser:</strong> <asp:Label ID="lblIsSuperUser" runat="server" /><br />
                        <strong>College ID:</strong> <asp:Label ID="lblCollegeId" runat="server" /><br />
                    </div>
                </div>
            </div>

            <div class="info-panel">
                <h4>Permission Matrix (Union of All Roles)</h4>
                <div class="permission-grid">
                    <div class="permission-card <%= CanCreateArticulation ? "permission-granted" : "permission-denied" %>">
                        <strong>Create Articulation</strong><br />
                        Status: <%= CanCreateArticulation ? "✓ Granted" : "✗ Denied" %><br />
                        <small>Granting Role: <%= GetPermissionRole("create") %></small>
                    </div>
                    <div class="permission-card <%= CanAccessAmbassador ? "permission-granted" : "permission-denied" %>">
                        <strong>Ambassador Module</strong><br />
                        Status: <%= CanAccessAmbassador ? "✓ Granted" : "✗ Denied" %><br />
                        <small>Granting Role: <%= GetPermissionRole("access_ambassador") %></small>
                    </div>
                    <div class="permission-card <%= CanAccessStudentIntake ? "permission-granted" : "permission-denied" %>">
                        <strong>Student Intake</strong><br />
                        Status: <%= CanAccessStudentIntake ? "✓ Granted" : "✗ Denied" %><br />
                        <small>Granting Role: <%= GetPermissionRole("access_student_intake") %></small>
                    </div>
                    <div class="permission-card <%= CanDelete ? "permission-granted" : "permission-denied" %>">
                        <strong>Delete Articulation</strong><br />
                        Status: <%= CanDelete ? "✓ Granted" : "✗ Denied" %><br />
                        <small>Granting Role: <%= GetPermissionRole("delete") %></small>
                    </div>
                </div>
            </div>

            <div class="info-panel">
                <h4>Test Actions</h4>
                <p>Click these buttons to test the audit logging functionality:</p>
                <asp:Button ID="btnTestCreate" runat="server" Text="Test Create Action" OnClick="btnTestCreate_Click" CssClass="btn btn-primary me-2" />
                <asp:Button ID="btnTestApprove" runat="server" Text="Test Approve Action" OnClick="btnTestApprove_Click" CssClass="btn btn-success me-2" />
                <asp:Button ID="btnTestDelete" runat="server" Text="Test Delete Action" OnClick="btnTestDelete_Click" CssClass="btn btn-warning me-2" />
                <asp:Button ID="btnRefreshSession" runat="server" Text="Refresh Session" OnClick="btnRefreshSession_Click" CssClass="btn btn-info" />
                
                <div class="mt-3">
                    <strong>Last Action Result:</strong>
                    <asp:Label ID="lblLastAction" runat="server" CssClass="text-muted" />
                </div>
            </div>

            <div class="info-panel">
                <h4>Implementation Notes</h4>
                <div class="alert alert-info">
                    <h6>Union-of-Roles Benefits:</h6>
                    <ul class="mb-0">
                        <li>Users no longer need to manually switch roles</li>
                        <li>All permissions from assigned roles are automatically available</li>
                        <li>Contextual role display shows most relevant role for current page</li>
                        <li>Comprehensive audit trail with role attribution</li>
                        <li>Improved user experience with simplified interface</li>
                    </ul>
                </div>
            </div>
        </div>
    </form>
    
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>