<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RequestAccount.aspx.cs" Inherits="ems_app.modules.popups.RequestAccount" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="en">
<head runat="server">
    <title>Request an Account</title>
    <!-- Bootstrap -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.0/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-KyZXEAg3QhqLMpG8r+8fhAXLRk2vvoC2f3B09zVXn8CA5QIVfZOJ3BCsw2P0p/We" crossorigin="anonymous">    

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
            color: #244d95 !important;
        }

        .login_wrapper {
            width: 600px;
        }
   
         /* Ensures that the checkbox and text are aligned on the same line */
        .checkbox-label {
            display: flex; /* Ensures that child elements are on the same line */
            align-items: center;
            font-size: 15px; 
            width: 600px;
            white-space: nowrap; 
        }
        input[disabled], select[disabled] {
            background-color: #7271715b !important; 
            color: white;
            align-items: center;
        }
    </style>
</head>

<body class="login d-flex justify-content-center align-items-center">
    <form id="form1" runat="server">
        <!--<div class="d-flex flex-column">
           -->
                <div class="row login_wrapper text-center">
                    <div class="col-xs-12 text-center" style="color: #FFFFFF; background-color: #31597D;">
                        <h1>Request an Account</h1>
                    </div>
                    <div class="col-xs-12 text-center mt-2">
                        <label class="checkbox-label" style="color: #FFFFFF; background-color: #31597D;">
                            <asp:CheckBox ID="chkFields" runat="server" AutoPostBack="true" OnCheckedChanged="chkEnableTextboxes" 
                                Text="&nbsp; I confirm that I am employed by a college within the California Community College System."></asp:CheckBox>
                        </label> 
                    </div>
                     <div class="new-user">
                        <div class="col-sm-12">
                            <label for="rtFirstName" class="d-flex justify-content-start" style="margin-top: 10px; color: #FFFFFF; background-color: #31597D;">*First Name </label>
                            <asp:TextBox ID="rtFirstName" runat="server" CssClass="form-control" Width="100%" Enabled="false"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="rtFirstName" ErrorMessage="* Required" ValidationGroup="UserData" CssClass="validators" />
                        </div>
                        <div class="col-sm-12">
                            <label for="rtLastName" class="d-flex justify-content-start" style="color: #FFFFFF; background-color: #31597D;">*Last Name </label>
                            <asp:TextBox ID="rtLastName" runat="server" CssClass="form-control" Width="100%" Enabled="false"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="rtLastName" ErrorMessage="* Required" ValidationGroup="UserData" CssClass="validators" />
                        </div>
                        <div class="col-sm-12">
                            <label for="rtbEmail" class="d-flex justify-content-start" style="color: #FFFFFF; background-color: #31597D;">*Institutional Email </label>
                            <asp:TextBox ID="rtbEmail" InputType="Email" TextMode="Email" CssClass="form-control" runat="server" Width="100%" Enabled="false"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="rtbEmail" ErrorMessage="* Required" ValidationGroup="UserData" CssClass="validators" />
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="rtbEmail" ErrorMessage="* Please enter a valid email." ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ValidationGroup="UserData" CssClass="validators" />
                        </div>
                        <div class="col-sm-12">
                            <label for="rbtInstEmail" class="d-flex justify-content-start" style="color: #FFFFFF; background-color: #31597D;">*Verify Email Address</label>
                            <asp:TextBox ID="rbtInstEmail" InputType="Email" TextMode="Email" CssClass="form-control" runat="server" Width="100%" Enabled="false"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="rtbEmail" ErrorMessage="* Required" ValidationGroup="UserData" CssClass="validators" />
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="rbtInstEmail" ErrorMessage="* Please enter a valid email." ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ValidationGroup="UserData" CssClass="validators" />
                        </div>
                        <div class="col-sm-12">
                            <label class="d-flex justify-content-start mt-2" style="color: #FFFFFF; background-color: #31597D;">*College</label>
                            <asp:SqlDataSource ID="sqlColleges" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select * from LookupColleges where collegeid not in ( 4,5,120) order by college "></asp:SqlDataSource>
                            <asp:DropDownList ID="ddlCollege" runat="server" Width="100%" DataSourceID="sqlColleges" DataTextField="College" DataValueField="CollegeID" AppendDataBoundItems="true" Enabled="false">
                                <asp:ListItem Text="Select a College" Value=""></asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="ddlCollege" ErrorMessage="* Required" ValidationGroup="UserData" CssClass="validators" />
                        </div>
                        <div class="col-sm-12">
                            <label class="d-flex justify-content-start mt-2" style="color: #FFFFFF; background-color: #31597D;">College Affiliation</label>
                            <asp:SqlDataSource ID="sqlCollegeAffiliation" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select * from CollegeAffiliation order by description "></asp:SqlDataSource>
                            <asp:DropDownList ID="ddCollegeAffiliation" runat="server" Width="100%" DataSourceID="sqlCollegeAffiliation" DataTextField="description" DataValueField="id" AppendDataBoundItems="true" Enabled="false">
                                <asp:ListItem Text="Select a College Affiliation" Value=""></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-sm-12 text-center">
                            <asp:Label ID="lblUserMessage" runat="server" Visible="false" />
                        </div>
                        <div class="col-sm-12 text-center">
                            <asp:LinkButton runat="server" ID="btnRequestUser" CssClass="btn btn-default submit submit-login" Text="<i class='fa fa-user-plus'></i> Submit" OnClick="btnRequestUser_Click" ValidationGroup="UserData"  />
                            <asp:LinkButton runat="server" ID="btnCancelRequest" CssClass="btn btn-default submit submit-login" CausesValidation="false" Text="<i class='fa fa-times'></i> Cancel" 
                              OnClick="btnCancelUser_Click"
                               OnClientClick="CloseModal(); return false;"/>
                        </div>
                    </div>
                </div>
           <!-- </div>
        </div>-->
    

    <script>
        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow)
                oWindow = window.radWindow;
            else if (window.frameElement && window.frameElement.radWindow)
                oWindow = window.frameElement.radWindow;
            return oWindow;
        }
        function CloseModal() {
            setTimeout(function () {
                GetRadWindow().close();
            }, 0);
        }

        function CloseModalAfterRequest() {
            setTimeout(function () {
                GetRadWindow().close();
            }, 10000);
        }
    </script>
    </form>
</body>
</html>