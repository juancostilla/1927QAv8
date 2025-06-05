<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TopNavBar.ascx.cs" Inherits="ems_app.UserControls.UI.TopNavBar" %>
<%@ Register Src="~/UserControls/ChangeUserRole.ascx" TagPrefix="uc1" TagName="ChangeUserRole" %>

<asp:HiddenField ID="hfUsername" runat="server" />
<asp:HiddenField ID="hfApplicationID" runat="server" />

<asp:Label ID="lblRoleName" runat="server" Text="" />

<telerik:RadComboBox ID="rcbRoles" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rcbRoles_SelectedIndexChanged">
</telerik:RadComboBox>

<!--
  We no longer show a manual role‐switch dropdown (pnlAvailableRoles) for standard users,
  since we’re doing a union‐of‐roles. If you still need the old panel for special Admin/SuperUser,
  you can re‐enable it under a feature flag.
-->
<asp:Panel ID="pnlAvailableRoles" runat="server" Visible="false"></asp:Panel>

<!-- rest of the existing markup unchanged -->
<div class="navbar navbar-expand-lg top-navbar">
  <!-- Left‐side: Tickets / Test Environment Link (if visible) -->
  <div class="nav-left">
    <asp:HyperLink ID="hlkTickets" runat="server" CssClass="nav-link" Visible="false">
      <asp:Literal ID="litTestEnvironmentDescription" runat="server" Text="" />
    </asp:HyperLink>
  </div>

  <!-- Spacer pushes user‐section to the far right -->
  <div class="ms-auto nav-right d-flex align-items-center">
    <!-- PotentialBlurb: new publicly uploaded students badge -->
    <div 
      id="PotentialBlurb" 
      runat="server" 
      visible="false"
      class="position-relative"
      title="You have new potential users. Click to view.">
      <span class="badge bg-danger potential-badge" id="PotentialBlurbSpan">
        <asp:LinkButton 
          ID="lnkPublicUpload" 
          runat="server" 
          CssClass="text-white text-decoration-none"
          OnClick="lnkPublicUpload_Click"
          />
      </span>
    </div>

    <!-- Avatar + dropdown caret -->
    <div class="dropdown user-menu-container">
      <a 
        href="#"
        id="dropdownUser1" 
        data-bs-toggle="dropdown" 
        aria-expanded="false"
        class="d-block link-light text-decoration-none user-avatar-link">
        
        <!-- Replace with actual user image if available -->
        <asp:Image 
          ID="imgAvatar" 
          runat="server" 
          ImageUrl="~/Common/images/img.jpg" 
          AlternateText='<%# hfUsername.Value %>'
          CssClass="rounded-circle avatar-img" 
          Width="32" Height="32" />
      </a>

      <ul class="dropdown-menu dropdown-menu-end text-small" aria-labelledby="dropdownUser1">
        <li>
          <a class="dropdown-item" href="../../modules/security/Profile.aspx">Profile</a>
        </li>
        <asp:Literal ID="litSuperUserMenuItem" runat="server" Visible="false" />
        <li>
          <asp:LinkButton 
            ID="linkMenuLogout" 
            CssClass="dropdown-item" 
            runat="server"
            OnClick="linkTopLogout_Click">
            Log out
          </asp:LinkButton>
        </li>
      </ul>
    </div>

    <div class="acting-role-container d-inline-flex align-items-center">
      <asp:Label 
        ID="lblActingRole" 
        runat="server" 
        CssClass="acting-role-text me-1"
        Text=""
        ToolTip="Your active role" />
    
      <span id="assignedRolesInfo" class="assigned-roles-info" title="">
        ℹ️
        <span class="tooltip-text"></span>
      </span>
    </div>

    <style>
      .acting-role-container {
        position: relative;
      }
      .acting-role-text {
        background: none !important;
        color: white !important;
        padding: 0.25rem 0.5rem;
        border-radius: 0.25rem;
        font-weight: 600;
        visibility: hidden;
        opacity: 0;
        transition: visibility 0s, opacity 0.3s ease-in-out;
        white-space: nowrap;
      }
      .assigned-roles-info {
        color: #999999;
        cursor: pointer;
        position: relative;
        font-weight: bold;
        margin-left: 0.25rem;
        display: inline-block;
      }
      .assigned-roles-info:hover .tooltip-text {
        visibility: visible;
        opacity: 1;
      }
      .assigned-roles-info:hover .tooltip-text::before {
        content: attr(title);
        display: block;
        white-space: normal;
        padding: 5px 10px;
        color: #ddd;
        background-color: #333;
        border-radius: 6px;
        position: absolute;
        bottom: 125%;
        left: 50%;
        transform: translateX(-50%);
        box-shadow: 0 0 5px rgba(0,0,0,0.5);
        z-index: 1000;
      }
      .acting-role-container:hover .acting-role-text {
        visibility: visible;
        opacity: 1;
        color: white !important;
      }
      .tooltip-text {
        visibility: hidden;
        width: max-content;
        background-color: #333333;
        color: #ddd;
        text-align: left;
        border-radius: 6px;
        padding: 5px 10px;
        position: absolute;
        z-index: 1000;
        bottom: 125%;
        left: 50%;
        transform: translateX(-50%);
        opacity: 0;
        transition: opacity 0.3s;
        white-space: nowrap;
        box-shadow: 0 0 5px rgba(0,0,0,0.5);
      }
      .tooltip-text::after {
        content: "";
        position: absolute;
        top: 100%;
        left: 50%;
        margin-left: -5px;
        border-width: 5px;
        border-style: solid;
        border-color: #333333 transparent transparent transparent;
      }
    </style>
  </div>
</div>
