<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TwoFactorVerify.aspx.cs" Inherits="ems_app.modules.users.TwoFactorVerify" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title></title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.0/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-KyZXEAg3QhqLMpG8r+8fhAXLRk2vvoC2f3B09zVXn8CA5QIVfZOJ3BCsw2P0p/We" crossorigin="anonymous">
    <link href="/Common/vendors/fontawesome/css/all.css" rel="stylesheet">
    <link href="/Common/vendors/fontawesome/css/v4-shims.css" rel="stylesheet">
    <link href="/Common/build/css/custom.css" rel="stylesheet">
    <link href="/Common/css/Auth.css" rel="stylesheet">
    <style type="text/css">
        .auth-card {
            max-width: 400px;
        }
        .card-body a {
            color:#203864 !important;
        }
    </style>
</head>
<body class="login d-flex justify-content-center align-items-center">
    <form id="form1" runat="server">
        <asp:HiddenField ID="swShowDialog" runat="server" ClientIDMode="Static" />
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server"></telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1" CssClass="fitContent">
            <div class="container">
                <div class="card auth-card">
                    <div class="card-header">
                        <i class="fas fa-lock auth-icon"></i>
                        <h2 class="mb-0">Two-Factor Authentication</h2>
                    </div>
                    <div class="card-body">
                        <p class="text-center mb-4">Enter your two factor authenticator code</p>
                        <div class="mb-3">
                            <telerik:RadTextBox ID="rtbVerifictionCode" runat="server" AutoCompleteType="Disabled" MaxLength="6" Font-Size="Large" CssClass="form-control text-center" Width="100%" placeholder="Enter code"></telerik:RadTextBox>
                        </div>
                        <div class="mb-3">
                            <p class="text-center fs-6"><asp:CheckBox ID="chkRememberThisDevice" runat="server"></asp:CheckBox> Remember this Device</p>
                        </div>
                        <div class="text-center mt-3 mb-3">
                            <a href="#" onclick="openRecoveryWindow(); return false;">Lost your authenticator device?</a>
                        </div>
                        <asp:RequiredFieldValidator ID="VerificationRequired" runat="server" ValidationGroup="Verification" CssClass="text-danger d-block mb-3" ControlToValidate="rtbVerifictionCode" Display="Static" Text="Please enter a valid authentication code."></asp:RequiredFieldValidator>
                        <telerik:RadButton ID="rbVerify" runat="server" Text="Verify" OnClick="btnVerify_Click" ValidationGroup="Verification" Primary="true" CssClass="w-100 btn btn-primary"></telerik:RadButton>
                        <asp:Label ID="lblResult" runat="server" CssClass="alert alert-warning mt-3 d-block" Visible="false"></asp:Label>
                    </div>
                </div>
            </div>
        </telerik:RadAjaxPanel>
        <telerik:RadWindow ID="RecoveryWindow" runat="server" VisibleOnPageLoad="false" Title="Recover Authentication Code" Width="500px" Height="425px">
            <ContentTemplate>
                <div class="p-3">
                    <h4>Reset Two-Factor Authentication</h4>
                    <p class="mt-3">This will deactivate two-factor authentication and allow you to enroll again.</p>
                    <p>Enter your email address to receive recovery instructions:</p>
                    <telerik:RadTextBox ID="rtbRecoveryEmail" runat="server" Width="100%" ValidationGroup="Recovery" Label="Email:" CssClass="mb-3"></telerik:RadTextBox>
                    <div class="d-flex justify-content-start mt-3 mb-3">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Recovery" CssClass="text-danger mb-3" ControlToValidate="rtbRecoveryEmail" Display="Dynamic" Text="Please enter an email address."></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="rtbRecoveryEmail" ErrorMessage="Please enter a valid email address." ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ValidationGroup="Recovery" CssClass="text-danger mb-3" Display="Dynamic" />
                        <asp:Label ID="lblRecoveryResult" runat="server" CssClass="d-block mt-3" Visible="false"></asp:Label>
                    </div>
                    <telerik:RadButton ID="rbSendRecoveryEmail" runat="server" Text="Send Recovery Email" OnClick="rbSendRecoveryEmail_Click" ValidationGroup="Recovery" Primary="true" CssClass="w-100"></telerik:RadButton>
                    <telerik:RadButton ID="rbCloseWindow" runat="server" Text="Close Window" OnClick="rbCloseWindow_Click" CausesValidation="false" Primary="true" CssClass="w-100" Visible="false"></telerik:RadButton>
                </div>
            </ContentTemplate>
        </telerik:RadWindow>
    </form>
    <script src="/Common/vendors/jquery/dist/jquery.min.js"></script>
    <script src="/Common/vendors/bootstrap/dist/js/bootstrap.min.js"></script>
    <script src="/Common/js/Auth.js"></script>
    <script type="text/javascript">
        function openRecoveryWindow() {
            var window = $find("<%= RecoveryWindow.ClientID %>");
                    window.show();
        }
    </script>
</body>
</html>

