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
        .custom-radwindow .rwTitleBar {
            background-color: #1E3964 !important; /* Custom blue color */
        }
        .custom-radwindow .rwTitleBar .rwTitle {
            color: #FFFFFF !important; /* White text color */
        }
        .custom-radwindow .rwContent {
            background-color: #FFFFFF !important; /* White background for content */
        }
        .custom-radwindow-warning .rwTitleBar {
            background-color: #961A1D !important;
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
            oWindow.close("submit");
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
            <telerik:RadWindow ID="rwCreateFacultyUserWithSubject" runat="server" Modal="true" Width="450px" Height="575px" Behaviors="Close, Move, Resize" KeepInScreenBounds="true" VisibleStatusbar="false" Title="Add New Faculty User" OnClientClose="closeAdditionalPopup" CssClass="custom-radwindow" />
            <telerik:RadWindow ID="rwUpdateFacultyUserWithSubject" runat="server" Modal="true" Width="600px" Height="450px" Behaviors="Close, Move, Resize" KeepInScreenBounds="true" VisibleStatusbar="false" Title="Update Existing User" OnClientClose="closeAdditionalPopup" CssClass="custom-radwindow" />
            <telerik:RadWindow ID="rwCreateUserWithArticulationOfficer" runat="server" NavigateUrl="CreateArticulationOfficer.aspx" Modal="true" Width="450px" Height="510px" Behaviors="Close, Move, Resize" KeepInScreenBounds="true" VisibleStatusbar="false" Title="Add New Articulation Officer" OnClientClose="closeAdditionalPopup" CssClass="custom-radwindow" />
            <telerik:RadWindow ID="rwUpdateUserWithArticulationOfficer" runat="server" NavigateUrl="UpdateUserWithArticulationOfficer.aspx" Modal="true" Width="600px" Height="450px" Behaviors="Close, Move, Resize" KeepInScreenBounds="true" VisibleStatusbar="false" Title="Update Existing User" OnClientClose="closeAdditionalPopup" CssClass="custom-radwindow" />
            <telerik:RadWindow ID="rwBypassAssignmentWarning" runat="server" Modal="true" Width="450px" Height="350px" Behaviors="Move, Resize" KeepInScreenBounds="true" VisibleStatusbar="false" Title="Warning" CssClass="custom-radwindow-warning">
                <ContentTemplate>
                    <div style="padding:1rem;display:flex;flex-direction:column;gap:1rem;">
                        <telerik:RadLabel ID="rlWarningText" runat="server" Text="By proceeding without assigning faculty or AO, this articulation cannot move forward until users are assigned. Setting up faculty users for the required subjects and sending notifications from 'Set up Workflow/Users' section of the Ambassador screen is required to complete the process." ForeColor="Black"></telerik:RadLabel>
                        <telerik:RadButton ID="rbAgreeWarning" runat="server" Text="I agree" OnClientClicked="closeBypassAssignmentWarningWindow" AutoPostBack="false" BackColor="#1E3964" ForeColor="#F2F3F4" style="border-radius: 6px;" Width="100%"></telerik:RadButton>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
            <telerik:RadWindow ID="rwSharedCurriculum" runat="server" Modal="true" Width="450px" Height="450px" Behaviors="Move, Resize" KeepInScreenBounds="true" VisibleStatusbar="false" Title="Shared Curriculum" CssClass="custom-radwindow">
                <ContentTemplate>
                    <div style="padding:1rem;display:flex;flex-direction:column;gap:1rem;">
                        <div id="sharedCurriculumAlert" runat="server" class="attention-box">
                            <telerik:RadLabel ID="rlSharedCurriculumAlertHeader" runat="server" Text="Attention needed" ForeColor="#9B6205" Font-Bold="True"></telerik:RadLabel>
                            <br />
                            <telerik:RadLabel ID="rlSharedCurriculumAlertText" Text="Please notify the following colleges to ensure they have the necessary faculty and articulation officers assigned for the articulation process." runat="server" ForeColor="#B18430"></telerik:RadLabel>
                        </div>
                        <div>
                            <telerik:RadLabel ID="rlSharedCurriculumCourseText" runat="server" ForeColor="Black"></telerik:RadLabel>
                            <telerik:RadLabel ID="rlSharedCurriculumCollegeText" runat="server" ForeColor="Black"></telerik:RadLabel>
                        </div>
                        <telerik:RadButton ID="rbAgreeSharedCurriculum" runat="server" Text="Continue" OnClientClicked="closeArticulationPresubmissionWindow" AutoPostBack="false" BackColor="#1E3964" ForeColor="#F2F3F4" style="border-radius: 6px;" Width="100%"></telerik:RadButton>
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
                    <div style="display:flex;flex-direction:column;gap:1rem;">
                        <div style="display:flex;flex-direction:column;gap:1rem;min-height:325px;">
                            <div id="noFacultyUserForSubjectAlert" runat="server" class="attention-box" Visible="false">
                                <telerik:RadLabel ID="rlNoFacultyUserForSubjectAlertHeader" runat="server" Text="Attention needed" ForeColor="#9B6205" Font-Bold="True"></telerik:RadLabel>
                                <br />
                                <telerik:RadLabel ID="rlNoFacultyUserForSubjectAlertText" runat="server" ForeColor="#B18430"></telerik:RadLabel>
                            </div>
                            <div runat="server" id="facultyUserWithSubjectRadGrids" style="display:flex;flex-direction:column;gap:1rem;"></div>
                            <div style="display:flex;flex-direction:column;gap:1rem;">
                                <telerik:RadButton ID="rbAddFacultyUser" runat="server" Text="Add New Faculty User" BackColor="#1E3964" ForeColor="#F9F9F1" OnClientClicked="openCreateFacultyUserWithSubjectRadWindow" AutoPostBack="false" style="border-radius: 6px;"></telerik:RadButton>
                                <telerik:RadButton ID="rbAssignExistingUser" runat="server" Text="Update Existing User" BackColor="#1E3964" ForeColor="#F9F9F1" OnClientClicked="openUpdateFacultyUserWithSubjectRadWindow" AutoPostBack="false" style="border-radius: 6px;"></telerik:RadButton>
                            </div>
                        </div>
                        <div style="text-align: right;">
                            <telerik:RadButton ID="rbNextFromFacultyUser" runat="server" Text="Next" OnClientClicked="nextActiveStep" AutoPostBack="false" BackColor="#1E3964" ForeColor="#F9F9F1" style="border-radius: 6px;"></telerik:RadButton>
                        </div>
                    </div>
                </telerik:RadWizardStep>
                <telerik:RadWizardStep ID="rwsArticulationOfficers" runat="server" Title="Articulation Officer">
                    <div style="display:flex;flex-direction:column;gap:1rem;">
                        <asp:SqlDataSource ID="sdsGetCollegeArticulationOfficers" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
                            SelectCommand="GetCollegeArticulationOfficers" 
                            SelectCommandType="StoredProcedure">
                            <SelectParameters>
                                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                        <div style="display:flex;flex-direction:column;gap:1rem;min-height:325px;">
                            <div id="noArticulationOfficersAlert" runat="server" class="attention-box" Visible="false">
                                <telerik:RadLabel ID="rlNoArticulationOfficersAlertHeader" runat="server" Text="Attention needed" ForeColor="#9B6205" Font-Bold="True"></telerik:RadLabel>
                                <br />
                                <telerik:RadLabel ID="rlNoArticulationOfficersAlertText" runat="server" Text="No articulation officers is assigned" ForeColor="#B18430"></telerik:RadLabel>
                            </div>
                            <telerik:RadGrid ID="rgArticulationOfficers" runat="server" AutoGenerateColumns="false" DataSourceID="sdsGetCollegeArticulationOfficers">
                                <ClientSettings>
                                    <Scrolling AllowScroll="true" ScrollHeight="200px"/>
                                </ClientSettings>
                                <MasterTableView>
                                    <Columns>
                                        <telerik:GridBoundColumn DataField="FullName" HeaderText="Full Name" UniqueName="FullName" />
                                        <telerik:GridBoundColumn DataField="Email" HeaderText="Email" UniqueName="Email" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                            <div style="display:flex;flex-direction:column;gap:1rem;">
                                <telerik:RadButton ID="rbAddArticulationOfficer" runat="server" Text="Add New Articulation Officer" BackColor="#1E3964" ForeColor="#F9F9F1" OnClientClicked="openCreateUserWithArticulationOfficerRadWindow" AutoPostBack="false" style="border-radius: 6px;"></telerik:RadButton>
                                <telerik:RadButton ID="rbAssignExistingUserArticulationOfficer" runat="server" Text="Update Existing User" BackColor="#1E3964" ForeColor="#F9F9F1" OnClientClicked="openUpdateUserWithArticulationOfficerRadWindow" AutoPostBack="false" style="border-radius: 6px;"></telerik:RadButton>
                            </div>
                        </div>
                        <div style="text-align: right;">
                            <telerik:RadButton ID="rbPreviousFromArticulationOfficer" runat="server" Text="Previous" OnClientClicked="previousActiveStep" AutoPostBack="false" BackColor="#1E3964" ForeColor="#F9F9F1" style="border-radius: 6px;"></telerik:RadButton>
                            <telerik:RadButton ID="rbNextFromArticulationOfficer" runat="server" Text="Next" OnClientClicked="nextActiveStep" AutoPostBack="false" BackColor="#1E3964" ForeColor="#F9F9F1" style="border-radius: 6px;"></telerik:RadButton>
                        </div>
                    </div>
                </telerik:RadWizardStep>
                <telerik:RadWizardStep ID="rwsFinalizeUsersForArticulation" runat="server" Title="Finalize">
                    <div style="display:flex;flex-direction:column;gap:1rem;">
                        <div id="alertSection" style="display:flex;flex-direction:column;gap:1rem;min-height:325px;">
                            <div id="finalizeUsersAlert" runat="server" class="attention-box">
                                <telerik:RadLabel ID="rlFinalizeUsersAlertHeader" runat="server" Text="Note" ForeColor="#9B6205" Font-Bold="True"></telerik:RadLabel>
                                <br />
                                <telerik:RadLabel ID="rlFinalizeUsersAlertText" runat="server" Text="By selecting 'submit', your selection of faculty and articulation officers will have access to take action on this articulation." ForeColor="#B18430"></telerik:RadLabel>
                            </div>
                            <div id="bypassStagesAlert" runat="server" class="attention-box" visible="false">
                                <telerik:RadLabel ID="rlBypassStagesAlertHeader" runat="server" Text="" ForeColor="#9B6205" Font-Bold="True"></telerik:RadLabel>
                                <br />
                                <telerik:RadLabel ID="rlBypassStagesAlertText" runat="server" Text="By proceeding without assigning faculty or AO, this articulation cannot move forward until users are assigned. Setting up faculty users for the required subjects and sending notifications from 'Set up Workflow/Users' section of the Ambassador screen is required to complete the process." ForeColor="#B18430"></telerik:RadLabel>
                            </div>
                        </div>
                        <div style="text-align: right;">
                            <telerik:RadButton ID="rbPreviousFromFinalize" runat="server" Text="Previous" OnClientClicked="previousActiveStep" AutoPostBack="false" BackColor="#1E3964" ForeColor="#F9F9F1" style="border-radius: 6px;"></telerik:RadButton>
                            <telerik:RadButton ID="rbSubmit" runat="server" Text="Submit" BackColor="#1E3964" ForeColor="#F2F3F4" style="border-radius: 6px;" OnClick="rbSubmit_OnClick"></telerik:RadButton>
                        </div>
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
        function closeAdditionalPopup() {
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
