<%@ Page Title="" Language="C#" Async="true" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="Ambassador.aspx.cs" Inherits="ems_app.modules.settings.Ambassador" %>

<%@ Register Src="~/UserControls/DataUpdateChoice.ascx" TagPrefix="uc" TagName="DataUploadChoice" %>
<%@ Register Src="~/UserControls/CourseEdit.ascx" TagPrefix="uc" TagName="CourseEdit" %>
<%@ Register Src="~/UserControls/CollegeCPLSettings.ascx" TagPrefix="uc" TagName="CollegeCPLSettings" %>


<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
    <link href="https://cdnjs.cloudflare.com/ajax/libs/intro.js/4.3.0/introjs.min.css" rel="stylesheet" />
    <style>
        .RadWizard .rwzContent {
            overflow: hidden !important;
        }

        .introjs-tooltip {
            max-width: fit-content !important;
            max-width: fit-content !important;
            min-width: 450px !important;
        }

        .introjs-tooltiptext {
            font-size: 14px !important;
        }

        .RadToolTip.rtRoundedCorner .rtContent {
            margin-right: 20px;
        }

        .SignUpImageMargin {
            margin-top: 200px;
        }

        .rbShowAll {
            padding: 5px !important;
        }

        .checkboxStage label {
            display: none !important;
        }

        .rwzFinish {
            display: none !important;
        }

        .tbTextCenter {
            text-align: center !important;
        }

        .edit-column {
            width: 30px !important;
            min-width: 30px !important;
            max-width: 30px !important;
            overflow: hidden;
        }

        .alert {
            border: none;
        }
        .iframe {
            border: 0;
            /* width: 100px; */
            width: 100% !important;
        }

        .col-7 {
            display: flex;
	        flex: 1 1 auto !important;
	        width: auto !important;
        }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="h2" id="SystemTitle" runat="server">MAP Ambassador</p>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hfAmbassadorSetupID" runat="server" />
    <asp:HiddenField ID="hfDomain" runat="server" />
    <div class="row d-flex justify-content-end">
        <telerik:RadLabel ID="RadLabel1" runat="server" Text="Show Tooltips" Width="100px"></telerik:RadLabel>
        <telerik:RadSwitch ID="rsTooltips" runat="server" Width="65px" AutoPostBack="true" Checked="true" OnCheckedChanged="rsTooltips_CheckedChanged">
            <ToggleStates>
                <ToggleStateOn Text="Yes" />
                <ToggleStateOff Text="No" />
            </ToggleStates>
        </telerik:RadSwitch>
    </div>
    <telerik:RadWizard RenderMode="Lightweight" ID="RadWizard1" runat="server" Width="100%" Skin="Material"  OnActiveStepChanged="RadWizard1_ActiveStepChanged">
        <WizardSteps>
            <telerik:RadWizardStep Title="Contact Log" StepType="Start" CssClass="additional-information">
                <asp:Panel runat="server" ID="pnlAdditionalContacts" CssClass="row">
                    <div class="col-6 col-md-4">
                        <fieldset class="map-workflow">
                            <h2 id="legendMapWorkflow" style="font-size: 18px !important; padding: 10px 0;" runat="server">MAP Workflow <span style="font-size: 13px !important;"><i class='fa fa-question-circle'></i></span></h2>
                            <telerik:RadToolTip ManualClose="true" ID="RadToolTip1" TargetControlID="legendMapWorkflow" runat="server" Text="The workflow consists of users who have an active role assignment within MAP.  This list can help keep record of the primary user in each role. There are 5 user types to which a person can be assigned: Ambassador, Initiator, Faculty, Articulation Officer, Implementation. Multiple people can be placed in each role. To assign user roles, visit the User module under Settings within the Main Menu." Width="500px"></telerik:RadToolTip>
                            <div class="row">
                                <div class="col-3 d-flex align-items-end">
                                    <label>MAP Ambassador (Yourself)</label>
                                </div>
                                <div class="col-9">
                                    <telerik:RadTextBox ID="rtbLeadManager" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                    <asp:Label runat="server" ID="iconMAPAmbassador" Text="<i class='fa fa-question-circle'></i>" />
                                    <telerik:RadToolTip ManualClose="true" ID="rttMAPAMbassador" TargetControlID="iconMAPAmbassador" runat="server" Text="The MAP Ambassador is the lead for the college MAP team. This role serves as the main point of contact with the statewide MAP Initiative Team and coordinator for the local college team. This role develops general knowledge of all MAP designated roles and tasks. The MAP Ambassador stays in contact with MAP Initiative Team to discuss updates, plans, training opportunities, and generate new ideas to maximize CPL for students." Width="500px"></telerik:RadToolTip>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-3 d-flex align-items-end">
                                    <label>MAP Ambassador Email</label>
                                </div>
                                <div class="col-9">
                                    <telerik:RadTextBox ID="rtbLeadManagerEmail" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true">
                                        <ClientEvents OnBlur="validateEmail" />
                                    </telerik:RadTextBox>
                                    <asp:Label ID="lblEmailError" runat="server" Text="Please enter a valid email address." ForeColor="Red" Font-Size="Small" Style="display:none;"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-3 d-flex align-items-end">
                                    <label>Initiator</label>
                                </div>
                                <div class="col-9">
                                    <telerik:RadTextBox ID="rtbLeadInitiator" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                    <asp:Label runat="server" ID="iconInitiator" Text="<i class='fa fa-question-circle'></i>" />
                                    <telerik:RadToolTip ManualClose="true" ID="rttInitiator" TargetControlID="iconInitiator" runat="server" Text="Not all colleges have an Initiator assigned to this role. Some rely on a counselor, articulation officer, or A&R staff for this function. Whether it is an initiator or counselor or otherwise, the role plays a key part in the success of the MAP process. The Initiator relies on their expertise in creating equivalencies to use MAP to link (or map) college courses with the appropriate credit recommendations. In MAP, these linkages are called Articulation Recommendations (ARs). Once an AR is created, it is automatically forwarded in the approval queue to the next approver (faculty in most cases)." Width="500px"></telerik:RadToolTip>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-3 d-flex align-items-end">
                                    <label>Initiator Email</label>
                                </div>
                                <div class="col-9">
                                    <telerik:RadTextBox ID="rtbLeadInitiatorEmail" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-3 d-flex align-items-end">
                                    <label>Faculty Lead</label>
                                </div>
                                <div class="col-9">
                                    <telerik:RadTextBox ID="rtbFacultyLead" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                    <asp:Label runat="server" ID="iconFaculty" Text="<i class='fa fa-question-circle'></i>" />
                                    <telerik:RadToolTip ManualClose="true" ID="rttFaculty" TargetControlID="iconFaculty" runat="server" Text="Not all colleges will have a MAP Faculty Lead assigned to this role. Instead, some colleges may divide the responsibilities among several Faculty Discipline Approvers.  Whether it is a MAP Faculty Lead or otherwise, the role is vitally important to ensure academic integrity of the approval process. The MAP Faculty Lead works with colleagues from a variety of disciplines to help them understand the MAP approval process for Military Credit for Prior Learning (MilCPL) and other Credit for Prior Learning (CPL). The overall goal is to build understanding and support for MilCPL and CPL while assisting faculty approvers to complete (or adopt) articulations for all possible courses at the college. " Width="500px">
                                    </telerik:RadToolTip>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-3 d-flex align-items-end">
                                    <label>Faculty Lead Email</label>
                                </div>
                                <div class="col-9">
                                    <telerik:RadTextBox ID="rtbFacultyLeadEmail" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-3 d-flex align-items-end">
                                    <label>Articulation Officer</label>
                                </div>
                                <div class="col-9">
                                    <telerik:RadTextBox ID="rtbArticulationOfficer" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                    <asp:Label runat="server" ID="iconArticulationOfficer" Text="<i class='fa fa-question-circle'></i>" />
                                    <telerik:RadToolTip ManualClose="true" ID="rttArticulationOffier" TargetControlID="iconArticulationOfficer" runat="server" Text="Not all colleges have an Articulation Officer assigned to this role. Some colleges may choose to bypass this step in the 4-tier approval process; others may assign a counselor to add notes to articulation decisions in MAP.  Whether it is an articulation officer or a counselor or otherwise, the role is important to ensure that all transfer considerations are noted on approved articulations. The Articulation Officer reviews faculty approved articulations and adds notes or considerations with respect to transferability of the articulated credit. These notes are available to counselors and initiators as they apply CPL to student records." Width="500px">
                                    </telerik:RadToolTip>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-3 d-flex align-items-end">
                                    <label>Articulation Officer Email</label>
                                </div>
                                <div class="col-9">
                                    <telerik:RadTextBox ID="rtbArticulationOfficerEmail" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                </div>
                            </div>
                        </fieldset>
                    </div>
                    <div class="col-6 col-md-4">
                        <fieldset class="veterans-resources">
                            <h2 id="legendVeteranResource" style="font-size: 18px !important; padding: 10px 0;" runat="server">Veterans Resource <span style="font-size: 13px !important;"><i class='fa fa-question-circle'></i></span></h2>
                            <telerik:RadToolTip ManualClose="true" ID="RadToolTip2" TargetControlID="legendVeteranResource" runat="server" Text="These representatives are the heart of military CPL at your campus. These contacts know the veteran student population and understand the skill sets they possess upon enrollment. Regarding articulation, these MAP team members are a vital resource in translating military learning to course credits." Width="500px"></telerik:RadToolTip>
                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>VPAA</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbVPAA" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                    <asp:Label runat="server" ID="iconVPAA" Text="<i class='fa fa-question-circle'></i>" />
                                    <telerik:RadToolTip ManualClose="true" ID="rttVPAA" TargetControlID="iconVPAA" runat="server" Text="The Vice President of Academic Affairs may or may not serve as the MAP Ambassador. Nevertheless, the VPAA plays a vital role in providing support and advocacy for CPL collegewide. If articulations are included in the Curriculum Committee consent agenda approval process, the VPAA may facilitate this. This role facilitates the appointment process for the various MAP roles and often makes determinations concerning funding from a variety of sources (SEA, SWF, HEERF, Grants, Foundation Grants) to support articulation activities." Width="500px"></telerik:RadToolTip>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>VPAA Email</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbVPAAEmail" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>School Certifying Official</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbSchoolCertifyngOfficial" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                    <asp:Label runat="server" ID="iconSchoolCert" Text="<i class='fa fa-question-circle'></i>" />
                                    <telerik:RadToolTip ManualClose="true" ID="rttSchoolCert" TargetControlID="iconSchoolCert" runat="server" Text="The School Certifying Official (SCO) will be responsible for all VA related matters that include certifying veterans utilizing educational benefits. SCO will provide general information on educational benefits and Credit for Prior Learning (CPL). The overall goal is to recruit and retain veterans by introducing MAP and utilizing outreach methods. " Width="500px"></telerik:RadToolTip>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>School Certifying Official Email</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbVeteranSchgoolCertifying" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>Veteran Rep/Counselor</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbVRCOfficial" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                    <asp:Label runat="server" ID="iconVetRep" Text="<i class='fa fa-question-circle'></i>" />
                                    <telerik:RadToolTip ManualClose="true" ID="rttVetRep" TargetControlID="iconVetRep" runat="server" Text="The JST Recipient will be notified when a potential student performs a search from the public <a href='https://veteransmapsearch.azurewebsites.net/default.aspx' target='_blank' style='text-decoration:underline;'>MAP Search Tool</a>. This user will require access to JST records within the Student/CPL Intake and should therefore be assigned the Ambassador or Initiator role. This person should work closely with the veteran population on your campus (i.e. Veterans Counselor or School Certifying Official)." Width="500px"></telerik:RadToolTip>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>Veteran Rep Email</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbVRCOfficialEmail" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                </div>
                            </div>
                        </fieldset>

                    </div>
                    <div class="col-6 col-md-4">
                        <fieldset class="institution-contacts">
                            <h2 id="legendInstitutionContacts" style="font-size: 18px !important; padding: 10px 0;" runat="server">Institution Contacts <span style="font-size: 13px !important;"><i class='fa fa-question-circle'></i></span></h2>
                            <telerik:RadToolTip ManualClose="true" ID="RadToolTip3" TargetControlID="legendInstitutionContacts" runat="server" Text="Individuals who may not necessarily have an active role in using the MAP Application but are part of the MAP Team at their college to promote CPL for their institution. Some roles within the institution contacts may need view access only to keep track of the CPL credits being awarded at their institutions." Width="500px"></telerik:RadToolTip>
                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>Primary Contact</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbPrimaryContact" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                    <asp:Label runat="server" ID="iconPrimaryContact" Text="<i class='fa fa-question-circle'></i>" />
                                    <telerik:RadToolTip ManualClose="true" ID="rttPrimaryContact" TargetControlID="iconPrimaryContact" runat="server" Text="This role serves as the primary point of contact with the MAP Leadership Team. Most often, the MAP Ambassador serves in this role. The primary contact forwards communications and information to college team members as needed and serves as a single point of contact between the colleges and the MAP." Width="500px"></telerik:RadToolTip>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>Primary Contact Email</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbPrimaryContactEmail" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true">
                                        <ClientEvents OnBlur="validateEmail2" />
                                    </telerik:RadTextBox>
                                     <asp:Label ID="lblErrorPrimaryContactEmail" runat="server" Text="Please enter a valid email address." ForeColor="Red" Font-Size="Small" Style="display:none;"></asp:Label>
                                </div>
                            </div>


                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>CPL Counselor Contact</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbCPLCouncelorContact" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                    <asp:Label runat="server" ID="iconCPLCouncelorContact" Text="<i class='fa fa-question-circle'></i>" />
                                    <telerik:RadToolTip ManualClose="true" ID="rttCPLCouncelorContact" TargetControlID="iconCPLCouncelorContact" runat="server" Text="This role serves as the CPL Counselor contact with the MAP Leadership Team." Width="500px"></telerik:RadToolTip>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>CPL Counselor Contact Email</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbCPLCouncelorContactEmail" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                </div>
                            </div>

                            
                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>CPL Coordinator</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbCPLCoordinator" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                    <asp:Label runat="server" ID="iconCPLCoordinator" Text="<i class='fa fa-question-circle'></i>" />
                                    <telerik:RadToolTip ManualClose="true" ID="RadToolTip4" TargetControlID="iconCPLCoordinator" runat="server" Text="A staff member who manages the Credit for Prior Learning (CPL) process, helping students earn college credit for skills and knowledge gained outside traditional classrooms through work experience, military training, or industry certifications." Width="500px"></telerik:RadToolTip>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>CPL Coordinator Email</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbCPLCoordinatorEmail" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>Academic Senate President</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbAcademicSenatePresident" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                    <asp:Label runat="server" ID="iconAcademicSenate" Text="<i class='fa fa-question-circle'></i>" />
                                    <telerik:RadToolTip ManualClose="true" ID="rttAcademicSenate" TargetControlID="iconAcademicSenate" runat="server" Text="The Academic Senate President plays a critical role in ensuring that policies and procedures associated with CPL are maintained at the college and district. MAP is unique in that it fundamentally relies on faculty for support and approval of CPL at the college. This is in alignment with participatory governance and 10+1. The Senate President sets the campus tone concerning the equitable acceptance of CPL at the college. Because not all faculty are familiar with the benefits of CPL for adult learners, nor the positive equity impact of CPL, we rely on the Senate leadership to educate and advocate for CPL among faculty colleagues." Width="500px"></telerik:RadToolTip>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>Academic Senate President Email</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbAcademicSenatePresidentEmail" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>College President</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbCEO" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                    <asp:Label runat="server" ID="iconCollegePresident" Text="<i class='fa fa-question-circle'></i>" />
                                    <telerik:RadToolTip ManualClose="true" ID="rttCollegePresident" TargetControlID="iconCollegePresident" runat="server" Text="The President/CEO supports the MAP Initiative vision to maximize CPL for veteran and other students by facilitating policy and procedure changes needed to advance CPL both locally and statewide." Width="500px"></telerik:RadToolTip>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>College President Email</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbCEOEmail" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>Curriculum Specialist</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbITContact" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                    <asp:Label runat="server" ID="iconCurriculumSpecialist" Text="<i class='fa fa-question-circle'></i>" />
                                    <telerik:RadToolTip ManualClose="true" ID="rttCurriculumSpecialist" TargetControlID="iconCurriculumSpecialist" runat="server" Text="The IT Contact is important during the initial configuration of MAP at the college. Because MAP can be used without additional course and program data (in vanilla form), the IT Contact may not be needed. For colleges that wish to include more complete course and program data (Course descriptions, SLOs, Courses in Programs, Cross Listed Course data, etc.), the It Contact will provide institution’s API integration or upload flat (csv) files directly into MAP.  Beyond providing periodic updates, IT Contact will have little to no responsibilities.  " Width="500px"></telerik:RadToolTip>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>Curriculum Specialist Email</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbITContactEmail" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>VPSS</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbVPSS" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                    <asp:Label runat="server" ID="iconVPSS" Text="<i class='fa fa-question-circle'></i>" />
                                    <telerik:RadToolTip ManualClose="true" ID="rttVPSS" TargetControlID="iconVPSS" runat="server" Text="The Vice President of Student Services (VPSS) plays a vital role in providing support and advocacy for CPL collegewide. The VPSS often oversees important CPL areas such as the Veterans Resource Center, Counseling, A&amp;R, and outreach. This role facilitates the appointment process for the various MAP roles (initiator, counselor, articulation officer) and often makes determinations concerning funding from a variety of sources to support CPL activities." Width="500px"></telerik:RadToolTip>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-4 d-flex align-items-end">
                                    <label>VPSS Email</label>
                                </div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbVPSSEmail" runat="server" Width="90%" CssClass="mt-1 mb-1" OnTextChanged="rtChangeManager_Changed" AutoPostBack="true"></telerik:RadTextBox>
                                </div>
                            </div>
                            <telerik:RadTextBox ID="rtbStatus" runat="server" Visible="false" Label="Status" Width="90%" CssClass="mt-1 mb-1" Display="false"></telerik:RadTextBox>
                            <telerik:RadTextBox ID="rtbVeterans" runat="server" Visible="false" Label="Veterans" Width="90%" CssClass="mt-1 mb-1" Display="false"></telerik:RadTextBox>
                        </fieldset>

                    </div>
                </asp:Panel>
            </telerik:RadWizardStep>
            <telerik:RadWizardStep Title="Set Up Workflow/Users" CssClass="workflow-configuration">
                <div class="row">
                    <div class="col-12">
                        <asp:SqlDataSource ID="sqlWorkflow" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select s.id, r.RoleName, s.BypassStage, r.RoleDescription, s.AutoApprovalNumberOfDays, sat.ApprovalTypeDescription from Stages s left outer join ROLES r on s.RoleId = r.RoleID left outer join StageApprovalType sat on s.EnforceApproval = sat.EnforceApproval and isnull(s.AutoApprovalNumberOfDays, 0) = isnull(sat.AutoApprovalNumberOfDays, 0) where s.CollegeId = @CollegeID and s.[Order] < 4 order by s.[Order]" UpdateCommand="UPDATE Stages SET BypassStage = @BypassStage, EnforceApproval = case when @AutoApprovalNumberOfDays > 0 then 0 else 1 end, AutoApprovalNumberOfDays = @AutoApprovalNumberOfDays WHERE id=@id">
                            <SelectParameters>
                                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                            </SelectParameters>
                            <UpdateParameters>
                                <asp:Parameter Name="id" Type="Int32" />
                                <asp:Parameter Name="BypassStage" Type="Boolean" />
                                <asp:Parameter Name="AutoApprovalNumberOfDays" Type="Int32" />
                            </UpdateParameters>
                        </asp:SqlDataSource>
                        <asp:SqlDataSource ID="sqlStageApprovalType" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select AutoApprovalNumberOfDays, ApprovalTypeDescription from StageApprovalType order by ID"></asp:SqlDataSource>
                        <p>
                            <asp:CheckBox runat="server" ID="chkSharedCurriculum" AutoPostBack="true" OnCheckedChanged="chkSharedCurriculum_CheckedChanged" />
                            Check here if you have a shared curriculum within any other college within your district
                        </p>
                        <asp:Panel ID="pnlSharedCurriculum" runat="server">
                            <p style="margin-left: 20px;">
                                <asp:CheckBox runat="server" ID="chkAutoApproveByMajority" AutoPostBack="true" OnCheckedChanged="chkAutoApproveByMajority_CheckedChanged" onclick="return confirmCheckBoxChange(this);" ClientIDMode="Static" />
                                <script type="text/javascript">
                                    function confirmCheckBoxChange(ctrl) {
                                        var checkbox = document.getElementById(ctrl.id);
                                        var dialog_msg = '';
                                        if (checkbox.checked) {
                                            dialog_msg = 'This update will enforce a 50+1% approval for your district, all sister colleges will be updated. Do you want to proceed ?';
                                        } else {
                                            dialog_msg = 'This update will enforce a 100% approval for your district, all sister colleges will be updated. Do you want to proceed ?';
                                        }
                                        if (confirm(dialog_msg)) {
                                            __doPostBack(ctrl.id, '');
                                        } else {
                                            return false;
                                        }
                                    }
                                </script>
                                If your college is part of a district and a majority (50+1%) of campuses within your district approves an articulation, it can be automatically moved forward at your college. Check this box to apply this rule.
                            </p>
                            <p style="margin-left: 20px;">
                                <asp:CheckBox runat="server" ID="chkAutoAdoptArticulations" AutoPostBack="true" OnCheckedChanged="chkAutoAdoptArticulations_CheckedChanged" />
                                Auto-Adopt Articulations from sister college and get notification mail
                            </p>
                            <p style="margin-left: 20px;">
                                <asp:CheckBox runat="server" ID="chkAllowFacultyNotifications" AutoPostBack="true" OnCheckedChanged="chkAllowFacultyNotifications_CheckedChanged" />
                                Allow Faculty Notification where Faculty of sister college gets notified
                            </p>
                        </asp:Panel>

                        <div style="display: none;">
                            <p>
                                <asp:CheckBox runat="server" ID="chkAutoPublish" AutoPostBack="true" OnCheckedChanged="chkAutoPublish_CheckedChanged" />
                                Finalized articulations should be published during the final, or Implementation, stage within MAP. Ambassadors can customize the option to “Publish” articulations automatically as they reach the final implementation stage. Check this box to enable the automatic publish feature.
                            </p>
                        </div>

                        <p>
                        <p>
                            <asp:CheckBox runat="server" ID="chckAllowEmailNotifTriggered" AutoPostBack="true" OnCheckedChanged="chkSetAllowEmailNotiTrig_CheckedChanged" />
                            Allow Automatic Email Notifications
                        </p>
                        <asp:Panel ID="pnlSendEmailButton" runat="server">
                            <p style="display: block; display:flex; gap:5px; justify-content:start; align-items:center;">
                                <telerik:RadButton ID="RadButton1" runat="server" Text="Resend Email Notifications" Width="180px" Primary="true" OnClick="rbSend_Noti_Click" AutoPostBack="true" CssClass="m-3"></telerik:RadButton>
                                <div style="display:none;">
                                <telerik:RadButton ID="rbProcessMajorityRulesAndNotify" runat="server" Text="Process Majority Rules And Notify" Width="180px" Primary="true" OnClick="rbProcessMajorityRulesAndNotify_Click" Visible="false" AutoPostBack="true" CssClass="m-3"></telerik:RadButton>
                                </div>
                            </p>
                        </asp:Panel>

        <div class="row" style="margin-bottom: 15px !important">
            <div class="col-md-12">
                <asp:SqlDataSource ID="sqlGetUnreadMessages" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetUnreadMessages" SelectCommandType="StoredProcedure">
                    <SelectParameters>
                        <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                        <asp:ControlParameter ControlID="hfDomain" ConvertEmptyStringToNull="false" Name="Domain" PropertyName="Value" Type="String" />
                    </SelectParameters>
                </asp:SqlDataSource>
                <telerik:RadGrid ID="RadGrid2" runat="server" AutoGenerateColumns="False" DataSourceID="sqlGetUnreadMessages" AllowPaging="True" PageSize="10" OnItemCreated="RadGrid2_ItemCreated" AllowFilteringByColumn="True">
                    <MasterTableView DataKeyNames="MessageID" HierarchyDefaultExpanded="false" AllowFilteringByColumn="True">
                        <Columns>
