<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MSAuthenticator.aspx.cs" Inherits="ems_app.modules.users.MSAuthenticator" %>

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
            <div class="container" style="width: 70%; margin: 0 auto;">
                <div class="jumbotron">
                    <div class="col-6" style="color:#fff !important;">
                        <h2 class="text-center">Two-Factor Authentication</h2>
                        <hr />
                        <div class="row">
                            <div class="col-md-12">
                                <div class="section">
                                    <h3>Step 1: Install Google Authenticator  
                                    </h3>
                                    <p>Please download and install Microsoft Authenticator on your IPhone/IPad/Android device, if already not installed.</p>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="section">
                                    <h3 >Step 2: Link your device to your account:  
                                    </h3>
                                    <p>You have two options to link your device to your account:</p>
                                    <p><b>Using QR Code:</b> Select<b> Scan a barcode</b>. If the Authenticator app cannot locate a barcode scanner app on your mobile device, you might be prompted to download and install one. If you want to install a barcode scanner app so you can complete the setup process, select Install, then go through the installation process. Once the app is installed, reopen Google Authenticator, then point your camera at the QR code on your computer screen.</p>

                                    <p>
                                        <b>Using Secret Key:</b>
                                        Select <b>Enter provided key</b>, then enter account name of your account in the <b>"Enter account name"</b> box. Next, enter the secret key appear on your computer screen in the <b>"Enter your key"</b> box. Make sure you've chosen to make the key Time based, then select Add.  
                                    </p>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div>
                                    <span style="font-weight: bold; font-size: 14px;">Account Name:</span>
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblAccountName"></asp:Label>
                                </div>

                                <div>
                                    <span style="font-weight: bold; font-size: 14px;">Secret Key:</span>
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblManualSetupCode"></asp:Label>
                                </div>

                                <h4 class="mt-4">Step 3: Verify Setup</h4>
                                <div class="mb-3">
                                    <label for="txtTotp" class="form-label">Authenticator Code:</label>
                                    <telerik:RadTextBox ID="rtbVerifictionCode" runat="server" MaxLength="6" TextMode="Password" AutoCompleteType="Disabled" CssClass="form-control text-center" Font-Bold="true" Font-Size="Large" Width="100%" placeholder="Enter 6-digit code"></telerik:RadTextBox>
                                </div>
                                <asp:RequiredFieldValidator ID="VerificationRequired" runat="server" ValidationGroup="Verification" CssClass="text-danger d-block mb-3" ControlToValidate="rtbVerifictionCode" Display="Static" Text="Please enter a valid authentication code."></asp:RequiredFieldValidator>
                                <telerik:RadButton ID="rbVerify" runat="server" Text="Validate" OnClick="btnLogin_Click" ValidationGroup="Verification" Primary="true" CssClass="w-100 btn btn-primary"></telerik:RadButton>
                                <asp:Label ID="lblResult" runat="server" CssClass="alert alert-success mt-3 d-block" Visible="false" ClientIDMode="Static"></asp:Label>
                            </div>
                        </div>
                        <div class="clearfix"></div>
                        <div class="col-md-12" style="margin-top: 2%">
                            <label for="txtTotp" style="color:#fff !important;">Authenticator Code:</label>
                            <asp:TextBox ID="txtTotp" runat="server"></asp:TextBox>
                            <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" />
                        </div>
                        <div class="alert alert-success col-md-12" runat="server" role="alert">
                            <asp:Label ID="lblResult" runat="server" Text=""></asp:Label>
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
