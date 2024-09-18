<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AccountRecovery.aspx.cs" Inherits="ems_app.modules.users.AccountRecovery" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8">
    <!-- Meta, title, CSS, favicons, etc. -->
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">

    <title></title>

    <!-- Bootstrap -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.0/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-KyZXEAg3QhqLMpG8r+8fhAXLRk2vvoC2f3B09zVXn8CA5QIVfZOJ3BCsw2P0p/We" crossorigin="anonymous">
    <!-- Font Awesome -->
    <%--<link href="/Common/vendors/font-awesome/css/font-awesome.min.css" rel="stylesheet">--%>

    <!-- Font Awesome 6.2.1 -->
    <link href="/Common/vendors/fontawesome/css/all.css" rel="stylesheet">
    <!-- update existing v4 CSS to use v6 icons and assets -->
    <link href="/Common/vendors/fontawesome/css/v4-shims.css" rel="stylesheet">


    <!-- Custom Theme Style -->
    <link href="/Common/build/css/custom.css" rel="stylesheet">
    <style type="text/css">
    </style>
</head>

<body class="login d-flex justify-content-center align-items-center">
    <form id="form1" runat="server">
        <asp:HiddenField ID="swShowDialog" runat="server" ClientIDMode="Static" />
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server"></telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1" CssClass="fitContent">
            <div class="container">
                <h2>Account Recovery</h2>
        
                <asp:Label ID="lblRecoveryResult" runat="server" Visible="false"></asp:Label>

                <asp:Panel ID="pnlRecoveryOptions" runat="server">
                    <h3>Choose a recovery method:</h3>
                    <asp:Button ID="btnUseBackupCode" runat="server" Text="Use Backup Code" OnClick="btnUseBackupCode_Click" CssClass="btn btn-primary m-2" />
                    <asp:Button ID="btnUseEmailVerification" runat="server" Text="Use Email Verification" OnClick="btnUseEmailVerification_Click" CssClass="btn btn-primary m-2" />
                </asp:Panel>

                <asp:Panel ID="pnlBackupCode" runat="server" Visible="false">
                    <h3>Recover using Backup Code</h3>
                    <div class="form-group">
                        <label for="<%= txtUserName.ClientID %>">Username:</label>
                        <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label for="<%= txtBackupCode.ClientID %>">Backup Code:</label>
                        <asp:TextBox ID="txtBackupCode" runat="server" CssClass="form-control" MaxLength="8"></asp:TextBox>
                    </div>
                    <asp:Button ID="btnVerifyBackupCode" runat="server" Text="Verify Backup Code" OnClick="btnVerifyBackupCode_Click" CssClass="btn btn-primary" OnClientClick="return validateBackupCode();" />
                    <asp:Label ID="lblBackupCodeResult" runat="server" Visible="false"></asp:Label>
                </asp:Panel>

                <asp:Panel ID="pnlEmailVerification" runat="server" Visible="false">
                    <h3>Recover using Email Verification</h3>
                    <div class="form-group">
                        <label for="<%= txtEmailUserName.ClientID %>">Username:</label>
                        <asp:TextBox ID="txtEmailUserName" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <asp:Button ID="btnSendRecoveryEmail" runat="server" Text="Send Recovery Email" OnClick="btnSendRecoveryEmail_Click" CssClass="btn btn-primary" />
                    <asp:Label ID="lblEmailResult" runat="server" Visible="false"></asp:Label>
                </asp:Panel>
            </div>
        </telerik:RadAjaxPanel>
    </form>
    <!-- jQuery -->
    <script src="/Common/vendors/jquery/dist/jquery.min.js"></script>
    <!-- Bootstrap -->
    <script src="/Common/vendors/bootstrap/dist/js/bootstrap.min.js"></script>
    <script type="text/javascript">
        function validateBackupCode() {
            var code = document.getElementById('<%= txtBackupCode.ClientID %>').value;
            if (code.length !== 8 || !/^[a-zA-Z0-9]+$/.test(code)) {
                alert('Please enter a valid 8-character backup code.');
                return false;
            }
            return true;
        }
    </script>
</body>
</html>
