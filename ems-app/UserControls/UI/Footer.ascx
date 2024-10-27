<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Footer.ascx.cs" Inherits="ems_app.UserControls.UI.Footer" %>
<%@ Register Src="CompanyName.ascx" TagName="CompanyName" TagPrefix="uc1" %>
<div>

   <a class="btn btn-close-white" style="background-color:#ffffff !important; color:#000000 !important;" href="/modules/security/EventLog.aspx"><i class="fa fa-tags" aria-hidden="true"></i></a>
    <asp:Label ID="lblAppName" runat="server" Text=""></asp:Label>
</div>
<div>
    <uc1:CompanyName ID="CompanyName1" runat="server" />
    <asp:Label ID="lblBussinesName" runat="server" Text="" Visible="false"></asp:Label>
</div>
