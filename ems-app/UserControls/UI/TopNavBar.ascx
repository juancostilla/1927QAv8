<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TopNavBar.ascx.cs" Inherits="ems_app.UserControls.UI.TopNavBar" %>
<%@ Register Src="~/UserControls/ChangeUserRole.ascx" TagPrefix="uc1" TagName="ChangeUserRole" %>
<style>
    .role-dropdown .p-icon:before, .role-dropdown .rcbInput, .role-dropdown .rcbEmptyMessage {
        color:#ffffff !important; 
    }
    #navbarNavDropdown {
        background: none !important;
        width: 100%;
    }
    /* Ensure dropdown menu font sizes are consistent */
    .dropdown-menu li, .dropdown-menu li a, .dropdown-menu li span {
        font-size: 0.9rem;
        line-height: 1.4;
    }
    /* Style for assigned roles label and text inline */
    .assigned-roles-label {
        font-weight: 600;
        margin-right: 4px;
    }
    .assigned-roles-text {
        font-weight: 400;
    }
</style>
<div class="navbar d-flex justify-content-between align-items-center" id="navbarNavDropdown" style="padding: 0 10px;">
    <!-- Left section: Tickets and environment description -->
    <div class="navbar-nav d-flex align-items-center">
        <asp:HyperLink ID="hlkTickets" runat="server" Visible="false" class="nav-link p-0">
            <asp:Literal ID="litTestEnvironmentDescription" runat="server" Text=""></asp:Literal>
        </asp:HyperLink>
    </div>

    <!-- Right section: Profile container with avatar, username, active role, and notifications -->
    <div class="d-flex justify-content-end align-items-center" style="gap: 10px; margin-right: 10px;">
        <asp:HiddenField ID="hfUsername" runat="server" />
        <asp:HiddenField ID="hfApplicationID" runat="server" />
        <asp:Panel ID="pnlAvailableRoles" runat="server" style="display:none;">
            <%-- Role selection removed for union-of-roles model --%>
        </asp:Panel>

        <div class="d-flex align-items-center" style="gap: 8px; cursor: default;">
            <!-- Avatar with notification badge -->
            <div style="position: relative;">
                <asp:Image ID="Image1" runat="server" ImageUrl="~/Common/images/img.jpg" AlternateText="UserName" class="rounded-circle" Width="32px" Height="32px" />
                <span class="position-absolute top-0 start-100 translate-middle badge rounded-pill badge-danger" title="You have New Potential users. Click here to view." id="PotentialBlurb" runat="server" style="z-index: 1051;">
                    <asp:LinkButton ID="lnkPublicUpload" runat="server" OnClick="lnkPublicUpload_Click" CssClass="text-white"></asp:LinkButton>
                    <span class="visually-hidden">unread messages</span>
                </span>
            </div>

            <!-- Username and active role label -->
            <div style="display: flex; align-items: center; gap: 6px;">
                <asp:Label ID="lblUserName" runat="server" CssClass="roleName" Text="" ClientIDMode="Static" style="white-space: nowrap; font-weight: 500;"></asp:Label>
                <asp:Label ID="lblActiveRole" runat="server" CssClass="active-role" Text="" ClientIDMode="Static" style="font-size: 0.9em; opacity: 0.7;"></asp:Label>
            </div>

            <!-- Profile dropdown -->
            <div class="dropdown text-end" style="padding-left: 10px; position: relative;">
                <a href="#" class="d-block link-light text-decoration-none dropdown-toggle" id="dropdownUser1" data-bs-toggle="dropdown" aria-expanded="false" style="text-decoration: none;">
                    <span class="visually-hidden">Toggle Profile Dropdown</span>
                </a>
<ul class="dropdown-menu dropdown-menu-end text-small" aria-labelledby="dropdownUser1" style="">
                    <li><a class="dropdown-item" href="../../modules/security/Profile.aspx">Profile</a></li>
                    <asp:Literal ID="litSuperUserMenuItem" runat="server" Visible="false"></asp:Literal>

                    <!-- Assigned Roles Section -->
                    <%-- Removed repeater for assigned roles list --%>
                    <li>
                        <asp:LinkButton ID="linkMenuLogout" CssClass="dropdown-item" runat="server" OnClick="linkTopLogout_Click">Log out</asp:LinkButton>
                    </li>
                    <li>
                        <a class="dropdown-item text-muted" href="#" title="All your permissions are combined automatically. No manual role switching required. Learn more.">
                            <i class="fa fa-question-circle"></i> Union-of-Roles Info
                        </a>
                    </li>
                </ul>
            </div>
        </div>
    </div>
</div>
