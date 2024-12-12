<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SetupTwoFactor.aspx.cs" Inherits="ems_app.modules.users.SetupTwoFactor" %>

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
    <link href="/Common/css/Auth.css?v=2024-12-12-11" rel="stylesheet">
    <style type="text/css">
        .auth-card {
            max-width: 600px;
        }
    </style>
</head>

<body class="login">
    <form id="form1" runat="server">
        <div class="content-wrapper">
            <telerik:RadScriptManager ID="RadScriptManager1" runat="server"></telerik:RadScriptManager>
            <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
             <div class="logo d-flex justify-content-center mb-6">
                <a href="https://map.rccd.edu/" target="_blank">
                    <img src="../../Common/images/MAP-Logo-White-Transparent.png" title="Return to MAP website" width="250" />
                </a>
            </div>
            <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1" CssClass="fitContent">
                <div class="container">
                    <div class="card auth-card">
                        <div class="card-header">
                            <i class="fas fa-lock auth-icon"></i>
                            <h2 class="mb-0">Set Up Two-Factor Authentication</h2>
                        </div>
                        <div class="card-body">
                            <p>Two-factor authentication allows us to keep your account secure even if someone knows your password. After turning on this security feature, when you log in from a new device we will ask your an additional verification code. This will help make sure only you have access to your account.</p>
                            <p>MAP provides two options for two-factor authentication:</p>
                            <ul class="steps-list mb-4">
                                <li><b>Email</b> - We will send the two-factor authentication code to your email address.</li>
                                <li><b>Authenticator App</b> - The two-factor authentication code will be displayed in an authenticator app installed on your mobile device (e.g., Google Authenticator, Microsoft Authenticator, Authy).</li>
                            </ul>
                        
                            <div class="mb-4">
                                <h5 class="mb-4">Which method would you like to use to secure your account?</h5>
                                <div class="text-center">
                                    <telerik:RadButton ID="rbTwoFactorAuthenticationMethodEmail" runat="server" Text="Email" Primary="true" OnClick="rbTwoFactorAuthenticationMethodEmail_Click" />&nbsp;
                                    <telerik:RadButton ID="rbTwoFactorAuthenticationMethodApp" runat="server" Text="Authenticator App" Primary="true" OnClick="rbTwoFactorAuthenticationMethodApp_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </telerik:RadAjaxPanel>
            <div style="width: 600px; margin: 0 auto;">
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