<%--                            <telerik:GridTemplateColumn HeaderText="Select" UniqueName="SelectColumn">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelect" runat="server" />
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>--%>

            <telerik:GridTemplateColumn HeaderText="Select" UniqueName="CheckBoxTemplateColumn" AllowFiltering="False">
                <HeaderTemplate>
                    <asp:CheckBox ID="chkSelectAll" runat="server" AutoPostBack="True" OnCheckedChanged="chkSelectAll_CheckedChanged" />
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:CheckBox ID="chkSelect" runat="server" AutoPostBack="false" />
                </ItemTemplate>
            </telerik:GridTemplateColumn>

<%--                            <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn">
                              <ItemTemplate>
                                <asp:CheckBox ID="chkSelect" runat="server" AutoPostBack="True" />
                              </ItemTemplate>
                              <HeaderTemplate>
                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="ToggleSelectedState" AutoPostBack="True" />
                              </HeaderTemplate>
                            </telerik:GridTemplateColumn>--%>
                            

                            <telerik:GridTemplateColumn HeaderText="Sent" UniqueName="StatusIcon" AllowFiltering="False">
                                <ItemTemplate>
                                    <asp:Image ID="imgStatus" runat="server" Width="20px" />
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>


                            <telerik:GridBoundColumn DataField="MessageID" HeaderText="Message ID" UniqueName="MessageID" Visible="false" />
                            
                            <telerik:GridBoundColumn DataField="course_area" HeaderText="Course/Area" UniqueName="course_area" AllowFiltering="True" />


                            <telerik:GridBoundColumn DataField="Criteria" HeaderText="Credit Recommendation" UniqueName="Criteria" AllowFiltering="True" />
                            <telerik:GridBoundColumn DataField="From_User" HeaderText="From User" UniqueName="From_User" Visible="false" />
                            <telerik:GridBoundColumn DataField="To_User" HeaderText="To User" UniqueName="To_User"  Visible="false" />
                            <telerik:GridBoundColumn DataField="url" UniqueName="url" Visible="false" />                             
                            <telerik:GridTemplateColumn HeaderText="Articulation Detail" UniqueName="art_detail" AllowFiltering="False">
                                <ItemTemplate>
                                    <asp:HyperLink ID="linkViewDetails" runat="server" Text="View Details" Target="_blank"></asp:HyperLink>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            
                            <telerik:GridBoundColumn DataField="ToUser" HeaderText="Sending To:" UniqueName="Email" AllowFiltering="True" />
