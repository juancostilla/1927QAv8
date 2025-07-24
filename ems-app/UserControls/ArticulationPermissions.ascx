<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ArticulationPermissions.ascx.cs" Inherits="ems_app.UserControls.ArticulationPermissions" %>

<div class="articulation-controls">
    <div class="filter-section">
        <label>Filter by Stage:</label>
        <asp:DropDownList ID="ddlStageFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlStageFilter_SelectedIndexChanged">
        </asp:DropDownList>
        
        <asp:CheckBox ID="chkShowMyQueue" runat="server" Text="Show items in my queue" AutoPostBack="true" OnCheckedChanged="chkShowMyQueue_CheckedChanged" />
    </div>
    
    <div class="action-buttons">
        <asp:Button ID="btnApprove" runat="server" Text="Approve" CssClass="btn-approve" OnClick="btnApprove_Click" Visible="false" />
        <asp:Button ID="btnDeny" runat="server" Text="Deny" CssClass="btn-deny" OnClick="btnDeny_Click" Visible="false" />
        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn-delete" OnClick="btnDelete_Click" Visible="false" />
    </div>
</div>