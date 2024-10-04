<%@ Page Title="" Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="ems_app.modules.security.Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
    <link href="https://cdnjs.cloudflare.com/ajax/libs/intro.js/4.3.0/introjs.min.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="h2">Profile</p>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        .btn {
            display: inline-block !important;
            margin-right: 2px !important;
            border: none !important;
        }

        .btn-primary {
            background-color: #011454 !important;
        }
    </style>
    <asp:SqlDataSource ID="sqlRoles" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [ROLES] ORDER BY [RoleName]"></asp:SqlDataSource>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1">
        <div class="row">
            <div class="col-md-6">
                <div class="panel-heading">
                    <h3 class="panel-title">User Information</h3>
                </div>
                <div class="panel-body">
                    <asp:Panel ID="pnlUser" runat="server" DefaultButton="rbUpdate">
                        <asp:HiddenField ID="hfUserID" runat="server" />
                        <asp:HiddenField ID="hfCryptPwd" runat="server" />
                        <asp:HiddenField ID="hfOnBoarding" runat="server" />
                        <div class="form-group">
                            <label style="font-weight: bold;">Role </label>
                            <telerik:RadComboBox ID="rcbRoles" runat="server" Width="100%" Culture="es-ES" DataSourceID="sqlRoles" DataTextField="RoleName" DataValueField="RoleID" Enabled="false"></telerik:RadComboBox>
                        </div>
                        <div id="firstname_anchor" class="form-group">
                            <label style="font-weight: bold">First Name </label>
                            <telerik:RadTextBox ID="rtFirstName" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
                        <div id="lastname_anchor" class="form-group">
                            <label style="font-weight: bold">Last Name </label>
                            <telerik:RadTextBox ID="rtLastName" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
                        <div id="email_anchor" class="form-group">
                            <label style="font-weight: bold">Email </label>
                            <telerik:RadTextBox ID="rtbEmail" InputType="Email" runat="server" Width="100%"></telerik:RadTextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="rtbEmail" ErrorMessage="* Required Field" ValidationGroup="UserData" CssClass="alert alert-danger" />
                        </div>
                        <div class="form-group">
                            <label style="font-weight: bold">User Name </label>
                            <telerik:RadTextBox ID="rtUserName" runat="server" Width="100%" Enabled="false"></telerik:RadTextBox>
                            <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="rtUserName" ErrorMessage="* Required Field" ValidationGroup="UserData" CssClass="alert alert-danger" />
                        </div>
                        <div id="notification_anchor" class="form-group">
                            <telerik:RadCheckBox ID="rchkAutomaticNotification" AutoPostBack="false" runat="server" CausesValidation="false" Text=" Allow Email Notifications" ToolTip="When this option is checked, MAP will automatically notify workflow members via emai about the course a"></telerik:RadCheckBox>
                        </div>
                        <div class="form-group">
                            <telerik:RadCheckBox ID="rchkWelcome" AutoPostBack="false" runat="server" CausesValidation="false" Text=" Show Self Guided Training tool" ToolTip="When this option is checked, MAP will automatically show Self Guided Training tool"></telerik:RadCheckBox>
                        </div>
                        <h3 class="my-3">Two-Factor Authentication</h3>
                        <div class="form-group">
                            <telerik:RadCheckBox ID="rchkTwoFactorAuthentication" OnCheckedChanged="rchkTwoFactorAuthentication_CheckedChanged" AutoPostBack="true" runat="server" CausesValidation="false" Text=" Enable Two Factor Authentication" ToolTip=""></telerik:RadCheckBox>
                        </div>
                        <div id="divTwoFactorAuthentication" runat="server">
                            <asp:Label ID="lbl2FAMandatory" runat="server" CssClass="text-danger" Visible="false"></asp:Label>
                            <div class="row">
                            <div class="col-4">
                                <div class="form-group">
                                    <telerik:RadRadioButtonList runat="server" ID="rblAutProvider" AutoPostBack="false">
                                        <Items>
                                            <telerik:ButtonListItem Text="Google Autheticator" Value="1" />
                                            <telerik:ButtonListItem Text="Microsoft Authenticator" Value="2" />
                                        </Items>
                                    </telerik:RadRadioButtonList>
                                </div>
                            </div>
                            <div class="col-4">
                                <label>Authentication Code:</label>
                                <telerik:RadLabel ID="rlAuthenticationCode" runat="server" Text="" Font-Bold="true" Font-Size="Large"></telerik:RadLabel>
                            </div>
                            <div class="col-4">
                                <div class="form-group" stye="margin-top:15px !important;">
                                    <label>Status:</label>
                                    <asp:Label ID="lbl2FAStatus" Font-Bold="true" runat="server"></asp:Label>
                                </div>
                                <div class="form-group">
                                    <label>Activation Date:</label>
                                    <asp:Label ID="lbl2FAActivationDate" runat="server"></asp:Label>
                                </div>
                            </div>
                            </div>
                            <asp:Button ID="btnSetup2FA" runat="server" Text="Set Up Two-Factor Authentication" OnClick="btnSetup2FA_Click" Visible="false" CssClass="btn btn-primary" />

                            <asp:Panel ID="div2FAManagement" runat="server" Visible="false">
                                <asp:Panel ID="pnlRegenerateKey" runat="server" CssClass="mt-4">
                                    <p>If you've lost access to your authenticator device or need to set up a new one, you can regenerate your Authentication Code.</p>
                                    <asp:Button ID="btnRegenerateSecret" runat="server" Text="Regenerate Auth Code" OnClick="btnRegenerateSecret_Click" CssClass="btn btn-secondary my-4"  />
                                </asp:Panel>
                                <asp:Panel ID="pnlVerifyNewKey" runat="server" Visible="false">
                                    <h5>New Secret Key Generated</h5>
                                    <p>Scan this QR code with your authenticator app:</p>
                                    <asp:Image ID="imgQRCode" runat="server" />
                                    <p>Or enter this secret key manually:
                                        <asp:Label ID="lblNewSecretKey" runat="server"></asp:Label></p>
                                    <div class="form-group">
                                        <label for="<%= txtVerificationCode.ClientID %>">Enter the verification code from your authenticator app:</label>
                                        <asp:TextBox ID="txtVerificationCode" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <asp:Button ID="btnVerifyNewKey" runat="server" Text="Verify and Activate New Key" OnClick="btnVerifyNewKey_Click" CssClass="btn btn-primary" />
                                    <asp:Label ID="lblVerificationResult" runat="server" Visible="false"></asp:Label>
                                </asp:Panel>
                            </asp:Panel>
                            <div style="display:none;">
                                <asp:Panel ID="pnlBackupCodes" runat="server" Visible="false">
                                    <h3>Backup Codes</h3>
                                    <p>Generate backup codes to use if you lose access to your authenticator device.</p>
                                    <asp:Button ID="btnGenerateBackupCodes" runat="server" Text="Generate Backup Codes" OnClick="btnGenerateBackupCodes_Click" CssClass="btn btn-warning" />
                                    <asp:Label ID="lblBackupCodes" runat="server" Visible="false"></asp:Label>
                                    <p>Store these codes in a safe place. Each code can only be used once.</p>
                                </asp:Panel>
                            </div>
                            <div class="form-group">
                                <asp:Label ID="lblUserMessage" runat="server" />
                            </div>
                        </div>
                        <div id="update_anchor" class="row text-center d-block d-flex justify-content-center" style="padding-top:15px !important;">
                            <telerik:RadButton ID="rbUpdate" OnClick="rbUpdate_Click" CssClass="btn btn-defaul" Width="150px" Primary="true" runat="server" Text="Update"></telerik:RadButton>
                        </div>
                    </asp:Panel>
                </div>
            </div>
            <div class="col-md-6">
                <div class="panel-heading">
                    <h3 class="panel-title">Change Password</h3>
                </div>
                <div class="panel-body change-password">
                    <asp:ChangePassword ID="ChangePassword1" runat="server" TextBoxStyle-CssClass="form-control" CancelButtonStyle-CssClass="btn btn-secondary m-buttons" ChangePasswordButtonStyle-CssClass="btn btn-secondary m-buttons" TitleTextStyle-ForeColor="#ffffff" ChangePasswordTitleText="" OnChangingPassword="ChangePassword1_ChangingPassword"
                        RenderOuterTable="false" NewPasswordRegularExpression="(?=^.{12,25}$)(?=(?:.*?\d){1})(?=.*[a-z])(?=(?:.*?[A-Z]){1})(?=(?:.*?[!@#$%*()_+^&}{:;?.]){1})(?!.*\s)[0-9a-zA-Z!@#$%*()_+^&]*$" NewPasswordRegularExpressionErrorMessage="Invalid password." CancelDestinationPageUrl="~/modules/dashboard/Default.aspx">
                    </asp:ChangePassword>
                    <ul class="d-block alert alert-warning h-25 m-2 list-unstyled" style="font-size: 9px;">
                        <li>Password hints : </li>
                        <li>Must have at least 12 characters and a maximum of 25 characters</li>
                        <li>At least 1 special characters.</li>
                        <li>At least 1 digit</li>
                        <li>At least 1 upper case character</li>
                    </ul>
                    <asp:Label ID="lblMessage" runat="server" />

                </div>
            </div>
        </div>
    </telerik:RadAjaxPanel>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
    <script src="https://cdnjs.cloudflare.com/ajax/libs/intro.js/4.3.0/intro.min.js" type="text/javascript"></script>
    <script src="../../Common/js/onboarding/Profile.js" type="text/javascript"></script>
    <script type="text/javascript">
        let onBoarding = document.getElementById('<%= hfOnBoarding.ClientID %>').value
        if (onBoarding == "True") {
            ShowOnboarding();
        }
    </script>
</asp:Content>
