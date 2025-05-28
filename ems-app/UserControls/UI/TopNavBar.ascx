﻿<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TopNavBar.ascx.cs" Inherits="ems_app.UserControls.UI.TopNavBar" %>
<%@ Import Namespace="ems_app.Controllers" %>
<%@ Register Src="~/UserControls/ChangeUserRole.ascx" TagPrefix="uc1" TagName="ChangeUserRole" %>

<style>
    .role-dropdown .p-icon:before, .role-dropdown .rcbInput, .role-dropdown .rcbEmptyMessage {
        color:#ffffff !important; 
    }
    #navbarNavDropdown {
        background: none !important;
    }
</style>
<div class="navbar" id="navbarNavDropdown">
    <ul class="navbar-nav">
        <li class="nav-item">
            <asp:HyperLink ID="hlkTickets" runat="server" Visible="false">
                <asp:Literal ID="litTestEnvironmentDescription" runat="server" Text=""></asp:Literal>
            </asp:HyperLink>
        </li>
    </ul>
</div>
<div class="d-flex justify-content-space-between">
    <asp:HiddenField ID="hfUsername" runat="server" />
    <asp:HiddenField ID="hfApplicationID" runat="server" />
        <asp:Panel ID="pnlAvailableRoles" runat="server" Visible="false">
            <!-- Removed manual role switching UI as per union-of-roles model -->
        </asp:Panel>
    <div class="dropdown text-end" style="padding-right: 10px; padding-left:10px;">
            <span class="position-absolute top-0 start-100 translate-middle badge rounded-pill badge-danger" title="You have New Potential users. Click here to view." id="PotentialBlurb" runat="server">
                <asp:LinkButton ID="lnkPublicUpload" runat="server" OnClick="lnkPublicUpload_Click" CssClass="text-white"></asp:LinkButton>
            <span class="visually-hidden">unread messages</span>
            </span>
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
    <asp:Label ID="lblRoles" runat="server" CssClass="roleName" Text="" ClientIDMode="Static"></asp:Label>
    <style>
        .role-help-container {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            margin-left: 10px;
        }
        .roleName {
            font-weight: 600;
            color: #fff;
            font-size: 14px;
        }
        .help-icon {
            cursor: pointer;
            width: 18px;
            height: 18px;
            opacity: 0.75;
            transition: opacity 0.3s ease;
        }
        .help-icon:hover {
            opacity: 1;
        }
    </style>
    <span class="role-help-container">
<div class="role-badges-container" style="display:inline-flex; gap:6px; align-items:center;">
    <asp:Repeater ID="rptUserRoles" runat="server">
        <ItemTemplate>
            <span class="role-badge" style="background-color:#007bff; color:#fff; padding:2px 8px; border-radius:12px; font-size:12px; font-weight:600;" title='<%# Eval("RoleName") %>'>
                <i class="fas fa-user-tag" aria-hidden="true" style="margin-right:4px;"></i><%# Eval("RoleName") %>
            </span>
        </ItemTemplate>
    </asp:Repeater>
</div>
<asp:Label ID="lblActiveRole" runat="server" CssClass="roleName active-role" Text="" ToolTip="Your active role based on this page context"></asp:Label>
<asp:ImageButton ID="helpIcon" runat="server" ImageUrl="~/Common/images/icons/help-icon.png" CssClass="help-icon" ToolTip="Click for info on combined permissions" Visible="true" OnClientClick="alert('All permissions from your assigned roles are combined. This means you have access to all features allowed by any of your roles.'); return false;" />
</span>
</div>
