<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TopNavBar.ascx.cs" Inherits="ems_app.UserControls.UI.TopNavBar" %>
<%@ Register Src="~/UserControls/ChangeUserRole.ascx" TagPrefix="uc1" TagName="ChangeUserRole" %>
<div class="navbar" id="navbarNavDropdown">
    <ul class="navbar-nav">
        <li class="nav-item">
            <a data-toggle="tooltip" data-placement="top" title="Help" href="../../modules/messages/Default.aspx">
                <%--- Production ---%>
               <%--<i class='fa fa-envelope' aria-hidden='true'></i>My Notifications **no longer used in prod--%>
                <%--<B> &nbsp;&nbsp;&nbsp;&nbsp;</B> <div style="display:none"><i class='fa fa-envelope' aria-hidden='true'></i>My Notifications</div>--%>
                 <%--- QA  ---%>
                <B> * MAP 2.0 QA SITE *&nbsp;&nbsp;&nbsp;&nbsp;</B> <div style="display:none"><i class='fa fa-envelope' aria-hidden='true'></i>My Notifications</div>
                <%--- Training ---%>
                <%--<B> * MAP 2.0 SANDBOX SITE *&nbsp;&nbsp;&nbsp;&nbsp;</B> <div style="display:none"><i class='fa fa-envelope' aria-hidden='true'></i>My Notifications</div>--%>
            </a>
        </li>
        <%--<li class="nav-item">
            <a data-toggle="tooltip" data-placement="top" title="Help" href="https://forms.office.com/Pages/ResponsePage.aspx?id=F5tmSTP640qOzDzxFreQ5S3pcGlRH_NCq2XW1MNPN3RUNFdOVUU5MEFGUEROVUVNNjVSTlZCQjY4UC4u" target="_blank">
                <i class='fa fa-pencil-square-o' aria-hidden='true'></i>CPL Form
            </a>
        </li>--%>
        <%--<li class="nav-item">
            <a data-toggle="tooltip" data-placement="top" title="Feedback" href="#" onclick="ShowFeedback();return false;">
                <i class='fa fa-pencil-square-o' aria-hidden='true'></i>Feedback
            </a>
        </li>--%>
       <%-- <li class="nav-item dropdown">
            <a data-toggle="tooltip" data-placement="top" title="Help" href="http://knowledgebase.militaryarticulationplatform.org/" target="_blank">
                <i class='fa fa-question-circle' aria-hidden='true'></i>Help
            </a>
           
        </li>--%>
        <%--<li class="nav-item">
            <a data-toggle="tooltip" data-placement="top" title="Tickets" href="https://help.militaryarticulationplatform.org/support/login" target="_blank">
                <i class='fa fa-cog' aria-hidden='true'></i> MAP Help Portal
            </a>
        </li--%>>
        <%--<li class="nav-item">
            <a data-toggle="tooltip" data-placement="top" title="Settings" href="../../modules/security/Profile.aspx">
                <i class='fa fa-cog' aria-hidden='true'></i>Settings
            </a>
        </li>--%>
    </ul>
</div>
<div class="d-flex justify-content-space-between">
    <uc1:ChangeUserRole runat="server" ID="ChangeUserRole" />
    <div class="dropdown text-end" style="padding-right: 10px; padding-left:10px;">
            <span class="position-absolute top-0 start-100 translate-middle badge rounded-pill badge-danger" title="You have New Potential users. Click here to view." id="PotentialBlurb" runat="server">
            <a href="/modules/military/StudentList.aspx" style="color:white;" id="PotentialBlurbText" runat="server">99+</a> 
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
    <asp:Label ID="lblUserName" runat="server" CssClass="roleName" Text=""></asp:Label>
    <asp:Label Visible="false" ID="lblRoleName" CssClass="roleName white-icon" runat="server" Text=""></asp:Label>
</div>



<style>
    .RadComboBox .rcbEmptyMessage, .RadComboBox_Material .p-icon:before {
        color: #c7c0c0 !important;
    }

    .RadComboBox .rcbEmptyMessage {
        font-weight: normal !important;
    }
</style>
