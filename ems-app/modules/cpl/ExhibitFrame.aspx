<%@ Page Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="ExhibitFrame.aspx.cs" Inherits="ems_app.modules.cpl.ExhibitFrame" Async="true" %>
<asp:Content ID="cntStyles" ContentPlaceHolderID="cphStyles" runat="server">
</asp:Content>

<asp:Content ID="cntMain" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <telerik:RadWindowManager ID="RadWindowManager1" runat="server"></telerik:RadWindowManager>

    <telerik:RadWindow ID="InformativeDialog" runat="server" Title="Session Expired"
        Modal="true" Width="400" Height="200" Behaviors="Close" VisibleOnPageLoad="false">
        <ContentTemplate>
            <p>Your session has expired, please re-enter your credentials</p>
            <div style="width: 100%; text-align: right;">
                <telerik:RadButton ID="btnLogin" runat="server" OnClick="linkTopLogout_Click" Text="Login" AutoPostBack="true">
                </telerik:RadButton>
            </div>
        </ContentTemplate>        
    </telerik:RadWindow>
    <asp:Panel ID="pnlContent" runat="server" CssClass="w-100 full-width full-screen">
        <iframe id="ifrmContent" src="<%=Map3Url%>" class="w-100 full-width full-screen"></iframe>
    </asp:Panel>
</asp:Content>

<asp:Content ID="cntScripts" ContentPlaceHolderID="cphScripts" runat="server">
    <script>
        window.addEventListener("message", function (event) {
            if (event.data && event.data.error === 401) {
                //alert("Sesión expirada o no autorizada en el iframe.");
                var informativeDialog = $find("<%= InformativeDialog.ClientID %>");

                if (informativeDialog) {
                    informativeDialog.show();
                } else {
                    console.error("Could not find the RadWindow with ID 'InformativeDialog'your session has expired, please reenter your credentials.");
                }
            }
        });
    </script>
</asp:Content>