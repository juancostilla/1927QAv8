<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TopNavBar.ascx.cs" Inherits="ems_app.UserControls.UI.TopNavBar" %>
<%@ Register Src="~/UserControls/ChangeUserRole.ascx" TagPrefix="uc1" TagName="ChangeUserRole" %>
<style>
    .role-dropdown .p-icon:before, .role-dropdown .rcbInput, .role-dropdown .rcbEmptyMessage {
        color:#ffffff !important; 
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
    .notification-badge {
        position: absolute;
        top: -5px;
        right: -5px;
        transform: translate(50%, -50%);
        cursor: pointer;
        z-index: 10;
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
    
    <!-- Union-of-Roles: Role switching panel hidden, contextual role displayed -->
    <asp:Panel ID="pnlAvailableRoles" runat="server" Visible="false">
        <asp:SqlDataSource ID="sqlUserAvailableRoles" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommandType="StoredProcedure" SelectCommand="spROLES_USER_GetAvailableRolesByUserID">
            <SelectParameters>
                <asp:SessionParameter Name="UserID" SessionField="UserID" Type="Int32" />
                <asp:SessionParameter Name="RoleID" SessionField="rcRoleID" Type="Int32" />
                <asp:ControlParameter Name="ApplicationID" ControlID="hfApplicationID" PropertyName="Value" Type="Int32" />
                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <telerik:RadComboBox ID="rcbRoles" Text="" runat="server" DataSourceID="sqlUserAvailableRoles" DataTextField="RoleName" DataValueField="RoleID" AutoPostBack="true" Width="170px" Filter="Contains" RenderMode="Lightweight" ToolTip="Please select the Role you would like to use as Default" DropDownAutoWidth="Enabled" OnSelectedIndexChanged="rcbRoles_SelectedIndexChanged" BorderStyle="None" EmptyMessage="Select a role" CssClass="role-dropdown">
        </telerik:RadComboBox>
    </asp:Panel>
    
    <div class="dropdown text-end d-flex align-items-center ms-auto topnav-dropdown" style="padding-right: 10px; padding-left:10px;">
        <div style="position: relative; display: inline-block;">
            <a href="#" class="d-block link-light text-decoration-none dropdown-toggle" id="dropdownUser1" data-bs-toggle="dropdown" aria-expanded="false" onclick="toggleDropdown(event)">
                <asp:Image ID="Image1" runat="server" ImageUrl="~/Common/images/img.jpg" AlternateText="UserName" class="rounded-circle" Width="32px" Height="32px" />
            </a>
            <span class="badge rounded-pill bg-danger notification-badge" title="You have New Potential users. Click here to view." id="PotentialBlurb" runat="server" style="display: none;">
                <asp:LinkButton ID="lnkPublicUpload" runat="server" OnClick="lnkPublicUpload_Click" CssClass="text-white"></asp:LinkButton>
                <span class="visually-hidden">unread messages</span>
            </span>
        </div>
        <div class="d-flex flex-column align-items-start ms-3">
            <asp:Label ID="lblUserName" runat="server" CssClass="roleName mb-0" Text="" ClientIDMode="Static" style="white-space: nowrap; overflow: hidden; text-overflow: ellipsis; max-width: 200px; font-weight: 500;"></asp:Label>
            <!-- CRITICAL FIX: Enhanced contextual role display -->
            <!-- This addresses: "Display ACTIVE role in header based on page" -->
            <asp:Label ID="lblActiveRole" runat="server" CssClass="small text-white" Text="" ClientIDMode="Static" style="font-size: 0.75rem; margin-top: -2px;"></asp:Label>
        </div>
        <ul class="dropdown-menu text-small" aria-labelledby="dropdownUser1">
            <li><a class="dropdown-item" href="../../modules/security/Profile.aspx">Profile</a></li>
            <asp:Literal ID="litSuperUserMenuItem" runat="server" Visible="false"></asp:Literal>
            <li>
                <asp:LinkButton ID="linkMenuLogout" CssClass="dropdown-item" runat="server" OnClick="linkTopLogout_Click">Log out</asp:LinkButton>
            </li>
        </ul>
    </div>
    <!-- Union-of-Roles: Keep original role label hidden -->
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
    
    // Initialize notification badge visibility
    function initializeNotificationBadge() {
        var badge = document.getElementById('<%= PotentialBlurb.ClientID %>');
        if (badge && badge.getAttribute('data-count') && badge.getAttribute('data-count') !== '0') {
            badge.style.display = 'inline-block';
        }
    }
    
    // Initialize when page loads
    document.addEventListener('DOMContentLoaded', function() {
        initializeNotificationBadge();
    });
</script>



