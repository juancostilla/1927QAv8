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
</head>
<body>
    <form id="form1" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
        <Scripts>
        </Scripts>
    </telerik:RadScriptManager>
    <div>
        <div class="attention-box">
            <telerik:RadLabel ID="rlAttentionHeader" runat="server" Text="Attention needed" ForeColor="#9B6205" Font-Bold="True"></telerik:RadLabel>
            <br />
            <telerik:RadLabel ID="rlAttentionText" runat="server" Text="No faculty user is assigned to the subject area:" ForeColor="#B18430"></telerik:RadLabel>
        </div>
        <telerik:RadGrid ID="rgFacultyUsers" runat="server" AutoGenerateColumns="false" DataSourceID="sdsGetCollegeFacultyUsers">
            <MasterTableView>
                <Columns>
                    <telerik:GridBoundColumn DataField="FirstName" HeaderText="First Name" UniqueName="FirstName" />
                    <telerik:GridBoundColumn DataField="LastName" HeaderText="Last Name" UniqueName="LastName" />
                    <telerik:GridBoundColumn DataField="Email" HeaderText="Email" UniqueName="Email" />
                    <telerik:GridBoundColumn DataField="RoleName" HeaderText="Role" UniqueName="RoleName" />
                    <telerik:GridBoundColumn DataField="CollegeID" HeaderText="College ID" UniqueName="CollegeID" />
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>
        <asp:SqlDataSource ID="sdsGetCollegeFacultyUsers" runat="server" 
            ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
            SelectCommand="GetCollegeFacultyUsers" 
            SelectCommandType="StoredProcedure">
            <SelectParameters>
                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <div class="button-stack">
            <telerik:RadButton ID="rbAddFacultyUser" runat="server" Text="Add Faculty User" BackColor="#000000" ForeColor="#F9F9F9"></telerik:RadButton>
            <telerik:RadButton ID="rbAssignExistingUser" runat="server" Text="Assign Existing User" BackColor="#000000" ForeColor="#F9F9F9"></telerik:RadButton>
            <telerik:RadButton ID="rbSubmit" runat="server" Text="Submit"></telerik:RadButton>
        </div>
    </div>
    </form>
</body>
</html>
