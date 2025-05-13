<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CheckCPLProcessWorkFlow.aspx.cs" Inherits="CheckCPLProcessWorkFlow" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css" rel="stylesheet" />
    <title></title>
    <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server" />
    <style type="text/css">
        .textbox-shadow {
            box-shadow: rgba(14, 30, 37, 0.12) 0px 2px 4px 0px, rgba(14, 30, 37, 0.32) 0px 2px 16px 0px;
        }

        .error-text {
            color: red;
            font-weight: bold;
        }

        #topBar {
        display: none;
        position: fixed;
        top: 0;
        width: 100%;
    }
    </style>
</head>
<body>

    <form id="form1" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
            <Scripts>
            </Scripts>
        </telerik:RadScriptManager>
        <asp:HiddenField ID="hfCollegeID" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfUserID" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfApplicationID" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfHideImplementation" runat="server" ClientIDMode="Static" />

        <div class="row" style="margin-bottom: 10px;">
            <telerik:RadLabel ID="RadLabel1" runat="server" Text="Workflow Step Completion" Font-Bold="true" Font-Size="12" Style="display: inline;" />
            <br />
            <telerik:RadLabel ID="RadLabel2" runat="server" Text="You're completing the Student step for " Style="display: inline;" />
        </div>

        <div class="row" style="margin-bottom: 10px;">
            <telerik:RadLabel ID="RadLabel3" runat="server" Text="Who should handle the next step ()" Font-Bold="true" Font-Size="12" Style="display: inline;" />
            <br />

            <asp:SqlDataSource ID="sqlUser" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select UserID, FirstName + ' ' + LastName as UserName from TBLUSERS where collegeid=@CollegeId and userid!=@UserId order by FirstName + ' ' + LastName">
                <SelectParameters>
                    <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeId" Type="Int32" />
                    <asp:ControlParameter ControlID="hfUserID" PropertyName="Value" Name="UserId" Type="Int32" />
                </SelectParameters>
            </asp:SqlDataSource>

            <telerik:RadComboBox ID="rcbUser" runat="server" Width="92%" Culture="es-ES" EmptyMessage="Select a user" DataSourceID="sqlUser" DataTextField="UserName" DataValueField="UserID" BorderStyle="Solid" Style="border: 1px solid #ccc; border-radius: 4px;"></telerik:RadComboBox>

            <telerik:RadButton runat="server" ID="rbAddUser" AutoPostBack="false" Font-Size="Larger" Height="38px" Width="38px" OnClientClicked="toggleNewUserPanel">
                <ContentTemplate><i class='fa fa-plus-circle'></i></ContentTemplate>
            </telerik:RadButton>

        </div>

        <div id="pnlNewUser" class="row" style="margin-bottom: 10px; border: 1px solid #ccc; border-radius: 4px; padding: 10px; display: none;">

            <telerik:RadLabel ID="RadLabel5" runat="server" Text="Add New User" Font-Bold="true" Font-Size="12" Style="display: inline;" />
            <br />

            <telerik:RadLabel ID="RadLabel7" runat="server" Text="Name" Font-Size="12" Style="display: inline;" />
            <br />
            <telerik:RadTextBox runat="server" ID="txtName" Width="96%" BorderStyle="Solid" Style="border: 1px solid #ccc; border-radius: 4px; margin-left: -10px;" /><br />

            <telerik:RadLabel ID="RadLabel8" runat="server" Text="Email" Font-Size="12" Style="display: inline;" />
            <br />
            <telerik:RadTextBox runat="server" ID="txtEmail" Width="96%" BorderStyle="Solid" Style="border: 1px solid #ccc; border-radius: 4px; margin-left: -10px;" /><br />

            <telerik:RadLabel ID="RadLabel9" runat="server" Text="Role" Font-Size="12" Style="display: inline;" />
            <br />

            <asp:SqlDataSource ID="sqlRoles" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT R.* FROM [ROLES] r LEFT OUTER JOIN Stages S ON R.RoleID = S.RoleId WHERE r.ApplicationID  = @ApplicationID and r.[CollegeID] = @CollegeID and (@HideImplementation = 0 OR (@HideImplementation = 1 AND ISNULL(S.[ORDER],0) <> 4 )) ORDER BY r.RoleName" CancelSelectOnNullParameter="false">
                <SelectParameters>
                    <asp:ControlParameter ControlID="hfApplicationID" PropertyName="Value" Name="ApplicationID" Type="Int32" />
                    <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeId" Type="Int32" />
                    <asp:ControlParameter ControlID="hfHideImplementation" PropertyName="Value" Name="HideImplementation" Type="Boolean" />
                </SelectParameters>
            </asp:SqlDataSource>

            <telerik:RadComboBox ID="rcbRoles" runat="server" Width="92%" Culture="es-ES" EmptyMessage="Select a Role" DataSourceID="sqlRoles" DataTextField="RoleName" DataValueField="RoleID" BorderStyle="Solid" Style="border: 1px solid #ccc; border-radius: 4px;"></telerik:RadComboBox>
              <br /> <br />

             <telerik:RadButton
            runat="server"
            ID="rbSaveNewUser"
            Text="Add User"
            AutoPostBack="true"
            BackColor="#203864"
            ForeColor="White"
            Width="93%"   
            Style="text-transform: none; padding: 10px;" /> 

        </div>

        <div class="row" style="margin-bottom: 10px;">
            <telerik:RadLabel ID="RadLabel4" runat="server" Text="Message" Font-Bold="true" Font-Size="12" Style="display: inline;" />
            <br />

            <telerik:RadTextBox
                runat="server"
                ID="txtMultiline"
                TextMode="MultiLine"
                Rows="5"
                Columns="50"
                Width="103%"
                Height="200px"
                EmptyMessage="Write your message here.."
                BorderStyle="Solid" Style="border: 1px solid #ccc; border-radius: 4px; margin-left: -10px;" />
        </div>
        <div class="row" style="margin-bottom: 10px;">
            <telerik:RadLabel ID="RadLabel6" runat="server" Text='This message will be sent to the selected user when you click ""Confirm and Send".' Style="display: inline;" />
        </div>

        <div class="row" style="display: flex; justify-content: space-between;">

            <telerik:RadButton
                runat="server"
                ID="rbCancel"
                Text="Cancel"
                Style="text-transform: none;"
                OnClientClicked="closeWindow"
                BackColor="white" />

            <div style="display: flex; gap: 10px;">
                <telerik:RadButton
                    runat="server"
                    ID="rbConfirmWSending"
                    Text="Confirm without sending"
                    AutoPostBack="true"
                    Style="text-transform: none;" />
                <telerik:RadButton
                    runat="server"
                    ID="rbConfirmSending"
                    Text="Confirm and send"
                    AutoPostBack="true"
                    BackColor="#203864"
                    ForeColor="White"
                    Style="text-transform: none;" />
            </div>
        </div>
    </form>

    <script type="text/javascript">

        function onRadWindowLoad(sender, args) {
            var window = sender;
            window.get_element().querySelector('.rwTopBar').style.display = 'none';

        }


        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow) oWindow = window.radWindow;
            else if (window.frameElement && window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
            return oWindow;
        }


        function closeWindow() {
            var wnd = GetRadWindow();
            if (wnd) {
                wnd.close();
            }
        }

        function toggleNewUserPanel() {
            var wnd = GetRadWindow();
            var heightDelta = 300;
            var currentHeight = wnd.get_height();
            var currentTop = wnd.get_top();
            var button = $find("<%= rbAddUser.ClientID %>");
            var iconContainer = button.get_element().querySelector("i");
            var comboBox = $find("<%= rcbUser.ClientID %>");

            var panel = document.getElementById("pnlNewUser");
            if (panel.style.display === "none" || panel.style.display === "") {
                panel.style.display = "block";
                wnd.set_height(currentHeight + heightDelta);
                wnd.set_top(currentTop - (heightDelta / 2));
                iconContainer.className = "fa fa-minus-circle";
                comboBox.set_enabled(false);
            } else {
                panel.style.display = "none";
                wnd.set_height(currentHeight - heightDelta);
                wnd.set_top(currentTop + (heightDelta / 2));
                iconContainer.className = "fa fa-plus-circle";
                comboBox.set_enabled(true);
            }
        }

    </script>
</body>

</html>
