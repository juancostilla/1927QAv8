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
        body {
            min-height: 100vh;
            margin: 0;
            padding: 0;
            /* Remove the flex display from body */
        }

        .content-wrapper {
            width: 100%;
            min-height: 100vh;
            padding: 20px;
            display: flex;          /* Move the flex display to wrapper */
            flex-direction: column; /* Stack children vertically */
            align-items: center;    /* Center children horizontally */
        }

        /* Add this to ensure proper spacing between elements */
        .logo {
            margin-top: 20px;
            width: 100%;
        }

        .container {
    display: flex;
    justify-content: center;
    width: 100%;
}

.auth-card {
    max-width: 400px;
    width: 100%;  /* Add this to ensure the card takes full width up to max-width */
}
    </style>
</head>
<body class="login">
    <form id="form1" runat="server">
        <div class="content-wrapper">
        <asp:HiddenField ID="swShowDialog" runat="server" ClientIDMode="Static" />
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server"></telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
         <div class="logo d-flex justify-content-center mb-5">
            <a href="https://map.rccd.edu/">
                <img src="../../Common/images/MAP-Logo-White-Transparent.png" title="Return to MAP website" width="250" />
            </a>
        </div>
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1" CssClass="fitContent">
            <div class="container">
                <div class="card auth-card">
                    <div class="card-header">
                        <i class="fas fa-lock auth-icon"></i>
                        <h2 class="mb-0">Two-Factor Authentication</h2>
                    </div>
                    <div class="card-body">
                        <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger" Visible="false"></asp:Label>
                        <p class="text-center mb-4"><asp:Label ID="lblInstructions" runat="server"></asp:Label>
                            <asp:LinkButton ID="lbResendRecoveryEmail" runat="server" Text="Resend Recovery Email" Visible="false" OnClientClick="openRecoveryWindow()"></asp:LinkButton>
                        </p>
                        <div class="mb-3">
                            <telerik:RadTextBox ID="rtbVerifictionCode" runat="server" AutoCompleteType="Disabled" MaxLength="6" Font-Size="Large" CssClass="form-control text-center" Width="100%" placeholder="Enter code"></telerik:RadTextBox>
                        </div>
                        <asp:Panel ID="pnlRememberThisDevice" runat="server" CssClass="mb-3">
                            <p class="text-center fs-6"><asp:CheckBox ID="chkRememberThisDevice" runat="server"></asp:CheckBox> Remember this Device</p>
                        </asp:Panel>
                        <asp:Panel ID="pnlLostAuthenticatorDevice" runat="server" CssClass="text-center mt-3 mb-3">
                            <a href="#" onclick="openRecoveryWindow(); return false;">Lost your authenticator device?</a>
                        </asp:Panel>
                        <asp:RequiredFieldValidator ID="VerificationRequired" runat="server" ValidationGroup="Verification" CssClass="text-danger d-block mb-3" ControlToValidate="rtbVerifictionCode" Display="Static" Text="Please enter a valid authentication code."></asp:RequiredFieldValidator>
                        <telerik:RadButton ID="rbVerify" runat="server" Text="Verify" OnClick="btnVerify_Click" ValidationGroup="Verification" Primary="true" CssClass="w-100 btn btn-primary"></telerik:RadButton>
                        <asp:Label ID="lblResult" runat="server" CssClass="alert alert-warning mt-3 d-block" Visible="false"></asp:Label>
                    </div>
                </div>             
            </div>         
        </telerik:RadAjaxPanel>
        <telerik:RadWindow ID="RecoveryWindow" runat="server" VisibleOnPageLoad="false" Title="Two-Factor Account Recovery" Width="500px" Height="400px">
            <ContentTemplate>
                <div class="p-3">
                    <h4>Send Recovery Email</h4>
                    <p class="mt-3">A recovery email with a one-time passcode will be sent to <asp:label ID="lblPartiallyObscuredEmailAddress" runat="server"></asp:label>. After entering the one-time passcode, you can re-enroll in two-factor authentication.</p>
                    <div class="d-flex justify-content-start mt-3 mb-3">
                        <asp:Label ID="lblRecoveryResult" runat="server" CssClass="d-block mt-3" Visible="false"></asp:Label>
                    </div>
                    <telerik:RadButton ID="rbSendRecoveryEmail" runat="server" Text="Send Recovery Email" OnClick="rbSendRecoveryEmail_Click" ValidationGroup="Recovery" Primary="true" CssClass="w-100"></telerik:RadButton>
                    <telerik:RadButton ID="rbCloseWindow" runat="server" Text="Close Window" OnClick="rbCloseWindow_Click" CausesValidation="false" Primary="true" CssClass="w-100" Visible="false"></telerik:RadButton>
                </div>
            </ContentTemplate>
        </telerik:RadWindow>
        <div style="width: 400px; margin: 0 auto;">
            <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbEmailVerification" CssClass="fitContent">
                <Items>
                    <telerik:RadPanelItem Text="Important: Email Verification Notice”" Expanded="false" EnableTheming="false" ToolTip="Click here to collapse/expand this area">
                        <HeaderTemplate>
                            <div class="d-flex justify-content-between align-items-center">
                                <div class="col-11 text-center" style="font-weight: bold;">
                                    Important: Email Verification Notice
                                </div>
                                <div class="col-1">
                                    <a class="rpExpandable">
                                        <span class="rpExpandHandle"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                                    </a>
                                </div>
                            </div>
                        </HeaderTemplate>
                        <ContentTemplate>
                            <div style="padding: 10px;">
                                <p style="text-align: left;">Having trouble getting your verification email? It might be in your spam folder or blocked.</p> 
                                <p style="text-align: left;">To fix this: </p>

                                <p style="text-align: left;">Add mapadmin@mappingarticulatedpathways.org to your Outlook safe senders list or whitelist and try the verification process again </p>

                                <p style="text-align: left;">If you still don't receive the email, please check with your IT Email Administrator to ensure our address is approved in your email system.</p>
                                <p style="text-align: left;">Need help? MAP support is here to assist you; use the chat feature or contact your Customer Success Manager.</p>
                            </div>
                        </ContentTemplate>
                    </telerik:RadPanelItem>
                </Items>
            </telerik:RadPanelBar>
            </div>
        </div>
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
         <!-- Start of FreshChat (theinfotechpartners.freshdesk.com) code -->
    <script>
        function initFreshChat() {
            window.fcWidget.init({
                token: "66b9e664-41fc-48ca-a814-820cbe1df0a7",
                host: "https://theinfotechpartners.freshchat.com",
                widgetUuid: "95c35c09-13f3-4dca-8e61-f74b24eb2275"
            });
        }
        function initialize(i, t) {
            var e; i.getElementById(t) ?
                initFreshChat() : ((e = i.createElement("script")).id = t, e.async = !0,
                    e.src = "https://theinfotechpartners.freshchat.com/js/widget.js", e.onload = initFreshChat, i.head.appendChild(e))
        }
        function initiateCall() { initialize(document, "Freshchat-js-sdk") }
        window.addEventListener ? window.addEventListener("load", initiateCall, !1) :
            window.attachEvent("load", initiateCall, !1);

        document.onreadystatechange = function () {
            var state = document.readyState;
            console.log('Execuite onreadystatechange');
            if (state == 'complete') {
                setTimeout(function () {
                    document.getElementById('interactive');
                    document.getElementById('load').style.visibility = "hidden";
                    console.log('Finished onreadystatechange');
                }, 1000);
            }
        }
    </script>
    <!-- End of FreshDesk code -->
</body>
</html>

