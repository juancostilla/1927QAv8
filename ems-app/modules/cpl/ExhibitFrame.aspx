<%@ Page Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="ExhibitFrame.aspx.cs" Inherits="ems_app.modules.cpl.ExhibitFrame" Async="true" %>
<asp:Content ID="cntStyles" ContentPlaceHolderID="cphStyles" runat="server">
</asp:Content>

<asp:Content ID="cntMain" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="pnlContent" runat="server" CssClass="w-100 full-width full-screen">
        <iframe id="ifrmContent" src="<%=Map3Url%>" class="w-100 full-width full-screen"></iframe>
    </asp:Panel>
</asp:Content>

<asp:Content ID="cntScripts" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>