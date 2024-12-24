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
            margin-bottom: 1rem;
        }
        .button-stack {
            display: flex;
            flex-direction: column;
            gap: 10px; /* Space between buttons */
        }
        .custom-radwindow .rwTitleBar {
            background-color: #203864 !important; /* Custom blue color */
        }
        .custom-radwindow .rwTitleBar .rwTitle {
            color: #FFFFFF !important; /* White text color */
        }
        .custom-radwindow .rwContent {
            background-color: #FFFFFF !important; /* White background for content */
        }
        .custom-radwindow-warning .rwTitleBar {
            background-color: #DE3131 !important;
        }
        .custom-radwindow-warning .rwTitleBar .rwTitle {
            color: #FFFFFF !important;
        }
        .custom-radwindow-warning .rwContent {
            background-color: #FFFFFF !important; /* White background for content */
        }
    </style>
    <script type="text/javascript">
        function closeArticulationPresubmissionWindow() {
            var oWindow = GetArticulationPresubmissionRadWindow();
            oWindow.close();
        }

        function GetArticulationPresubmissionRadWindow() {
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
    <telerik:RadWindowManager ID="RadWindowManager1" runat="server">
        <Windows>
            <telerik:RadWindow ID="rwCreateFacultyUserWithSubject" runat="server" Modal="true" Width="450px" Height="510px" Behaviors="Close, Move, Resize" KeepInScreenBounds="true" VisibleStatusbar="false" Title="Add Faculty User" OnClientClose="closeCreateFacultyUserWithSubjectRadWindow" CssClass="custom-radwindow" />
            <telerik:RadWindow ID="rwUpdateFacultyUserWithSubject" runat="server" Modal="true" Width="450px" Height="400px" Behaviors="Close, Move, Resize" KeepInScreenBounds="true" VisibleStatusbar="false" Title="Assign Existing Faculty User With Subject" OnClientClose="closeUpdateFacultyUserWithSubjectRadWindow" CssClass="custom-radwindow" />
            <telerik:RadWindow ID="rwCreateUserWithArticulationOfficer" runat="server" NavigateUrl="CreateArticulationOfficer.aspx" Modal="true" Width="450px" Height="510px" Behaviors="Close, Move, Resize" KeepInScreenBounds="true" VisibleStatusbar="false" Title="Add Articulation Officer" OnClientClose="closeCreateUserWithArticulationOfficerRadWindow" CssClass="custom-radwindow" />
            <telerik:RadWindow ID="rwUpdateUserWithArticulationOfficer" runat="server" NavigateUrl="UpdateUserWithArticulationOfficer.aspx" Modal="true" Width="450px" Height="400px" Behaviors="Close, Move, Resize" KeepInScreenBounds="true" VisibleStatusbar="false" Title="Assign Existing User With AO" OnClientClose="closeUpdateUserWithArticulationOfficerRadWindow" CssClass="custom-radwindow" />
            <telerik:RadWindow ID="rwBypassAssignmentWarning" runat="server" Modal="true" Width="450px" Height="350px" Behaviors="Move, Resize" KeepInScreenBounds="true" VisibleStatusbar="false" Title="Warning" CssClass="custom-radwindow-warning">
                <ContentTemplate>
                    <div style="padding:1rem;display:flex;flex-direction:column;gap:1rem;">
                        <telerik:RadLabel ID="rlWarningText" runat="server" Text="By proceeding without assigning faculty or AO, this articulation cannot move forward until users are assigned. Setting up faculty users for the required subjects and sending notifications from 'Set up Workflow/Users' section of the Ambassador screen is required to complete the process." ForeColor="#DE3131"></telerik:RadLabel>
                        <telerik:RadButton ID="rbAgreeWarning" runat="server" Text="I agree" OnClientClicked="closeBypassAssignmentWarningWindow" AutoPostBack="false" BackColor="#000000" ForeColor="#F9F9F9" style="border-radius: 6px;" Width="100%"></telerik:RadButton>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>
    <div style="padding: 1rem;">
        <div style="text-align:center;">
            <telerik:RadCheckBox ID="rcbBypassAssignment" runat="server" AutoPostBack="false" OnClientClicked="toggleSubmitButton" Visible="false"/>
        </div>
        <telerik:RadWizard ID="rwArticulationWizard" runat="server" Width="100%" DisplayNavigationButtons="false">
            <WizardSteps>
                <telerik:RadWizardStep ID="rwsFacultyUsersWithSubject" runat="server" Title="Faculty">
                    <div>
                        <asp:SqlDataSource ID="sdsGetCollegeFacultyUsers" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
                            SelectCommand="GetCollegeFacultyUsers" 
                            SelectCommandType="StoredProcedure">
                            <SelectParameters>
                                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                        <div id="noFacultyUserForSubjectAlert" runat="server" class="attention-box" style="margin-bottom: 160px;">
                            <telerik:RadLabel ID="rlNoFacultyUserForSubjectAlertHeader" runat="server" Text="Attention needed" ForeColor="#9B6205" Font-Bold="True"></telerik:RadLabel>
                            <br />
                            <telerik:RadLabel ID="rlNoFacultyUserForSubjectAlertText" runat="server" Text="" ForeColor="#B18430"></telerik:RadLabel>
                        </div>
                        <telerik:RadGrid ID="rgFacultyUsers" runat="server" AutoGenerateColumns="false" DataSourceID="sdsGetCollegeFacultyUsers" style="margin-bottom: 1rem;">
                            <ClientSettings>
                              <Scrolling AllowScroll="true" ScrollHeight="240px"/>
                            </ClientSettings>
                            <MasterTableView>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="FullName" HeaderText="Full Name" UniqueName="FullName" />
                                    <telerik:GridBoundColumn DataField="Email" HeaderText="Email" UniqueName="Email" />
                                    <telerik:GridBoundColumn DataField="Subject" HeaderText="Subject" UniqueName="Subject" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                        <div class="button-stack">
                            <telerik:RadButton ID="rbAddFacultyUser" runat="server" Text="Add Faculty User" BackColor="#000000" ForeColor="#F9F9F9" OnClientClicked="openCreateFacultyUserWithSubjectRadWindow" AutoPostBack="false" style="border-radius: 6px;"></telerik:RadButton>
                            <telerik:RadButton ID="rbAssignExistingUser" runat="server" Text="Assign Existing Faculty User With Subject" BackColor="#000000" ForeColor="#F9F9F9" OnClientClicked="openUpdateFacultyUserWithSubjectRadWindow" AutoPostBack="false" style="margin-bottom: 1rem; border-radius: 6px;"></telerik:RadButton>
                        </div>
                        <div style="text-align: right;">
                            <telerik:RadButton ID="rbNextFromFacultyUser" runat="server" Text="Next" OnClientClicked="nextActiveStep" AutoPostBack="false" BackColor="#203864" ForeColor="#F9F9F1" style="border-radius: 6px;"></telerik:RadButton>
                        </div>
                    </div>
                </telerik:RadWizardStep>
                <telerik:RadWizardStep ID="rwsArticulationOfficers" runat="server" Title="Articulation Officer">
                    <div>
                        <asp:SqlDataSource ID="sdsGetCollegeArticulationOfficers" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
                            SelectCommand="GetCollegeArticulationOfficers" 
                            SelectCommandType="StoredProcedure">
                            <SelectParameters>
                                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                        <div id="noArticulationOfficersAlert" runat="server" class="attention-box" style="margin-bottom: 160px;">
                            <telerik:RadLabel ID="rlNoArticulationOfficersAlertHeader" runat="server" Text="Attention needed" ForeColor="#9B6205" Font-Bold="True"></telerik:RadLabel>
                            <br />
                            <telerik:RadLabel ID="rlNoArticulationOfficersAlertText" runat="server" Text="No articulation officers is assigned" ForeColor="#B18430"></telerik:RadLabel>
                        </div>
                        <telerik:RadGrid ID="rgArticulationOfficers" runat="server" AutoGenerateColumns="false" DataSourceID="sdsGetCollegeArticulationOfficers" style="margin-bottom: 1rem;">
                            <ClientSettings>
                                <Scrolling AllowScroll="true" ScrollHeight="240px"/>
                            </ClientSettings>
                            <MasterTableView>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="FullName" HeaderText="Full Name" UniqueName="FullName" />
                                    <telerik:GridBoundColumn DataField="Email" HeaderText="Email" UniqueName="Email" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                        <div class="button-stack">
                            <telerik:RadButton ID="rbAddArticulationOfficer" runat="server" Text="Add Articulation Officer" BackColor="#000000" ForeColor="#F9F9F9" OnClientClicked="openCreateUserWithArticulationOfficerRadWindow" AutoPostBack="false" style="border-radius: 6px;"></telerik:RadButton>
                            <telerik:RadButton ID="rbAssignExistingUserArticulationOfficer" runat="server" Text="Assign Existing User With Articulation Officer Role" BackColor="#000000" ForeColor="#F9F9F9" OnClientClicked="openUpdateUserWithArticulationOfficerRadWindow" AutoPostBack="false" style="margin-bottom: 1rem; border-radius: 6px;"></telerik:RadButton>
                        </div>
                        <div style="text-align: right;">
                            <telerik:RadButton ID="rbPreviousFromArticulationOfficer" runat="server" Text="Previous" OnClientClicked="previousActiveStep" AutoPostBack="false" BackColor="#203864" ForeColor="#F9F9F1" style="border-radius: 6px;"></telerik:RadButton>
                            <telerik:RadButton ID="rbNextFromArticulationOfficer" runat="server" Text="Next" OnClientClicked="nextActiveStep" AutoPostBack="false" BackColor="#203864" ForeColor="#F9F9F1" style="border-radius: 6px;"></telerik:RadButton>
                        </div>
                    </div>
                </telerik:RadWizardStep>
                <telerik:RadWizardStep ID="rwsFinalizeUsersForArticulation" runat="server" Title="Finalize">
                    <div id="alertSection">
                        <div id="finalizeUsersAlert" runat="server" class="attention-box">
                            <telerik:RadLabel ID="rlFinalizeUsersAlertHeader" runat="server" Text="Attention needed" ForeColor="#9B6205" Font-Bold="True"></telerik:RadLabel>
                            <br />
                            <telerik:RadLabel ID="rlFinalizeUsersAlertText" runat="server" Text="By submitting, your selection of faculty users and articulation officers will be involved in this articulation's process." ForeColor="#B18430"></telerik:RadLabel>
                        </div>
                        <div id="bypassStagesAlert" runat="server" class="attention-box" visible="false">
                            <telerik:RadLabel ID="rlBypassStagesAlertHeader" runat="server" Text="" ForeColor="#9B6205" Font-Bold="True"></telerik:RadLabel>
                            <br />
                            <telerik:RadLabel ID="rlBypassStagesAlertText" runat="server" Text="" ForeColor="#B18430"></telerik:RadLabel>
                        </div>
                    </div>
                    <div style="text-align: right;">
                        <telerik:RadButton ID="rbPreviousFromFinalize" runat="server" Text="Previous" OnClientClicked="previousActiveStep" AutoPostBack="false" BackColor="#203864" ForeColor="#F9F9F1" style="border-radius: 6px;"></telerik:RadButton>
                        <telerik:RadButton ID="rbSubmit" runat="server" Text="Submit" OnClientClicked="closeArticulationPresubmissionWindow" BackColor="#203864" ForeColor="#F2F3F4" style="border-radius: 6px;"></telerik:RadButton>
                        </div>
                </telerik:RadWizardStep>
            </WizardSteps>
        </telerik:RadWizard>
    </div>
    <script type="text/javascript">
        function nextActiveStep() {
            var radWizardController = $find("<%= rwArticulationWizard.ClientID%>");
            // get current step user is on
            var currentStepIndex = radWizardController.get_activeIndex();
            // loop through steps after current step to find the next enabled step
            for (var i = currentStepIndex + 1; i < radWizardController.get_wizardSteps().get_count(); i++) {
                var step = radWizardController.get_wizardSteps().getWizardStep(i);
                // if step is enabled, move user to that step and stop since we found the next active step
                if (step.get_enabled()) {
                    step.set_active(true);
                    break;
                }
            }
        }
        function previousActiveStep() {
            var radWizardController = $find("<%= rwArticulationWizard.ClientID%>");
            // get current step user is on
            var currentStepIndex = radWizardController.get_activeIndex();
            // loop through steps before current step to find the previous enabled step
            for (var i = currentStepIndex - 1; i >= 0; i--) {
                var step = radWizardController.get_wizardSteps().getWizardStep(i);
                // if step is enabled, move user to that step and stop since we found the previous active step
                if (step.get_enabled()) {
                    step.set_active(true);
                    break;
                }
            }
        }

        function openCreateFacultyUserWithSubjectRadWindow() {
            var oWnd = $find("<%= rwCreateFacultyUserWithSubject.ClientID %>");
            oWnd.show();
        }
        function openUpdateFacultyUserWithSubjectRadWindow() {
            var oWnd = $find("<%= rwUpdateFacultyUserWithSubject.ClientID %>");
            oWnd.show();
        }
        function openUpdateUserWithArticulationOfficerRadWindow() {
            var oWnd = $find("<%= rwUpdateUserWithArticulationOfficer.ClientID %>");
            oWnd.show();
        }
        function openCreateUserWithArticulationOfficerRadWindow() {
            var oWnd = $find("<%= rwCreateUserWithArticulationOfficer.ClientID %>");
            oWnd.show();
        }
        function closeUpdateUserWithArticulationOfficerRadWindow() {
            location.reload();
        }
        function closeUpdateFacultyUserWithSubjectRadWindow() {
            location.reload();
        }
        function closeCreateFacultyUserWithSubjectRadWindow() {
            location.reload();
        }
        function closeCreateUserWithArticulationOfficerRadWindow() {
            location.reload();
        }
        function toggleSubmitButton(sender, args) {
            var submitButton = $find("<%= rbSubmit.ClientID %>");
            submitButton.set_enabled(sender.get_checked());

            if (sender.get_checked()) {
                var warningWindow = $find("<%= rwBypassAssignmentWarning.ClientID %>");
                warningWindow.show();
                var RadWizardProject = $find("<%= rwArticulationWizard.ClientID%>");
                RadWizardProject.get_wizardSteps().getWizardStep(2).set_active(true);
            }
            else {
                var RadWizardProject = $find("<%= rwArticulationWizard.ClientID%>");
                var wizardSteps = RadWizardProject.get_wizardSteps();
                for (var i = 0; i < wizardSteps.get_count(); i++) {
                    var step = wizardSteps.getWizardStep(i);
                    if (step.get_enabled()) {
                        step.set_active(true);
                        break;
                    }
                }
            }
        }
        function closeBypassAssignmentWarningWindow() {
            var warningWindow = $find("<%= rwBypassAssignmentWarning.ClientID %>");
            warningWindow.close();
        }
    </script>
    </form>
</body>
</html>
