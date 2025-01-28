<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChangePassword.aspx.cs" Inherits="ems_app.modules.security.ChangePassword" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Change Pasword</title>
    <!-- Bootstrap -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.0/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-KyZXEAg3QhqLMpG8r+8fhAXLRk2vvoC2f3B09zVXn8CA5QIVfZOJ3BCsw2P0p/We" crossorigin="anonymous" />
    <!-- Font Awesome -->
    <script src="https://use.fontawesome.com/6c4529ef90.js"></script>
    <!-- Custom Theme Style -->
    <link href="<%= this.ResolveUrl("~/Common/build/css/custom.css") %>?v=<%=DateTime.Now.Ticks.ToString()%>" rel="stylesheet" />
    <style>
        .password-section tbody tr td table tbody {
            display: flex;
            flex-direction: column;
        }

        .password-section tbody tr td table tbody tr:not(:last-child) {
            display: flex;
            flex-direction: column;
        }

        .password-section tbody tr td table tbody tr:nth-child(4),
        .password-section tbody tr td table tbody tr:nth-child(5) {
            text-align: center;
            margin-bottom: 0.25rem;
            width: 27ch; 
        }

        .password-section tbody tr td table tbody tr:not(:last-child) label {
            display: flex;  
            margin-bottom: 0.25rem;
        }

        .password-section tbody tr td table tbody tr:last-child td:last-child input {
            margin-left: 1rem !important;
        }
    </style>
</head>
<body class="login d-flex justify-content-center align-items-center" style="background-color: #fff;">
    <form id="form1" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server"></telerik:RadScriptManager>
        <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server"></telerik:RadAjaxManager>
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1">
            <telerik:RadToolTip runat="server" ID="RadToolTip1" Width="480px" Height="100px" OffsetX="-50" OffsetY="-50" IsClientID="false" EnableViewState="true" ShowCallout="false" RenderInPageRoot="true" RelativeTo="BrowserWindow" ContentScrolling="Auto" Position="BottomRight" Animation="Fade" HideEvent="ManualClose">
                <p id="divMsgs" runat="server">
                    <asp:Label ID="Label1" runat="server" EnableViewState="true" Font-Bold="True">
                    </asp:Label>
                    <asp:Label ID="Label2" runat="server" EnableViewState="true" Font-Bold="True">
                    </asp:Label>
                </p>
            </telerik:RadToolTip>
            <asp:HiddenField ID="hfUserID" runat="server" />
            <asp:HiddenField ID="hfCryptPwd" runat="server" />
            <div class="row" style="padding: 20px;">
                <div class="d-flex flex-column">
                    <div class="logo d-flex justify-content-center">
                        <img src="../../Common/images/MAP-Logo-White-Transparent.png" title="MAP articulates college courses with ACE military credit recommendations and allows colleges to reach out to regional veterans, offering up to one year of credit in programs leading to high wage jobs and transfer." width="250" />
                    </div>
                    <div class="map">
                        <div class="login-app-site-description" style="display: none;">
                            MAP articulates college courses with ACE military credit recommendations and allows colleges to reach out to regional veterans, offering up to one year of credit in programs leading to high wage jobs and transfer.
                        </div>

                    </div>
                    <div class="login_wrapper text-center">
                        <div class="panel-heading d-flex justify-content-center mb-4">
                        </div>
                        <div class="panel-body change-password d-flex justify-content-center">
                            <div class="d-flex flex-column align-items-center">
                                <ul class="d-block alert alert-warning h-25 m-2 list-unstyled">
                                    <li>Password hints : </li>
                                    <li>At least 1 special characters.</li>
                                    <li>At least 1 digit</li>
                                    <li>At least 1 upper case character</li>
                                </ul>
                                <asp:ChangePassword ID="ChangePassword1" runat="server" CssClass="m-3 password-section" TextBoxStyle-CssClass="form-control" CancelButtonStyle-CssClass="btn btn-secondary m-buttons" ChangePasswordButtonStyle-CssClass="btn btn-primary m-buttons" TitleTextStyle-ForeColor="#ffffff" ChangePasswordTitleText="" OnCancelButtonClick="ChangePassword1_CancelButtonClick" OnChangingPassword="ChangePassword1_ChangingPassword" LabelStyle-ForeColor="White" ValidatorTextStyle-ForeColor="Red" FailureTextStyle-BackColor="Red"
                                    RenderOuterTable="true" NewPasswordRegularExpression="(?=^.{8,25}$)(?=(?:.*?\d){1})(?=.*[a-z])(?=(?:.*?[A-Z]){1})(?=(?:.*?[!@#$%*()_+^&}{:;?.]){1})(?!.*\s)[0-9a-zA-Z!@#$%*()_+^&]*$" NewPasswordRegularExpressionErrorMessage="Password error, please follow password hint instructions" CancelDestinationPageUrl="~/modules/dashboard/Default.aspx">

                                            <ChangePasswordTemplate>



