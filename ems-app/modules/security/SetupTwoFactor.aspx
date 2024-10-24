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
        <link href="/Common/css/Auth.css" rel="stylesheet">
    <style type="text/css">
        .auth-card {
            max-width: 600px;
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
                        <h2 class="mb-0">Set Up Two-Factor Authentication</h2>
                    </div>
                    <div class="card-body">
                        <p>Follow these steps to set up two-factor authentication:</p>
                        <ol class="steps-list mb-4">
                            <li>Install an authenticator app on your mobile device (e.g., Google Authenticator, Microsoft Authenticator).</li>
                            <li>Scan the QR code below with your authenticator app or enter the secret key manually.</li>
                            <li>Enter the 6-digit verification code from your authenticator app to confirm the setup.</li>
                        </ol>
                        
                        <div class="mb-4">
                            <h5 class="mb-4">Choose your authenticator app:</h5>
                            <telerik:RadRadioButtonList runat="server" ID="rblAutProvider" AutoPostBack="true" OnSelectedIndexChanged="rblAutProvider_SelectedIndexChanged">
                                <Items>
                                    <telerik:ButtonListItem Text="Google Authenticator" Value="1" />
                                    <telerik:ButtonListItem Text="Microsoft Authenticator" Value="2" />
                                    <telerik:ButtonListItem Text="Other Authenticator App" Value="3" />
                                </Items>
                            </telerik:RadRadioButtonList>
                        </div>
                    </div>
                </div>
            </div>
        </telerik:RadAjaxPanel>
    </form>
    <script src="/Common/vendors/jquery/dist/jquery.min.js"></script>
    <script src="/Common/vendors/bootstrap/dist/js/bootstrap.min.js"></script>
    <script src="/Common/js/Auth.js"></script>
    <script type="text/javascript">
</script>
</body>
</html>
