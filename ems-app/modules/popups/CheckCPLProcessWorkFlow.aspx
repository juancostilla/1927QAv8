<%@ Page Language="C#" Async="true" AutoEventWireup="true" CodeBehind="CheckCPLProcessWorkFlow.aspx.cs" Inherits="CheckCPLProcessWorkFlow" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/toastify-js/src/toastify.min.css" />
    <title></title>
    <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server" />
    <style type="text/css">
        .toast-big {
            position: fixed !important;
            top: 50% !important;
            left: 50% !important;
            transform: translate(-50%, -50%) !important;
            z-index: 9999;
            padding: 1rem 1.5rem !important;
            font-size: 1.1rem !important;
            width: auto !important;
            max-width: 60%;
            text-align: center;
            border-radius: 10px;
            box-shadow: 0 0 8px rgba(0,0,0,0.15);
        }

        div.RadGrid .rgCommandCell a {
            float: right;
        }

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
        <asp:HiddenField ID="hfToggleIndicator" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfUserExists" runat="server" ClientIDMode="Static" />

        <div class="row" style="margin-bottom: 10px;">
            <telerik:RadLabel ID="rlNextStep" runat="server" Text="Who should handle the next step ()" Font-Bold="true" Font-Size="12" Style="display: inline;"></telerik:RadLabel>
            <br />

            <asp:SqlDataSource ID="sqlUser" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select UserID, FirstName + ' ' + LastName  + ' (' + B.ROLENAME + ')'  as UserName from TBLUSERS A INNER JOIN ROLES B ON B.ROLEID=A.ROLEID where A.collegeid=@CollegeId and A.userid!=@UserId order by A.FirstName + ' ' + A.LastName  + ' (' + B.ROLENAME + ')' ">
                <SelectParameters>
                    <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeId" Type="Int32" />
                    <asp:ControlParameter ControlID="hfUserID" PropertyName="Value" Name="UserId" Type="Int32" />
                </SelectParameters>
            </asp:SqlDataSource>

            <telerik:RadComboBox ID="rcbUser" runat="server" Width="92%" Culture="es-ES" EmptyMessage="Select a user" DataSourceID="sqlUser" DataTextField="UserName" DataValueField="UserID" BorderStyle="Solid" Style="border: 0px solid #ccc; border-radius: 4px;" AutoPostBack="true" OnSelectedIndexChanged="rcbUser_SelectedIndexChanged"></telerik:RadComboBox>

            <telerik:RadButton runat="server" ID="rbAddUser" AutoPostBack="false" Font-Size="Larger" Height="38px" Width="38px" OnClientClicked="toggleNewUserPanel">
                <ContentTemplate><i class='fa fa-plus-circle'></i></ContentTemplate>
            </telerik:RadButton>

        </div>
        <br />
        <div id="pnlNewUser" class="row" runat="server" style="width: 535px; margin-left: 2px; margin-bottom: 10px; border: 1px solid #ccc; border-radius: 4px; padding: 10px; display: none;">
            <br />
            <telerik:RadLabel ID="RadLabel5" runat="server" Text="Add New User" Font-Bold="true" Font-Size="12" Style="display: inline;" />
            <br />
            <telerik:RadLabel ID="RadLabel7" runat="server" Text="FirstName" Font-Size="12" Style="display: inline;" />
            <br />
            <telerik:RadTextBox runat="server" ID="txtdata1_1" Width="90%" BorderStyle="Solid" Style="border: 1px solid #ccc; border-radius: 4px; margin-left: 12px;" AutoPostBack="true"  nblur="triggerLostFocus()" AutoCompleteType="None"/><br />
            <br />
            <telerik:RadLabel ID="RadLabel1" runat="server" Text="lastName" Font-Size="12" Style="display: inline;" />
            <br />
            <telerik:RadTextBox runat="server" ID="txtdata1_2" Width="90%" BorderStyle="Solid" Style="border: 1px solid #ccc; border-radius: 4px; margin-left: 12px;" AutoCompleteType="None"/><br />
            <br />
            <telerik:RadLabel ID="RadLabel2" runat="server" Text="UserName" Font-Size="12" Style="display: inline;" />
            <br />
            <telerik:RadTextBox runat="server" ID="txtdata1_3" Width="90%" BorderStyle="Solid" Style="border: 1px solid #ccc; border-radius: 4px; margin-left: 12px;" AutoCompleteType="None"/><br />
            <br />
            <telerik:RadLabel ID="RadLabel8" runat="server" Text="Email:" Font-Size="12" Style="display: inline;" />
            <br />
            <telerik:RadTextBox runat="server" ID="txtdata2" Width="90%" BorderStyle="Solid" Style="border: 1px solid #ccc; border-radius: 4px; margin-left: 12px;" AutoCompleteType="None" /><br />
            <br />
            <telerik:RadLabel ID="RadLabel9" runat="server" Text="Role:" Font-Size="12" Style="display: inline;" />
            <br />
            <asp:SqlDataSource ID="sqlRoles" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT R.* FROM [ROLES] r LEFT OUTER JOIN Stages S ON R.RoleID = S.RoleId WHERE r.ApplicationID  = @ApplicationID and r.[CollegeID] = @CollegeID and (@HideImplementation = 0 OR (@HideImplementation = 1 AND ISNULL(S.[ORDER],0) <> 4 )) ORDER BY r.RoleName" CancelSelectOnNullParameter="false">
                <SelectParameters>
                    <asp:ControlParameter ControlID="hfApplicationID" PropertyName="Value" Name="ApplicationID" Type="Int32" />
                    <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeId" Type="Int32" />
                    <asp:ControlParameter ControlID="hfHideImplementation" PropertyName="Value" Name="HideImplementation" Type="Boolean" />
                </SelectParameters>
            </asp:SqlDataSource>

            <telerik:RadComboBox ID="rcbRoles" runat="server" Width="91%" Culture="es-ES" EmptyMessage="Select a Role" DataSourceID="sqlRoles" DataTextField="RoleName" DataValueField="RoleID" BorderStyle="Solid" Style="border: 0px solid #ccc; border-radius: 4px; margin-left: 3px;" OnClientSelectedIndexChanged="onFacultySelected"></telerik:RadComboBox>
            <br />
            <div id="divSubject" name="divSubject" style="display:none;">
                 <br />
                 <telerik:RadLabel ID="rlSubject" runat="server" Text="Subject:" Font-Size="12" Style="display: inline;" />
                 <br />
                <asp:SqlDataSource ID="sqlSubjects" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select * from tblSubjects where college_id = @CollegeID order by subject" >
                     <SelectParameters>
                         <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                     </SelectParameters>
                 </asp:SqlDataSource>
     
                 <telerik:RadComboBox ID="rcbSubjects"  Width="91%" Culture="es-ES" EmptyMessage="Select Subjects" DataSourceID="sqlSubjects" DataTextField="subject" DataValueField="subject_id" runat="server" BorderStyle="Solid" Style="border: 0px solid #ccc; border-radius: 4px; margin-left: 3px;" CheckBoxes="true">
                 </telerik:RadComboBox>
             </div>
             <telerik:RadButton runat="server" ID="btnbConfirmWSending" Text="" OnClick="rbConfirmCPLProcessWSending_Click" AutoPostBack="true" Style="display: none;" />
            <telerik:RadButton runat="server" ID="btnbConfirmSending" Text="" OnClick="rbConfirmCPLProcess_Click" AutoPostBack="true" Style="display: none;" />
              <br />
        </div>

        <div class="row" style="margin-bottom: 10px; width=103%;">
          
             <div style="display: inline;">
              <telerik:RadLabel ID="RadLabel3" runat="server" Text="Subject:" Font-Bold="true" Font-Size="12" Style="display: inline;" />
              <telerik:RadLabel ID="RadLabel10" runat="server" Text="Action Required: Review of CPL for Student" Font-Bold="false" Font-Size="12" Style="display: inline; margin-left: -4px;" />
            </div>           
            <br />
             <br />
            <telerik:RadLabel ID="RadLabel4" runat="server" Text="Message" Font-Bold="true" Font-Size="12" Style="display: inline;" />
            <br />
            <telerik:RadTextBox runat="server" ID="txtMultiline" TextMode="MultiLine" Rows="5" Columns="50" Width="103%" Height="250px" EmptyMessage="Write your message here.." BorderStyle="Solid" Style="border: 1px solid #ccc; border-radius: 4px; margin-left: -15px;" />
        </div>
        <div class="row" style="margin-bottom: 10px;">
            <telerik:RadLabel ID="RadLabel6" runat="server" Text='This message will be sent to the selected user when you click "Confirm and Send".' Style="display: inline;" />
        </div>

        <div class="row" style="display: flex; justify-content: space-between; align-items: center;">
            <div style="display: flex; gap: 10px;">
                <telerik:RadButton runat="server" ID="rbCancel" Text="Cancel" Style="text-transform: none;" OnClientClicked="closeWindow" AutoPostBack="false" BackColor="white" />
                <telerik:RadButton runat="server" ID="rbConfirmWSending" Text="Confirm without sending" OnClientClicked="confirmWSending" AutoPostBack="false" Style="text-transform: none;" />
                <telerik:RadButton runat="server" ID="rbConfirmSending" Text="Confirm and send" OnClientClicked="confirmSending" AutoPostBack="false" BackColor="#203864" ForeColor="White" Style="text-transform: none;" />
            </div>
        </div>



        <telerik:RadWindow RenderMode="Auto" ID="modalConfirmCPLProcess" runat="server" Title="" Width="550px" Height="200px" Behaviors="Close" Modal="true" VisibleStatusbar="false" ShowContentDuringLoad="false" Skin="Bootstrap">

            <ContentTemplate>
                <div class="row">
                    <div class="col text-center">
                        <h5>If you are sure to confirm the step completion select OK.</h5>
                    </div>
                </div>

                <div class="row mt-4">
                    <div class="col text-center">
                        <telerik:RadButton ID="RadButton3" runat="server" Text="OK"
                            OnClick="rbConfirmCPLProcess_Click" CssClass="mx-2" AutoPostBack="true" />
                        <telerik:RadButton ID="RadButton4" runat="server" Text="Cancel"
                            OnClientClicked="CancelConfirmModalCplProcess" AutoPostBack="false" CssClass="mx-2" />

                    </div>
                </div>
            </ContentTemplate>
        </telerik:RadWindow>

        <telerik:RadWindow RenderMode="Lightweight" ID="modalConfirmCPLProcessWSending" runat="server" Title="" Width="550px" Height="200px" Behaviors="Close" Modal="true" VisibleStatusbar="false" ShowContentDuringLoad="false" Skin="Bootstrap">
            <ContentTemplate>

                <div class="row">
                    <div class="col text-center">
                        <h5>If you are sure to confirm the step completion without sending email select OK.</h5>
                    </div>
                </div>
                <div class="row mt-4">
                    <div class="col text-center">
                        <telerik:RadButton ID="RadButton2" runat="server" Text="OK" OnClick="rbConfirmCPLProcessWSending_Click" AutoPostBack="true"></telerik:RadButton>
                        <telerik:RadButton ID="RadButton5" runat="server" Text="Cancel" OnClientClicked="CancelConfirmModalCplProcessWSending" AutoPostBack="false"></telerik:RadButton>
                    </div>
                </div>
            </ContentTemplate>
        </telerik:RadWindow>
    </form>


