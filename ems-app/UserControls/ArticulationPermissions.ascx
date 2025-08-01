<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ArticulationPermissions.ascx.cs" Inherits="ems_app.UserControls.ArticulationPermissions" %>
<!-- Union-of-Roles Articulation Permissions Control -->
<!-- Users automatically receive combined permissions from all assigned roles -->
<!-- Manual role switching deprecated in favor of dynamic permission aggregation -->

<div class="articulation-controls">
    <div class="role-info">
        <span class="active-role-label">Active Role:</span>
        <span class="active-role-value"><%=GetActiveRoleDisplay()%></span>
        <span class="role-context" title="<%=GetCurrentRoleContext()%>">ⓘ</span>
    </div>
    
    <div class="filter-section">
        <label>Filter by Stage:</label>
        <asp:DropDownList ID="ddlStageFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlStageFilter_SelectedIndexChanged">
        </asp:DropDownList>
        
        <asp:CheckBox ID="chkShowMyQueue" runat="server" Text="Show items in my queue" AutoPostBack="true" OnCheckedChanged="chkShowMyQueue_CheckedChanged" />
        
        <div class="filter-help">
            <small>Note: Approve/Deny buttons appear only when a specific stage is selected and "Show my queue" is checked.</small>
        </div>
    </div>
    
    <div class="action-buttons">
        <asp:Button ID="btnApprove" runat="server" Text="Approve" CssClass="btn-approve" OnClick="btnApprove_Click" Visible="false" />
        <asp:Button ID="btnDeny" runat="server" Text="Deny" CssClass="btn-deny" OnClick="btnDeny_Click" Visible="false" />
        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn-delete" OnClick="btnDelete_Click" Visible="false" />
    </div>
    
    <div class="permissions-info" style="margin-top: 10px; font-size: 0.9em; color: #666;">
        <strong>Available Actions:</strong> <%=string.Join(", ", GetUserPermissions())%>
    </div>
</div>

<style>
.articulation-controls {
    padding: 15px;
    border: 1px solid #ddd;
    border-radius: 5px;
    background-color: #f9f9f9;
    margin-bottom: 15px;
}

.role-info {
    margin-bottom: 10px;
    padding: 8px;
    background-color: #e8f4f8;
    border-radius: 3px;
    border-left: 4px solid #2196F3;
}

.active-role-label {
    font-weight: bold;
    color: #333;
}

.active-role-value {
    color: #2196F3;
    font-weight: bold;
    margin-left: 5px;
}

.role-context {
    margin-left: 5px;
    cursor: help;
    color: #666;
}

.filter-section {
    margin-bottom: 15px;
}

.filter-section label {
    display: inline-block;
    margin-right: 10px;
    font-weight: bold;
}

.filter-help {
    margin-top: 5px;
    color: #666;
}

.action-buttons {
    margin-top: 10px;
}

.action-buttons .btn-approve {
    background-color: #4CAF50;
    color: white;
    margin-right: 5px;
}

.action-buttons .btn-deny {
    background-color: #f44336;
    color: white;
    margin-right: 5px;
}

.action-buttons .btn-delete {
    background-color: #ff9800;
    color: white;
}

.permissions-info {
    border-top: 1px solid #ddd;
    padding-top: 10px;
}
</style>