<%--                            <telerik:GridBoundColumn DataField="MessageID" HeaderText="Message ID" UniqueName="MessageID" />
                            <telerik:GridBoundColumn DataField="From_User" HeaderText="From User" UniqueName="From_User" />
                            <telerik:GridBoundColumn DataField="To_User" HeaderText="To User" UniqueName="To_User" />
                            <telerik:GridBoundColumn DataField="ActionTaken" HeaderText="ActionTaken" UniqueName="ActionTaken" />
                            <telerik:GridBoundColumn DataField="Body" HeaderText="Body" UniqueName="Body" />
                            <telerik:GridBoundColumn DataField="Email" HeaderText="Email" UniqueName="Email" />
                            <telerik:GridBoundColumn DataField="IsSent" HeaderText="IsSent" UniqueName="IsSent" Visible="false" />--%>
                        </Columns>
                        <DetailTables>
                            <telerik:GridTableView runat="server" DataKeyNames="MessageID"  AllowPaging="False" AllowFilteringByColumn="False">
                                <ParentTableRelation>
                                    <telerik:GridRelationFields DetailKeyField="MessageID" MasterKeyField="MessageID" />
                                    <%--<telerik:GridRelationFields DetailKeyField="course_area" MasterKeyField="course_area" />--%>
                                </ParentTableRelation>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Body" HeaderText="Body" UniqueName="Body" AllowFiltering="False" />
                                </Columns>
                            </telerik:GridTableView>
                        </DetailTables>
                    </MasterTableView>
                    <PagerStyle Mode="NextPrevAndNumeric" />
                </telerik:RadGrid>
            </div>
        </div>



                        <%--                        <telerik:RadNotification ID="RadNotification1" runat="server" EnableRoundedCorners="true" Width="400px" Height="120px"
                            Skin="Web20" Position="Center" OffsetY="50" AutoCloseDelay="5000">
                        </telerik:RadNotification>--%>

                        <telerik:RadNotification ID="RadNotification1" runat="server" EnableRoundedCorners="true" Width="400px" Height="120px" Position="Center" OffsetY="50" AutoCloseDelay="5000">
                        </telerik:RadNotification>


                        <telerik:RadGrid ID="rgWorkflow" runat="server" CellSpacing="-1" DataSourceID="sqlWorkflow" Width="100%" AllowAutomaticUpdates="true" PageSize="20" AllowSorting="true" MasterTableView-AllowMultiColumnSorting="true" AllowFilteringByColumn="false" OnItemDataBound="rgWorkflow_ItemDataBound" OnItemCommand="rgWorkflow_ItemCommand">
                            <GroupingSettings CaseSensitive="false" />
                            <ExportSettings IgnorePaging="true" ExportOnlyData="true">
                            </ExportSettings>
                            <ClientSettings>
                                <Selecting AllowRowSelect="False" />
                            </ClientSettings>
                            <MasterTableView AutoGenerateColumns="False" DataSourceID="sqlWorkflow" DataKeyNames="id" CommandItemDisplay="Top" EditMode="Batch" PageSize="10" CommandItemSettings-ShowAddNewRecordButton="false" NoMasterRecordsText="No records to display" EnableNoRecordsTemplate="true" ShowHeadersWhenNoRecords="true" AllowFilteringByColumn="false" CommandItemSettings-ShowExportToExcelButton="true" AllowPaging="true" CommandItemSettings-ExportToExcelText="Export to Excel">
                                <NoRecordsTemplate>
                                    <p>No records to display</p>
                                </NoRecordsTemplate>
                                <BatchEditingSettings EditType="Cell" />
                                <CommandItemTemplate>
                                    <div class="commandItems">
                                        <telerik:RadButton ID="btnClear" runat="server" Text="Clear Filters" ButtonType="StandardButton" CommandName="Clear">
                                            <ContentTemplate>
                                                <i class='fa fa-refresh'></i>CLEAR FILTERS
                                            </ContentTemplate>
                                        </telerik:RadButton>
                                    </div>
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="id" UniqueName="id" Display="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn SortExpression="RoleName" HeaderText="Approval Stage" DataField="RoleName" UniqueName="Stage" AllowFiltering="True" ReadOnly="true" HeaderStyle-Width="190px" HeaderStyle-Font-Bold="true" ItemStyle-Font-Bold="false" ItemStyle-Font-Size="15px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn SortExpression="RoleDescription" HeaderText="Description" DataField="RoleDescription" UniqueName="RoleDescription" AllowFiltering="True" ReadOnly="true" HeaderStyle-Width="300px" HeaderStyle-Font-Bold="true" ItemStyle-Font-Bold="false" ItemStyle-Font-Size="15px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="250px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridTemplateColumn DataField="AutoApprovalNumberOfDays" DataType="System.Int32" HeaderText="No Approval Needed" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" HeaderStyle-Font-Bold="true" HeaderStyle-HorizontalAlign="Left" HeaderStyle-CssClass="workflow-noapprovalneeded" Display="false">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblApprovalType" Text='<%# Eval("ApprovalTypeDescription") %>'></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <telerik:RadDropDownList runat="server" ID="ddlApprovalType" DataSourceID="sqlStageApprovalType" DataValueField="AutoApprovalNumberOfDays" DataTextField="ApprovalTypeDescription"></telerik:RadDropDownList>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn DataField="BypassStage" DataType="System.Boolean" HeaderText="Bypass Stage" UniqueName="BypassStage" HeaderStyle-Width="110px" ItemStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="true" HeaderStyle-HorizontalAlign="Center" HeaderStyle-CssClass="workflow-bypassstage">
                                        <ItemTemplate>
                                            <asp:CheckBox runat="server" AutoPostBack="true" ID="CheckBox1" Text='Test' Enabled="true" Checked='<%# Convert.ToBoolean(Eval("BypassStage")) %>' onclick="checkBoxClick(this, event);" CssClass="checkboxStage" OnCheckedChanged="cbBypass_OnCheckChanged"/>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:CheckBox runat="server" ID="CheckBox2" />
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </div>
<%--                    <div class="col-12 text-right">
                        <telerik:RadLinkButton ID="RadLinkButton1" runat="server" Text="Add Users" Font-Bold="true" NavigateUrl="~/modules/security/Users.aspx" Target="_blank" CssClass="add-users"></telerik:RadLinkButton>
                        <telerik:RadLinkButton ID="RadLinkButton2" runat="server" Text="Configure Veteran Letter Template" Font-Bold="true" NavigateUrl="~/modules/settings/Templates.aspx" Target="_blank" CssClass="VeteranLetter" Visible="false"></telerik:RadLinkButton>
                    </div>--%>
                </div>
            </telerik:RadWizardStep>
            <telerik:RadWizardStep Title="College Data" ValidationGroup="CollegeSetup" CausesValidation="true" CssClass="college-setup">
                <div class="row">
                    <asp:SqlDataSource ID="sqlStudentCount" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="spStudentHeadCount_List" SelectCommandType="StoredProcedure">
                        <SelectParameters>
                            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbStudentCount" Width="100%" CssClass="mb-2">
                        <Items>
                            <telerik:RadPanelItem Text="California Community College Student Count" Expanded="true" EnableTheming="false" ToolTip="Click here to collapse/expand this area" CssClass="bg-light">
                                <HeaderTemplate>
                                    <div class="d-flex justify-content-between align-items-center bg-light">
                                        <div class="col-8">
                                            California Community College Student Count
                                        </div>
                                        <div class="col-1">
                                            <a class="rpExpandable">
                                                <span class="rpExpandHandle"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                                            </a>
                                        </div>
                                    </div>
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <div style="padding: 10px 10px 0px 10px">
                                        <div class="row">
                                            <div class="col-12">
                                                <telerik:RadGrid runat="server" ID="rgStudentCount" DataSourceID="sqlStudentCount" OnItemCreated="rgStudentCount_ItemCreated" OnUpdateCommand="rgStudentCount_UpdateCommand" AllowAutomaticUpdates="false">
                                                    <MasterTableView DataKeyNames="StudentHeadCountID, CurrentYear, LookupCatalogYearID" AutoGenerateColumns="false" EditMode="InPlace">
                                                        <Columns>
                                                            <telerik:GridEditCommandColumn UniqueName="StudentCountGridEdit" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="30px" ItemStyle-Width="30px" HeaderStyle-CssClass="edit-column" ItemStyle-CssClass="edit-column"/>
                                                            <telerik:GridBoundColumn HeaderText="Catalog Year" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="200px" HeaderStyle-Font-Bold="true" DataField="CatalogYear" UniqueName="CatalogYear" ReadOnly="true">
                                                            </telerik:GridBoundColumn>
                                                            <telerik:GridNumericColumn HeaderText="Total service members enrolled" HeaderTooltip="Total number of service members enrolled at your college according to the VA Benefits" DataFormatString="{0:#,#}" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true" DataField="StudentHeadCount" UniqueName="StudentHeadCount" MaxLength="10">
                                                            </telerik:GridNumericColumn>
                                                            <telerik:GridNumericColumn HeaderText="Total service members in MAP" DataFormatString="{0:#,#}" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true" DataField="StudentCPLtypeMilitaryCount" UniqueName="StudentCPLtypeMilitaryCount" MaxLength="10" ReadOnly="true">
                                                            </telerik:GridNumericColumn>
                                                        </Columns>
                                                    </MasterTableView>
                                                </telerik:RadGrid>
                                            </div>
                                        </div>
                                        <div style="text-align: center;">
 <%--                                           <telerik:RadLabel runat="server" Text="Note: Only students in the current catalog year can be edited, please utilize the help chat if you need support"></telerik:RadLabel>
     --%>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </telerik:RadPanelItem>
                        </Items>
                    </telerik:RadPanelBar>
                    <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbMyNotifications" Width="100%" CssClass="mb-2">
                        <Items>
                            <telerik:RadPanelItem Text="Course Catalog" Expanded="true" EnableTheming="false" ToolTip="Click here to collapse/expand this area" CssClass="bg-light">
                                <HeaderTemplate>
                                    <div class="d-flex justify-content-between align-items-center bg-light">
                                        <div class="col-3">
                                            Catalog Description 
                                        </div>
                                        <div class="col-8 d-flex justify-content-end fs-6 gap-3">
                                            <asp:Label runat="server" ID="lblCatalogDescription_LastUpdatedOn" Style="font-size: 13px; font-weight: bold;"></asp:Label>
                                        </div>
                                        <div class="col-1">
                                            <a class="rpExpandable">
                                                <span class="rpExpandHandle"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                                            </a>
                                        </div>
                                    </div>
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <div class="row">
                                        <div class="col-12">
                                            <uc:CourseEdit runat="server" ID="ucCourseEdit"></uc:CourseEdit>
                                        </div>
                                        <div style="display: none;">
                                            <uc:DataUploadChoice runat="server" ID="ducCourses" OnFileUploaded="ducCourses_FileUploaded"></uc:DataUploadChoice>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </telerik:RadPanelItem>
                        </Items>
                    </telerik:RadPanelBar>
                    <asp:SqlDataSource ID="sqlSLO" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select SU.[subject], CIF.course_number, CONCAT(SU.[subject], ' ', CIF.course_number) as Course,  SLODescription, SLOSorder,dbo.[udf_ExpandDigits](course_number, 5, '0') as CourseNbr from StudentLearningOutcome S LEFT OUTER JOIN Course_IssuedForm CIF ON S.outline_id = CIF.outline_id LEFT OUTER JOIN tblSubjects SU ON CIF.subject_id = SU.subject_id WHERE CIF.college_id = @CollegeID and SU.college_id = @CollegeID and CIF.[status] = 0 order by SU.Subject, dbo.[udf_ExpandDigits](course_number, 5, '0'), SLOSorder">
                        <SelectParameters>
                            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                        </SelectParameters>
                    </asp:SqlDataSource>

                    <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbSubjects" Width="100%" CssClass="mb-2">
                        <Items>
                            <telerik:RadPanelItem Text="Manage Subjects" Expanded="false" EnableTheming="false" CssClass="bg-light">
                                <HeaderTemplate>
                                    <div class="d-flex justify-content-between align-items-center bg-light">
                                        <div class="col-3">Manage Subjects</div>
                                        <div class="col-8 d-flex justify-content-end fs-6 gap-3"></div>
                                        <div class="col-1">
                                            <a class="rpExpandable">
                                                <span class="rpExpandHandle"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                                            </a>
                                        </div>
                                    </div>
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <div class="row">
                                        <div class="col-12">
                                            <telerik:RadGrid ID="rgSubjects" runat="server" DataSourceID="sqlSubjects" Width="100%" AllowAutomaticInserts="false" AllowAutomaticUpdates="false" AllowAutomaticDeletes="false" PageSize="10" AllowSorting="true" AllowPaging="true" OnInsertCommand="rgSubjects_InsertCommand"
    OnUpdateCommand="rgSubjects_UpdateCommand" OnDeleteCommand="rgSubjects_DeleteCommand">
                                                <MasterTableView AutoGenerateColumns="False" DataKeyNames="subject_id" CommandItemDisplay="Top" EditMode="InPlace">
                                                    <Columns>
                                                        <telerik:GridBoundColumn DataField="subject_id" UniqueName="subject_id" Display="false" ReadOnly="true" />
                                                        <telerik:GridBoundColumn DataField="subject" HeaderText="Subject Code" UniqueName="subject" MaxLength="10" />
                                                        <telerik:GridBoundColumn DataField="subjectname" HeaderText="Subject Name" UniqueName="subjectname" />
                                                        <telerik:GridTemplateColumn HeaderText="Type" UniqueName="Type">
                                                            <ItemTemplate>
                                                                <%# Eval("isareacredit") != DBNull.Value && Convert.ToInt32(Eval("isareacredit")) == 1 ? "Area" : "Elective" %>

                                                            </ItemTemplate>
                                                            <EditItemTemplate>
                                                                <asp:RadioButtonList ID="rblType" runat="server" RepeatDirection="Horizontal" SelectedValue='<%# 
    (Eval("isareacredit") is DBNull) ? "Elective" : 
    (Convert.ToInt32(Eval("isareacredit")) == 1 ? "Area" : "Elective") 