</body>


<script type="text/jscript" src="https://cdn.jsdelivr.net/npm/toastify-js"></script>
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

   function closeWindowAction() {
      sessionStorage.setItem('CPLProcessAction','True');
      var wnd = GetRadWindow();
      if (wnd) {
          wnd.close();
      }
  }
      
    function toggleNewUserPanel() {
        var wnd = GetRadWindow();
        var heightDelta = 280;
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
            document.getElementById("hfToggleIndicator").value = "1";
        } else {
            panel.style.display = "none";
            wnd.set_height(currentHeight - heightDelta);
            wnd.set_top(currentTop + (heightDelta / 2));
            iconContainer.className = "fa fa-plus-circle";
            comboBox.set_enabled(true);
            document.getElementById("hfToggleIndicator").value = "0";
        }
    }

    function toggleNewUserPanelNewUser() {
        var wnd = GetRadWindow();
        var heightDelta = 280;
        var currentHeight =550;
        var currentTop = wnd.get_top();
        var button = $find("<%= rbAddUser.ClientID %>");
        var iconContainer = button.get_element().querySelector("i");
     

        var panel = document.getElementById("pnlNewUser");
     
        panel.style.display = "block";
        wnd.set_height(currentHeight + heightDelta);
        wnd.set_top(currentTop - (heightDelta / 2));
        iconContainer.className = "fa fa-minus-circle";

        var NewUserExists = document.getElementById("hfUserExists").value;
        if (NewUserExists == "true") {
            showMessageAlter("The user already exists.");
            document.getElementById("hfUserExists").value = "false";
        }
    }

    function showMessageAlter(message) {

        Toastify({
            text: message,
            duration: 2000,
            gravity: "top",
            position: "left",
            backgroundColor: "#4CAF50",
            className: "toast-big"
        }).showToast();

    }

    function CancelConfirmModalCplProcess() {
        var wnd = $find("<%= modalConfirmCPLProcess.ClientID %>");
        wnd.close();
    }

    function CancelConfirmModalCplProcessWSending() {
        var wnd = $find("<%= modalConfirmCPLProcessWSending.ClientID %>");
        wnd.close();
    }

    function confirmSending() {
        if (validEntryData()) {
            confirmSendingPostBack();
        }
    }
    function confirmWSending() {
        confirmWSendingPostBack();
    }

    function confirmSendingPostBack() {
        __doPostBack('<%= btnbConfirmSending.UniqueID %>', '');
     }
     function confirmWSendingPostBack() {
         __doPostBack('<%= btnbConfirmWSending.UniqueID %>', '');
     }

    function validEntryData() {

        const rbUser = $find("<%= rcbUser.ClientID %>");

        if (rbUser.get_enabled() == false) {
            const email = $find("<%= txtdata2.ClientID %>").get_value();
            const firstname = $find("<%= txtdata1_1.ClientID %>").get_value();
            const lastname = $find("<%= txtdata1_2.ClientID %>").get_value();
            const username = $find("<%= txtdata1_3.ClientID %>").get_value();
            const role = $find("<%= rcbRoles.ClientID %>").get_value();

            if (firstname === "") {
                showMessage("The first name of the user is not completed.");
                return false;
            }

            if (lastname === "") {
                showMessage("The last name of the user is not completed.");
                return false;
            }

            if (username === "") {
                showMessage("The Username field is not completed.");
                return false;
            }

            if (!validEmail(email)) {
                showMessage("The email is not valid.");
                return false;
            }
            if (role === "") {
                showMessage("You must select a Role.");
                return false;
            }
        } else {
            if (rbUser.get_value() === "") {
                showMessage("You must select a User.");
                return false;
            }
        }
        const message = $find("<%= txtMultiline.ClientID %>").get_value();
        if (message === "") {
            showMessage("You must write a message.");
            return false;
        }
        return true;

        function showMessage(message) {

            Toastify({
                text: message,
                duration: 2000,
                gravity: "top",
                position: "left",
                backgroundColor: "#4CAF50",
                className: "toast-big"
            }).showToast();

        }

        function validEmail(email) {
            const pattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            return pattern.test(email);
        }
    }

    function triggerLostFocus() {
        __doPostBack('<%= txtdata1_1.UniqueID %>', '');
    }

    function onFacultySelected() {
     
        const role = $find("<%= rcbRoles.ClientID %>").get_text();

         var subject = document.getElementById("divSubject");

        if (role == "Faculty") {
            subject.style.display = "block";
        } else {
          
            subject.style.display = "none";
        }
    }

</script>


</html>
