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
            margin-bottom: 1rem;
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
    <div style="padding:1rem;">
        <asp:SqlDataSource ID="sdsGetUsersWithoutArticulationOfficer" runat="server" 
            ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
            SelectCommand="GetUsersWithoutArticulationOfficer" 
            SelectCommandType="StoredProcedure">
            <SelectParameters>
                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <div id="attentionBox" runat="server" class="attention-box">
            <telerik:RadLabel ID="rlAutoAssignArticulationOfficerPrompt" runat="server" Text="The following role will be automatically assigned to the selected user:" ForeColor="#9B6205" Font-Bold="True"></telerik:RadLabel>
            <br />
            <telerik:RadLabel ID="rlAutoAssignArticulationOfficer" runat="server" Text="Articulation Officer" ForeColor="#B18430"></telerik:RadLabel>
        </div>
        <div class="field-stack">
            <telerik:RadComboBox ID="rcbUsersWithoutArticulationOfficer" runat="server" DataSourceID="sdsGetUsersWithoutArticulationOfficer" DataTextField="FullNameWithUserName" DataValueField="UserID" OnSelectedIndexChanged="rcbUsersWithoutArticulationOfficer_OnSelectedIndexChanged" AppendDataBoundItems="true" Width="100%" style="margin-bottom:1.5rem;" AutoPostBack="true" Filter="Contains" MarkFirstMatch="true" EmptyMessage="Select a user" MaxHeight="125px"></telerik:RadComboBox>
            <telerik:RadButton ID="rbAssignExistingUserArticulationOfficer" runat="server" Text="Assign Existing User With AO" BackColor="#000000" ForeColor="#F9F9F9" OnClick="rbAssignExistingUserArticulationOfficer_Click" style="margin-bottom:0.10rem;"></telerik:RadButton>
            <telerik:RadLabel ID="rlErrorValidationMessage" runat="server" Text="Please select a user." Font-Bold="True" ForeColor="#B10000" CssClass="error-box" Visible="false"></telerik:RadLabel>
        </div>
    </div>
    </form>
</body>
</html>