%>
'>
                                                                    <asp:ListItem Text="Area" Value="Area" />
                                                                    <asp:ListItem Text="Elective" Value="Elective" />
                                                                </asp:RadioButtonList>
                                                            </EditItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <telerik:GridEditCommandColumn UniqueName="EditCommandColumn" />
                                                        <telerik:GridButtonColumn ConfirmText="Are you sure you want to delete this subject?" ButtonType="FontIconButton" HeaderText="Delete" CommandName="Delete" Text="" UniqueName="DeleteColumn" />
                                                    </Columns>
                                                </MasterTableView>
                                            </telerik:RadGrid>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </telerik:RadPanelItem>
                        </Items>
                    </telerik:RadPanelBar>
                    <asp:SqlDataSource ID="sqlSubjects" runat="server"
                        ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
                        SelectCommand="SELECT subject_id, subject, subjectname, college_id, secondary_key, iselective, isareacredit, default_value FROM tblSubjects WHERE college_id = @CollegeID"
                        InsertCommand="INSERT INTO tblSubjects (subject, subjectname, college_id, secondary_key, iselective, isareacredit, default_value, user_id) VALUES (@subject, @subjectname, @college_id, @secondary_key, @iselective, @isareacredit, @default_value, @user_id)"
                        UpdateCommand="UPDATE tblSubjects SET subject=@subject, subjectname=@subjectname, iselective=@iselective, isareacredit=@isareacredit, user_id=@user_id WHERE subject_id=@subject_id"
                        DeleteCommand="DELETE FROM tblSubjects WHERE subject_id=@subject_id">
                        <SelectParameters>
                            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                        </SelectParameters>
                        <InsertParameters>
                            <asp:Parameter Name="subject" Type="String" />
                            <asp:Parameter Name="subjectname" Type="String" />
                            <asp:SessionParameter Name="college_id" SessionField="CollegeID" Type="Int32" />
                            <asp:SessionParameter Name="user_id" SessionField="UserID" Type="Int32" />
                            <asp:Parameter Name="secondary_key" Type="String" />
                            <asp:Parameter Name="iselective" Type="Int32" />
                            <asp:Parameter Name="isareacredit" Type="Int32" />
                            <asp:Parameter Name="default_value" Type="Int32" DefaultValue="0" />

                        </InsertParameters>
                        <UpdateParameters>
                            <asp:Parameter Name="subject" Type="String" />
                            <asp:Parameter Name="subjectname" Type="String" />
                            <asp:Parameter Name="iselective" Type="Int32" />
                            <asp:Parameter Name="isareacredit" Type="Int32" />
                            <asp:Parameter Name="subject_id" Type="Int32" />
                        </UpdateParameters>
                        <DeleteParameters>
                            <asp:Parameter Name="subject_id" Type="Int32" />
                        </DeleteParameters>
                    </asp:SqlDataSource>

            <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbElectiveSubjects" Width="100%" CssClass="mb-2">
            <Items>
            <telerik:RadPanelItem Text="Elective Subjects" Expanded="false" EnableTheming="false" CssClass="bg-light">
            <HeaderTemplate>
                <div class="d-flex justify-content-between align-items-center bg-light">
                    <div class="col-8">Elective Subjects</div>
                    <div class="col-1">
                        <a class="rpExpandable">
                            <span class="rpExpandHandle">
                                <i class="fa fa-angle-down" aria-hidden="true"></i>
                            </span>
                        </a>
                    </div>
                </div>
            </HeaderTemplate>
            <ContentTemplate>
                <div style="padding: 10px 10px 0px 10px">
                    <div class="row">
                        <div class="col-12">

                            <!-- SqlDataSource for DropDown -->
                            <asp:SqlDataSource ID="sqlAllSubjects" runat="server"
                                ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
                                SelectCommand="SELECT subject_id, subject + ' - ' + subjectname AS SubjectDisplay FROM tblSubjects WHERE college_id = @CollegeID and iselective = 1 and subject_id not in (select subject_id from tblElectiveSubjects where college_id = @CollegeID)">
                                <SelectParameters>
                                    <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                                </SelectParameters>
                            </asp:SqlDataSource>

                            <!-- SqlDataSource for Elective Subjects -->
                            <asp:SqlDataSource ID="SqlDataSource1" runat="server"
                                ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
                                SelectCommand="SELECT s.subject_id, s.subject, s.subjectname FROM tblElectiveSubjects e INNER JOIN tblSubjects s ON s.subject_id = e.subject_id WHERE e.college_id = @CollegeID"
                                InsertCommand="INSERT INTO tblElectiveSubjects (subject_id, college_id, user_id) VALUES (@subject_id, @college_id, @user_id)"
                                DeleteCommand="DELETE FROM tblElectiveSubjects WHERE subject_id = @subject_id AND college_id = @college_id">
                                <SelectParameters>
                                    <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                                </SelectParameters>
                                <InsertParameters>
                                    <asp:ControlParameter ControlID="ddlSubject" Name="subject_id" PropertyName="SelectedValue" Type="Int32" />
                                    <asp:SessionParameter Name="college_id" SessionField="CollegeID" Type="Int32" />
                                    <asp:SessionParameter Name="user_id" SessionField="UserID" Type="Int32" />
                                </InsertParameters>
                                <DeleteParameters>
                                    <asp:Parameter Name="subject_id" Type="Int32" />
                                    <asp:SessionParameter Name="college_id" SessionField="CollegeID" Type="Int32" />
                                </DeleteParameters>
                            </asp:SqlDataSource>

                            <!-- RadGrid for Elective Subjects -->
                            <telerik:RadGrid ID="rgElectiveSubjects" runat="server"
                                DataSourceID="sqlElectiveSubjects"
                                AutoGenerateColumns="false"
                                AllowPaging="true"
                                PageSize="10"
                                AllowAutomaticInserts="false"
                                AllowAutomaticDeletes="false"
                                OnInsertCommand="rgElectiveSubjects_InsertCommand"
                                OnDeleteCommand="rgElectiveSubjects_DeleteCommand">
                                <MasterTableView CommandItemDisplay="Top" EditMode="InPlace" DataKeyNames="subject_id">
                                    <Columns>
                                        <telerik:GridTemplateColumn HeaderText="Subject" UniqueName="subject">
                                            <ItemTemplate>
                                                <%# Eval("subject") + " - " + Eval("subjectname") %>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:DropDownList ID="ddlSubject" runat="server"
                                                    DataSourceID="sqlAllSubjects"
                                                    DataTextField="SubjectDisplay"
                                                    DataValueField="subject_id"
                                                    AppendDataBoundItems="true">
                                                    <asp:ListItem Text="-- Select Subject --" Value="" />
                                                </asp:DropDownList>
                                            </EditItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridEditCommandColumn ButtonType="FontIconButton" />
                                        <telerik:GridButtonColumn ConfirmText="Are you sure you want to remove this elective?"
                                            ButtonType="FontIconButton" CommandName="Delete" Text="" UniqueName="DeleteColumn" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>

                                                </div>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </telerik:RadPanelItem>
                            </Items>
                        </telerik:RadPanelBar>

                    
                        <asp:SqlDataSource ID="sqlElectiveSubjects" runat="server"
                            ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
                            SelectCommand="SELECT es.subject_id, s.subject, s.subjectname FROM tblElectiveSubjects es
                                           INNER JOIN tblSubjects s ON es.subject_id = s.subject_id
                                           WHERE es.college_id = @CollegeID"
                            InsertCommand="INSERT INTO tblElectiveSubjects (subject_id, college_id, user_id)
                                           VALUES (@subject_id, @college_id, @user_id)"
                            DeleteCommand="DELETE FROM tblElectiveSubjects WHERE subject_id = @subject_id AND college_id = @college_id">
                            <SelectParameters>
                                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                            </SelectParameters>
                            <InsertParameters>
                                <asp:Parameter Name="subject_id" Type="Int32" />
                                <asp:SessionParameter Name="college_id" SessionField="CollegeID" Type="Int32" />
                                <asp:SessionParameter Name="user_id" SessionField="UserID" Type="Int32" />
                            </InsertParameters>
                            <DeleteParameters>
                                <asp:Parameter Name="subject_id" Type="Int32" />
                                <asp:SessionParameter Name="college_id" SessionField="CollegeID" Type="Int32" />
                            </DeleteParameters>
                        </asp:SqlDataSource>



                    <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbSLOs" Width="100%" CssClass="mb-2">
                        <Items>
                            <telerik:RadPanelItem Text="Course Student Learning Outcomes" Expanded="true" EnableTheming="false" ToolTip="Click here to collapse/expand this area" CssClass="bg-light">
                                <HeaderTemplate>
                                    <div class="d-flex justify-content-between align-items-center bg-light">
                                        <div class="col-3">
                                            Course Student Learning Outcomes
                                        </div>
                                        <div class="col-8 d-flex justify-content-end fs-6 gap-3">
                                            <asp:Label runat="server" ID="lblStudentLearningOutcome_LastUpdatedOn" Style="font-size: 13px; font-weight: bold;"></asp:Label>
                                        </div>
                                        <div class="col-1">
                                            <a class="rpExpandable">
                                                <span class="rpExpandHandle"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                                            </a>
                                        </div>
                                    </div>
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <div class="row">
                                        <div class="col-12">
                                            <telerik:RadGrid ID="rgSLOs" runat="server" CellSpacing="-1" DataSourceID="sqlSLO" Width="100%" PageSize="20" AllowSorting="true" MasterTableView-AllowMultiColumnSorting="true" AllowFilteringByColumn="false">
                                                <GroupingSettings CaseSensitive="false" />
                                                <ExportSettings IgnorePaging="true" ExportOnlyData="true" FileName="MAPSLOExport">
                                                </ExportSettings>
                                                <ClientSettings>
                                                    <Selecting AllowRowSelect="True" />
                                                    <ClientEvents />
                                                </ClientSettings>
                                                <MasterTableView AutoGenerateColumns="False" DataSourceID="sqlSLO" CommandItemDisplay="Top" PageSize="10" CommandItemSettings-ShowRefreshButton="false" CommandItemSettings-ShowAddNewRecordButton="false" NoMasterRecordsText="No records to display" EnableNoRecordsTemplate="true" ShowHeadersWhenNoRecords="true" AllowFilteringByColumn="false" CommandItemSettings-ShowExportToExcelButton="true" AllowPaging="true" CommandItemSettings-ExportToExcelText="Export to Excel">
                                                    <NoRecordsTemplate>
                                                        <p>No records to display</p>
                                                    </NoRecordsTemplate>
                                                    <BatchEditingSettings EditType="Cell" />
                                                    <Columns>
                                                        <telerik:GridBoundColumn SortExpression="subject" HeaderText="Subject" DataField="subject" UniqueName="subject" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" Display="false">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="course_number" HeaderText="Course Number" DataField="course_number" UniqueName="course_number" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" Display="false">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="Course" HeaderText="Course" DataField="Course" UniqueName="Course" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ReadOnly="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="SLODescription" HeaderText="SLO Description" DataField="SLODescription" UniqueName="SLODescription" HeaderStyle-Width="300px" HeaderStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="SLOSorder" HeaderText="Order" DataField="SLOSorder" UniqueName="SLOSorder" HeaderStyle-Width="60px" HeaderStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                    </Columns>
                                                </MasterTableView>
                                            </telerik:RadGrid>
                                        </div>
                                        <div style="display: none;">
                                            <uc:DataUploadChoice runat="server" ID="ducSLOs" OnFileUploaded="ducSLOs_FileUploaded"></uc:DataUploadChoice>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </telerik:RadPanelItem>
                        </Items>
                    </telerik:RadPanelBar>
                    <asp:SqlDataSource ID="sqlCrossListed" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select SU.subject, CIF.course_number, CONCAT(SU.subject, ' ', CIF.course_number) AS ParentCourse, CHSU.subject child_subject, CHCIF.course_number child_course_number, CONCAT(CHSU.subject, ' ', CHCIF.course_number) AS ChildCourse, CL.iOrder from CrossListing CL LEFT OUTER JOIN Course_IssuedForm CIF ON CL.outline_id = CIF.outline_id LEFT OUTER JOIN tblSubjects SU ON CIF.subject_id = SU.subject_id  LEFT OUTER JOIN Course_IssuedForm CHCIF ON CL.child_outline_id = CHCIF.outline_id LEFT OUTER JOIN tblSubjects CHSU ON CHCIF.subject_id = CHSU.subject_id WHERE CL.collegeid = @CollegeID ORDER BY ParentCourse, ChildCourse">
                        <SelectParameters>
                            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbCrossListed" Width="100%" CssClass="mb-2">
                        <Items>
                            <telerik:RadPanelItem Text="Course Cross Listed Families" Expanded="true" EnableTheming="false" ToolTip="Click here to collapse/expand this area" CssClass="bg-light">
                                <HeaderTemplate>
                                    <div class="d-flex justify-content-between align-items-center bg-light">
                                        <div class="col-3">
                                            Course Cross Listed Families
                                        </div>
                                        <div class="col-8 d-flex justify-content-end fs-6 gap-3">
                                        </div>
                                        <div class="col-1">
                                            <a class="rpExpandable">
                                                <span class="rpExpandHandle"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                                            </a>
                                        </div>
                                    </div>
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <div class="row">
                                        <div class="col-12">
                                            <telerik:RadGrid ID="rgCrossListed" runat="server" CellSpacing="-1" DataSourceID="sqlCrossListed" Width="100%" PageSize="20" AllowSorting="true" MasterTableView-AllowMultiColumnSorting="true" AllowFilteringByColumn="false">
                                                <GroupingSettings CaseSensitive="false" />
                                                <ExportSettings IgnorePaging="true" ExportOnlyData="true" FileName="MAPCrossListedCourseExport">
                                                </ExportSettings>
                                                <ClientSettings>
                                                    <Selecting AllowRowSelect="True" />
                                                    <ClientEvents />
                                                </ClientSettings>
                                                <MasterTableView AutoGenerateColumns="False" DataSourceID="sqlCrossListed" CommandItemDisplay="Top" PageSize="10" CommandItemSettings-ShowRefreshButton="false" CommandItemSettings-ShowAddNewRecordButton="false" NoMasterRecordsText="No records to display" EnableNoRecordsTemplate="true" ShowHeadersWhenNoRecords="true" AllowFilteringByColumn="false" CommandItemSettings-ShowExportToExcelButton="true" AllowPaging="true" CommandItemSettings-ExportToExcelText="Export to Excel">
                                                    <NoRecordsTemplate>
                                                        <p>No records to display</p>
                                                    </NoRecordsTemplate>
                                                    <BatchEditingSettings EditType="Cell" />
                                                    <ColumnGroups>
                                                        <telerik:GridColumnGroup HeaderText="Parent" Name="Parent" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="true">
                                                        </telerik:GridColumnGroup>
                                                        <telerik:GridColumnGroup HeaderText="Child" Name="Child" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="true">
                                                        </telerik:GridColumnGroup>
                                                    </ColumnGroups>
                                                    <Columns>
                                                        <telerik:GridBoundColumn SortExpression="subject" HeaderText="Subject" DataField="subject" UniqueName="subject" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ColumnGroupName="Parent" HeaderTooltip="Dept. Name (CB00)" Display="false">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="course_number" HeaderText="Course Number" DataField="course_number" UniqueName="course_number" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ColumnGroupName="Parent" HeaderTooltip="Dept. # (CB01A)" Display="false">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="ParentCourse" HeaderText="Course" DataField="ParentCourse" UniqueName="ParentCourse" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ColumnGroupName="Parent" ReadOnly="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="child_subject" HeaderText="Subject" DataField="child_subject" UniqueName="child_subject" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ColumnGroupName="Child" HeaderTooltip="Dept. Name (CB00)" Display="false">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="child_course_number" HeaderText="Course Number" DataField="child_course_number" UniqueName="child_course_number" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ColumnGroupName="Child" HeaderTooltip="Dept. # (CB01A)" Display="false">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="ChildCourse" HeaderText="Course" DataField="ChildCourse" UniqueName="ChildCourse" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ColumnGroupName="Child" ReadOnly="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="iOrder" HeaderText="Order" DataField="iOrder" UniqueName="iOrder" HeaderStyle-Width="60px" HeaderStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                    </Columns>
                                                </MasterTableView>
                                            </telerik:RadGrid>
                                        </div>
                                        <div style="display: none;">
                                            <uc:DataUploadChoice runat="server" ID="ducCrossListed" OnFileUploaded="ducCrossListed_FileUploaded"></uc:DataUploadChoice>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </telerik:RadPanelItem>
                        </Items>
                    </telerik:RadPanelBar>
                    <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbDefaultAreaE" Width="100%" CssClass="mb-2">
                        <Items>
                            <telerik:RadPanelItem Text="Default Area E Global Credit" Expanded="false" EnableTheming="false" ToolTip="Click here to collapse/expand this area" CssClass="bg-light">
                                <HeaderTemplate>
                                    <div class="d-flex justify-content-between align-items-center bg-light">
                                        <div class="col-3">
                                            Default Area Credit
                                        </div>
                                        <div class="col-8 d-flex justify-content-end fs-6 gap-3">
                                        </div>
                                        <div class="col-1">
                                            <a class="rpExpandable">
                                                <span class="rpExpandHandle"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                                            </a>
                                        </div>
                                    </div>
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <asp:SqlDataSource ID="sqlCourses" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select c.outline_id, CONCAT(s.subject, ' ', c.course_number, ' ', c.course_title, ' - Units : ', u.unit) Description from Course_IssuedForm c join tblSubjects s on c.subject_id = s.subject_id join tblLookupUnits u on c.unit_id = u.unit_id  where c.CourseType = 1 and c.[status] = 0 and c.college_id = @CollegeID order by s.subject, c.course_number">
                                        <SelectParameters>
                                            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                                        </SelectParameters>
                                    </asp:SqlDataSource>
                                    <asp:SqlDataSource ID="sqlUnits" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT unit_id, TRY_CONVERT(DECIMAL(10,1), unit) unit, default_value, college_id, secondary_key FROM tblLookupUnits WHERE college_id = 1 AND TRY_CONVERT(DECIMAL(10,2), unit) > 0 AND TRY_CONVERT(DECIMAL(10,2), unit) * 2 = FLOOR(TRY_CONVERT(DECIMAL(10,2), unit) * 2) AND CHARINDEX('.', unit) > 0 AND unit_id <> 6 ORDER BY TRY_CONVERT(FLOAT, unit)"></asp:SqlDataSource>
                                    <asp:SqlDataSource ID="sqlAreaCreditType" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select * from AreaCreditType"></asp:SqlDataSource>
                                    <asp:SqlDataSource ID="sqlDefaultAreaEGlobalCredit" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select ac.ID, ac.CollegeID, ac.Area, ac.Min_Unit_id, ac.Max_Unit_id, ac.WaiveAreaERequirement, ac.AreaCreditTypeID, ac.Title, ac.TranscriptCode, ac.Link, ac.Notes, ac.CPLUnitLimit, ac.Outline_id, act.AreaCreditType, concat(s.subject,'-',c.course_number,' ',c.course_title) 'CourseName',dbo.fn_GetCatalogYearDescription(ac.ID) as CatalogYear,dbo.fn_GetCatalogYearDescriptionToolTip(ac.ID) as CatalogYearToolTip from DefaultAreaEGlobalCredit ac left outer join AreaCreditType act on ac.AreaCreditTypeID = act.AreaCreditTypeID left outer join Course_IssuedForm c on ac.Outline_id = c.outline_id left outer join tblSubjects s on c.subject_id = s.subject_id where CollegeID = @CollegeID" DeleteCommand="DELETE FROM DefaultAreaEGlobalCredit WHERE ID = @ID" UpdateCommand="UPDATE [dbo].[DefaultAreaEGlobalCredit] SET [Area] = @Area ,[Min_Unit_id] = @Min_Unit_id ,[Max_Unit_id] = @Max_Unit_id ,[WaiveAreaERequirement] = @WaiveAreaERequirement ,[AreaCreditTypeID] = @AreaCreditTypeID ,[Title] = @Title ,[TranscriptCode] = @TranscriptCode ,[Link] = @Link ,[Notes] = @Notes ,[CPLUnitLimit] = @CPLUnitLimit ,[Outline_id] = @Outline_id WHERE ID = @ID" InsertCommand="INSERT INTO [dbo].[DefaultAreaEGlobalCredit] ([CollegeID] ,[Area] ,[Min_Unit_id] ,[Max_Unit_id] ,[WaiveAreaERequirement] ,[AreaCreditTypeID] ,[Title] ,[TranscriptCode] ,[Link] ,[Notes] ,[CPLUnitLimit] ,[Outline_id]) VALUES (@CollegeID ,@Area ,@Min_Unit_id ,@Max_Unit_id ,@WaiveAreaERequirement ,@AreaCreditTypeID ,@Title ,@TranscriptCode ,@Link ,@Notes ,@CPLUnitLimit ,@Outline_id)">
                                        <SelectParameters>
                                            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                                        </SelectParameters>
                                        <InsertParameters>
                                            <asp:Parameter Name="Area" Type="String" />
                                            <asp:Parameter Name="Min_Unit_id" Type="Int32" />
                                            <asp:Parameter Name="Max_Unit_id" Type="Int32" />
                                            <asp:Parameter Name="WaiveAreaERequirement" Type="Boolean" />
                                            <asp:Parameter Name="AreaCreditTypeID" Type="Int32" />
                                            <asp:Parameter Name="Title" Type="String" />
                                            <asp:Parameter Name="TranscriptCode" Type="String" />
                                            <asp:Parameter Name="Link" Type="String" />
                                            <asp:Parameter Name="Notes" Type="String" />
                                            <asp:Parameter Name="Outline_id" Type="Int32" />
                                            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                                        </InsertParameters>
                                        <UpdateParameters>
                                            <asp:Parameter Name="Area" Type="String" />
                                            <asp:Parameter Name="Min_Unit_id" Type="Int32" />
                                            <asp:Parameter Name="Max_Unit_id" Type="Int32" />
                                            <asp:Parameter Name="WaiveAreaERequirement" Type="Boolean" />
                                            <asp:Parameter Name="AreaCreditTypeID" Type="Int32" />
                                            <asp:Parameter Name="Title" Type="String" />
                                            <asp:Parameter Name="TranscriptCode" Type="String" />
                                            <asp:Parameter Name="Link" Type="String" />
                                            <asp:Parameter Name="Notes" Type="String" />
                                            <asp:Parameter Name="Outline_id" Type="Int32" />
                                            <asp:Parameter Name="ID" Type="Int32" />
                                        </UpdateParameters>
                                        <DeleteParameters>
                                            <asp:Parameter Name="ID" Type="Int32" />
                                        </DeleteParameters>
                                    </asp:SqlDataSource>
                                    <div class="row">
                                        <telerik:RadGrid ID="rgDefaultAreaEGlobalCredit" runat="server" CellSpacing="-1" DataSourceID="sqlDefaultAreaEGlobalCredit" Width="100%" AllowAutomaticUpdates="true" AllowAutomaticInserts="true" AllowAutomaticDeletes="true" PageSize="20" AllowSorting="true" MasterTableView-AllowMultiColumnSorting="true" Visible="false">
                                            <GroupingSettings CaseSensitive="false" />
                                            <ExportSettings IgnorePaging="true" ExportOnlyData="true">
                                            </ExportSettings>
                                            <ClientSettings>
                                                <Selecting AllowRowSelect="True" />
                                            </ClientSettings>
                                            <MasterTableView AutoGenerateColumns="False" DataKeyNames="ID" DataSourceID="sqlDefaultAreaEGlobalCredit" CommandItemDisplay="Top" EditMode="Batch" PageSize="10" CommandItemSettings-ShowRefreshButton="false" CommandItemSettings-ShowAddNewRecordButton="true" NoMasterRecordsText="No records to display" EnableNoRecordsTemplate="true" ShowHeadersWhenNoRecords="true" AllowFilteringByColumn="false" CommandItemSettings-ShowExportToExcelButton="true" AllowPaging="true" CommandItemSettings-ExportToExcelText="Export to Excel">
                                                <NoRecordsTemplate>
                                                    <p>No records to display</p>
                                                </NoRecordsTemplate>
                                                <BatchEditingSettings EditType="Cell" />
                                                <Columns>
                                                    <telerik:GridBoundColumn DataField="ID" UniqueName="ID" Display="false">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn SortExpression="Area" HeaderText="Area" UniqueName="Area" DataField="Area" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="30px" HeaderStyle-Width="80px">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridDropDownColumn DataSourceID="sqlUnits" ListTextField="unit" ListValueField="unit_id" UniqueName="Min_Unit_id" SortExpression="Min_Unit_id" HeaderText="Min Units" DataField="Min_Unit_id" AllowFiltering="true" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Center">
                                                    </telerik:GridDropDownColumn>
                                                    <telerik:GridDropDownColumn DataSourceID="sqlUnits" ListTextField="unit" ListValueField="unit_id" UniqueName="Max_Unit_id" SortExpression="Max_Unit_id" HeaderText="Max Units" DataField="Max_Unit_id" AllowFiltering="true" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Center">
                                                    </telerik:GridDropDownColumn>
                                                    <telerik:GridDropDownColumn DataSourceID="sqlAreaCreditType" ListTextField="AreaCreditType" ListValueField="AreaCreditTypeID" UniqueName="AreaCreditTypeID" SortExpression="AreaCreditTypeID" HeaderText="Area Credit Type" DataField="AreaCreditTypeID" AllowFiltering="true" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Center">
                                                    </telerik:GridDropDownColumn>
                                                    <telerik:GridBoundColumn SortExpression="Title" HeaderText="Title" UniqueName="Title" DataField="Title" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" HeaderStyle-Width="200px">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridDropDownColumn DataSourceID="sqlCourses" ListTextField="Description" ListValueField="outline_id" UniqueName="Outline_id" SortExpression="Outline_id" HeaderText="Course" DataField="Outline_id" AllowFiltering="true" HeaderStyle-Width="300px">
                                                    </telerik:GridDropDownColumn>
                                                    <telerik:GridBoundColumn SortExpression="TranscriptCode" HeaderText="Transcript Code" UniqueName="TranscriptCode" DataField="TranscriptCode" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="100px" HeaderStyle-Width="80px">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn SortExpression="Link" HeaderText="Link" UniqueName="Link" DataField="Link" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="100px" HeaderStyle-Width="80px">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn SortExpression="Notes" HeaderText="Notes" UniqueName="Notes" DataField="Notes" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="100px" HeaderStyle-Width="80px">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridCheckBoxColumn DataField="WaiveAreaERequirement" DataType="System.Boolean" UniqueName="WaiveAreaERequirement" AllowFiltering="true" HeaderStyle-Width="65px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" AutoPostBackOnFilter="true" CurrentFilterFunction="EqualTo">
                                                    </telerik:GridCheckBoxColumn>
                                                </Columns>
                                            </MasterTableView>
                                        </telerik:RadGrid>
                                        <telerik:RadGrid ID="RadGrid1" runat="server" AllowPaging="True"
                                            AllowSorting="True" AutoGenerateEditColumn="False"
                                            DataSourceID="sqlDefaultAreaEGlobalCredit" GridLines="None"
                                            AllowAutomaticDeletes="true"
                                            OnUpdateCommand="RadGrid1_UpdateCommand"
                                            OnItemDataBound="RadGrid1_ItemDataBound"
                                            OnInsertCommand="RadGrid1_InsertCommand"
                                            OnDeleteCommand="RadGrid1_DeleteCommand"
                                          
                                            >
                                            <MasterTableView AutoGenerateColumns="False" DataSourceID="sqlDefaultAreaEGlobalCredit"
                                                DataKeyNames="ID" CommandItemDisplay="Top" CommandItemSettings-ShowRefreshButton="false">
                                                <Columns>
                                                    <telerik:GridCheckBoxColumn DataField="WaiveAreaERequirement" DataType="System.Boolean" HeaderText="Area E Credit Waived" UniqueName="WaiveAreaERequirement" AllowFiltering="true" HeaderStyle-Width="65px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" AutoPostBackOnFilter="true" CurrentFilterFunction="EqualTo" HeaderTooltip="Our institution waives area E and does not award credit" >
                                                    </telerik:GridCheckBoxColumn>
                                                    <telerik:GridTemplateColumn DataField="Area" HeaderText="Area *" UniqueName="Area">
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label1" runat="server" Text='<%# Eval("Area") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <EditItemTemplate>
                                                            <telerik:RadTextBox ID="txtArea" runat="server" Text='<%# Bind("Area") %>'
                                                                EmptyMessage="Please enter Area" MaxLength="50">
                                                            </telerik:RadTextBox>
                                                            <asp:RequiredFieldValidator ID="rfvTxtArea" runat="server" ControlToValidate="txtArea"
                                                            ErrorMessage="Area is required" Display="Dynamic" ForeColor="Red" EnableClientScript ="false" Enabled="false"></asp:RequiredFieldValidator>
                                                        </EditItemTemplate>
                                                    </telerik:GridTemplateColumn>
                                                    
                                                    <telerik:GridTemplateColumn DataField="Title" HeaderText="Title *" UniqueName="Title">
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label2" runat="server" Text='<%# Eval("Title") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <EditItemTemplate>
                                                            <telerik:RadTextBox ID="txtTitle" runat="server" Text='<%# Bind("Title") %>'
                                                                EmptyMessage="Please enter Title" MaxLength="50">
                                                            </telerik:RadTextBox>
                                                            <asp:RequiredFieldValidator ID="rfvTxtAreaTitle" runat="server" ControlToValidate="txtTitle"
                                                            ErrorMessage="Title is required" Display="Dynamic" ForeColor="Red" EnableClientScript ="false" Enabled="false"></asp:RequiredFieldValidator>
                                                        </EditItemTemplate>
                                                    </telerik:GridTemplateColumn>
                                                     <telerik:GridTemplateColumn DataField="CPLPlanYear" HeaderText="Eligible CPL Plan Year(s)*:" UniqueName="CPLPlanYear">
                                                         <ItemTemplate>
                                                            <asp:Label ID="lblCatalogyear" runat="server" Text='<%# Eval("CatalogYear") %>' ToolTip='<%# Eval("CatalogYearToolTip") %>'></asp:Label>
                                                        </ItemTemplate>
                                                         <EditItemTemplate>
                                                              <asp:SqlDataSource ID="sqlCPLPlanYear" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select ID, CatalogYear from LookupCatalogYear order by ID" >
                                                              </asp:SqlDataSource>
     
                                                              <telerik:RadComboBox ID="rcbCPLPlanYear"  Width="200px" EmptyMessage="Select CPL Plan Year(s)" 
                                                                  DataSourceID="sqlCPLPlanYear" 
                                                                  DataTextField="CatalogYear" 
                                                                  DataValueField="ID" 
                                                                  runat="server" 
                                                                  CheckBoxes="true"
                                                                  AutoClose="false" 
                                                                  OnClientItemChecked="onClientItemChecked"
                                                                  AutoPostBack="false"
                                                                  >
                                                               </telerik:RadComboBox> 
                                                         </EditItemTemplate>
                                                     </telerik:GridTemplateColumn>
                                                    <telerik:GridTemplateColumn DataField="AreaCreditType" HeaderText="Area Credit Type*" UniqueName="AreaCreditType">
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label3" runat="server" Text='<%# Eval("AreaCreditType") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <EditItemTemplate>
                                                            <telerik:RadComboBox ID="rcbAreaCreditType" Width="200px" DropDownAutoWidth="Enabled" AppendDataBoundItems="true"
                                                                runat="server"
                                                                AutoPostBack="true"
                                                                DataSourceID="sqlAreaCreditType"
                                                                DataTextField="AreaCreditType"
                                                                DataValueField="AreaCreditTypeID"
                                                                SelectedValue='<%# Eval("AreaCreditTypeID") %>'
                                                                OnSelectedIndexChanged="rcbAreaCreditType_SelectedIndexChanged">
                                                                <Items>
                                                                    <telerik:RadComboBoxItem Text="Select Area Credit Type" Value="" />
                                                                </Items>
                                                            </telerik:RadComboBox>
                                                             <asp:CompareValidator runat="server" ID="Comparevalidator1" ValueToCompare="Select Area Credit Type"
	                                                        Operator="NotEqual" ControlToValidate="rcbAreaCreditType" ErrorMessage="Area Credit Type is required"
	                                                        Display="Dynamic" ForeColor="Red" />
                                                        </EditItemTemplate>
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridTemplateColumn DataField="CourseName" HeaderText="Course" UniqueName="CourseName">
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label4" runat="server" Text='<%# Eval("CourseName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <EditItemTemplate>
                                                            <telerik:RadComboBox ID="rcbCourses" Width="600px" DropDownAutoWidth="Enabled" AppendDataBoundItems="true"
                                                                runat="server"
                                                                DataTextField="Description"
                                                                DataValueField="outline_id">
                                                                <Items>
                                                                    <telerik:RadComboBoxItem Text="Select College Course" Value="0" />
                                                                </Items>
                                                            </telerik:RadComboBox>
                                                            <asp:RequiredFieldValidator ID="rfvCourses" runat="server" ControlToValidate="rcbCourses"
                                                            InitialValue="0" ErrorMessage="Course is required" Display="Dynamic" ForeColor="Red"></asp:RequiredFieldValidator>
                                                        </EditItemTemplate>
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridDropDownColumn DataSourceID="sqlUnits" ListTextField="unit" ListValueField="unit_id" UniqueName="Max_Unit_id" SortExpression="Max_Unit_id" HeaderText="Units" DataField="Max_Unit_id" AllowFiltering="true" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Center">
                                                    </telerik:GridDropDownColumn>
                                                    
                                                    <telerik:GridBoundColumn SortExpression="Notes" HeaderText="Notes" UniqueName="Notes" DataField="Notes" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="100px" HeaderStyle-Width="80px">
                                                    </telerik:GridBoundColumn>                                                    
                                                    <telerik:GridEditCommandColumn UniqueName="EditCommandColumn" HeaderText="Edit" FilterControlWidth="100px" HeaderStyle-Width="80px" HeaderStyle-HorizontalAlign="Left">
                                                    </telerik:GridEditCommandColumn>
                                                    <telerik:GridButtonColumn ConfirmText="Are you sure you want to delete this item?"  FilterControlWidth="100px" HeaderStyle-Width="80px" HeaderStyle-HorizontalAlign="Left"
                                                        ConfirmDialogType="RadWindow"
                                                        ConfirmTitle="Delete"
                                                        ButtonType="FontIconButton" HeaderText="Delete"
                                                        CommandName="Delete" Text="" UniqueName="DeleteColumn">
                                                        <ItemStyle/>
                                                    </telerik:GridButtonColumn>
                                                </Columns>
                                            </MasterTableView>
                                        </telerik:RadGrid>
                                    </div>
                                </ContentTemplate>
                            </telerik:RadPanelItem>
                        </Items>
                    </telerik:RadPanelBar>
                    <asp:SqlDataSource ID="sqlExistingArticulations" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetAmbassadorExistingArticulationList" SelectCommandType="StoredProcedure">
                        <SelectParameters>
                            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbExistingArticulations" Width="100%" CssClass="mb-2">
                        <Items>
                            <telerik:RadPanelItem Text="Existing Articulations" Expanded="false" EnableTheming="false" ToolTip="Click here to collapse/expand this area" CssClass="bg-light">
                                <HeaderTemplate>
                                    <div class="d-flex justify-content-between align-items-center bg-light">
                                        <div class="col-3">
                                            Existing Articulations
                                        </div>
                                        <div class="col-8 d-flex justify-content-end fs-6 gap-3">
                                        </div>
                                        <div class="col-1">
                                            <a class="rpExpandable">
                                                <span class="rpExpandHandle"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                                            </a>
                                        </div>
                                    </div>
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <div class="row">
                                        <div class="col-12">
                                            <telerik:RadGrid ID="rgExistingArticulations" runat="server" CellSpacing="-1" DataSourceID="sqlExistingArticulations" Width="100%" PageSize="20" AllowSorting="true" MasterTableView-AllowMultiColumnSorting="true" AllowFilteringByColumn="false">
                                                <GroupingSettings CaseSensitive="false" />
                                                <ExportSettings IgnorePaging="true" ExportOnlyData="true" FileName="MAPArticulationsExport">
                                                </ExportSettings>
                                                <ClientSettings>
                                                    <Selecting AllowRowSelect="True" />
                                                    <ClientEvents />
                                                </ClientSettings>
                                                <MasterTableView AutoGenerateColumns="False" DataSourceID="sqlExistingArticulations" CommandItemDisplay="Top" PageSize="10" CommandItemSettings-ShowRefreshButton="false" CommandItemSettings-ShowAddNewRecordButton="false" NoMasterRecordsText="No records to display" EnableNoRecordsTemplate="true" ShowHeadersWhenNoRecords="true" AllowFilteringByColumn="false" CommandItemSettings-ShowExportToExcelButton="true" AllowPaging="true" CommandItemSettings-ExportToExcelText="Export to Excel">
                                                    <NoRecordsTemplate>
                                                        <p>No records to display</p>
                                                    </NoRecordsTemplate>
                                                    <BatchEditingSettings EditType="Cell" />
                                                    <Columns>
                                                        <telerik:GridBoundColumn SortExpression="subject" HeaderText="Subject" DataField="subject" UniqueName="subject" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" Display="false">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="course_number" HeaderText="Course Number" DataField="course_number" UniqueName="course_number" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" Display="false">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="Course" HeaderText="Course" DataField="Course" UniqueName="Course" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ReadOnly="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="AceID" HeaderText="ACE ID" DataField="AceID" UniqueName="AceID" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="Title" HeaderText="Title" DataField="Title" UniqueName="Title" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="TeamRevd" HeaderText="Team Reviewed" DataField="TeamRevd" UniqueName="TeamRevd" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" DataType="System.DateTime" DataFormatString="{0:MM/dd/yyyy}">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="Notes" HeaderText="Notes" DataField="Notes" UniqueName="Notes" HeaderStyle-Width="200px" HeaderStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                    </Columns>
                                                </MasterTableView>
                                            </telerik:RadGrid>
                                        </div>
                                        <div style="display: none;">
                                            <uc:DataUploadChoice runat="server" ID="ducExistingArticulations" OnFileUploaded="ducExistingArticulations_FileUploaded"></uc:DataUploadChoice>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </telerik:RadPanelItem>
                        </Items>
                    </telerik:RadPanelBar>
                    <asp:SqlDataSource ID="sqlPrograms" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetAmbassadorProgramList" SelectCommandType="StoredProcedure">
                        <SelectParameters>
                            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbPrograms" Width="100%" CssClass="mb-2">
                        <Items>
                            <telerik:RadPanelItem Text="Program Description" Expanded="true" EnableTheming="false" ToolTip="Click here to collapse/expand this area" CssClass="bg-light">
                                <HeaderTemplate>
                                    <div class="d-flex justify-content-between align-items-center bg-light">
                                        <div class="col-3">
                                            Program Description
                                        </div>
                                        <div class="col-8 d-flex justify-content-end fs-6 gap-3">
                                            <asp:Label runat="server" ID="lblProgramDescription_LastUpdatedOn" Style="font-size: 13px; font-weight: bold;"></asp:Label>
                                        </div>
                                        <div class="col-1">
                                            <a class="rpExpandable">
                                                <span class="rpExpandHandle"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                                            </a>
                                        </div>
                                    </div>
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <div class="row">
                                        <div class="col-12">
                                            <telerik:RadGrid ID="rgPrograms" runat="server" CellSpacing="-1" DataSourceID="sqlPrograms" Width="100%" PageSize="20" AllowSorting="true" MasterTableView-AllowMultiColumnSorting="true" AllowFilteringByColumn="false" AllowAutomaticUpdates="true" OnBatchEditCommand="rgPrograms_BatchEditCommand">
                                                <GroupingSettings CaseSensitive="false" />
                                                <ExportSettings IgnorePaging="true" ExportOnlyData="true" FileName="MAPProgramExport">
                                                </ExportSettings>
                                                <ClientSettings>
                                                    <Selecting AllowRowSelect="True" />
                                                    <ClientEvents />
                                                    <Scrolling AllowScroll="True" UseStaticHeaders="True" ScrollHeight=""/>
                                                </ClientSettings>
                                                <MasterTableView AutoGenerateColumns="False" DataSourceID="sqlPrograms" CommandItemDisplay="Top" PageSize="10" CommandItemSettings-ShowRefreshButton="false" CommandItemSettings-ShowAddNewRecordButton="false" NoMasterRecordsText="No records to display" EnableNoRecordsTemplate="true" ShowHeadersWhenNoRecords="true" AllowFilteringByColumn="false" CommandItemSettings-ShowExportToExcelButton="true" AllowPaging="true" CommandItemSettings-ExportToExcelText="Export to Excel" EditMode="Batch">
                                                    <NoRecordsTemplate>
                                                        <p>No records to display</p>
                                                    </NoRecordsTemplate>
                                                    <BatchEditingSettings EditType="Cell" />
                                                    <Columns>
                                                        <telerik:GridBoundColumn DataField="issuedformid" UniqueName="issuedformid" Display="false">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="ProgramOfStudy" HeaderText="Program of Study" DataField="ProgramOfStudy" UniqueName="ProgramOfStudy" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true" HeaderTooltip="Title" ReadOnly="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="DegreeType" HeaderText="Degree Type" DataField="DegreeType" UniqueName="DegreeType" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true" ReadOnly="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="ProgramDescription" HeaderText="Program Description" DataField="ProgramDescription" UniqueName="ProgramDescription" HeaderStyle-Width="370px" HeaderStyle-Font-Bold="true" ItemStyle-BackColor="#FFFFE0">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="AcademicProgram" HeaderText="Academic Program" DataField="AcademicProgram" UniqueName="AcademicProgram" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ReadOnly="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="TopCode" HeaderText="TOP Code" DataField="TopCode" UniqueName="TopCode" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ReadOnly="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="CipCode" HeaderText="CIP Code" DataField="CipCode" UniqueName="CipCode" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ReadOnly="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="SocCode" HeaderText="SOC Code" DataField="SocCode" UniqueName="SocCode" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ItemStyle-BackColor="#FFFFE0">
                                                        </telerik:GridBoundColumn>
                                                    </Columns>
                                                </MasterTableView>
                                            </telerik:RadGrid>
                                        </div>
                                        <div style="display: none;">
                                            <uc:DataUploadChoice runat="server" ID="ducPrograms" OnFileUploaded="ducPrograms_FileUploaded"></uc:DataUploadChoice>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </telerik:RadPanelItem>
                        </Items>
                    </telerik:RadPanelBar>

                    <asp:SqlDataSource ID="sqlProgramLearningOutcomes" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetAmbassadorProgramLearningOutcomes" SelectCommandType="StoredProcedure">
                        <SelectParameters>
                            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbProgramLearningOutcomes" Width="100%" CssClass="mb-2">
                        <Items>
                            <telerik:RadPanelItem Text="Program Learning Outcomes" Expanded="false" EnableTheming="false" ToolTip="Click here to collapse/expand this area" CssClass="bg-light">
                                <HeaderTemplate>
                                    <div class="d-flex justify-content-between align-items-center bg-light">
                                        <div class="col-3">
                                            Program Learning Outcomes (Optional)
                                        </div>
                                        <div class="col-8 d-flex justify-content-end fs-6 gap-3">
	                                        <asp:Label runat="server" ID="lblProgramLearningOutcome_LastUpdatedOn" style="font-size:13px; font-weight:bold;"></asp:Label>
                                        </div>
                                        <div class="col-1">
                                            <a class="rpExpandable">
                                                <span class="rpExpandHandle"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                                            </a>
                                        </div>
                                    </div>
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <telerik:RadGrid ID="rgProgramLearningOutcomes" runat="server" CellSpacing="-1" DataSourceID="sqlProgramLearningOutcomes" Width="100%" PageSize="20" AllowSorting="true" MasterTableView-AllowMultiColumnSorting="true" AllowFilteringByColumn="false"
                                        OnPreRender="rgProgramLearningOutcomes_PreRender">
                                        <GroupingSettings CaseSensitive="false" />
                                        <ExportSettings IgnorePaging="true" ExportOnlyData="true" FileName="MAPPLOExport">
                                        </ExportSettings>
                                        <ClientSettings>
                                            <Selecting AllowRowSelect="True" />
                                            <ClientEvents />
                                        </ClientSettings>
                                        <MasterTableView AutoGenerateColumns="False" DataSourceID="sqlProgramLearningOutcomes" CommandItemDisplay="Top" PageSize="10" CommandItemSettings-ShowRefreshButton="false" CommandItemSettings-ShowAddNewRecordButton="false" NoMasterRecordsText="No records to display" EnableNoRecordsTemplate="true" ShowHeadersWhenNoRecords="true" AllowFilteringByColumn="false" CommandItemSettings-ShowExportToExcelButton="true" AllowPaging="true" CommandItemSettings-ExportToExcelText="Export to Excel">
                                            <NoRecordsTemplate>
                                                <p>If you require this data to be updated, please contact customer.support@mappingarticulatedpathways.org.</p>
                                            </NoRecordsTemplate>
                                            <BatchEditingSettings EditType="Cell" />
                                            <Columns>
                                                <telerik:GridBoundColumn HeaderText="Program of Study" DataField="program" UniqueName="program_of_study" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true"></telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn HeaderText="Degree Type" DataField="degree" UniqueName="degree" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true"></telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn HeaderText="PLO Description" DataField="SLODescription" UniqueName="slo_description" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true"></telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn HeaderText="Order" DataField="SLOSorder" UniqueName="slos_order" HeaderStyle-Width="10px" HeaderStyle-Font-Bold="true"></telerik:GridBoundColumn>
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </ContentTemplate>
                            </telerik:RadPanelItem>
                        </Items>
                    </telerik:RadPanelBar>
                    <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbProgramRequirements" Width="100%" CssClass="mb-2">
                        <Items>
                            <telerik:RadPanelItem Text="Program Requirements" Expanded="false" EnableTheming="false" ToolTip="Click here to collapse/expand this area" CssClass="bg-light">
                                <HeaderTemplate>
                                    <div class="d-flex justify-content-between align-items-center bg-light">
                                        <div class="col-3">
                                            Program Requirements (Optional)
                                        </div>
                                        <div class="col-8 d-flex justify-content-end fs-6 gap-3">
                                        </div>
                                        <div class="col-1">
                                            <a class="rpExpandable">
                                                <span class="rpExpandHandle"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                                            </a>
                                        </div>
                                    </div>
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <div class="row">
                                        <div class="col-8">
                                            <b>If you require this data to be updated, please contact customer.support@mappingarticulatedpathways.org.</b>
                                        </div>
                                        <div class="col-4">
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </telerik:RadPanelItem>
                        </Items>
                    </telerik:RadPanelBar>
                </div>
            </telerik:RadWizardStep>
            <telerik:RadWizardStep Title="Custom College CPL Settings" ValidationGroup="CustomCollegeSettings" CausesValidation="false" CssClass="custom-college-settings">
                <uc:CollegeCPLSettings runat="server" id="CollegeCPLSettings" />
            </telerik:RadWizardStep>          
            <telerik:RadWizardStep runat="server" StepType="Complete" CssClass="complete">
                <%--              <p>MAP Cohort 2022 registration form completed.</p>
                <telerik:RadButton ID="rbBack" runat="server" Text="Back" Width="120px" Primary="true" OnClick="rbBack_Click" AutoPostBack="true" CssClass="m-3"></telerik:RadButton>--%>
            </telerik:RadWizardStep>
        </WizardSteps>
    </telerik:RadWizard>
    <div class="row">
        <div class="col-md-12">
            <br />
            <br />
            <asp:Panel ID="pnlMessage" runat="server" Visible="false">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </asp:Panel>
        </div>
    </div>

    <telerik:RadWindowManager ID="RadWindowManager2" runat="server">
        <Windows>
          <telerik:RadWindow RenderMode="Lightweight" ID="modalVeteranExists" runat="server" Title="Notice" Width="550px" Height="230px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
              <ContentTemplate>
                  <div class="row">
                      <div class="col" style="text-align: center">
                          <p>
                              <h5>It is not possible to uncheck this catalog year due to </h5>
                              <h5>there are veterans with this default area credits in the same range of years.</h5>
                          </p>
                      </div>
                  </div>
              </ContentTemplate>
          </telerik:RadWindow>
         </Windows>
    </telerik:RadWindowManager>

