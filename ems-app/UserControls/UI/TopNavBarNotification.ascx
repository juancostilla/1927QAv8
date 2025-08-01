﻿<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TopNavBarNotification.ascx.cs" Inherits="ems_app.UserControls.UI.TopNavBarNotification" %>
<%@ Register Src="~/UserControls/ChangeUserRole.ascx" TagPrefix="uc1" TagName="ChangeUserRole" %>
<style>
    .role-dropdown .p-icon:before, .role-dropdown .rcbInput, .role-dropdown .rcbEmptyMessage {
        color: #ffffff !important;
    }
    #navbarNavDropdown {
        background: none !important;
    }
    .topnav-dropdown {
        position: relative;
    }
    .topnav-dropdown .dropdown-menu {
        position: absolute;
        top: 100%;
        right: 0;
        z-index: 1000;
        display: none;
        min-width: 160px;
        padding: 0.5rem 0;
        margin: 0;
        font-size: 0.875rem;
        color: #212529;
        text-align: left;
        list-style: none;
        background-color: #fff;
        background-clip: padding-box;
        border: 1px solid rgba(0,0,0,.15);
        border-radius: 0.375rem;
        box-shadow: 0 0.5rem 1rem rgba(0,0,0,.175);
    }
    .topnav-dropdown.show .dropdown-menu {
        display: block;
    }
</style>

<div class="d-flex align-items-center" id="navbarNavDropdown" style="width: 100%;">
    <ul class="navbar-nav">
        <li class="nav-item">
            <asp:HyperLink ID="hlkTickets" runat="server" Visible="false">
                <asp:Literal ID="litTestEnvironmentDescription" runat="server" Text=""></asp:Literal>
            </asp:HyperLink>
        </li>
    </ul>
    <asp:HiddenField ID="hfUsername" runat="server" />
    <asp:HiddenField ID="hfApplicationID" runat="server" />
    <asp:Label ID="lblRole" Visible="false" runat="server" CssClass="roleName" Text="" ClientIDMode="Static"></asp:Label>
    
    <div class="dropdown text-end d-flex align-items-center ms-auto topnav-dropdown" style="padding-right: 10px; padding-left: 10px;">
        <a href="#" class="d-block link-light text-decoration-none dropdown-toggle" id="dropdownUser1" data-bs-toggle="dropdown" aria-expanded="false" onclick="toggleDropdown(event)">
            <asp:Image ID="Image1" runat="server" ImageUrl="~/Common/images/img.jpg" AlternateText="UserName" class="rounded-circle" Width="32px" Height="32px" />
        </a>
        <asp:Label ID="lblUserName" runat="server" CssClass="roleName ms-3 mb-0" Text="" ClientIDMode="Static" style="white-space: nowrap; overflow: hidden; text-overflow: ellipsis; max-width: 150px;"></asp:Label>
        <ul class="dropdown-menu text-small" aria-labelledby="dropdownUser1">
            <li><a class="dropdown-item" href="../../modules/security/Profile.aspx">Profile</a></li>
            <asp:Literal ID="litSuperUserMenuItem" runat="server" Visible="false"></asp:Literal>
            <li>
                <asp:LinkButton ID="linkMenuLogout" CssClass="dropdown-item" runat="server" OnClick="linkTopLogout_Click">Log out</asp:LinkButton>
            </li>
        </ul>
    </div>
    <asp:Label Visible="false" ID="lblRoleName" CssClass="roleName white-icon" runat="server" Text=""></asp:Label>
</div>

<script type="text/javascript">
    function toggleDropdown(event) {
        event.preventDefault();
        event.stopPropagation();
        
        var dropdown = event.target.closest('.topnav-dropdown');
        var isOpen = dropdown.classList.contains('show');
        
        // Close all other dropdowns
        document.querySelectorAll('.topnav-dropdown.show').forEach(function(el) {
            el.classList.remove('show');
        });
        
        // Toggle current dropdown
        if (!isOpen) {
            dropdown.classList.add('show');
        }
    }
    
    // Close dropdown when clicking outside
    document.addEventListener('click', function(event) {
        if (!event.target.closest('.topnav-dropdown')) {
            document.querySelectorAll('.topnav-dropdown.show').forEach(function(el) {
                el.classList.remove('show');
            });
        }
    });
</script>