<div class="m-3 password-section">
        <div class="form-group row" style="display: none;">
            <label for="CurrentPassword" class="col-sm-4 col-form-label">Password</label>
            <div class="col-sm-8">
                
                <asp:TextBox ID="CurrentPassword" runat="server" Text="*********" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator ID="CurrentPasswordRequired" runat="server" 
                    ControlToValidate="CurrentPassword" ErrorMessage="Password is required." 
                    ToolTip="Password is required." ValidationGroup="ChangePassword1" CssClass="text-danger">*</asp:RequiredFieldValidator>
            </div>
        </div>

        <!-- New Password -->
        <div class="form-group row">
           <%--<label for="NewPassword" class="col-sm-4 col-form-label" style="color:#ffffff;">New Password:</label>--%>
           <div class="col-12" style="text-align: left;">
               <asp:Label ID="NewPasswordLabel" runat="server" AssociatedControlID="NewPassword" CssClass="text-white">New Password</asp:Label>
                <asp:TextBox ID="NewPassword" runat="server" TextMode="Password" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator ID="NewPasswordRequired" runat="server" 
                    ControlToValidate="NewPassword" ErrorMessage="New Password is required." 
                    ToolTip="New Password is required." ValidationGroup="ChangePassword1" CssClass="text-danger">*</asp:RequiredFieldValidator>
            </div>
        </div>

        <!-- Confirm New Password -->
        <div class="form-group row">
            <%--<label for="ConfirmNewPassword" class="col-sm-4 col-form-label">Confirm New Password</label>--%>
            <div class="col-12" style="text-align: left;">
                <asp:Label ID="ConfirmNewPasswordLabel" runat="server" AssociatedControlID="ConfirmNewPassword" CssClass="text-white">Confirm New Password:</asp:Label>
                <asp:TextBox ID="ConfirmNewPassword" runat="server" TextMode="Password" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator ID="ConfirmNewPasswordRequired" runat="server" 
                    ControlToValidate="ConfirmNewPassword" ErrorMessage="Confirm New Password is required." 
                    ToolTip="Confirm New Password is required." ValidationGroup="ChangePassword1" CssClass="text-danger">*</asp:RequiredFieldValidator>
            </div>
        </div>

        <!-- Password Match Validation -->
        <div class="form-group row">
            <div class="col-sm-12 text-center">
                <asp:CompareValidator ID="NewPasswordCompare" runat="server" 
                    ControlToCompare="NewPassword" ControlToValidate="ConfirmNewPassword" 
                    Display="Dynamic" CssClass="text-danger"
                    ErrorMessage="The Confirm New Password must match the New Password entry." 
                    ValidationGroup="ChangePassword1"></asp:CompareValidator>
            </div>
        </div>

        <!-- Failure Message -->
        <div class="form-group row">
            <div class="col-sm-12 text-center text-danger">
                <asp:Literal ID="FailureText" runat="server" EnableViewState="False"></asp:Literal>
            </div>
        </div>

        <div class="form-group row">
            <div class="col-sm-12 text-left">
                <!-- Botón de cambio de contraseña -->
                <asp:Button ID="ChangePasswordPushButton" runat="server" 
                    CommandName="ChangePassword" Text="Change Password" 
                    CssClass="btn btn-primary me-4" ValidationGroup="ChangePassword1" />

                <!-- Botón de cancelar -->
                <asp:Button ID="CancelPushButton" runat="server" CausesValidation="False" 
                    CommandName="Cancel" Text="Cancel" CssClass="btn btn-secondary ms-1" />
            </div>
        </div>

    </div>



