<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TOS.aspx.cs" Inherits="ems_app.modules.users.TOS" %>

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
        .CheckboxStyle .rbText {
            color: white !important;
            font-size: 18px !important;
        }
        .CheckboxStyle .rbToggleCheckbox {
            color: white !important;
        }
        .CheckboxStyle .rbToggleCheckboxChecked {
            color: white !important;
        }
    </style>
    </head>
    
    <body class="login d-flex justify-content-center align-items-start">
        <form id="form1" runat="server">
            <telerik:RadScriptManager ID="RadScriptManager1" runat="server"></telerik:RadScriptManager>
            <div class="d-flex flex-column" style="height:100vh; padding:50px !important">
                <telerik:RadPdfViewer runat="server" ID="RadPdfViewer1" RenderMode="Lightweight" Height="100%" Width="100%" Scale="Fit to Width">
                    <ToolBarSettings Items="pager, spacer, zoom, toggleSelection, spacer, search, download, print"></ToolBarSettings>
                </telerik:RadPdfViewer>

                <telerik:RadButton ID="btmCheckBox" runat="server" ButtonType="ToggleButton" ToggleType="CheckBox" Text="I agree to the Terms of Service" AutoPostBack="false" OnClientClicked="onCheckboxClick" CssClass="CheckboxStyle"/>
                <telerik:RadButton ID="btnConfirm" runat="server" Text="Confirm" Enabled="false" CssClass="btn" OnClick="btnConfirm_Click"/>
            </div>
        </form>

        
    </body>
    
</html>

<script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/pdf.js/2.2.2/pdf.js"></script>
<script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/pdf.js/2.2.2/pdf.worker.js"></script>
<script type="text/javascript">
    window.pdfjsLib.GlobalWorkerOptions.workerSrc = 'https://cdnjs.cloudflare.com/ajax/libs/pdf.js/2.2.2/pdf.worker.js';
</script>
<script type="text/javascript">
    function onCheckboxClick(sender, args) {
        var btn = $find("<%= btnConfirm.ClientID %>");
        btn.set_enabled(sender.get_checked());
    }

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