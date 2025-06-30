<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ems_app.modules.users.Login" %>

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
        .login-failure {
            color: red;
            font-weight: bold;
        }

        .validators {
            margin: 0px;
            padding: 0px;
            float: right;
            color: #ff0000;
        }

        .RadPanelBar_Material, .RadPanelBar .rpLast .rpRootLink, .RadPanelBar .rpLast .rpHeaderTemplate {
            background-color: transparent !important;
            border: none !important;
            color: #ffffff !important;
        }
        .RadPanelBar_Material .rpSelected .rpExpandHandle {
            color: #ffffff !important;
        }
    </style>
</head>

<body class="login d-flex justify-content-center align-items-start">
    <form id="form1" runat="server">
      <telerik:RadWindowManager ID="RadWindowManager2" runat="server">
            <Windows>
              <telerik:RadWindow RenderMode="Lightweight" ID="modalMultipleAccount" runat="server" Title="Notice" Width="550px" Height="230px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
                  <ContentTemplate>
                      <div class="row">
                          <div class="col" style="text-align: center">
                              <p>
                                  <h5>There are multiple accounts linked to this email address.</h5>
                                  <br />
                                   <h5>Please provide your username or click <strong>"Forgot username or password?"</strong> to recover it.</h5>
                              </p>
                          </div>
                      </div>
                  </ContentTemplate>
              </telerik:RadWindow>
             </Windows>
        </telerik:RadWindowManager>

        <div id="contenedorBackup" style="display:none;">
            <div style="text-align:center; padding: 20px; color: black;">
                <h5>There are multiple accounts linked to this email address.</h5>
                <p>Please provide your username or click "Forgot username or password?" to recover it.</p>
            </div>
        </div>

        <asp:HiddenField ID="swShowDialog" runat="server" ClientIDMode="Static" />
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server"></telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1" CssClass="fitContent">
          <telerik:RadWindowManager ID="RadWindowManager1" runat="server" EnableViewState="false" Modal="false" Left="500px" Top="50px"> </telerik:RadWindowManager>
            <div class="d-flex flex-column">
                <div class="logo d-flex justify-content-center">
                    <a href="https://map.rccd.edu/">
                       <img src="../../Common/images/MAP-Logo-White-Transparent.png" title="MAP articulates college courses with ACE military credit recommendations and allows colleges to reach out to regional veterans, offering up to one year of credit in programs leading to high wage jobs and transfer." width="250" style="padding-top: 80px;" />
                    </a>
                </div>
                <div class="map">
                    <div class="login-app-site-description" style="display: none;">
                        MAP articulates college courses with ACE military credit recommendations and allows colleges to reach out to regional veterans, offering up to one year of credit in programs leading to high wage jobs and transfer.
                    </div>

                </div>
                <div class="login_wrapper text-center">
                    <h3 class="d-flex justify-content-start mt-3">
                        <!--<asp:Label ID="lblAppName" runat="server" Text=""></asp:Label>-->
                    </h3>
                    <!--<div class="separator"></div>-->
                    <br />
                    <telerik:RadNotification RenderMode="Lightweight" ID="rnSystemNotification" ClientIDMode="Static" runat="server" Text="System Maintenance is scheduled for Sunday January 7, 2024 04:00PM PST" Position="Center" AutoCloseDelay="0" Width="450" Height="220" Title="System Maintenance Notice" EnableRoundedCorners="true" Visible="false">
                        <ContentTemplate>
                            <div class="text-center m-3">
                                <p>
                                    Notice: The Mapping Articulated Pathways Production Site will be disabled Starting on January 7th, 2024 4:00PM PST. 
                                </p>
                               <%-- <p>Please contact support <a style="color: #000;" href="mailto: mappingarticulatedpathways.org">mapadmin@mappingarticulatedpathways.org</a> if you wish to maintain your Training Site data.</p>--%>

                                <p>
                                    <asp:LinkButton runat="server" ID="lnkDontShow" ClientIDMode="Static" CausesValidation="false" Text="Do not show this message again." CssClass="btn btn-light" />
                                </p>

                                <%--                        <p style="color:red;">
                           Sunday,  April 10 2022 from 06:00AM - 6:30AM PST.
                        </p>
                        <p>
                            During this period, you will experience connectivity issues.
                        </p>
                        <p>
                            We apologize for this inconvenience and appreciate your patience during this maintenance window.
                        </p>--%>
                            </div>
                        </ContentTemplate>
                    </telerik:RadNotification>
                    <telerik:RadNotification RenderMode="Lightweight" ID="rnDisableTrainning" runat="server" Text="" Position="Center" AutoCloseDelay="0" Width="400" Height="230" Title="System Maintenance Notice" EnableRoundedCorners="true" Visible="false">
                        <ContentTemplate>
                            <div class="text-center">
                                <p>
                                    Notice: The MAP Training Site will be disabled starting on January 1, 2023. Please contact support (link - mapadmin@mappingarticulatedpathways.org) if you wish to maintain your Training Site data.
                                </p>
                                <telerik:RadButton ID="rbDismiss" runat="server" Text="Do not show this message again"></telerik:RadButton>
                            </div>
                        </ContentTemplate>
                    </telerik:RadNotification>
                    <div>
                        <asp:Panel ID="panelLogin" runat="server" DefaultButton="Login1$Login" CssClass="d-flex justify-content-center">
                            <asp:Login ID="Login1" runat="server" OnAuthenticate="Login1_Authenticate" TitleText="" DisplayRememberMe="false" LoginButtonType="Button" UserNameLabelText="User : " LoginButtonStyle-Width="100%" FailureTextStyle-CssClass="alert alert-warning" Width="250px" LabelStyle-Width="70px">
                                <LayoutTemplate>
                                    <div>
                                        <h3 class=" d-flex justify-content-start">Login</h3>
                                        <br />
                                        <div class="mb-3">
                                            <label for="Login1_UserName" class="form-label d-flex justify-content-start" style="color: #FFFFFF; background-color: #31597D;">Email or username:</label>
                                            <asp:TextBox ID="UserName" CssClass="form-control" runat="server" placeholder="Email or username" BackColor="LightYellow"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" CssClass="validators" ControlToValidate="UserName" Text="*"></asp:RequiredFieldValidator>
                                        </div>
                                        <div class="mb-3">
                                            <label for="exampleInputPassword1" class="form-label d-flex justify-content-start">Password:</label>
                                            <asp:TextBox ID="Password" CssClass="form-control" runat="server" TextMode="Password" placeholder="Password" BackColor="LightYellow"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" CssClass="validators" ControlToValidate="Password" Text="*"></asp:RequiredFieldValidator>
                                        </div>
                                        <div class="mb-3">
                                            <asp:Button ID="Login" CommandName="Login" runat="server" CssClass="btn btn-default submit submit-login" Text="Login"></asp:Button>
                                        </div>
                                        <div class="mb-3">
                                            <asp:Label ID="FailureText" CssClass="login-failure" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                </LayoutTemplate>
                            </asp:Login>
                          </asp:Panel>
                    </div>
                    <div class="clearfix"></div>
                    <div class="row">
                        <div class="col-md-6">
                            <br />
                            <asp:LinkButton runat="server" ID="btnForgotPassword" CausesValidation="false" Text="Forgot username or password?" OnClick="btnForgotPassword_Click" />
                        </div>
                        <div class="col-md-6">
                            <br />
                            <asp:LinkButton runat="server" ID="btnNewUser" CausesValidation="false" Text="Request an Account" OnClick="btnNewUser_Click" />
                        </div>
                    </div>
                    <br />
                    <div class="new-user" id="divForgotPassword" runat="server">
                        <div class="col-md-12">
                            <h2>Recover your password</h2>
                        </div>
                        <div class="col-md-12">
                            We can help you recover your username or password. Enter your email and you will receive instructions.
                        </div>
                        <asp:Panel ID="pnlLogin" runat="server" DefaultButton="btnSend">
                            <div class="col-md-12">
                                <label for="rtbUsername" class="form-label d-flex justify-content-start" style="color: #FFFFFF; background-color: #31597D;">Email:</label>
                                <asp:TextBox runat="server" ID="rtbUsername" CssClass="form-control" Width="100%"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="rtbUsername" ErrorMessage="* Required" ValidationGroup="ValidateForgotPassword" CssClass="validators" />
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="rtbUsername" ErrorMessage="* Please enter a valid email." ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ValidationGroup="ValidateForgotPassword" CssClass="validators" />
                                <asp:Label ID="lblRememberPassword" runat="server" Visible="false"></asp:Label>
                                <br />
                            </div>
                            <div class="col-md-12">
                                <asp:LinkButton runat="server" ID="btnSend" CssClass="btn btn-default submit submit-login" Text="<i class='fa fa-paper-plane'></i> Send" OnClick="btnSend_Click" ValidationGroup="ValidateForgotPassword" />
                                <asp:LinkButton runat="server" ID="btnCancel" CssClass="btn btn-default submit submit-login" CausesValidation="false" Text="<i class='fa fa-times'></i> Cancel" OnClick="btnCancel_Click" />
                            </div>
                        </asp:Panel>
                    </div>

                    <div class="clearfix"></div>

                    <div class="row login-footer">
                        <div class="col-12 text-center">
                            <img src="../../Common/images/Firefox-logo.png" alt="Firefox" style="width: 32px; height: 30px; display: none;" />
                            <p>Mozilla Firefox recommended browser.</p>
                        </div>
                        <div class="col-12 text-center">
                            <h3 style="display: none;">
                                <asp:Label ID="lblBussinesName" runat="server" Text=""></asp:Label></h3>
                            <p>© 2017-2025 California MAP Initiative. All Rights Reserved.</p>
                            <div style="width: 590px; margin: 0 auto;">    
                                <div class="d-flex flex-column">
                                    <p>MAP Initiative technology, training, and support services are provided at no cost to colleges and are made possible by the:<br />
                                        California Community College <a href="https://www.cccco.edu/About-Us/Vision-2030/vision-2030-demonstration-projects/common-cloud-data-platform" target="_blank">Chancellor’s Office</a><br />
                                        <a href="https://sd31.senate.ca.gov/" target="_blank">and funding sponsored by Senator Sabrina Cervantes</a>, District 31, and The <a href="https://latinocaucus.legislature.ca.gov/" target="_blank">California Latino Legislative Caucus</a> (Prop 98 Appropriations)<br />
                                        U.S. Representative <a href="https://calvert.house.gov/" target="_blank">Ken Calvert</a>, 41st District (2023 FIPSE grant)<br />
                                        Support from the <a href="https://rccd.edu/index.html" target="_blank">Riverside Community College District</a> and <a href="https://www.norcocollege.edu/index.html" target="_blank">Norco College</a><br />
                                        Collaboration of the <a href="https://www.asccc.org/" target="_blank">Academic Senate of the California Community Colleges</a></p>
                                </div>
                                <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbSecurityStatement" Width="100%" CssClass="mb-2">
                                    <Items>
                                        <telerik:RadPanelItem Text="Security Statement" Expanded="false" EnableTheming="false" ToolTip="Click here to collapse/expand this area">
                                            <HeaderTemplate>
                                                <div class="d-flex justify-content-between align-items-center">
                                                    <div class="col-11 text-center" style="font-weight: bold;">
                                                        Security Statement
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
                                                    <p style="text-align: left;">We are dedicated to safeguarding the information within our systems by adhering to industry best practices and guidelines, including those set by the National Institute of Standards and Technology (NIST) and the Center for Internet Security. Our security measures encompass robust encryption protocols, continuous monitoring, and regular assessments (the latest of which was conducted by an independent agency in 2024) to ensure the integrity, confidentiality, and availability of our data. We are committed to maintaining the highest level of security to protect against emerging threats and ensure the safety of  the institutions' and their students' information.</p>
                                                </div>
                                            </ContentTemplate>
                                        </telerik:RadPanelItem>
                                    </Items>
                                </telerik:RadPanelBar>
                                <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbMyNotifications" Width="100%" CssClass="mb-2">
                                    <Items>
                                        <telerik:RadPanelItem Text="My Notifications" Expanded="false" EnableTheming="false" ToolTip="Click here to collapse/expand this area">
                                            <HeaderTemplate>
                                                <div class="d-flex justify-content-between align-items-center">
                                                    <div class="col-11 text-center" style="font-weight: bold;">
                                                        FERPA Compliance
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
                                                    <p style="text-align: left;">The MAP platform is hosted in a secure FERPA-compliant, Microsoft Azure cloud environment, and the following best practices for data governance are in place:</p>
                                                    <ul style="text-align: left;">
                                                        <li>Security protocols are utilized, and MAP SSL certificate and data encryption routines protect all student personal identifiable information (PII).</li>
                                                        <li>The Server Firewall has been configured to secure both the QA Training and Production platforms; database and network security access have been configured.</li>
                                                        <li>MAP Administrator and Ambassador accounts have been configured to give or restrict access to the platform.</li>
                                                        <li>A security governance framework is in place to ensure that procedural, personnel, physical, and technical controls remain effective through the platform's lifetime and in response to changes in threat and technology developments.</li>
                                                        <li>The MAP platform uses the Microsoft Azure Antimalware, which runs in real-time and provides protection that helps prevent, identify, and remove viruses, spyware, and other malicious software.</li>
                                                        <li>MAP has embedded a security validation routine that alerts users when they are accessing copies of student documentation containing personal identifying information.</li>
                                                    </ul>
                                                </div>
                                            </ContentTemplate>
                                        </telerik:RadPanelItem>
                                    </Items>
                                </telerik:RadPanelBar>
                                                                <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbPrivacyNotice" Width="100%" CssClass="mb-2">
                                    <Items>
                                        <telerik:RadPanelItem Text="MAP Privacy Notice" Expanded="false" EnableTheming="false" ToolTip="Click here to collapse/expand this area">
                                            <HeaderTemplate>
                                                <div class="d-flex justify-content-between align-items-center">
                                                    <div class="col-11 text-center" style="font-weight: bold;">
                                                        Privacy Notice
                                                    </div>
                                                    <div class="col-1">
                                                        <a class="rpExpandable">
                                                            <span class="rpExpandHandle"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                                                        </a>
                                                    </div>
                                                </div>
                                            </HeaderTemplate>
                                            <ContentTemplate>
                                                <div style="padding: 10px;overflow-y:auto;height:300px;">
													<p style="text-align: left;">Mapping Articulated Pathways (MAP)</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">Last Updated: 02/28/2025</p>
													<p style="text-align: left;">INTRODUCTION</p>
													<p style="text-align: left;">This Privacy Notice explains how ITPI ("We","Us") collects, uses, shares, and protects personal data when you use our Azure-hosted application Mapping Articulated Pathways ("The Application"). We are committed to protecting your privacy and handling your data in an open and transparent manner.</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">INFORMATION WE COLLECT</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">Information You Provide to Us</p>
													<ul style="text-align: left;">
														<li>Account information (name, email address, contact details).</li>
														<li>Profile and role information you choose to add to your account.</li>
														<li>Content and data you upload, provide, or create while using the Application.</li>
														<li>Communication data when you contact our support team.</li>
													</ul>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">Information We Collect Automatically</p>
													<p style="text-align: left;"></p>
													<ul style="text-align: left;">
														<li>Usage data (features accessed, buttons clicked, actions taken).</li>
														<li>Log data (IP address, browser type, device information).</li>
														<li>Performance data (crash reports, load times).</li>
														<li>Session variables and similar tracking technologies.</li>
													</ul>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">HOW WE USE YOUR INFORMATION</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">We use your personal data for the following purposes:</p>
													<ul style="text-align: left;">
														<li>Providing and maintaining the Application and its functionalities.</li>
														<li>Improving and optimizing the Application's performance and user experience.</li>
														<li>Detecting and preventing security incidents and protecting against malicious activities.</li>
														<li>Communicating with you about the Application, including updates and support.</li>
														<li>Complying with legal obligations and enforcing our terms.</li>
													</ul>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">DATA STORAGE AND RETENTION</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">Azure Data Centers:</p>
													<p style="text-align: left;">Your data is stored in Microsoft Azure data centers located in "West US and East US".</p>
													<p style="text-align: left;">Data Retention:</p>
													<p style="text-align: left;">We retain your personal data for as long as necessary to fulfill the purposes described in this notice, unless a longer retention period is required by law. When data is no longer needed, it is securely deleted or anonymized.</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">DATA SHARING AND DISCLOSURE</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">We may share your information with:</p>
													<ul style="text-align: left;">
														<li>Microsoft as our cloud service provider (subject to appropriate safeguards).</li>
														<li>Third-party service providers who help us operate our Application (e.g., analytics, customer support).</li>
														<li>Law enforcement agencies or other public authorities when required by law.</li>
													</ul>
													<p style="text-align: left;">We do not sell your personal data to third parties.</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">INTERNATIONAL DATA TRANSFERS</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">We do not transfer your personal data outside USA or the regions where our Azure data centers are located, we implement appropriate safeguards in accordance with applicable data protection laws, including:</p>
													<ul style="text-align: left;">
														<li>Standard Contractual Clauses approved by the state of California.</li>
														<li>Data Transfer Impact Assessments.</li>
														<li>Additional technical and organizational measures as necessary.</li>
													</ul>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">YOUR PRIVACY RIGHTS</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">Depending on your location, you may have the following rights regarding your personal data:</p>
													<ul style="text-align: left;">
														<li>Access and obtain a copy of your data.</li>
														<li>Correct inaccurate data.</li>
														<li>Delete your personal data.</li>
														<li>Data portability (receive your data n a structured, commonly used format).</li>
														<li>Withdraw consent (where processing is based on consent).</li>
														<li>Exercise such other rights and choices as may be afforded to you under applicable US state privacy laws and regulations.</li>
													</ul>
													<p style="text-align: left;">To exercise these rights, please contact us using the details provided in the Contact Us Section.</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">DATA SECURITY</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">The security, integrity, and confidentiality of your data are extremely important to us. We have implemented technical, administrative, and physical security measures that are designed to protect your information from unauthorized access, disclosure, use, and modification. We regularly review our security procedures to consider appropriate new technology and methods, including:</p>
													<ul style="text-align: left;">
														<li>Encryption of data in transit and at rest.</li>
														<li>Access controls and authentication mechanisms.</li>
														<li>Regular security assessments and audits.</li>
														<li>Microsoft Azure's comprehensive security controls.</li>
														<li>Withdraw consent (where processing is based on consent).</li>
														<li>Staff training on data protection and security.</li>
													</ul>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">CHILDREN'S PRIVACY</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">The Application is not intended for use by children under the age of 16. We do not knowingly collect personal data from children.</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">CHANGES TO THIS PRIVACY NOTICE</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">We may update this Privacy Notice periodically to reflect changes in our practices or legal requirements. We will notify you of any material changes through the Application or via email.</p>
													<p style="text-align: left;"></p> 
													<p style="text-align: left;">AZURE-SPECIFIC PRIVACY INFORMATION</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">Microsoft as a Data Processor.</p>
													<p style="text-align: left;">Microsoft acts as a data processor for any personal data processed through our Azure-hosted Application. For information about Microsoft's data processing activities and compliance commitments, please visit Microsoft's Trust Center(https://www.microsoft.com/en-us/trust-center).</p>
													<p style="text-align: left;">Azure Monitoring and Diagnostics.</p>
													<p style="text-align: left;">The Application uses Azure monitoring and diagnostic services to maintain performance and security. These services collect technical data about the Application's operation that may include limited personal data such as IP addresses>.</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">CONTACT US</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">If you have questions or concerns about this Privacy Notice or our privacy practices, please contact:</p>
													<p style="text-align: left;">Data Protection Contact:</p>
													<p style="text-align: left;">Alex Campos</p>
													<p style="text-align: left;">ITPI - Chief Technology Officer.</p>
													<p style="text-align: left;">Email: alex.campos@theinfotechpartners.com</p>
													<p style="text-align: left;">Address: PO Box 292 </p>
													<p style="text-align: left;">Highland, CA 92346</p>
													<p style="text-align: left;"></p>
													<p style="text-align: left;">MAP Project Manager:</p>
													<p style="text-align: left;">Calvin Gloria</p>
													<p style="text-align: left;">Veterans Resource Center</p>
													<p style="text-align: left;">Email: Calvin.Gloria@norcocollege.edu</p>
													<p style="text-align: left;">Address: 2001 Third Street</p>
													<p style="text-align: left;">Norco, CA 92860</p>
                                                </div>
                                            </ContentTemplate>
                                        </telerik:RadPanelItem>
                                    </Items>
                                </telerik:RadPanelBar>
                                                                <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbTOS" Width="100%" CssClass="mb-2">
                                    <Items>
                                        <telerik:RadPanelItem Text="MAP Terms of Service" Expanded="false" EnableTheming="false" ToolTip="Click here to collapse/expand this area">
                                            <HeaderTemplate>
                                                <div class="d-flex justify-content-between align-items-center">
                                                    <div class="col-11 text-center" style="font-weight: bold;">
                                                        Terms of Service
                                                    </div>
                                                    <div class="col-1">
                                                        <a class="rpExpandable">
                                                            <span class="rpExpandHandle"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                                                        </a>
                                                    </div>
                                                </div>
                                            </HeaderTemplate>
                                            <ContentTemplate>
                                                <div>
                                                    <p>
                                                      Welcome to the Mapping Articulated Pathways (MAP) Platform, a system developed and administered to support Credit for Prior Learning (CPL) across the California Community Colleges. By accessing or using the MAP Platform, you agree to be bound by the following Terms of Service. If you do not agree with any part of these terms, you may not access or use the platform.
                                                    </p>

                                                    <section>
                                                      <h3>1. Purpose</h3>
                                                      <p>
                                                        The MAP Platform facilitates the evaluation and documentation of prior learning for the purpose of awarding college credit. It enables faculty, staff, and authorized administrators to manage CPL articulations, student submissions, and approval workflows in a secure, compliant environment.
                                                      </p>
                                                    </section>

                                                    <section>
                                                      <h3>2. Authorized Use</h3>
                                                      <p>Use of the MAP Platform is restricted to:</p>
                                                      <ul class="list-disc pl-6">
                                                        <li>Authorized personnel from participating California Community Colleges</li>
                                                        <li>Individuals with legitimate educational interests as defined by FERPA</li>
                                                        <li>Platform administrators and contracted service providers supporting MAP operations</li>
                                                      </ul>
                                                      <p>Users agree to access only data and features relevant to their institutional roles and responsibilities.</p>
                                                    </section>

                                                    <section>
                                                      <h3>3. Data Collection and Use</h3>
                                                      <p>MAP collects or receives from users the following categories of information, including but not limited to:</p>
                                                      <ul class="list-disc pl-6">
                                                        <li>Student Data: Name, date of birth, email, phone number, student ID, academic history, CPL requests, Credit by Exam/Portfolio Review scores, supporting documentation (e.g., military transcripts, certificates), etc.</li>
                                                        <li>System Data: Log activity, approval records, audit trails</li>
                                                      </ul>
                                                      <p>All data is used solely for CPL-related purposes by you and your institution&apos;s authorized users. In the case of Student Data, it is provided either by you, your institutional users, or by the students themselves. Data may not be used for any commercial, unrelated academic, or non-authorized research activities. Data will never be shared or changed by the MAP team or contracted service providers supporting MAP operations without express consent from your institution&apos;s authorized user(s).</p>
                                                      <p>MAP document parsing routines make every effort to redact personally identifiable information (PII) from uploaded documents but cannot guarantee complete redaction. Institutions and their users are solely responsible for managing user access and ensuring appropriate handling of PII in accordance with FERPA and applicable privacy regulations. By uploading documents to MAP, institutions acknowledge their responsibility for securing and managing any sensitive information contained within those documents.</p>
                                                      <p>MAP implements administrative, technical, and physical safeguards designed to protect data from unauthorized access, disclosure, or misuse. Data retention and deletion policies are governed by institutional agreements and applicable law.</p>
                                                    </section>

                                                    <section>
                                                      <h3>4. Privacy and FERPA Compliance</h3>
                                                      <p>The MAP Platform complies with the Family Educational Rights and Privacy Act (FERPA) and applicable California law. Key privacy provisions include:</p>
                                                      <ul class="list-disc pl-6">
                                                        <li>Role-based access limited to authorized users</li>
                                                        <li>Encryption of all personally identifiable information (PII) in transit and at rest</li>
                                                        <li>Student rights to review, correct, or withdraw their data via their home institution</li>
                                                        <li>Consent verification for student-submitted materials</li>
                                                        <li>No redisclosure of student data without explicit authorization</li>
                                                      </ul>
                                                    </section>

                                                    <section>
                                                      <h3>5. Access Controls and Confidentiality</h3>
                                                      <p>Data access is restricted to:</p>
                                                      <ul class="list-disc pl-6">
                                                        <li>Authorized MAP team members and designated service providers</li>
                                                        <li>Authorized personnel at participating colleges, with access limited to their own students&apos; data</li>
                                                      </ul>
                                                      <p>All users agree to maintain strict confidentiality and follow institutional and system-level policies for safeguarding student records. Accessing or disclosing any data without proper authorization is strictly prohibited.</p>
                                                    </section>

                                                    <section>
                                                      <h3>6. Security Practices</h3>
                                                      <p>MAP&apos;s technical infrastructure and policies align with leading industry frameworks, including the Center for Internet Security (CIS) Controls v8.1 and Microsoft Azure Cloud Security Framework.</p>
                                                      <p>Security features include:</p>
                                                      <ul class="list-disc pl-6">
                                                        <li>Real-time threat monitoring</li>
                                                        <li>Secure coding practices</li>
                                                        <li>Regular vulnerability scans and penetration testing</li>
                                                        <li>Multi-factor authentication (2FA)</li>
                                                        <li>Enforced separation between MAP data and unrelated systems</li>
                                                      </ul>
                                                    </section>



           
            <section>
              <h3>7. Data Retention and Disposal</h3>
              <p>Student data is retained only for as long as necessary to support CPL processing, compliance, and reporting. Secure data disposal practices are followed when data is no longer needed, in accordance with regulatory and institutional retention schedules. Your institution&apos;s data is solely yours and can be updated or removed by you and your institution&apos;s authorized users at any time.</p>
            </section>

            <section>
              <h3>8. Incident Response and Breach Notification</h3>
              <p>In the event of a suspected data breach, MAP administrators will:</p>
              <ul class="list-disc pl-6">
                <li>Notify affected parties within 24 hours</li>
                <li>Cooperate fully with institutional and system-level incident response teams</li>
                <li>Take immediate action to mitigate risk and prevent recurrence</li>
              </ul>
            </section>

            <section>
              <h3>9. Audit and Oversight</h3>
              <p>The MAP Platform maintains detailed audit logs of access and activity to ensure accountability. Participating institutions and system administrators may review these logs for compliance purposes. Platform usage is subject to periodic reviews and quality assurance evaluations.</p>
            </section>

            <section>
              <h3>10. Termination of Use</h3>
              <p>Accounts may be suspended or terminated if a user is found in violation of these Terms, misuses student data, or attempts unauthorized access.</p>
            </section>

            <section>
              <h3>11. Limitation of Liability</h3>
              <p>The MAP Platform is provided &quot;as is.&quot; Neither the platform administrators nor affiliated service providers will be held liable for indirect, incidental, or consequential damages arising from use or inability to use the platform, except where required by law.</p>
            </section>

            <section>
              <h3>12. Modifications</h3>
              <p>These Terms may be updated periodically to reflect changes in law, policy, or platform capabilities. Continued use of the platform after an update constitutes acceptance of the revised terms.</p>
            </section>

            <section>
              <h3>13. Contact</h3>
              <p>For questions or concerns about these Terms or your access to the MAP Platform, contact: map@rccd.edu, www.map.rccd.edu</p>
            </section>
          </div>
                                            </ContentTemplate>
                                        </telerik:RadPanelItem>
                                    </Items>
                                </telerik:RadPanelBar>
                            </div>
                        </div>
                    </div>
                </div>

            </div>
        </telerik:RadAjaxPanel>
 

     <script>

         function openModalMultipleAccount() {
             var win = $find("modalMultipleAccount");
             if (win) {
                 console.log("RadWindow encontrado");
                 win.show();

                 var content = win.get_contentElement();
                 console.log("Contenido:", content.innerHTML);
             } else {
                 console.error("RadWindow NO encontrado");
             }
         }

         function cleanPage() {
             document.addEventListener("DOMContentLoaded", function () {
                 const headings = document.querySelectorAll("h1");
                 const labels = document.querySelectorAll("label[for='Login1_UserName']");
                 const label = document.querySelector("label[for='Login1_Password']");
                 const link = document.getElementById("btnForgotPassword");
                 const btnNewUser = document.getElementById("btnNewUser");
                 const input = document.querySelector('.rwStatusBar input[type="text"], .rwStatusBar input');
                 if (btnNewUser) {
                     btnNewUser.style.color = "#FFFFFF";
                     btnNewUser.style.backgroundColor = "#31597D";
                 }

                 if (link) {
                     link.style.color = "#FFFFFF";
                     link.style.backgroundColor = "#31597D";
                 }

                 if (label) {
                     label.style.color = "#FFFFFF";
                     label.style.backgroundColor = "#31597D";
                 }

                 headings.forEach(h3 => {
                     const text = h3.textContent.trim().toLowerCase();
                     if (text === "login") {
                         h3.style.color = "#FFFFFF";
                         h3.style.backgroundColor = "#31597D";
                     }
                 });
                 labels.forEach(label => {
                     label.style.color = "#FFFFFF";
                     label.style.backgroundColor = "#31597D";
                 });

             });
         }
     </script>


   </form>
   <!-- jQuery -->
   <script src="/Common/vendors/jquery/dist/jquery.min.js"></script>
   <!-- Bootstrap -->
   <script src="/Common/vendors/bootstrap/dist/js/bootstrap.min.js"></script>


    <script type="text/javascript">

        //$(function () {
        //    let dsh = getCookie("dialogShown");
        //    alert(dsh);
        //    if (dsh != null)
        //    {
        //        if (dsh == "false") {
        //            $('#rnSystemNotification_popup').hide();
        //        } else {
        //            let domainName = window.location.hostname;
        //            var trainingHost = "maptrainingplatform.azurewebsites.net";
        //            //var trainingHost = "localhost";
        //            if (domainName == trainingHost) {
        //                $('#rnSystemNotification_popup').show();
        //            } else {
        //                $('#rnSystemNotification_popup').hide();
        //            }
        //        }
        //    }


        //    $("#lnkDontShow").click(function () {
        //        document.cookie = "dialogShown=false";
        //        location.reload();
        //    });
        //});

        function getCookie(cname) {
            let name = cname + "=";
            let decodedCookie = decodeURIComponent(document.cookie);
            let ca = decodedCookie.split(';');
            for (let i = 0; i < ca.length; i++) {
                let c = ca[i];
                while (c.charAt(0) == ' ') {
                    c = c.substring(1);
                }
                if (c.indexOf(name) == 0) {
                    return c.substring(name.length, c.length);
                }
            }
            return "";
        }

     </script>
     <!-- Loading handler -->
<script>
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
    <!-- End of Loading handler -->
    <!-- Start of HubSpot Embed Code -->
  <script type="text/javascript" id="hs-script-loader" async defer src="//js-na2.hs-scripts.com/242161468.js"></script>
  <!-- End of HubSpot Embed Code -->
</body>
</html>

