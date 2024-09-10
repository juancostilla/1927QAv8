<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RequestAccount.aspx.cs" Inherits="ems_app.modules.popups.RequestAccount" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Request an Account</title>
    <!-- Bootstrap -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.0/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-KyZXEAg3QhqLMpG8r+8fhAXLRk2vvoC2f3B09zVXn8CA5QIVfZOJ3BCsw2P0p/We" crossorigin="anonymous">    

    <!-- Custom Theme Style -->
    <link href="/Common/build/css/custom.css" rel="stylesheet">
    <style type="text/css">
        body {
            font-family: Arial, sans-serif;
            background: linear-gradient(to bottom, #8890ab, #b0b8cb);
            color: #000000;
            text-align: center;
/*            padding: 50px;*/
        }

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
        form {
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0px 0px 10px rgba(0, 0, 0, 0.1);
            display: inline-block;
            text-align: left;
        }

        h2 {
            font-size: 28px;
            color: #192157;
            font-weight: bold;
        }

        .btn-cancel-request {
            background-color: #434542;
            color: white;
        }

        .note-text {
            color: #404053; 
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="row">
            <div class="col-md-12 text-center">
                <h2>Request an account</h2>
            </div>
            <div class="col-md-12 text-center note-text">
                <h6>Note: Employment with a California Community <br /> College is required</h6>
            </div>
            <div class="col-md-12">
                <label class="d-flex justify-content-start" style="margin-top: 10px;">*First Name </label>
                <asp:TextBox ID="rtFirstName" runat="server" CssClass="form-control" Width="100%"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="rtFirstName" ErrorMessage="* Required" ValidationGroup="UserData" CssClass="validators" />
            </div>
            <div class="col-md-12">
                <label class="d-flex justify-content-start">*Last Name </label>
                <asp:TextBox ID="rtLastName" runat="server" CssClass="form-control" Width="100%"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="rtLastName" ErrorMessage="* Required" ValidationGroup="UserData" CssClass="validators" />
            </div>
            <div class="col-md-12">
                <label class="d-flex justify-content-start">*Institutional email </label>
                <asp:TextBox ID="rtbEmail" InputType="Email" TextMode="Email" CssClass="form-control" runat="server" Width="100%"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="rtbEmail" ErrorMessage="* Required" ValidationGroup="UserData" CssClass="validators" />
                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="rtbEmail" ErrorMessage="* Please enter a valid email." ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ValidationGroup="UserData" CssClass="validators" />
            </div>
            <div class="col-md-12">
                <label class="d-flex justify-content-start">*Verify email address</label>
                <asp:TextBox ID="rbtInstEmail" InputType="Email" TextMode="Email" CssClass="form-control" runat="server" Width="100%"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="rtbEmail" ErrorMessage="* Required" ValidationGroup="UserData" CssClass="validators" />
                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="rbtInstEmail" ErrorMessage="* Please enter a valid email." ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ValidationGroup="UserData" CssClass="validators" />
            </div>
            <div class="col-md-12">
                <label class="d-flex justify-content-start" style="margin-top: 10px;">*College </label>
                <asp:SqlDataSource ID="sqlColleges" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select * from LookupColleges where collegeid not in ( 4,5,120,63) order by college "></asp:SqlDataSource>
                <asp:DropDownList ID="ddlCollege" runat="server" Width="100%" DataSourceID="sqlColleges" DataTextField="College" DataValueField="CollegeID" AppendDataBoundItems="true">
                    <asp:ListItem Text="Select a College" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="ddlCollege" ErrorMessage="* Required" ValidationGroup="UserData" CssClass="validators" />
            </div>

            <div class="col-md-12">
                <label class="d-flex justify-content-start" style="margin-top: 10px;">College Afiliation</label>
                <asp:SqlDataSource ID="sqlCollegeAffiliation" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select * from CollegeAffiliation order by description "></asp:SqlDataSource>
                <asp:DropDownList ID="ddCollegeAfiliation" runat="server" Width="100%" DataSourceID="sqlCollegeAffiliation" DataTextField="description" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="Select a College Afiliation" Value=""></asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="col-md-12 text-center">
                <asp:Label ID="lblUserMessage" runat="server" Visible="false" />
            </div>
            <div class="col-md-12 text-center">
                <asp:LinkButton runat="server" ID="btnRequestUser" CssClass="btn btn-default submit submit-login" Text="Submit" OnClick="btnRequestUser_Click" ValidationGroup="UserData" />
                <asp:LinkButton runat="server" ID="LinkButton1" CssClass="btn btn-default submit btn-cancel-request" CausesValidation="false" Text="Cancel" 
                  OnClick="btnCancelUser_Click"
                   OnClientClick="CloseModal(); return false;"/>
            </div>
        </div>
    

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
            // GetRadWindow().close();
            setTimeout(function () {
                GetRadWindow().close();
            }, 0);
        }
        </script>
    </form>
</body>
</html>