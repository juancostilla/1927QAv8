<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ArticulationPresubmission.aspx.cs" Inherits="ArticulationPresubmission" %>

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
        .button-stack {
            display: flex;
            flex-direction: column;
            gap: 10px; /* Space between buttons */
        }
    </style>
    <script type="text/javascript">
        function closeRadWindow() {
            var oWindow = GetRadWindow();
            oWindow.close();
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
        <div id="attentionBox" runat="server" class="attention-box">
            <telerik:RadLabel ID="rlAttentionHeader" runat="server" Text="Attention needed" ForeColor="#9B6205" Font-Bold="True"></telerik:RadLabel>
            <br />
            <telerik:RadLabel ID="rlAttentionText" runat="server" Text="No faculty user is assigned to the subject area:" ForeColor="#B18430"></telerik:RadLabel>
        </div>
        <telerik:RadGrid ID="rgFacultyUsers" runat="server" AutoGenerateColumns="false" DataSourceID="sdsGetCollegeFacultyUsers">
            <MasterTableView>
                <Columns>
                    <telerik:GridBoundColumn DataField="FullName" HeaderText="Full Name" UniqueName="FullName" />
                    <telerik:GridBoundColumn DataField="Email" HeaderText="Email" UniqueName="Email" />
                    <telerik:GridBoundColumn DataField="Subject" HeaderText="Subject" UniqueName="Subject" />
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>
        <asp:SqlDataSource ID="sdsGetCollegeFacultyUsers" runat="server" 
            ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
            SelectCommand="GetCollegeFacultyUsers" 
            SelectCommandType="StoredProcedure">
            <SelectParameters>
                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                <asp:SessionParameter Name="OutlineID" SessionField="SelectedCourseAsOutlineID" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="sdsGetFacultyUsersWithNonspecifiedSubject" runat="server" 
            ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
            SelectCommand="GetFacultyUsersWithNonspecifiedSubject" 
            SelectCommandType="StoredProcedure">
            <SelectParameters>
                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                <asp:SessionParameter Name="OutlineID" SessionField="SelectedCourseAsOutlineID" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <telerik:RadDropDownList ID="rddlFacultyUsersWithNonspecifiedSubject" runat="server" DataSourceID="sdsGetFacultyUsersWithNonspecifiedSubject" DataTextField="FullNameWithUserName" DataValueField="UserID" AppendDataBoundItems="true">
             <Items>
                <telerik:DropDownListItem Text="Select a faculty user" Value="" />
            </Items>
        </telerik:RadDropDownList>
        <div class="button-stack">
            <telerik:RadButton ID="rbAddFacultyUser" runat="server" Text="Add Faculty User" BackColor="#000000" ForeColor="#F9F9F9"></telerik:RadButton>
            <telerik:RadButton ID="rbAssignExistingUser" runat="server" Text="Assign Existing User" BackColor="#000000" ForeColor="#F9F9F9" OnClick="rbAssignExistingUser_Click" ValidationGroup="AssignUserGroup"></telerik:RadButton>
            <asp:CustomValidator ID="cvFacultyUserSelection" runat="server" ControlToValidate="rddlFacultyUsersWithNonspecifiedSubject" ErrorMessage="Please select a faculty user to proceed." OnServerValidate="cvFacultyUserSelection_ServerValidate" Display="Dynamic" ValidationGroup="AssignUserGroup"></asp:CustomValidator>
            <telerik:RadButton ID="rbSubmit" runat="server" Text="Submit" OnClientClicked="closeRadWindow"></telerik:RadButton>
        </div>
    </div>
    </form>
</body>
</html>
