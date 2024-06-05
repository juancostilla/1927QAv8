<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TopNavBarNotification.ascx.cs" Inherits="ems_app.UserControls.UI.TopNavBarNotification" %>
<%@ Register Src="~/UserControls/ChangeUserRole.ascx" TagPrefix="uc1" TagName="ChangeUserRole" %>
<style>
    .role-dropdown .p-icon:before, .role-dropdown .rcbInput, .role-dropdown .rcbEmptyMessage {
        color: #ffffff !important;
    }
</style>
<div class="navbar" id="navbarNavDropdown">
    <ul class="navbar-nav">
        <li class="nav-item">
            <asp:HyperLink ID="hlkTickets" runat="server" ToolTip="Tickets" Visible="false">
                <asp:Literal ID="litTestEnvironmentDescription" runat="server" Text=""></asp:Literal>
            </asp:HyperLink>
        </li>
    </ul>
</div>
<div class="d-flex justify-content-space-between">
    <asp:HiddenField ID="hfUsername" runat="server" />
    <asp:HiddenField ID="hfApplicationID" runat="server" />
    <asp:Label ID="lblRolName" runat="server" CssClass="roleName" Text="" ClientIDMode="Static"></asp:Label>
    <div class="dropdown text-end" style="padding-right: 10px; padding-left: 10px;">
        <a href="#" class="d-block link-light text-decoration-none dropdown-toggle" id="dropdownUser1" data-bs-toggle="dropdown" aria-expanded="false">
            <asp:Image ID="Image1" runat="server" ImageUrl="~/Common/images/img.jpg" AlternateText="UserName" class="rounded-circle" Width="32px" Height="32px" />
        </a>
        <ul class="dropdown-menu text-small" aria-labelledby="dropdownUser1" style="">
            <li><a class="dropdown-item" href="../../modules/security/Profile.aspx">Profile</a></li>
            <asp:Literal ID="litSuperUserMenuItem" runat="server" Visible="false"></asp:Literal>
            <li>
                <asp:LinkButton ID="linkMenuLogout" CssClass="dropdown-item" runat="server" OnClick="linkTopLogout_Click">Log out</asp:LinkButton>
            </li>
        </ul>
    </div>
    <asp:Label ID="lblUserName" runat="server" CssClass="roleName" Text="" ClientIDMode="Static"></asp:Label>
    <asp:Label Visible="false" ID="lblRoleName" CssClass="roleName white-icon" runat="server" Text=""></asp:Label>
</div>



