<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreateFacultyUserWithSubject.aspx.cs" Inherits="CreateFacultyUserWithSubject" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <telerik:RadStyleSheetManager id="RadStyleSheetManager1" runat="server" />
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
    <div>
        <div>
            <div id="primaryRoleLabel">
                <telerik:RadLabel ID="rlPrimaryRole" runat="server" Font-Bold="true"></telerik:RadLabel>
            </div>
            <div id="firstNameField">
                <telerik:RadLabel ID="rlFirstName" runat="server" Text="First Name" Font-Bold="true"></telerik:RadLabel>
                <telerik:RadTextBox ID="rtbFirstName" runat="server"></telerik:RadTextBox>
                <asp:RequiredFieldValidator ID="rfvFirstName" runat="server" ControlToValidate="rtbFirstName" ErrorMessage="First Name is required." Display="Dynamic" ForeColor="Red"></asp:RequiredFieldValidator>
            </div>
            <div id="lastNameField">
                <telerik:RadLabel ID="rlLastName" runat="server" Text="Last Name" Font-Bold="true"></telerik:RadLabel>
                <telerik:RadTextBox ID="rtbLastName" runat="server"></telerik:RadTextBox>
                <asp:RequiredFieldValidator ID="rfvLastName" runat="server" ControlToValidate="rtbLastName" ErrorMessage="Last Name is required." Display="Dynamic" ForeColor="Red"></asp:RequiredFieldValidator>
            </div>
            <div id="emailField">
                <telerik:RadLabel ID="rlEmail" runat="server" Text="Email" Font-Bold="true"></telerik:RadLabel>
                <telerik:RadTextBox ID="rtbEmail" InputType="Email" runat="server"></telerik:RadTextBox>
                <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="rtbEmail" ErrorMessage="Email is required." Display="Dynamic" ForeColor="Red"></asp:RequiredFieldValidator>
            </div>
            <div id="userNameField">
                <telerik:RadLabel ID="rlUserName" runat="server" Text="User Name" Font-Bold="true"></telerik:RadLabel>
                <telerik:RadTextBox ID="rtbUserName" runat="server"></telerik:RadTextBox>
                <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="rtbUserName" ErrorMessage="User Name is required." Display="Dynamic" ForeColor="Red"></asp:RequiredFieldValidator>
            </div>
        </div>
        <telerik:RadButton ID="rbAddFacultyUser" runat="server" Text="Add Faculty User" BackColor="#000000" ForeColor="#F9F9F9" OnClick="rbAddFacultyUser_Click"></telerik:RadButton>
        <asp:ValidationSummary ID="vsSummary" runat="server" HeaderText="Please correct the following errors:" ForeColor="Red" DisplayMode="BulletList" />
        <asp:CustomValidator ID="cvUserExist" runat="server" Display="None" />
    </div>
    </form>
</body>
</html>