<%--                                                <div class="m-3 password-section">
                                                    <div class="row">
                                                        <div class="col-12">
                                                            <div style="display:none;"> 
                                                                <asp:TextBox ID="CurrentPassword" runat="server" Text="*********"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="CurrentPasswordRequired" runat="server" 
                                                                    ControlToValidate="CurrentPassword" ErrorMessage="Password is required." 
                                                                    ToolTip="Password is required." ValidationGroup="ChangePassword1">*</asp:RequiredFieldValidator>
                                                            </div>
                                                        </div>
                                                    </div>
                                                   <div class="row">
                                                        <div class="col-12" style="text-align: left;">
                                                            <asp:Label ID="NewPasswordLabel" runat="server" AssociatedControlID="NewPassword">New Password</asp:Label>

                                                        </div>
                                                    </div>
                                                   <div class="row">
                                                        <div class="col-12" style="text-align: left;">
                                                           <asp:Label ID="Label4" runat="server" AssociatedControlID="ConfirmNewPassword">Confirm New Password</asp:Label>
                                                           <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ConfirmNewPassword"  ErrorMessage="Confirm New Password is required." ToolTip="Confirm New Password is required." ValidationGroup="ChangePassword1">*</asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                </div>--%>


   <%--         <table cellpadding="1" cellspacing="0" style="border-collapse:collapse;" class="form-control">
                <tr>
                    <td>
                        <table cellpadding="0">
                            <tr>
                                <td align="left">
                                    <div style="display:none;">
                                    <asp:Label ID="CurrentPasswordLabel" runat="server" 
                                        AssociatedControlID="CurrentPassword">Password</asp:Label>
                                    </div>
                                </td>
                                <td style="width: 166px">
                                    <div style="display:none;"> 
                                    <asp:TextBox ID="CurrentPassword" runat="server" Text="*********"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="CurrentPasswordRequired" runat="server" 
                                        ControlToValidate="CurrentPassword" ErrorMessage="Password is required." 
                                        ToolTip="Password is required." ValidationGroup="ChangePassword1">*</asp:RequiredFieldValidator>
                                    </div>

                                </td>
                            </tr>
                            <tr>
                                <td align="left">
                                    <asp:Label ID="NewPasswordLabel" runat="server" 
                                        AssociatedControlID="NewPassword">New Password</asp:Label>
                                </td>
                                <td style="width: 166px">
                                    <asp:TextBox ID="NewPassword" runat="server" TextMode="Password"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="NewPasswordRequired" runat="server" 
                                        ControlToValidate="NewPassword" ErrorMessage="New Password is required." 
                                        ToolTip="New Password is required." ValidationGroup="ChangePassword1">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td align="left">
                                    <asp:Label ID="ConfirmNewPasswordLabel" runat="server" 
                                        AssociatedControlID="ConfirmNewPassword">Confirm New Password</asp:Label>
                                </td>
                                <td style="width: 166px">
                                    <asp:TextBox ID="ConfirmNewPassword" runat="server" TextMode="Password"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="ConfirmNewPasswordRequired" runat="server" 
                                        ControlToValidate="ConfirmNewPassword" 
                                        ErrorMessage="Confirm New Password is required." 
                                        ToolTip="Confirm New Password is required." ValidationGroup="ChangePassword1">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td align="center" colspan="2">
                                    <asp:CompareValidator ID="NewPasswordCompare" runat="server" 
                                        ControlToCompare="NewPassword" ControlToValidate="ConfirmNewPassword" 
                                        Display="Dynamic" 
                                        ErrorMessage="The Confirm New Password must match the New Password entry." 
                                        ValidationGroup="ChangePassword1"></asp:CompareValidator>
                                </td>
                            </tr>
                            <tr>
                                <td align="center" colspan="2" style="color:Red;">
                                    <asp:Literal ID="FailureText" runat="server" EnableViewState="False"></asp:Literal>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">
                                    <asp:Button ID="ChangePasswordPushButton" runat="server" 
                                        CommandName="ChangePassword" Text="Change Password"  Class="btn btn-primary m-buttons"
                                        ValidationGroup="ChangePassword1" />
                                </td>
                                <td style="width: 166px">
                                    <asp:Button ID="CancelPushButton" runat="server" CausesValidation="False" Class="btn btn-secondary m-buttons"
                                        CommandName="Cancel" Text="Cancel" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>--%>
        </ChangePasswordTemplate>



                                </asp:ChangePassword>
                                <asp:Label ID="lblMessage" runat="server" />
                            </div>
                        </div>
                        <div class="row login-footer">
                            <div class="col-12 text-center">
                                <img src="../../Common/images/Firefox-logo.png" alt="Firefox" style="width: 32px; height: 30px; display: none;" />
                                <p>Mozilla Firefox recommended browser.</p>
                            </div>
                            <div class="col-12 text-center">
                                <h3 style="display: none;">
                                    <asp:Label ID="lblBussinesName" runat="server" Text=""></asp:Label></h3>
                                <p>© 2017-2024 California MAP Initiative. All Rights Reserved.</p>
                                <p>The California MAP Initiative is funded by a legislative grant sponsored by <a href="https://a60.asmdc.org/" style="font-weight: bold; text-decoration: underline;" target="_blank">Assembly member Sabrina Cervantes</a> (60th Assembly District) and the <a href="https://latinocaucus.legislature.ca.gov/" style="font-weight: bold; text-decoration: underline;" target="_blank">California Latino Legislative Caucus.</a></p>
                                <%--<p class="text-center"><a href="#">FERPA Compliance</a></p>--%>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <telerik:RadNotification RenderMode="Lightweight" ID="rnMessage" runat="server" Text="" Position="TopCenter" AutoCloseDelay="2000" Width="350" Height="110" Title="Notification" EnableRoundedCorners="false">
            </telerik:RadNotification>
            <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager1" runat="server">
            </telerik:RadWindowManager>
            <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager2" runat="server">
            </telerik:RadWindowManager>
        </telerik:RadAjaxPanel>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
    </form>
    <!-- jQuery -->
    <!-- jQuery -->
    <script src="<%= this.ResolveUrl("~/Common/vendors/jquery/dist/jquery.min.js") %>"></script>
    <!-- Bootstrap -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.0/dist/js/bootstrap.bundle.min.js" integrity="sha384-U1DAWAznBHeqEIlVSCgzq+c9gqGAJn5c/t99JyeKa9xxaYpSvHU5awsuZVVFIhvj" crossorigin="anonymous"></script>
    <!-- Custom Theme Scripts -->
    <script src="<%= this.ResolveUrl("~/Common/js/main.js") %>?ver=<%=DateTime.Now.Ticks.ToString()%>"></script>
    <script>

</script>
</body>
</html>

