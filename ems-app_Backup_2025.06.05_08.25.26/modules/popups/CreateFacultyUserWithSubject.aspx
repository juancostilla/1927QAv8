<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreateFacultyUserWithSubject.aspx.cs" Inherits="CreateFacultyUserWithSubject" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <telerik:RadStyleSheetManager id="RadStyleSheetManager1" runat="server" />
    <style>
        .attention-box {
            border-left: 5px solid #E4B100;
            padding: 10px;
            background-color: #FCF9C2;
        }
        .error-box {
            border-left: 5px solid #FF0000;
            padding: 10px;
            background-color: #F8D7DA;
            color: #721C24;
            font-family: "Roboto","Noto",sans-serif; /* Same font as Telerik */
        }
    </style>
    <script type="text/javascript">
        function refreshParentAndClose() {
            var oWindow = GetRadWindow();
            oWindow.BrowserWindow.location.reload(); // Refresh the parent window
            oWindow.close(); // Close the RadWindow
        }

        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow) oWindow = window.radWindow;
            else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
            return oWindow;
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
        <Scripts>
        </Scripts>
    </telerik:RadScriptManager>
    <div style="padding:1rem;display:flex;flex-direction:column;gap:1rem;">
        <div id="attentionBox" runat="server" class="attention-box">
            <telerik:RadLabel ID="rlAutoAssignRoleAndSubjectPrompt" runat="server" Text="The following will be automatically assigned to the created user:" ForeColor="#9B6205" Font-Bold="True"></telerik:RadLabel>
            <br />
            <div style="display:flex;flex-direction:column;">
                <telerik:RadLabel ID="rlAutoAssignRole" runat="server" Text="Primary Role: Faculty" ForeColor="#B18430"></telerik:RadLabel>
                <telerik:RadLabel ID="rlAutoAssignSubject" runat="server" Text="" ForeColor="#B18430" Visible="false"></telerik:RadLabel>
            </div>
        </div>
        <asp:CustomValidator ID="cvAllFields" runat="server" ErrorMessage="Please fill in all required fields." Display="Dynamic" ForeColor="Red" OnServerValidate="ValidateAllFields" CssClass="error-box"></asp:CustomValidator>
        <div id="inputFields" style="display:flex;flex-direction:column;gap:0.5rem;">
            <div id="firstNameField" style="white-space:nowrap">
                <div style="display: flex;">
                    <telerik:RadLabel ID="rlFirstName" runat="server" Text="First Name: " Font-Bold="true"></telerik:RadLabel>
                    <telerik:RadTextBox ID="rtbFirstName" runat="server" Width="100%"></telerik:RadTextBox>
                </div>
            </div>
            <div id="lastNameField" style="white-space:nowrap">
                <div style="display: flex;">
                    <telerik:RadLabel ID="rlLastName" runat="server" Text="Last Name: " Font-Bold="true"></telerik:RadLabel>
                    <telerik:RadTextBox ID="rtbLastName" runat="server" Width="100%"></telerik:RadTextBox>
                </div>
            </div>
            <div id="emailField" style="white-space:nowrap">
                <div style="display: flex;">
                    <telerik:RadLabel ID="rlEmail" runat="server" Text="Email: " Font-Bold="true"></telerik:RadLabel>
                    <telerik:RadTextBox ID="rtbEmail" InputType="Email" runat="server" Width="100%"></telerik:RadTextBox>
                </div>
            </div>
            <div id="userNameField" style="white-space:nowrap">
                <div style="display: flex;">
                    <telerik:RadLabel ID="rlUserName" runat="server" Text="Username: " Font-Bold="true"></telerik:RadLabel>
                    <telerik:RadTextBox ID="rtbUserName" runat="server" Width="100%"></telerik:RadTextBox>
                </div>
            </div>
            <div id="facultySubjectsField">
                <telerik:RadLabel ID="rlFacultySubjects" runat="server" Text="Assign Subject(s): " Font-Bold="true"></telerik:RadLabel>
                <telerik:RadComboBox ID="rcbSubjectIds" runat="server" CheckBoxes="true" EnableCheckAllItemsCheckBox="true" AutoPostBack="true" OnSelectedIndexChanged="rcbSubjectIds_OnSelectedIndexChanged" EmptyMessage="Select subject(s) to assign" Width="100%" CheckedItemsTexts="DisplayAllInInput"></telerik:RadComboBox>
            </div>
        </div>
        <telerik:RadButton ID="rbAddFacultyUser" runat="server" Text="Add Faculty User" BackColor="#1E3964" ForeColor="#F9F9F9" OnClick="rbAddFacultyUser_Click" Width="100%"></telerik:RadButton>
    </div>
    </form>
</body>
</html>