</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
    <script src="https://cdnjs.cloudflare.com/ajax/libs/intro.js/4.3.0/intro.min.js" type="text/javascript"></script>
    <script src="../../Common/js/onboarding/Ambassador.js?v=16" type="text/javascript"></script>
    <script>

        function onClientItemChecked(sender, eventArgs) {
            var item = eventArgs.get_item();
            var checked = item.get_checked();

            if (!checked) {
                __doPostBack(sender.get_id(), 'OnItemChecked');
            }
        }


        function openModalVeteransExists() {
            var win = $find("modalVeteranExists");
            if (win) {
                win.show();
            }
        }

        function checkBoxClick(sender, args) {

            var initialValue = sender.checked;
            console.log(initialValue);

            if (initialValue) {
                if (confirm("You are attempting to bypass " + sender.nextSibling.innerHTML + " approval. Are you sure you want to remove " + sender.nextSibling.innerHTML + " from your workflow and other district colleges with shared workflow?")) {

                    var grid = $find("<%= rgWorkflow.ClientID %>");
                    var masterTableView = grid.get_masterTableView();
                    var batchEditingManager = grid.get_batchEditingManager();
                    var parentCell = $telerik.$(sender).closest("td")[0];
                    var initialValue = sender.checked;
                    sender.checked = !sender.checked;

                    batchEditingManager.changeCellValue(parentCell, initialValue);


                } else {

                    sender.checked = false;
                }
            } else
                if (confirm("You are attempting to turn off bypass " + sender.nextSibling.innerHTML + " approval. Are you sure you want to add " + sender.nextSibling.innerHTML + " to your workflow and other district colleges with shared workflow?")) {

                    var grid = $find("<%= rgWorkflow.ClientID %>");
                    var masterTableView = grid.get_masterTableView();
                    var batchEditingManager = grid.get_batchEditingManager();
                    var parentCell = $telerik.$(sender).closest("td")[0];
                    var initialValue = sender.checked;
                    sender.checked = !sender.checked;

                    batchEditingManager.changeCellValue(parentCell, initialValue);
                } else {

                    sender.checked = false;
                }
        }

        function validateEmail() {
            var emailField = document.getElementById('<%= rtbLeadManagerEmail.ClientID %>');
            var email = emailField.value;
            var regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

            var errorLabel = document.getElementById('<%= lblEmailError.ClientID %>');
            

        }

        function validateEmail2() {
            var emailField = document.getElementById('<%= rtbPrimaryContactEmail.ClientID %>');
            var email = emailField.value;
            var regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
                                                          
            var errorLabel = document.getElementById('<%= lblErrorPrimaryContactEmail.ClientID %>');

        }

        function resetEmailValidation() {
            var emailField = document.getElementById('<%= rtbLeadManagerEmail.ClientID %>');
            var errorLabel = document.getElementById('<%= lblEmailError.ClientID %>');
            emailField.style.backgroundColor = 'white';
            errorLabel.style.display = 'none';
        }

        function resetEmailValidation2() {
            var emailField = document.getElementById('<%= rtbLeadManagerEmail.ClientID %>');
            var errorLabel = document.getElementById('<%= lblErrorPrimaryContactEmail.ClientID %>');
            emailField.style.backgroundColor = 'white';
            errorLabel.style.display = 'none';
        }

        document.addEventListener('keydown', function (event) {
            if (event.key === 'Enter' || event.keyCode === 13) {
                event.preventDefault();
            }
        });

    </script>

</asp:Content>
