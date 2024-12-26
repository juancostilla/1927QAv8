<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdateFacultyUserWithSubject.aspx.cs" Inherits="UpdateFacultyUserWithSubject" %>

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
        .field-stack {
            display: flex;
            flex-direction: column;
        }
        .error-box {
            border-left: 5px solid #E40000;
            padding: 10px;
            background-color: #F9C2C2;
            margin-top: 1rem;
            color: #B10000;
            font-family: "Roboto","Noto",sans-serif;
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
        <asp:SqlDataSource ID="sdsGetCollegeUsers" runat="server" 
            ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
            SelectCommand="GetCollegeUsers" 
            SelectCommandType="StoredProcedure">
            <SelectParameters>
                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <div id="attentionNeededBox" runat="server" class="attention-box">
            <telerik:RadLabel ID="rlNoFacultyUserForSubjectAlertHeader" runat="server" Text="Attention needed" ForeColor="#9B6205" Font-Bold="True"></telerik:RadLabel>
            <br />
            <telerik:RadLabel ID="rlNoFacultyUserForSubjectAlertText" runat="server" Text="Please select an existing user to continue subject assignment" ForeColor="#B18430"></telerik:RadLabel>
        </div>
        <telerik:RadComboBox ID="rcbCollegeUsers" runat="server" DataSourceID="sdsGetCollegeUsers" DataTextField="FullNameWithUserName" DataValueField="UserID" AppendDataBoundItems="true" Width="100%" OnSelectedIndexChanged="rcbCollegeUsers_OnSelectedIndexChanged" AutoPostBack="true" Filter="Contains" MarkFirstMatch="true" EmptyMessage="Select a faculty user" MaxHeight="125px"></telerik:RadComboBox>
        <telerik:RadComboBox ID="rcbSubjectIds" runat="server" CheckBoxes="true" EnableCheckAllItemsCheckBox="true" AutoPostBack="true" EmptyMessage="Select subject(s) to assign" Width="100%" CheckedItemsTexts="DisplayAllInInput" Enabled="false"></telerik:RadComboBox>
        <telerik:RadButton ID="rbAssignExistingUser" runat="server" Text="Assign Existing User" BackColor="#000000" ForeColor="#F9F9F9" OnClick="rbAssignExistingUser_Click" Enabled="false"></telerik:RadButton>
    </div>
    </form>
</body>
</html>
