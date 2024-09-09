<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SetupTwoFactor.aspx.cs" Inherits="ems_app.modules.users.SetupTwoFactor" %>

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
                <h2>Set Up Two-Factor Authentication</h2>
                <p>Follow these steps to set up two-factor authentication:</p>
                <ol>
                    <li>Install an authenticator app on your mobile device (e.g., Google Authenticator, Microsoft Authenticator).</li>
                    <li>Scan the QR code below with your authenticator app or enter the secret key manually.</li>
                    <li>Enter the 6-digit verification code from your authenticator app to confirm the setup.</li>
                </ol>

                <div class="row">
                    <div class="col-md-12">
                            <div class="form-group">
                                <telerik:RadRadioButtonList runat="server" ID="rblAutProvider" AutoPostBack="true" OnSelectedIndexChanged="rblAutProvider_SelectedIndexChanged">
                                    <Items>
                                        <telerik:ButtonListItem Text="Google Autheticator" Value="1" />
                                        <telerik:ButtonListItem Text="Microsoft Authenticator" Value="2" />
                                    </Items>
                                </telerik:RadRadioButtonList>
                            </div>
                        </div>
                </div>

            </div>
        </telerik:RadAjaxPanel>
    </form>
    <!-- jQuery -->
    <script src="/Common/vendors/jquery/dist/jquery.min.js"></script>
    <!-- Bootstrap -->
    <script src="/Common/vendors/bootstrap/dist/js/bootstrap.min.js"></script>
    <script type="text/javascript">
</script>
</body>
</html>
