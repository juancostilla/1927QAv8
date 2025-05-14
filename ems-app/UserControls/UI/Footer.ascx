<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Footer.ascx.cs" Inherits="ems_app.UserControls.UI.Footer" %>
<%@ Register Src="CompanyName.ascx" TagName="CompanyName" TagPrefix="uc1" %>
<div>
    <div class="row">
        <div id="dvEventLog" runat="server" class="col">
            <a class="btn btn-close-white" style="background-color: #ffffff !important; color: #000000 !important;" href="/modules/security/EventLog.aspx"><i class="fa fa-tags" aria-hidden="true"></i></a>
        </div>
        <div id="dvTOSLog" runat="server" class="col">
            <a class="btn btn-close-white" style="background-color: #ffffff !important; color: #000000 !important;" href="/modules/security/TOSAdmin.aspx"><i class="fa fa-hdd-o" aria-hidden="true"></i></a>
        </div>
        <div style="width:400px;align-self:flex-end;height:30px;">
            <asp:Label ID="lblAppName" runat="server" Text=""></asp:Label>
        </div>
    </div>
</div>
<div>
    <uc1:CompanyName ID="CompanyName1" runat="server" />
    <asp:Label ID="lblBussinesName" runat="server" Text="" Visible="false"></asp:Label>
</div>
