<%@ Page Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="ExhibitFrame.aspx.cs" Inherits="ems_app.modules.cpl.ExhibitFrame" Async="true" %>
<asp:Content ID="cntStyles" ContentPlaceHolderID="cphStyles" runat="server">
</asp:Content>

<asp:Content ID="cntMain" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="pnlContent" runat="server" CssClass="full-width full-height">
        <asp:Literal ID="litContent" runat="server"></asp:Literal>
    </asp:Panel>
</asp:Content>

<asp:Content ID="cntScripts" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>