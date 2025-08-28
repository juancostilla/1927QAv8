<%@ Page Title="" Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="SuperUser.aspx.cs" Inherits="ems_app.modules.dashboard.SuperUser" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
    <style>
        .viewWrap {
    padding: 5px;
    background: url(Img/metal.png) repeat;
    -moz-box-shadow: inset 0 0px 5px rgba(41,51,58,0.5);
    -webkit-box-shadow: inset 0 0px 5px rgba(41,51,58,0.5);
    box-shadow: inset 0 0px 5px rgba(41,51,58,0.5);
}
 
.contactWrap {
    padding: 5px 0;
    color: #333;
    width:100%;
}
 
    .contactWrap td {
        padding: 0 5px 0 0;
        font-size: 10px;
        border-style: none !important;
        border-width: 0 0 0 0 !important;
    }

 
.template img {
    margin:0 5px;
    float:left;
    border-radius:100%;
}
 
.template{
    overflow:hidden;
}
 
    .template .title {
        font-weight:bold;
        text-align:right;
    }
 
div.RadListView {
    border:none;
}
        .RadGrid_Material .rgFooter, .RadGrid_Material .rgFooter a {
            color:black !important;
            background-color:lightgray !important;
        }

        .ambassador-details .RadLabel_Material {
            padding-bottom: 8px;
            font-size: 11px !important;
            display: block;
            font-weight: normal;
        }

        .ambassador-details label {
            display: block;
            margin-top: 10px;
            font-weight: bold;
            color: #607D8B;
        }

        .ambassador-details a {
            color: darkblue;
            font-size: 11px !important;
        }

        .role-tooltip {
            display: flex;
            align-items: end;
        }

        .role-tooltip label {
            margin-right: 4px;
        }
    </style>
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="appTitle" id="SystemTitle" runat="server">College Statistics</p>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    

    <asp:SqlDataSource ID="sqlCollegeList" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" runat="server" SelectCommandType="StoredProcedure" SelectCommand="GetSuperUserCollegeList">
        <SelectParameters>
            <asp:SessionParameter Name="UserID" SessionField="UserID" Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="sqlArticulationCourses" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetArticulationCourses" SelectCommandType="StoredProcedure">
        <SelectParameters>
            <asp:SessionParameter Name="Username" SessionField="UserName" Type="String" />
            <asp:SessionParameter Name="RoleID" SessionField="RoleID" Type="Int32" />
            <asp:Parameter Name="OrderBy" Type="String" DefaultValue="0" />
            <asp:Parameter Name="StageFilter" Type="Int32" DefaultValue="0" />
            <asp:SessionParameter Name="SelectedCollegeID" SessionField="CollegeID" Type="Int32" />
            <asp:Parameter Name="ShowDenied" Type="Boolean" DefaultValue="False" />
            <asp:Parameter Name="AceIDs" Type="String" DefaultValue="" />
            <asp:Parameter Name="ShowMyQueue" Type="Boolean" DefaultValue="False" />
            <asp:SessionParameter Name="UserID" SessionField="UserID" Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="SqlDataSource5" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
        SelectCommand="SELECT productId = 1">
    </asp:SqlDataSource>

    <h2>Welcome <asp:Label runat="server" ID="lblUserName"></asp:Label>!<br />
    Please select a college to view.</h2>
    <asp:Label ID="lblError" runat="server" Visible="false" ForeColor="Red"></asp:Label>
    <telerik:RadGrid RenderMode="Lightweight" ID="rgCollegeList" runat="server" DataSourceID="sqlCollegeList" AllowPaging="true" AllowSorting="true" AllowFilteringByColumn="true" Width="100%" AutoGenerateColumns="false" PageSize="20" ShowGroupPanel="true" AllowMultiRowSelection="true" OnPreRender="rgCollegeList_PreRender" OnItemCommand="rgCollegeList_ItemCommand">
        <GroupingSettings CollapseAllTooltip="Collapse all groups" CaseSensitive="False" RetainGroupFootersVisibility="true" ShowUnGroupButton="true"></GroupingSettings>
        <ExportSettings FileName="CollegeDistrictContacts" ExportOnlyData="True" IgnorePaging="True">
        </ExportSettings>
        <ClientSettings AllowColumnsReorder="true" ReorderColumnsOnClient="true">
            <Selecting AllowRowSelect="true" />
            <%--<Resizing AllowRowResize="True" EnableRealTimeResize="True"></Resizing>--%>
            <Scrolling AllowScroll="true" ScrollHeight="1520px" />
        </ClientSettings>
        <HeaderStyle BackColor="#8BC34A" ForeColor="#FFFFFF"  />
        <ItemStyle BackColor="#ffffff" Font-Bold="true" CssClass="RadGrid_TopLine"  />
        <AlternatingItemStyle Font-Bold="true" BackColor="#ffffff" CssClass="RadGrid_TopLine" />
        <MasterTableView CommandItemDisplay="Top" DataKeyNames="CollegeID,College,CollegeLogo,isTestCollege" AllowFilteringByColumn="true" AllowMultiColumnSorting="true" HierarchyDefaultExpanded="false" HierarchyLoadMode="ServerBind" CommandItemSettings-AddNewRecordText="false" EnableHeaderContextMenu="true" ShowFooter="true" FooterStyle-Font-Bold="true">
		<ColumnGroups>
                 <telerik:GridColumnGroup HeaderText="Articulated" Name="ARTICULATED" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="true">
                        <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                 </telerik:GridColumnGroup>
                <telerik:GridColumnGroup HeaderText="Credit Awarded" Name="AWARDED" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="true">
                        <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                 </telerik:GridColumnGroup>
            </ColumnGroups>
            <PagerStyle Mode="NextPrevNumericAndAdvanced" Position="Bottom" PageSizeControlType="RadComboBox" AlwaysVisible="true" />
            <CommandItemSettings ShowAddNewRecordButton="False" ShowExportToExcelButton="True" />
            <NestedViewTemplate>
                <asp:Panel runat="server" ID="InnerContainer" CssClass="viewWrap">
                    <telerik:RadTabStrip RenderMode="Lightweight" runat="server" ID="TabStip1" MultiPageID="Multipage1" SelectedIndex="0">
                        <Tabs>
                            <telerik:RadTab runat="server" Text="Contact Information" PageViewID="PageView1">
                            </telerik:RadTab>
                            <telerik:RadTab runat="server" Text="Statistics" PageViewID="PageView2">
                            </telerik:RadTab>
                        </Tabs>
                    </telerik:RadTabStrip>
                    <telerik:RadMultiPage runat="server" ID="Multipage1" SelectedIndex="0" RenderSelectedPageOnly="false">
                        <telerik:RadPageView runat="server" ID="PageView1">
                            <asp:Label ID="lblCollege" Font-Bold="true" Font-Italic="true" Text='<%# Eval("College") %>'
                                Visible="false" runat="server"></asp:Label>
                            <telerik:RadListView runat="server" ID="RadListView" DataSourceID="sqlContacts" ItemPlaceholderID="ContactsContainer"  >
                                <LayoutTemplate>
                                    <div class="contactWrap RadListView">
                                        <asp:PlaceHolder ID="ContactsContainer" runat="server"></asp:PlaceHolder>
                                    </div>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <div class="row ambassador-details" style="height: 325px; overflow-y: auto;">
                                        <!-- MAP WORKFLOW SECTION -->
                                        <div class="col">
                                            <h2 id="headerMapWorkflow" style="font-size: 18px !important; padding: 10px 0; text-decoration-line: underline; text-decoration-thickness: 3px;" runat="server">MAP Workflow <span style="font-size: 13px !important;"><i class='fa fa-question-circle'></i></span></h2>
                                            <telerik:RadToolTip ManualClose="true" ID="rttHeaderMapWorkflow" TargetControlID="headerMapWorkflow" runat="server" Text="The workflow consists of users who have an active role assignment within MAP.  This list can help keep record of the primary user in each role. There are 5 user types to which a person can be assigned: Ambassador, Initiator, Faculty, Articulation Officer, Implementation. Multiple people can be placed in each role. To assign user roles, visit the User module under Settings within the Main Menu." Width="500px" Position="MiddleRight"></telerik:RadToolTip>
                                            <div class="role-tooltip">
                                                <label>MAP Ambassador</label>                                    
                                                <asp:Label runat="server" ID="iconMAPAmbassador" Text="<i class='fa fa-question-circle'></i>" />
                                                <telerik:RadToolTip ManualClose="true" ID="rttMAPAMbassador" TargetControlID="iconMAPAmbassador" runat="server" Text="The MAP Ambassador is the lead for the college MAP team. This role serves as the main point of contact with the statewide MAP Initiative Team and coordinator for the local college team. This role develops general knowledge of all MAP designated roles and tasks. The MAP Ambassador stays in contact with MAP Initiative Team to discuss updates, plans, training opportunities, and generate new ideas to maximize CPL for students." Width="550px" Position="MiddleRight"></telerik:RadToolTip>
                                            </div>
                                            <telerik:RadLabel ID="rlMapAmbassador" runat="server" Text='<%# FormatContactInfo(Eval("LEAD_MANAGER"), Eval("LEAD_MANAGER_EMAIL")) %>'></telerik:RadLabel>
                                            <div class="role-tooltip">
                                                <label>Lead Initiator</label>   
                                                <asp:Label runat="server" ID="iconInitiator" Text="<i class='fa fa-question-circle'></i>" />
                                                <telerik:RadToolTip ManualClose="true" ID="rttInitiator" TargetControlID="iconInitiator" runat="server" Text="Not all colleges have an Initiator assigned to this role. Some rely on a counselor, articulation officer, or A&R staff for this function. Whether it is an initiator or counselor or otherwise, the role plays a key part in the success of the MAP process. The Initiator relies on their expertise in creating equivalencies to use MAP to link (or map) college courses with the appropriate credit recommendations. In MAP, these linkages are called Articulation Recommendations (ARs). Once an AR is created, it is automatically forwarded in the approval queue to the next approver (faculty in most cases)." Width="550px" Position="MiddleRight"></telerik:RadToolTip>
                                            </div>
                                            <telerik:RadLabel ID="rlLeadInitiator" runat="server" Text='<%# FormatContactInfo(Eval("LEAD_INITIATOR"), Eval("LEAD_INITIATOR_EMAIL")) %>'></telerik:RadLabel>
                                            <div class="role-tooltip">
                                                <label>Faculty Lead</label>
                                                <asp:Label runat="server" ID="iconFaculty" Text="<i class='fa fa-question-circle'></i>" />
                                                <telerik:RadToolTip ManualClose="true" ID="rttFaculty" TargetControlID="iconFaculty" runat="server" Text="Not all colleges will have a MAP Faculty Lead assigned to this role. Instead, some colleges may divide the responsibilities among several Faculty Discipline Approvers.  Whether it is a MAP Faculty Lead or otherwise, the role is vitally important to ensure academic integrity of the approval process. The MAP Faculty Lead works with colleagues from a variety of disciplines to help them understand the MAP approval process for Military Credit for Prior Learning (MilCPL) and other Credit for Prior Learning (CPL). The overall goal is to build understanding and support for MilCPL and CPL while assisting faculty approvers to complete (or adopt) articulations for all possible courses at the college. " Width="550px" Position="MiddleRight"></telerik:RadToolTip>
                                            </div>
                                            <telerik:RadLabel ID="rlFacultyLead" runat="server" Text='<%# FormatContactInfo(Eval("FACULTY_LEAD"), Eval("FACULTY_LEAD_EMAIL")) %>'></telerik:RadLabel>
                                            <div class="role-tooltip">
                                                <label>Articulation Officer</label>
                                                <asp:Label runat="server" ID="iconArticulationOfficer" Text="<i class='fa fa-question-circle'></i>" />
                                                <telerik:RadToolTip ManualClose="true" ID="rttArticulationOffier" TargetControlID="iconArticulationOfficer" runat="server" Text="Not all colleges have an Articulation Officer assigned to this role. Some colleges may choose to bypass this step in the 4-tier approval process; others may assign a counselor to add notes to articulation decisions in MAP.  Whether it is an articulation officer or a counselor or otherwise, the role is important to ensure that all transfer considerations are noted on approved articulations. The Articulation Officer reviews faculty approved articulations and adds notes or considerations with respect to transferability of the articulated credit. These notes are available to counselors and initiators as they apply CPL to student records." Width="550px" Position="MiddleRight"></telerik:RadToolTip>
                                            </div>
                                            <telerik:RadLabel ID="rlArticulationOfficer" runat="server" Text='<%# FormatContactInfo(Eval("ARTICULATION_OFFICER"), Eval("ARTICULATION_OFFICER_EMAIL")) %>'></telerik:RadLabel>
                                        </div>
                                        <!-- VETERANS RESOURCE SECTION -->
                                        <div class="col">
                                            <h2 id="headerVeteranResource" style="font-size: 18px !important; padding: 10px 0; text-decoration-line: underline; text-decoration-thickness: 3px;" runat="server">Veterans Resource <span style="font-size: 13px !important;"><i class='fa fa-question-circle'></i></span></h2>
                                            <telerik:RadToolTip ManualClose="true" ID="rttHeaderVeteranResource" TargetControlID="headerVeteranResource" runat="server" Text="These representatives are the heart of military CPL at your campus. These contacts know the veteran student population and understand the skill sets they possess upon enrollment. Regarding articulation, these MAP team members are a vital resource in translating military learning to course credits." Width="500px" Position="MiddleRight"></telerik:RadToolTip>
                                            <div class="role-tooltip">
                                                <label>VPAA</label>
                                                <asp:Label runat="server" ID="iconVPAA" Text="<i class='fa fa-question-circle'></i>" />
                                                <telerik:RadToolTip ManualClose="true" ID="rttVPAA" TargetControlID="iconVPAA" runat="server" Text="The Vice President of Academic Affairs may or may not serve as the MAP Ambassador. Nevertheless, the VPAA plays a vital role in providing support and advocacy for CPL collegewide. If articulations are included in the Curriculum Committee consent agenda approval process, the VPAA may facilitate this. This role facilitates the appointment process for the various MAP roles and often makes determinations concerning funding from a variety of sources (SEA, SWF, HEERF, Grants, Foundation Grants) to support articulation activities." Width="550px" Position="MiddleRight"></telerik:RadToolTip>
                                            </div>
                                            <telerik:RadLabel ID="rlVPAA" runat="server" Text='<%# FormatContactInfo(Eval("VPAA"), Eval("VPAA_EMAIL")) %>'></telerik:RadLabel>
                                            <div class="role-tooltip">
                                                <label>School Certifying Official</label>
                                                <asp:Label runat="server" ID="iconSchoolCert" Text="<i class='fa fa-question-circle'></i>" />
                                                <telerik:RadToolTip ManualClose="true" ID="rttSchoolCert" TargetControlID="iconSchoolCert" runat="server" Text="The School Certifying Official (SCO) will be responsible for all VA related matters that include certifying veterans utilizing educational benefits. SCO will provide general information on educational benefits and Credit for Prior Learning (CPL). The overall goal is to recruit and retain veterans by introducing MAP and utilizing outreach methods. " Width="550px" Position="MiddleRight"></telerik:RadToolTip>
                                            </div>
                                            <telerik:RadLabel ID="rlSchoolCertifyingOfficial" runat="server" Text='<%# FormatContactInfo(Eval("SCHOOL_CERTIFYING_OFFICIAL"), Eval("VETERAN_SCHOOL_CERTIFYING_OFFICIAL_EMAIL")) %>'></telerik:RadLabel>
                                            <div class="role-tooltip">
                                                <label>Veteran Rep/Counselor</label>
                                                <asp:Label runat="server" ID="iconVetRep" Text="<i class='fa fa-question-circle'></i>" />
                                                <telerik:RadToolTip ManualClose="true" ID="rttVetRep" TargetControlID="iconVetRep" runat="server" Text="The JST Recipient will be notified when a potential student performs a search from the public <a href='https://veteransmapsearch.azurewebsites.net/default.aspx' target='_blank' style='text-decoration:underline;'>MAP Search Tool</a>. This user will require access to JST records within the Student/CPL Intake and should therefore be assigned the Ambassador or Initiator role. This person should work closely with the veteran population on your campus (i.e. Veterans Counselor or School Certifying Official)." Width="550px" Position="MiddleRight"></telerik:RadToolTip>
                                            </div>
                                            <telerik:RadLabel ID="rlVeteranRepCounselor" runat="server" Text='<%# FormatContactInfo(Eval("VRC_OFFICIAL_FROM_MAP_COHOERT_APPLICATION"), Eval("VRC_OFFICIAL_FROM_MAP_COHOERT_APPLICATION_EMAIL")) %>'></telerik:RadLabel>
                                        </div>
                                        <!-- INSTITUTION CONTACTS SECTION -->
                                        <div class="col">
                                            <h2 id="headerInstitutionContacts" style="font-size: 18px !important; padding: 10px 0; text-decoration-line: underline; text-decoration-thickness: 3px;" runat="server">Institution Contacts <span style="font-size: 13px !important;"><i class='fa fa-question-circle'></i></span></h2>
                                            <telerik:RadToolTip ManualClose="true" ID="rttHeaderInstitutionContacts" TargetControlID="headerInstitutionContacts" runat="server" Text="Individuals who may not necessarily have an active role in using the MAP Application but are part of the MAP Team at their college to promote CPL for their institution. Some roles within the institution contacts may need view access only to keep track of the CPL credits being awarded at their institutions." Width="500px" Position="MiddleLeft"></telerik:RadToolTip>
                                            <div class="role-tooltip">
                                                <label>Primary Contact</label>
                                                <asp:Label runat="server" ID="iconPrimaryContact" Text="<i class='fa fa-question-circle'></i>" />
                                                <telerik:RadToolTip ManualClose="true" ID="rttPrimaryContact" TargetControlID="iconPrimaryContact" runat="server" Text="This role serves as the primary point of contact with the MAP Leadership Team. Most often, the MAP Ambassador serves in this role. The primary contact forwards communications and information to college team members as needed and serves as a single point of contact between the colleges and the MAP." Width="550px" Position="MiddleLeft"></telerik:RadToolTip>
                                            </div>
                                            <telerik:RadLabel ID="rlPrimaryContact" runat="server" Text='<%# FormatContactInfo(Eval("PRIMARY_CONTACT"), Eval("PRIMARY_CONTACT_EMAIL")) %>'></telerik:RadLabel>
                                            <div class="role-tooltip">
                                                <label>CPL Counselor Contact</label>
                                                <asp:Label runat="server" ID="iconCPLCouncelorContact" Text="<i class='fa fa-question-circle'></i>" />
                                                <telerik:RadToolTip ManualClose="true" ID="rttCPLCouncelorContact" TargetControlID="iconCPLCouncelorContact" runat="server" Text="This role serves as the CPL Counselor contact with the MAP Leadership Team." Width="550px" Position="MiddleLeft"></telerik:RadToolTip>
                                            </div>
                                            <telerik:RadLabel ID="rlCplCounselorContact" runat="server" Text='<%# FormatContactInfo(Eval("CPL_COUNCELOR_CONTACT"), Eval("CPL_COUNCELOR_CONTACT_EMAIL")) %>'></telerik:RadLabel>
                                            <div class="role-tooltip">
                                                <label>CPL Coordinator</label>
                                                <asp:Label runat="server" ID="iconCPLCoordinator" Text="<i class='fa fa-question-circle'></i>" />
                                                <telerik:RadToolTip ManualClose="true" ID="RadToolTip4" TargetControlID="iconCPLCoordinator" runat="server" Text="A staff member who manages the Credit for Prior Learning (CPL) process, helping students earn college credit for skills and knowledge gained outside traditional classrooms through work experience, military training, or industry certifications." Width="550px" Position="MiddleLeft"></telerik:RadToolTip>
                                            </div>
                                            <telerik:RadLabel ID="rlCplCoordinator" runat="server" Text='<%# FormatContactInfo(Eval("CPL_COORDINATOR"), Eval("CPL_COORDINATOR_EMAIL")) %>'></telerik:RadLabel>
                                            <div class="role-tooltip">
                                                <label>Academic Senate President</label>
                                                <asp:Label runat="server" ID="iconAcademicSenate" Text="<i class='fa fa-question-circle'></i>" />
                                                <telerik:RadToolTip ManualClose="true" ID="rttAcademicSenate" TargetControlID="iconAcademicSenate" runat="server" Text="The Academic Senate President plays a critical role in ensuring that policies and procedures associated with CPL are maintained at the college and district. MAP is unique in that it fundamentally relies on faculty for support and approval of CPL at the college. This is in alignment with participatory governance and 10+1. The Senate President sets the campus tone concerning the equitable acceptance of CPL at the college. Because not all faculty are familiar with the benefits of CPL for adult learners, nor the positive equity impact of CPL, we rely on the Senate leadership to educate and advocate for CPL among faculty colleagues." Width="550px" Position="MiddleLeft"></telerik:RadToolTip>
                                            </div>
                                            <telerik:RadLabel ID="rlAcademicSenatePresident" runat="server" Text='<%# FormatContactInfo(Eval("ACADEMIC_SENATE_PRESIDENT"), Eval("ACADEMIC_SENATE_PRESIDENT_EMAIL")) %>'></telerik:RadLabel>
                                            <div class="role-tooltip">
                                                <label>College President</label>
                                                <asp:Label runat="server" ID="iconCollegePresident" Text="<i class='fa fa-question-circle'></i>" />
                                                <telerik:RadToolTip ManualClose="true" ID="rttCollegePresident" TargetControlID="iconCollegePresident" runat="server" Text="The President/CEO supports the MAP Initiative vision to maximize CPL for veteran and other students by facilitating policy and procedure changes needed to advance CPL both locally and statewide." Width="550px" Position="MiddleLeft"></telerik:RadToolTip>
                                            </div>
                                            <telerik:RadLabel ID="rlCollegePresident" runat="server" Text='<%# FormatContactInfo(Eval("CEO"), Eval("CEO_EMAIL")) %>'></telerik:RadLabel>
                                            <div class="role-tooltip">
                                                <label>Curriculum Specialist</label>
                                                <asp:Label runat="server" ID="iconCurriculumSpecialist" Text="<i class='fa fa-question-circle'></i>" />
                                                <telerik:RadToolTip ManualClose="true" ID="rttCurriculumSpecialist" TargetControlID="iconCurriculumSpecialist" runat="server" Text="The IT Contact is important during the initial configuration of MAP at the college. Because MAP can be used without additional course and program data (in vanilla form), the IT Contact may not be needed. For colleges that wish to include more complete course and program data (Course descriptions, SLOs, Courses in Programs, Cross Listed Course data, etc.), the It Contact will provide institution’s API integration or upload flat (csv) files directly into MAP.  Beyond providing periodic updates, IT Contact will have little to no responsibilities.  " Width="550px" Position="MiddleLeft"></telerik:RadToolTip>
                                            </div>
                                            <telerik:RadLabel ID="rlCurriculumSpecialist" runat="server" Text='<%# FormatContactInfo(Eval("IT_CONTACT"), Eval("IT_CONTACT_EMAIL")) %>'></telerik:RadLabel>
                                            <div class="role-tooltip">
                                                <label>VPSS</label>
                                                <asp:Label runat="server" ID="iconVPSS" Text="<i class='fa fa-question-circle'></i>" />
                                                <telerik:RadToolTip ManualClose="true" ID="rttVPSS" TargetControlID="iconVPSS" runat="server" Text="The Vice President of Student Services (VPSS) plays a vital role in providing support and advocacy for CPL collegewide. The VPSS often oversees important CPL areas such as the Veterans Resource Center, Counseling, A&amp;R, and outreach. This role facilitates the appointment process for the various MAP roles (initiator, counselor, articulation officer) and often makes determinations concerning funding from a variety of sources to support CPL activities." Width="550px" Position="MiddleLeft"></telerik:RadToolTip>
                                            </div>
                                            <telerik:RadLabel ID="rlVPSS" runat="server" Text='<%# FormatContactInfo(Eval("VPSS"), Eval("VPSS_EMAIL")) %>'></telerik:RadLabel>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </telerik:RadListView>
                            <asp:SqlDataSource ID="sqlContacts" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommandType="StoredProcedure" SelectCommand="GetMAPCohort">
                                <SelectParameters>
                                    <asp:ControlParameter ControlID="lblCollege" PropertyName="Text" Type="String" Name="CollegeName"></asp:ControlParameter>
                                </SelectParameters>
                            </asp:SqlDataSource>
                        </telerik:RadPageView>
                        <telerik:RadPageView runat="server" ID="PageView2">
                            <telerik:RadHtmlChart runat="server" ID="PieChart1" Height="160px" Width="420px" DataSourceID="SqlDataSource5" Transitions="false">
                                <Appearance>
                                    <FillStyle BackgroundColor="Transparent" />
                                </Appearance>
                                <ChartTitle Text="College Statistics for 2022">
                                    <Appearance Align="Center" Position="Top">
                                        <TextStyle Margin="0 0 20 0" />
                                    </Appearance>
                                </ChartTitle>
                                <Legend>
                                    <Appearance Position="Right" Visible="true">
                                    </Appearance>
                                </Legend>
                                <PlotArea>
                                    <Series>
                                        <telerik:PieSeries StartAngle="90" DataFieldY="spentMoney" NameField="pName">
                                            <LabelsAppearance Position="OutsideEnd">
                                            </LabelsAppearance>
                                        </telerik:PieSeries>
                                    </Series>
                                </PlotArea>
                            </telerik:RadHtmlChart>
                            
                        </telerik:RadPageView>
                    </telerik:RadMultiPage>
                </asp:Panel>
            </NestedViewTemplate>
            <Columns>
                <telerik:GridTemplateColumn HeaderStyle-Width="30px" AllowFiltering="false">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbtnGoToCollege3" title="Go To College" runat="server" OnClick="lbtnGoToCollege_Click"><i class="fa fa-external-link fa-lg"></i>
                        </asp:LinkButton>
                        <%--<asp:Label runat="server" ID="lblCollegeCoursesLoaded" Text="<i class='fa fa-check fa-lg' style='color:green'></i>" ToolTip="College courses loaded" CssClass="ms-2" Visible='<%# Eval("CollegeCoursesLoaded") %>' />--%>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>
                <telerik:GridBoundColumn DataField="College"  HeaderText="College" HeaderStyle-Width="20%" FilterControlWidth="120" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false" HeaderStyle-HorizontalAlign="Center" FooterText="COHORT Totals">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="DISTRICT" HeaderText="District" HeaderStyle-Width="20%" FilterControlWidth="120" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false" HeaderStyle-HorizontalAlign="Center">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="LEAD_MANAGER" HeaderText="Ambassador" HeaderStyle-Width="10%" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="LEAD_INITIATOR" HeaderText="Lead Initiator" HeaderStyle-Width="10%" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="FACULTY_LEAD" HeaderText="Lead Faculty" HeaderStyle-Width="10%" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="VeteranCount" HeaderText="Students" HeaderStyle-Width="7%" FilterControlWidth="38" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false" AllowFiltering="false" ItemStyle-HorizontalAlign="Center" Aggregate="Sum" FooterAggregateFormatString="{0:### ##0}" FooterStyle-HorizontalAlign="Center" >
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="PotentialStudents" HeaderText="Public Uploads" HeaderStyle-Width="7%" FilterControlWidth="38" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false" AllowFiltering="false" ItemStyle-HorizontalAlign="Center" Aggregate="Sum" FooterAggregateFormatString="{0:### ##0}" FooterStyle-HorizontalAlign="Center" >
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="ArticulationCount" HeaderText="College Courses" HeaderStyle-Width="7%" FilterControlWidth="38" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false"  HeaderStyle-HorizontalAlign="Center" AllowFiltering="false" HeaderTooltip="Course(s) that have been Articulated with one or more Credit Recommendations" ColumnGroupName="ARTICULATED"  ItemStyle-HorizontalAlign="Center" Aggregate="Sum" FooterAggregateFormatString="{0:### ##0}" FooterStyle-HorizontalAlign="Center">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="ArticulationsPendingComnpletion" HeaderText="College Courses Pending Completion" HeaderStyle-Width="9%" FilterControlWidth="40" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false" HeaderStyle-HorizontalAlign="Center" AllowFiltering="false" HeaderTooltip="Course that are Pending Articulation with one or more Credit Recommendations" ColumnGroupName="ARTICULATED"  ItemStyle-HorizontalAlign="Center" Aggregate="Sum" FooterAggregateFormatString="{0:### ##0}" FooterStyle-HorizontalAlign="Center" >
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="ArticulatedCreditRecommendations" HeaderText="Credit Recommendations" HeaderStyle-Width="11%" FilterControlWidth="40" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false" HeaderStyle-HorizontalAlign="Center" AllowFiltering="false" HeaderTooltip="Unique Articulated Credit Recommendations that are Fully Approved" ColumnGroupName="ARTICULATED"  ItemStyle-HorizontalAlign="Center" Aggregate="Sum" FooterAggregateFormatString="{0:### ##0}" FooterStyle-HorizontalAlign="Center" >
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="CreditRecommendationsPendingCompletion" HeaderText="Credit Recommendations Pending Completion" HeaderStyle-Width="11%" FilterControlWidth="40" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false" HeaderStyle-HorizontalAlign="Center" AllowFiltering="false" HeaderTooltip="Unique Credit Recommendations that are Pending Approval" ColumnGroupName="ARTICULATED"  ItemStyle-HorizontalAlign="Center" Aggregate="Sum" FooterAggregateFormatString="{0:### ##0}" FooterStyle-HorizontalAlign="Center" >
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="ArticulatedOccupationsCourses" HeaderText="Exhibit IDs" HeaderStyle-Width="9%" FilterControlWidth="40" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false" HeaderStyle-HorizontalAlign="Center" AllowFiltering="false" HeaderTooltip="ACE and MAP exhibit IDs articulated with" ColumnGroupName="ARTICULATED"  ItemStyle-HorizontalAlign="Center" Aggregate="Sum" FooterAggregateFormatString="{0:### ##0}" FooterStyle-HorizontalAlign="Center" >
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="DeniedArticulationCount" HeaderText="Denied Articulations" HeaderStyle-Width="9%" FilterControlWidth="40" CurrentFilterFunction="EqualTo" AutoPostBackOnFilter="true" ShowFilterIcon="false" HeaderStyle-HorizontalAlign="Center" AllowFiltering="false" HeaderTooltip="Denied Articulations" ColumnGroupName="ARTICULATED"  ItemStyle-HorizontalAlign="Center" Aggregate="Sum" FooterAggregateFormatString="{0:### ##0}" FooterStyle-HorizontalAlign="Center" >
                </telerik:GridBoundColumn>                
                <%--<telerik:GridBoundColumn DataField="StudentsAwardedUnitsCount" HeaderText="Articulated Credit Recommendations" HeaderStyle-Width="7%" FilterControlWidth="40" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="StudentsAwardedUnitsCount" HeaderText="Articulations Pending Completion" HeaderStyle-Width="7%" FilterControlWidth="40" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false">
                </telerik:GridBoundColumn>--%>
                <telerik:GridBoundColumn DataField="StudentsAwardedUnitsCount" HeaderText="Students Awarded" HeaderStyle-Width="7%" FilterControlWidth="40" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false" display="false">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="TotalUnitsAwardedCount" HeaderText="Total Units Awarded" FilterControlWidth="40" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false" Display="false" >
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn SortExpression="StudentsAwarded" HeaderText="Students Awarded" DataField="StudentsAwarded" UniqueName="StudentsAwarded" AllowFiltering="false" HeaderStyle-Width="70px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ShowSortIcon="true" AllowSorting="true" ColumnGroupName="AWARDED"  Aggregate="Sum" FooterAggregateFormatString="{0:### ##0}" FooterStyle-HorizontalAlign="Center" >
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn SortExpression="AverageUnitsAwarded" HeaderText="Average Credits" DataField="AverageUnitsAwarded" UniqueName="AverageUnitsAwarded" AllowFiltering="false" HeaderStyle-Width="70px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ShowSortIcon="true" AllowSorting="true" ColumnGroupName="AWARDED"  Aggregate="Sum" FooterAggregateFormatString="{0:### ##0}" FooterStyle-HorizontalAlign="Center" >
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn SortExpression="TotalUnitsAwarded" HeaderText="Total MAP Credits" DataField="TotalUnitsAwarded" UniqueName="TotalUnitsAwarded" AllowFiltering="false" HeaderStyle-Width="70px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ShowSortIcon="true" AllowSorting="true" ColumnGroupName="AWARDED" Aggregate="Sum" FooterAggregateFormatString="{0:### ##0}" FooterStyle-HorizontalAlign="Center" >
                </telerik:GridBoundColumn>
            </Columns>
        </MasterTableView>
    </telerik:RadGrid>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
    <script type="text/javascript">
    </script>
</asp:Content>