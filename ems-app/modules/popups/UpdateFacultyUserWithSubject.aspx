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
        <asp:SqlDataSource ID="sdsGetFacultyUsersWithNonspecifiedSubject" runat="server" 
            ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
            SelectCommand="GetFacultyUsersWithNonspecifiedSubject" 
            SelectCommandType="StoredProcedure">
            <SelectParameters>
                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                <asp:SessionParameter Name="OutlineID" SessionField="SelectedCourseAsOutlineID" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <div id="attentionBox" runat="server" class="attention-box">
            <telerik:RadLabel ID="rlAutoAssignSubjectPrompt" runat="server" Text="The following subject will be automatically assigned to the selected faculty user:" ForeColor="#9B6205" Font-Bold="True"></telerik:RadLabel>
            <br />
            <telerik:RadLabel ID="rlAutoAssignSubject" runat="server" Text="" ForeColor="#B18430"></telerik:RadLabel>
        </div>
        <div class="field-stack">
            <telerik:RadDropDownList ID="rddlFacultyUsersWithNonspecifiedSubject" runat="server" DataSourceID="sdsGetFacultyUsersWithNonspecifiedSubject" DataTextField="FullNameWithUserName" DataValueField="UserID" AppendDataBoundItems="true" Width="100%" style="margin-bottom:1rem;" OnSelectedIndexChanged="rddlFacultyUsersWithNonspecifiedSubject_OnSelectedIndexChanged" AutoPostBack="true">
                 <Items>
                    <telerik:DropDownListItem Text="Select a faculty user" Value="" />
                </Items>
            </telerik:RadDropDownList>
            <telerik:RadButton ID="rbAssignExistingUser" runat="server" Text="Assign Existing User" BackColor="#000000" ForeColor="#F9F9F9" OnClick="rbAssignExistingUser_Click" ValidationGroup="AssignUserGroup"></telerik:RadButton>
            <asp:CustomValidator ID="cvFacultyUserSelection" runat="server" ControlToValidate="rddlFacultyUsersWithNonspecifiedSubject" ErrorMessage="Please select a faculty user to proceed." OnServerValidate="cvFacultyUserSelection_ServerValidate" Display="Dynamic" ValidationGroup="AssignUserGroup" CssClass="error-box"></asp:CustomValidator>
        </div>
    </div>
    </form>
</body>
</html>
