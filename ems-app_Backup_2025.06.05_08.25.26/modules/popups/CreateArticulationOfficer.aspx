<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreateArticulationOfficer.aspx.cs" Inherits="CreateArticulationOfficer" %>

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
            <telerik:RadLabel ID="rlAutoAssignRoleHeader" runat="server" Text="The following role will be automatically assigned to the created user:" ForeColor="#9B6205" Font-Bold="True"></telerik:RadLabel>
            <br />
            <telerik:RadLabel ID="rlAutoAssignRoleText" runat="server" Text="Primary Role: Articulation Officer" ForeColor="#B18430"></telerik:RadLabel>
        </div>
        <asp:CustomValidator ID="cvAllFields" runat="server" ErrorMessage="Please fill in all required fields." Display="Dynamic" ForeColor="Red" OnServerValidate="ValidateAllFields" CssClass="error-box"></asp:CustomValidator>
        <div id="inputFields" style="display:flex;flex-direction:column;gap:0.5rem;">
            <div id="firstNameField" style="white-space:nowrap">
                <div style="display: flex;">
                    <telerik:RadLabel ID="rlFirstName" runat="server" Text="First Name: " Font-Bold="true"></telerik:RadLabel>
                    <telerik:RadTextBox ID="rtbFirstName" runat="server" Width="100%"></telerik:RadTextBox>
                </div>
            </div>
            <div id="lastNameField" style="white-space:nowrap"">
                <div style="display: flex;">
                    <telerik:RadLabel ID="rlLastName" runat="server" Text="Last Name: " Font-Bold="true"></telerik:RadLabel>
                    <telerik:RadTextBox ID="rtbLastName" runat="server" Width="100%"></telerik:RadTextBox>
                </div>
            </div>
            <div id="emailField" style="white-space:nowrap"">
                <div style="display: flex;">
                    <telerik:RadLabel ID="rlEmail" runat="server" Text="Email: " Font-Bold="true"></telerik:RadLabel>
                    <telerik:RadTextBox ID="rtbEmail" InputType="Email" runat="server" Width="100%"></telerik:RadTextBox>
                </div>
            </div>
            <div id="userNameField" style="white-space:nowrap"">
                <div style="display: flex;">
                    <telerik:RadLabel ID="rlUserName" runat="server" Text="Username: " Font-Bold="true"></telerik:RadLabel>
                    <telerik:RadTextBox ID="rtbUserName" runat="server" Width="100%"></telerik:RadTextBox>
                </div>
            </div>
        </div>
        <telerik:RadButton ID="rbAddArticulationOfficer" runat="server" Text="Add Articulation Officer" BackColor="#1E3964" ForeColor="#F9F9F9" OnClick="rbAddArticulationOfficer_Click" Width="100%"></telerik:RadButton>
    </div>
    </form>
</body>
</html>
