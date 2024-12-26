<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdateUserWithArticulationOfficer.aspx.cs" Inherits="UpdateUserWithArticulationOfficer" %>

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
        <asp:SqlDataSource ID="sdsGetUsersWithoutArticulationOfficer" runat="server" 
            ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
            SelectCommand="GetUsersWithoutArticulationOfficer" 
            SelectCommandType="StoredProcedure">
            <SelectParameters>
                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <div id="attentionBox" runat="server" class="attention-box">
            <telerik:RadLabel ID="rlAutoAssignArticulationOfficerPrompt" runat="server" Text="Please select an existing user to continue. The following role will be automatically assigned to the selected user:" ForeColor="#9B6205" Font-Bold="True"></telerik:RadLabel>
            <br />
            <telerik:RadLabel ID="rlAutoAssignArticulationOfficer" runat="server" Text="Articulation Officer" ForeColor="#B18430"></telerik:RadLabel>
        </div>
        <telerik:RadComboBox ID="rcbUsersWithoutArticulationOfficer" runat="server" DataSourceID="sdsGetUsersWithoutArticulationOfficer" DataTextField="FullNameWithUserName" DataValueField="UserID" OnSelectedIndexChanged="rcbUsersWithoutArticulationOfficer_OnSelectedIndexChanged" AppendDataBoundItems="true" Width="100%" AutoPostBack="true" Filter="Contains" MarkFirstMatch="true" EmptyMessage="Select an existing user" MaxHeight="125px"></telerik:RadComboBox>
        <telerik:RadButton ID="rbAssignExistingUserArticulationOfficer" runat="server" Text="Assign Existing User With AO" BackColor="#000000" ForeColor="#F9F9F9" OnClick="rbAssignExistingUserArticulationOfficer_Click" Enabled="false" Width="100%"></telerik:RadButton>
    </div>
    </form>
</body>
</html>
