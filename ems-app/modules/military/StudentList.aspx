<%@ Page Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="StudentList.aspx.cs" Inherits="ems_app.modules.military.StudentList" %>

<%@ Register Src="~/UserControls/UploadStudents.ascx" TagPrefix="uc1" TagName="UploadStudents" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
    <style type="text/css">
        div.RadGrid .rgCommandCell a {
            float: right; /* Position the buttons on the right side */
        }

        .rgAdd {
            float: left !important;
        }

        .rotated {
            width: 80px;
            display: inline-block;
            vertical-align: middle;
            transform: rotate(315.0deg);
        }

        html div.RadAsyncUpload .ruButton.ruBrowse {
            color: white;
            background-color: #203864;
            font-size: 12px;
            width: 70px;
        }

        .delete-button {
            color: red !important;
        }

        .btnHiden {
            display: none !important;
        }

        .input-filter {
            background-color: lightyellow !important;
            border: none !important;
            margin-bottom: 5px !important;
            width: 100% !important;
            height: 30px;
            padding: 15px;
        }

        .commandItemToolbar {
            display: flex;
            justify-content: end;
            align-items: center;
            gap: 5px;
            padding: 5px;
        }

            .commandItemToolbar .RadButton_Material.rbButton {
                margin: 5px;
                height: 30px;
            }

        .RadGrid_Material .rgMasterTable {
            border: none !important;
        }
         html div.RadAsyncUpload .ruButton.ruBrowse {
            font-weight: 500;
        }
        .RadAutoCompleteBox_Material .racTokenList {
            border-bottom: 1px solid #CFD8DC !important;
        }
        .RadAutoCompleteBox_Material .racTokenList:before {
            border:none !important;
        }

        .RadAutoCompleteBox_Material .racHovered.racTokenList, .RadAutoCompleteBox_Material .racFocused.racTokenList {
            box-shadow:none !important;
        }
        .RadAutoCompleteBox_Material .racToken {
            width: 100% !important;
            white-space: pre-wrap !important;
        }
        .RadAutoCompleteBox_Material .racToken:before {
            height: auto !important;
        }
        .RadAutoCompleteBox_Material .racRemoveTokenLink {
            display: flex !important;
        }
        .autocomplete-filter {
            margin:5px auto !important;
        }
        .rddlItem {
            text-align: center;
        }
        .hideStarIcon {
            visibility: hidden;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="h2" runat="server">Student Intake</p>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
         .table-responsive .RadGrid_Material .rgRow > td > a,.table-responsive  .RadGrid_Material .rgAltRow > td > a, .RadGrid_Material .rgFooter > td > a, .RadGrid_Material .rgEditForm > td > a, .RadGrid_Material .rgEditRow > td > a, .RadGrid_Material .rgHoveredRow > td > a {
            color: #455A64 !important;
        }
        .RadUpload .ruInputs {
            text-align:center !important; 
        }
    </style>
    <asp:SqlDataSource ID="sqlServices" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select * from LookupService order by Description"></asp:SqlDataSource>
    <asp:SqlDataSource ID="sqlCatalogYear" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select * from LookupCatalogYear order by ID"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlOrigin" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select * from VeteranOrigin order by Description"></asp:SqlDataSource>
    <telerik:RadWindowManager ID="RadWindowManager11" runat="server" OnClientClose="closeRadWindow" EnableViewState="false"  AsyncPostBackTimeout="300" OnAsyncPostBackError="RadScriptManager11_AsyncPostBackError">

            <Windows>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalConfirmDuplicateStudentsPopup" runat="server" Title="Action Required" Width="1100px" Height="780px" Modal="true" VisibleStatusbar="false" NavigateUrl="~/modules/popups/ConfirmDuplicateStudent.aspx" CenterIfModal="true" KeepInScreenBounds="true" OnClientClose="OnClientCloseDuplicateStudent" DestroyOnClose="true" VisibleOnPageLoad="false">
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalConfirm" runat="server" Title="" Width="550px" Height="250px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
                <ContentTemplate>
                    <div class="row">
                        <div class="col" style="text-align: center">
                            <p>
                                <h5>If this document has been reviewed and verified select OK.</h5>
                            </p>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col" style="text-align: right">
                            <telerik:RadButton ID="btnConfirm" runat="server" Text="OK" OnClick="btnConfirm_Click"></telerik:RadButton>
                        </div>
                        <div class="col" style="text-align: left">
                            <telerik:RadButton ID="btnCancelConfirm" runat="server" Text="Cancel" OnClientClicked="CancelModalConfirm" AutoPostBack="false"></telerik:RadButton>
                        </div>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="createCourseCreditRecommendationArticulation" runat="server" Title="Search Articulations" Width="1100px" Height="720px" Modal="true" VisibleStatusbar="false" CenterIfModal="true" KeepInScreenBounds="true" NavigateUrl="~/modules/popups/CreditRecommendations.aspx?SourceID=3" OnClientShow="OnClientShowCreateArticulationCr" OnClientClose="OnClientCloseCreateArticulationCr">
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="createAreaCreditRecommendationArticulation" runat="server" Title="Search Articulations" Width="1100px" Height="720px" Modal="true" VisibleStatusbar="false" CenterIfModal="true" KeepInScreenBounds="true" NavigateUrl="~/modules/popups/CreditRecommendations.aspx?SourceID=3&AreaCredit=true" OnClientShow="OnClientShowCreateArticulationCr" OnClientClose="OnClientCloseCreateArticulationCr">
            </telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>
    <telerik:RadWindowManager ID="selectNoJstWindowManager" runat="server">
        <Windows>
            <telerik:RadWindow ID="selectedNoJstWindow" runat="server" VisibleOnPageLoad="false" Modal="true" Width="300px" Height="150px">
                <ContentTemplate>
                    <asp:Label ID="selectedNoJstLbl" runat="server" Text="No rows selected." />
                </ContentTemplate>
            </telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1" ClientEvents-OnRequestStart="onRequestStart">
        <telerik:RadNotification ID="rnStudentIntake" runat="server" Position="Center" Width="650px" Height="450px" ShowCloseButton="true" ContentScrolling="Y" Pinned="false" AutoCloseDelay="0"></telerik:RadNotification>
        <asp:HiddenField ID="hfVeteranID" runat="server" />
        <asp:HiddenField ID="hfCPLType" runat="server" Value="" />
        <asp:HiddenField ID="hfLearningMode" runat="server" Value="" />
        <asp:HiddenField ID="hfCatalogYear" runat="server" Value="" />
        <asp:HiddenField ID="hfCampaignID" runat="server" Value="30" />
        <asp:HiddenField ID="hfStudentID" runat="server" />
        <div class="row text-center">
            <h2 class="d-block w-100 m-4"><strong>Credit For Prior Learning Student Log</strong></h2>
        </div>
        <div class="row">
            <div class="col-3">
            </div>
            <div class="col-6" style="display:flex; justify-content:center; align-items:center; gap:5px;">
                <telerik:RadButton RenderMode="Lightweight" runat="server" Width="200px" ID="rbUploadCPLDoc" OnClick="rbUploadCPLDoc_Click" Primary="true" Text="" ToolTip="">
                    <ContentTemplate>
                        <i class='fa fa-upload'></i> Upload CPL Docs 
                    </ContentTemplate>
                </telerik:RadButton>		   
                <telerik:RadLinkButton RenderMode="Lightweight" runat="server" Width="200px" ID="RadButton1" Primary="true" Text="" Target="_blank" NavigateUrl="../military/Student.aspx?VeteranID=0" >
                    <ContentTemplate>
                        <i class='fa fa-plus-square-o'></i> Manually Add Student 
                    </ContentTemplate>
                </telerik:RadLinkButton>
                <telerik:RadButton RenderMode="Lightweight" runat="server" Width="200px" ID="rbUpload" Primary="true" Text="" OnClick="rbUpload_Click" ToolTip="Click here to upload a .csv file listing the students to be loaded into MAP. Further instructions will follow after clicking this button.">
                    <ContentTemplate>
                        <i class='fa fa-user-plus'></i> Batch Student Upload 
                    </ContentTemplate>
                </telerik:RadButton>
            </div>
            <div class="col-3">
            </div>
        </div>
        <div class="row text-center" style="padding-top:10px !important;">
            <p>MAP redacts students PII (SSN and DOB) from original JST PDF files. Original JSTs can be dowloaded <a href="https://jst.doded.mil/jst/" target="_blank" style="color:blue; text-decoration:underline;">here.</a></p>	
        </div>
        <div id="divCompleteUpload" class="row col-md-12 complete" style="display: none;" runat="server">
            <asp:Label ID="lblUploadDisclosure" CssClass="red bold" runat="server"></asp:Label>
            <telerik:RadButton ID="btnComple" runat="server" OnClick="btnCompleteUpload_Click" Text="Complete Upload" Skin="Material" Width="180px" Font-Bold="true" BackColor="#203864" ForeColor="White" Font-Size="15px" CssClass="btnHiden" ClientIDMode="Static"></telerik:RadButton>
        </div>
							 
        <div id="pnlUploadCPLDoc" runat="server" style="display:flex; margin-top: 40px !important; padding-left: 15px !important; width:50%; margin:0 auto;">
			  
            <div class="row">
                <div class="col-12">
                    <p style="font-weight:bold; width:100%; text-align:center;" >To load Joint Services Transcripts (JSTs) into MAP, click the upload button and select the file(s).</p>
                    <telerik:RadAsyncUpload RenderMode="Lightweight" runat="server" ID="AsyncUpload1" Localization-Select="<i class='fa fa-upload'></i>&nbsp; Upload" Font-Bold="true"
                        OnClientFilesSelected="showUploadConfirm" OnClientFileUploaded="OnClientFileUploaded" OnClientFilesUploaded="OnClientFilesUploaded"
                        MultipleFileSelection="Automatic" ToolTip="" >
                    </telerik:RadAsyncUpload>    
                    <div id="loadingDiv" class="loadingDiv" runat="server" style="display: none; width:340px; margin:0 auto;">
                        <img src="../../Common/images/hb.gif" height="95" width="340" />
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-12 d-flex justify-content-center align-items-end">
                    <telerik:RadButton RenderMode="Lightweight" runat="server" ID="rbCloseUploadCPLDoc" OnClick="rbCloseUploadCPLDoc_Click" Text="Cancel" Width="80px"></telerik:RadButton>
                </div>
            </div>
        </div>
        <br />
        <!-- BATCH UPLOAD -->
        <div id="pnlUpload" runat="server" style="display:flex; margin-top: 20px; width:50%; margin:0 auto;">
            <div class="row">
            <div class="col-10">
                <div runat="server">
                    <uc1:UploadStudents runat="server" ID="ucUploadStudents" OnFileUploaded="UploadStudents_FileUploaded" />
                </div>
            </div>
            <div class="col-2 d-flex justify-content-end align-items-end">
                <telerik:RadButton RenderMode="Lightweight" runat="server" ID="rbCloseUpload" Text="Close" Width="60px" OnClick="rbCloseUpload_Click"></telerik:RadButton>
            </div>
            </div>
        </div>
        <br />
        <!-- BATCH UPLOAD -->
        <div class="row" style="border-top:1px solid #c1c1c1; display:none;">
            <div class="col-10" style="justify-content: end; align-items: center;">
                <p style="margin-top: 20px;">Filter students by most common program goals, transfer destinations, credit recommendations and exhibits below:</p>
            </div>
            <div class="col-2" style="display: flex; justify-content: end; align-items: center; gap: 5px;">
                <div style="display:none !important;">
                <span>Reset Filters </span>
                <telerik:RadButton ID="rbRefresh" runat="server" Text="" ButtonType="StandardButton" OnClick="rbRefresh_Click" CommandArgument="ProgramGoal" ToolTip="Refresh program goals">
                    <ContentTemplate>
                        <i class='fa fa-refresh'></i>
                    </ContentTemplate>
                </telerik:RadButton>
                </div>
            </div>
        </div>
        <telerik:RadPanelBar ID="RadPanelBar1" runat="server" Width="100%" RenderMode="Lightweight">
            <Items>
                <telerik:RadPanelItem Text="Existing Articulations" Expanded="true" EnableTheming="false" ToolTip="Click here to collapse/expand this area" CssClass="bg-light">
                    <HeaderTemplate>
                        <div class="d-flex justify-content-between align-items-center bg-light">
                            <div class="col-5">
                                Filter students by most common program goals, transfer destinations, credit recommendations and exhibits below:
                            </div>
                            <div class="col-6 d-flex justify-content-end fs-6 gap-3">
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
                            <div class="col-5">
                                <div class="commandItemToolbar">
                                    <input type="text" id="txtFilterCreditRecommendation" onkeyup="filterRadGrid('rgCreditRecs','txtFilterCreditRecommendation')" placeholder="Search by Credit Recommendation..." class="input-filter" />
                                </div>
                                <asp:SqlDataSource ID="sqlCreditRecommendations" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="spVeteransCreditRecommendationsSummary" SelectCommandType="StoredProcedure">
                                    <SelectParameters>
                                        <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" DbType="Int32" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                                <div class="table-responsive">
                                    <telerik:RadGrid ID="rgCreditRecs" runat="server" AutoGenerateColumns="false" DataSourceID="sqlCreditRecommendations" Width="100%" OnItemCommand="Filter_ItemCommand" ClientIDMode="Static" Height="270px" AllowSorting="True" AllowMultiRowSelection="true" OnPreRender="rgCreditRecs_OnPreRender">
                                        <ClientSettings>
                                            <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" ScrollHeight="230px" />
                                        </ClientSettings>
                                        <MasterTableView ShowFooter="false" CommandItemDisplay="None" GridLines="Horizontal" AllowFilteringByColumn="false">
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="CreditRecommendation" UniqueName="CreditRecommendation" Display="false"></telerik:GridBoundColumn>
                                                <telerik:GridTemplateColumn UniqueName="CreditRecommendationLink" HeaderText="Credit Recommendation" DataField="CreditRecommendation" ReadOnly="true" ItemStyle-HorizontalAlign="Left" SortExpression="CreditRecommendation">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ToolTip='Click here to filter Students by Credit Recommendation' CommandName="FilterArticulations" CommandArgument="CreditRecommendation" ID="lnkCreditRecommendation" Text='<%# DataBinder.Eval(Container, "DataItem.CreditRecommendation") %>' />
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn DataField="CollegeRecordCount" UniqueName="CollegeRecordCount" HeaderText="College Count" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="125px">
                                                    <ItemTemplate>
                                                        <telerik:RadLabel ID="rlCollegeRecordCount" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.CollegeRecordCount") %>'></telerik:RadLabel>
                                                        <telerik:RadToolTip RenderMode="Lightweight" ID="rttCollegesImplementCreditRecommendation" runat="server" 
                                                            TargetControlID="rlCollegeRecordCount" RelativeTo="Element" 
                                                            Position="MiddleRight" RenderInPageRoot="true" ShowEvent="OnMouseOver" 
                                                            HideEvent="LeaveTargetAndToolTip" AutoCloseDelay="0" Text='<%# DataBinder.Eval(Container, "DataItem.CollegeRecordCountString") %>'>
                                                        </telerik:RadToolTip>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn DataField="RecordCount" HeaderStyle-Width="125px" HeaderText="Student Count" UniqueName="RecordCount" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right"></telerik:GridBoundColumn>
                                                <telerik:GridTemplateColumn HeaderText="Actions" UniqueName="ArticulateActions">
                                                    <HeaderStyle Width="250px" HorizontalAlign="Center"/>
                                                    <ItemTemplate>
                                                        <div style="display:flex;align-items:center;">
                                                            <telerik:RadLabel ID="rlCollegeArticulateCreditRecommendation" runat="server" CssClass='<%# !Convert.IsDBNull(DataBinder.Eval(Container.DataItem, "CollegeArticulateCourseAreaString")) && !string.IsNullOrEmpty((string)DataBinder.Eval(Container.DataItem, "CollegeArticulateCourseAreaString")) ? "" : "hideStarIcon" %>'>
                                                                <i class="fa-solid fa-star"></i>
                                                            </telerik:RadLabel>
                                                            <telerik:RadToolTip RenderMode="Lightweight" ID="rttCollegeArticulateCreditRecommendation" runat="server" 
                                                                TargetControlID="rlCollegeArticulateCreditRecommendation" RelativeTo="Element" 
                                                                Position="MiddleRight" RenderInPageRoot="true" ShowEvent="OnMouseOver" 
                                                                HideEvent="LeaveTargetAndToolTip" AutoCloseDelay="0" Text='<%# DataBinder.Eval(Container, "DataItem.CollegeArticulateCourseAreaString") %>'>
                                                            </telerik:RadToolTip>
                                                            <telerik:RadDropDownList ID="ddlArticulationOptions" runat="server" EmptyMessage="Articulate" Width="100%" AutoPostBack="true" OnSelectedIndexChanged="ddlArticulationOptions_OnSelectedIndexChanged" RenderMode="Lightweight">
                                                                <Items>
                                                                    <telerik:DropDownListItem Text="Articulate" Value="" />
                                                                    <telerik:DropDownListItem Text="Articulate as Course" Value="Course" />
                                                                    <telerik:DropDownListItem Text="Articulate as Area" Value="Area" />
                                                                </Items>
                                                            </telerik:RadDropDownList>
                                                        </div>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                    <div class="autocomplete-filter">
                                        <telerik:RadAutoCompleteBox ID="racbSelectedCred" Label="Filter : " TextSettings-SelectionMode="Multiple" EmptyMessage="" runat="server" Delimiter="|" BorderStyle="None" Width="100%" OnEntryRemoved="racbSelectedCred_EntryRemoved" OnClientRequesting="onClientItemsRequesting">
                                        </telerik:RadAutoCompleteBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-3">
                                <div class="commandItemToolbar">
                                    <input type="text" id="txtFilterExhibits" onkeyup="filterRadGrid('rgExhibits','txtFilterExhibits')" placeholder="Search by Industry Certifications and Military Occupations..." class="input-filter" />
                                </div>
                                <asp:SqlDataSource ID="sqlExhibits" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetVeteranExhibits" SelectCommandType="StoredProcedure">
                                    <SelectParameters>
                                        <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" DbType="Int32" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                                <div class="table-responsive">
                                    <telerik:RadGrid ID="rgExhibits" runat="server" AutoGenerateColumns="false" DataSourceID="sqlExhibits" Width="100%" OnItemCommand="Filter_ItemCommand" ClientIDMode="Static" Height="270px" AllowSorting="True" AllowMultiRowSelection="true">
                                        <ClientSettings>
                                            <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" ScrollHeight="230px" />
                                        </ClientSettings>
                                        <MasterTableView ShowFooter="false" CommandItemDisplay="None" GridLines="Horizontal" AllowFilteringByColumn="false">
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="Title" UniqueName="Title" Display="false"></telerik:GridBoundColumn>
                                                <telerik:GridTemplateColumn UniqueName="TitleLink" HeaderText="Industry Certifications and Military Occupations" DataField="Title" ReadOnly="true" ItemStyle-HorizontalAlign="Left" SortExpression="Title">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ToolTip='Click here to filter Students by Exhibit' CommandName="FilterArticulations" CommandArgument="Exhibit" ID="lnkCreditRecommendation" Text='<%# DataBinder.Eval(Container, "DataItem.Title") %>' />
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn DataField="StudentsCount" HeaderStyle-Width="70px" HeaderText="Count" UniqueName="StudentsCount" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right"></telerik:GridBoundColumn>
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                    <div class="autocomplete-filter">
                                        <telerik:RadAutoCompleteBox ID="racbSelectedExhibit" Label="" EmptyMessage="" runat="server" BorderStyle="None" Width="100%" OnEntryRemoved="racbSelectedExhibit_EntryRemoved" OnClientRequesting="onClientItemsRequesting">
                                        </telerik:RadAutoCompleteBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-2">
                                <div class="commandItemToolbar">
                                    <input type="text" id="txtFilterProgramGoals" onkeyup="filterRadGrid('rgProgramGoals','txtFilterProgramGoals')" placeholder="Search by Program Goals..." class="input-filter" />
                                </div>
                                <asp:SqlDataSource ID="sqlProgramGoals" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommandType="StoredProcedure" SelectCommand="GetProgramGoalsSummary">
                                    <SelectParameters>
                                        <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" DbType="Int32" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                                <div class="table-responsive">
                                    <telerik:RadGrid ID="rgProgramGoals" runat="server" AutoGenerateColumns="false" DataSourceID="sqlProgramGoals" Width="100%" OnItemCommand="Filter_ItemCommand" ClientIDMode="Static" Height="270px" AllowSorting="True" AllowMultiRowSelection="true">
                                        <ClientSettings>
                                            <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" ScrollHeight="230px" />
                                        </ClientSettings>
                                        <MasterTableView ShowFooter="false" CommandItemDisplay="None" GridLines="Horizontal" AllowFilteringByColumn="false">
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="GoalDescription" UniqueName="GoalDescription" Display="false"></telerik:GridBoundColumn>
                                                <telerik:GridTemplateColumn UniqueName="programGoalLink" HeaderText="Program Goal" DataField="GoalDescription" ReadOnly="true" ItemStyle-HorizontalAlign="Left" SortExpression="GoalDescription">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ToolTip='Click here to filter Students by Program Goal' CommandName="FilterArticulations" CommandArgument="ProgramGoal" ID="lnkProgramGoal" Text='<%# DataBinder.Eval(Container, "DataItem.GoalDescription") %>' />
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn DataField="Count" HeaderStyle-Width="70px" HeaderText="Count" UniqueName="Count" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right"></telerik:GridBoundColumn>
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                    <div class="autocomplete-filter">
                                        <telerik:RadAutoCompleteBox ID="racbProgramGoal" Label="" EmptyMessage="" runat="server" BorderStyle="None" Width="100%" OnEntryRemoved="racbProgramGoal_EntryRemoved" OnClientRequesting="onClientItemsRequesting">
                                        </telerik:RadAutoCompleteBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-2">
                                <div class="commandItemToolbar">
                                    <input type="text" id="txtFilterTransferDestinations" onkeyup="filterRadGrid('rgTransferDestinations','txtFilterTransferDestinations')" placeholder="Search by Transfer Destination..." class="input-filter" />
                                </div>
                                <asp:SqlDataSource ID="sqlTransferDestinations" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetVeteranTransferDestinationSummary" SelectCommandType="StoredProcedure">
                                    <SelectParameters>
                                        <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" DbType="Int32" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                                <div class="table-responsive">
                                    <telerik:RadGrid ID="rgTransferDestinations" runat="server" AutoGenerateColumns="false" DataSourceID="sqlTransferDestinations" Width="100%" OnItemCommand="Filter_ItemCommand" ClientIDMode="Static" Height="270px" AllowSorting="True" AllowMultiRowSelection="true">
                                        <ClientSettings>
                                            <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" ScrollHeight="230px" />
                                        </ClientSettings>
                                        <MasterTableView ShowFooter="false" CommandItemDisplay="None" GridLines="Horizontal" AllowFilteringByColumn="false">
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="TransferDestination" UniqueName="TransferDestination" Display="false"></telerik:GridBoundColumn>
                                                <telerik:GridTemplateColumn UniqueName="TransferDestinationLink" HeaderText="Transfer Destination" DataField="TransferDestination" ReadOnly="true" ItemStyle-HorizontalAlign="Left" SortExpression="TransferDestination">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ToolTip='Click here to filter Students by TransferDestination' CommandName="FilterArticulations" CommandArgument="TransferDestination" ID="lnkTransferDestination" Text='<%# DataBinder.Eval(Container, "DataItem.TransferDestination") %>' />
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn DataField="Count" HeaderText="Count" UniqueName="Count" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></telerik:GridBoundColumn>
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                    <div class="autocomplete-filter">
                                        <telerik:RadAutoCompleteBox ID="racbSelectedTransferDestination" Label="" EmptyMessage="" runat="server" BorderWidth="0" BorderStyle="None" Width="100%" OnEntryRemoved="racbSelectedTransferDestination_EntryRemoved" OnClientRequesting="onClientItemsRequesting">
                                        </telerik:RadAutoCompleteBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </telerik:RadPanelItem>
            </Items>
        </telerik:RadPanelBar>
        <!-- DO NOT DISPLAY BUTTON BELOW - USED FOR BATCH SCANNING JSTs IN THE DATABASE -->
        <div class="row" style="margin-top: 20px; padding-left: 15px !important;">
            <telerik:RadButton RenderMode="Lightweight" runat="server" Width="200px" ID="rbScanJST" Visible="false" Text="Scan JSTs" OnClick="rbScanJST_Click" ToolTip="Scan all Veteran JSTs"></telerik:RadButton>
        </div>
        <asp:SqlDataSource ID="sqlCPLType" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM ( SELECT ID, CONCAT(CPLTypeDescription, ' (', CPLTypeCode, ')') AS CPLTypeDescription, CPLTypeCode, SortOrder FROM   dbo.CPLType where Active = 1 union 
SELECT 0, 'All', '',0 ) A order by SortOrder"></asp:SqlDataSource>
        <asp:SqlDataSource ID="sqlLearningMode" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM ( SELECT ID, CPLModeofLearningDescription AS LearningModeDescription, ModeofLearningCode LearningModeCode, SortOrder FROM   dbo.CPLModeofLearning where Active = 1 union 
SELECT 0, 'All', '',0 ) A order by SortOrder"></asp:SqlDataSource>
        <asp:SqlDataSource ID="sqlCatalogYearFilter" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM ( SELECT ID, CatalogYearShort FROM LookupCatalogYear WHERE ID <> 1 union SELECT 1, 'All') A order by ID"></asp:SqlDataSource>
        <asp:HiddenField ID="_Uploaded" runat="server" Value="" />
        <asp:HiddenField ID="_EdPlan" runat="server" Value="" />
        <asp:HiddenField ID="_Analysis" runat="server" Value="" />
        <asp:HiddenField ID="_Counselor" runat="server" Value="" />
        <asp:HiddenField ID="_Student" runat="server" Value="" />
        <asp:HiddenField ID="_Transcribed" runat="server" Value="" />
        <asp:HiddenField ID="_ProgramGoals" runat="server" Value="" />
        <asp:HiddenField ID="_TransferDestination" runat="server" Value="" />
        <asp:HiddenField ID="_Exhibit" runat="server" Value="" />
        <asp:SqlDataSource ID="sqlVeteran" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
            InsertCommand="INSERT INTO [dbo].[Veteran] (CampaignID,[FirstName],[LastName],[BirthDate],[Rank],[CollegeID],[ServiceID],IsValidPDFFormat,CPLDoc, CatalogYear) VALUES(@CampaignID,@FirstName,@LastName,@BirthDate,@Rank,@CollegeID,@ServiceID,@IsValidPDFFormat,@CPLDoc, (SELECT ID FROM LookupCatalogYear WHERE GETDATE() > StartDate AND GETDATE() < EndDate))" 
            DeleteCommand="DELETE FROM [Veteran] WHERE [ID] = @ID" 
            UpdateCommand="UPDATE Veteran SET   UpdatedBy = @UpdatedBy, UpdatedOn = getdate(), CampaignID = @CampaignID, CollegeID = @CollegeID, IsValidPDFFormat = @IsValidPDFFormat, CPLDoc = @CPLDoc WHERE [ID] = @id">
            <DeleteParameters>
                <asp:Parameter Name="ID" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="CampaignID" Type="Int32" />
                <asp:Parameter Name="StudentID" Type="String" />
                <asp:Parameter Name="FirstName" Type="String" />
                <asp:Parameter Name="LastName" Type="String" />
                <asp:Parameter Name="BirthDate" Type="DateTime" />
                <asp:Parameter Name="Rank" Type="String" />
                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                <asp:Parameter Name="ServiceID" Type="Int32" ConvertEmptyStringToNull="true" />
                <asp:Parameter Name="IsValidPDFFormat" Type="Boolean" />
                <asp:Parameter Name="CPLDoc" Type="Int32" />
            </InsertParameters>
            <UpdateParameters>
                <asp:Parameter Name="id" Type="Int32" />
                <asp:Parameter Name="CampaignID" Type="Int32" />
                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                <asp:SessionParameter Name="UpdatedBy" SessionField="UserID" Type="Int32" />
                <asp:Parameter Name="IsValidPDFFormat" Type="Boolean" />
                <asp:Parameter Name="CPLDoc" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
        <telerik:RadGrid ID="rgStudents" runat="server" AutoGenerateColumns="False" EnableHeaderContextMenu="true" Skin="Material" AllowSorting="true"
            AllowPaging="true" AllowCustomPaging="true" PageSize="20" AllowFilteringByColumn="true" Width="100%" AllowAutomaticDeletes="true" ShowFooter="true" AllowMultiRowSelection="true"
            OnNeedDataSource="rgStudents_NeedDataSource" OnItemCommand="rgStudents_ItemCommand" OnItemDataBound="rgStudents_ItemDataBound" OnPreRender="rgStudents_PreRender" OnSortCommand="rgStudents_SortCommand" OnBatchEditCommand="rgStudents_BatchEditCommand">
            <MasterTableView>
                <PagerStyle AlwaysVisible="true" PageSizes="int[] { 10,20,50 }" EnableAllOptionInPagerComboBox="true" />
            </MasterTableView>
            <ClientSettings AllowKeyboardNavigation="true" Resizing-AllowColumnResize="true">
                <Scrolling />
                <Selecting AllowRowSelect="True" EnableDragToSelectRows="False"/>
                <ClientEvents />
            </ClientSettings>
            <ExportSettings ExportOnlyData="true" FileName="Credit For Prior Learning Student Log" IgnorePaging="true" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Biff" OpenInNewWindow="true" Excel-AutoFitColumnWidth="AutoFitAll" UseItemStyles="false" HideStructureColumns="true">
            </ExportSettings>
            <GroupingSettings CaseSensitive="false" />
            <MasterTableView DataKeyNames="id" EditMode="Batch" CommandItemDisplay="Top" AllowMultiColumnSorting="false" EnableHeaderContextMenu="true" HeaderStyle-Height="76px" AlternateRowColor="true" AlternatingItemStyle-BackColor="#CFD8DC" CommandItemSettings-ShowAddNewRecordButton="false" CommandItemSettings-ShowRefreshButton="true" CommandItemSettings-ShowExportToExcelButton="true" CommandItemStyle-HorizontalAlign="Left" CommandItemSettings-ExportToExcelText="Export to Excel" SortHeaderContextMenuColumns="true">
                <BatchEditingSettings EditType="Cell"/>
                <CommandItemTemplate>
                    <div class="commandItems">
                        <telerik:RadButton ID="btnClear" runat="server" Text="Clear" ButtonType="StandardButton" CommandName="Clear">
                            <ContentTemplate>
                                <i class='fa fa-refresh'></i>Clear filters
                            </ContentTemplate>
                        </telerik:RadButton>
                        <telerik:RadButton ID="btnExcel" runat="server" Text="Print" ButtonType="StandardButton" CommandName="ExportToExcel">
                            <ContentTemplate>
                                <i class='fa fa-file-excel-o'></i>Export to Excel
                            </ContentTemplate>
                        </telerik:RadButton>
                        <telerik:RadButton ID="btnDownloadJst" runat="server" Text="Download JST" ButtonType="StandardButton" CommandName="DownloadJst" OnClick="btnDownloadJst_OnClick">
                            <ContentTemplate>
                                <i class='fa fa-download'></i>Download JST
                            </ContentTemplate>
                        </telerik:RadButton>
                        <telerik:RadButton ID="btnRefresh" runat="server" Text="Print" ButtonType="StandardButton" CommandName="Refresh">
                        <ContentTemplate>
                        <i class='fa fa-refresh'></i> Refresh
                        </ContentTemplate>
                        </telerik:RadButton>
                        <telerik:RadButton ID="btnSave" runat="server" Text="Save Changes" ButtonType="StandardButton" CommandName="Update" OnClientClicked="SaveChangesInGrid">
                            <ContentTemplate>
                            <i class='fa fa-save'></i> Save Changes
                            </ContentTemplate>
                        </telerik:RadButton>
                    </div>
                </CommandItemTemplate>
                <Columns>
                    <telerik:GridClientSelectColumn UniqueName="selectSingleJst" HeaderStyle-Width="25px"></telerik:GridClientSelectColumn>
                    <telerik:GridTemplateColumn HeaderText="Public Upload" AllowFiltering="true" HeaderStyle-Width="70px" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="10px" ReadOnly="true" HeaderStyle-Font-Bold="true" HeaderTooltip="Students contacting your college using the public MAP Search feature will be identified with this icon." EnableHeaderContextMenu="true" AllowSorting="true" DataField="PotentialStudent" SortExpression="PotentialStudent" Exportable="false" HeaderStyle-Font-Underline="true">
                        <FilterTemplate>
                            <div style="text-align: center;">
                                <telerik:RadSwitch ID="rsPublicUpload" runat="server" Width="65px" OnCheckedChanged="rsPublicUpload_OnCheckChanged">
                                    <ToggleStates>
                                        <ToggleStateOn Text="ON" />
                                        <ToggleStateOff Text="OFF" />
                                    </ToggleStates>
                                </telerik:RadSwitch>
                            </div>
                        </FilterTemplate>
                        <ItemTemplate>
                            <div style="text-align: center;">
                                <asp:LinkButton runat="server" CommandName="btnPublicUpload" ID="btnPublicUpload" Text='<i class="fa fa-map-marker" aria-hidden="true" style="font-size: 1.5em;"></i>' Visible="false" Enabled="false" ToolTip="This is a prospective student. To confirm this student attends your college, please add their student ID." />
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="CPL Plan" AllowFiltering="false" HeaderStyle-Width="45px" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="10px" ReadOnly="true" HeaderStyle-Font-Bold="true" HeaderTooltip="View and export student's MAP CPL Summary Report." EnableHeaderContextMenu="true" Exportable="false" HeaderStyle-Font-Underline="true">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="ViewMilitarCredits" ID="btnViewMilitarCredits" ToolTip="View CPL Summary Report" Text='<i class="fa fa-file-text-o" aria-hidden="true" style="font-size: 1.5em;"></i>' />
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Edit" AllowFiltering="false" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="40px" ItemStyle-Width="10px" ReadOnly="true" HeaderStyle-Font-Bold="true" HeaderTooltip="Edit student." Exportable="false">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="btnEditStudent" ID="btnEditStudent" ToolTip="Edit CPL Student" Text='<i class="fa-regular fa-pen-to-square" aria-hidden="true" style="font-size: 1.5em;"></i>' />
                            <%--<asp:LinkButton runat="server" ToolTip="Edit student" CommandName="btnEditStudent"  ID="btnEditStudent" Text='<i class="fa fa-pencil-square-o" aria-hidden="true"></i>' />--%>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>

                    <telerik:GridBoundColumn DataField="id" UniqueName="id" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn ReadOnly="true" DataField="StudentID" UniqueName="StudentID" FilterControlWidth="75px" HeaderText="Student ID" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" Visible="true" HeaderStyle-Width="85px" EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="StudentIDUpdated" UniqueName="StudentIDUpdated" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="PotentialStudent" UniqueName="PotentialStudentStatus" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn ReadOnly="true" DataField="LastName" UniqueName="LastName" HeaderStyle-Width="115px" HeaderText="Last Name" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn ReadOnly="true" DataField="FirstName" UniqueName="FirstName" FilterControlWidth="60px" HeaderStyle-Width="110px" HeaderText="First Name" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="MiddleName" UniqueName="MiddleName" HeaderStyle-Width="80px" HeaderText="Middle Name" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="35px" Display="false" EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true">
                    </telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn HeaderStyle-Width="60px" DataField="CPLTypeStudent" HeaderText="CPL Type" UniqueName="CreditTypeColumn" FilterControlAltText="Filter CPLTypeStudent column" FilterControlWidth="45px" Visible="true" HeaderStyle-Font-Bold="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true">
                        <ItemTemplate>
                            <%# Eval("CPLTypeStudent") %>
                        </ItemTemplate>
                        <FilterTemplate>
                            <telerik:RadComboBox RenderMode="Lightweight" ID="RadComboBoxCPLType" DataSourceID="sqlCPLType" DataTextField="CPLTypeDescription"
                                DataValueField="CPLTypeCode" Width="45px" AppendDataBoundItems="true" DropDownAutoWidth="Enabled" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddlCreditType_SelectedIndexChanged" ToolTip="Cx: Credit By Exam		
IC:  Industry Certification	
M:   Military				
PR:  Portfolio Review		
SA:  Standarized Assessment	">
                                <Items>
                                    <telerik:RadComboBoxItem Text="" Value="" />
                                </Items>
                            </telerik:RadComboBox>
                        </FilterTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderStyle-Width="60px" DataField="LearningModeStudent" HeaderText="Learning Mode" UniqueName="LearningModeColumn" FilterControlAltText="Filter LearningModeStudent column" FilterControlWidth="45px" Visible="true" HeaderStyle-Font-Bold="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true">
                        <ItemTemplate>
                            <%# Eval("LearningModeStudent") %>
                        </ItemTemplate>
                        <FilterTemplate>
                            <telerik:RadComboBox RenderMode="Lightweight" ID="RadComboBoxLearningMode" DataSourceID="sqlLearningMode" DataTextField="LearningModeDescription"
                                DataValueField="LearningModeCode" Width="45px" AppendDataBoundItems="true" DropDownAutoWidth="Enabled" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddlLearningMode_SelectedIndexChanged" ToolTip="">
                                <Items>
                                    <telerik:RadComboBoxItem Text="" Value="" />
                                </Items>
                            </telerik:RadComboBox>
                        </FilterTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridNumericColumn ReadOnly="true" DataField="EligibleCredits" UniqueName="EligibleCredits" HeaderText="Potential Credits" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="EqualTo" HeaderStyle-HorizontalAlign="Center" DataFormatString="{0:###,##0.0}" Aggregate="Sum" DecimalDigits="1" FooterAggregateFormatString="{0:###,##0.0}" HeaderStyle-Width="80px" FilterControlWidth="40px" FooterStyle-HorizontalAlign="Center" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderTooltip="Projected Credits Attainable Based on Current Approvals." EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true" SortExpression="EligibleCredits">
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn ReadOnly="true" DataField="CreditsInReview" UniqueName="CreditsInReview" HeaderText="Credits in Review" HeaderStyle-Font-Bold="true"  AutoPostBackOnFilter="true" CurrentFilterFunction="EqualTo" Aggregate="Sum" DataFormatString="{0:###,##0.0}" DecimalDigits="1" FooterAggregateFormatString="{0:### ##0.0}" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="80px" FilterControlWidth="40px" FooterStyle-HorizontalAlign="Center" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderTooltip="Credits that have associated active or implemented articulations." EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true" SortExpression="CreditsInReview">
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn ReadOnly="true" DataField="AppliedCredits" UniqueName="AppliedCredits" HeaderText="Applied Credits" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="EqualTo" HeaderStyle-HorizontalAlign="Center" Aggregate="Sum" DataFormatString="{0:###,##0.0}" DecimalDigits="1" FooterAggregateFormatString="{0:### ##0.0}" HeaderStyle-Width="80px" FooterStyle-HorizontalAlign="Center" FilterControlWidth="40px" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderTooltip="Credits that have been identified as ready for transcription." EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true" SortExpression="AppliedCredits">
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn ReadOnly="true" DataField="TranscribedCredits" UniqueName="TranscribedCredits" HeaderText="Transcribed Credits" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="EqualTo" HeaderStyle-HorizontalAlign="Center" Aggregate="Sum" DataFormatString="{0:###,##0.0}" DecimalDigits="1" FooterAggregateFormatString="{0:### ##0.0}" HeaderStyle-Width="80px" FooterStyle-HorizontalAlign="Center" FilterControlWidth="40px" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderTooltip="Credits that have been identified as ready for transcription." EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true" SortExpression="TranscribedCredits">
                    </telerik:GridNumericColumn>
                    <%--<telerik:GridBoundColumn DataField="AppliedCreditsColor" UniqueName="AppliedCreditsColor" HeaderText="Applied Credits Color" HeaderStyle-Font-Bold="true" Display="false">
                    </telerik:GridBoundColumn>--%>
                    <telerik:GridBoundColumn ReadOnly="true" DataField="Email" UniqueName="Email" HeaderStyle-Width="160px" HeaderText="Email" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="MobilePhone" UniqueName="MobilePhone" HeaderText="Phone" HeaderStyle-Width="110px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" Display="false" EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true">
                    </telerik:GridBoundColumn>
                    <telerik:GridDropDownColumn DataField="ServiceID" HeaderText="Branch" UniqueName="ServiceID" HeaderStyle-Width="90px" DataSourceID="sqlServices" ListTextField="Description" ListValueField="id" HeaderStyle-Font-Bold="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true" Display="false">
                        <FilterTemplate>
                            <telerik:RadComboBox RenderMode="Lightweight" ID="RadComboBoxServiceID" DataSourceID="sqlServices" DataTextField="Description"
                                DataValueField="id" Width="90px" AppendDataBoundItems="true" DropDownAutoWidth="Enabled" SelectedValue='<%# ((GridItem)Container).OwnerTableView.GetColumn("ServiceID").CurrentFilterValue %>'
                                runat="server" OnClientSelectedIndexChanged="ServiceIDIndexChanged">
                                <Items>
                                    <telerik:RadComboBoxItem Text="All" />
                                </Items>
                            </telerik:RadComboBox>
                            <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">
                                <script type="text/javascript">
                                    function ServiceIDIndexChanged(sender, args) {
                                        var tableView = $find("<%# ((GridItem)Container).OwnerTableView.ClientID %>");
                                        tableView.filter("ServiceID", args.get_item().get_value(), "EqualTo");
                                    }
                                </script>
                            </telerik:RadScriptBlock>
                        </FilterTemplate>
                    </telerik:GridDropDownColumn>



                    <telerik:GridTemplateColumn DataField="DocUpload" UniqueName="DocUploadExport" HeaderStyle-Width="1px" HeaderStyle-Font-Underline="true" HeaderStyle-Font-Bold="true" HeaderText="Upload" Exportable="true">
                        <ItemTemplate>
                            <asp:Label ID="lblDocUpload" runat="server" Text='<%# Convert.ToBoolean(Eval("DocUpload")) ? (Convert.ToBoolean(Eval("NeedsFurtherReview")) ? "Review" : "Yes") : "No" %>'></asp:Label>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>

                    

                    <telerik:GridBoundColumn DataField="CPLDoc" UniqueName="CPLDoc" Display="false" Exportable="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="NeedsFurtherReview" UniqueName="NeedsFurtherReview" ConvertEmptyStringToNull="true" Display="false" Exportable="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="IsValidPDFFormat" UniqueName="IsValidPDFFormat" ConvertEmptyStringToNull="true" Display="false" Exportable="false">
                    </telerik:GridBoundColumn>

                    <telerik:GridTemplateColumn HeaderStyle-Width="65px" DataField="ID" HeaderText="CPL Plan Year" UniqueName="CatalogYearColumn" FilterControlAltText="Filter CatalogYear column" FilterControlWidth="45px" Visible="true" HeaderStyle-Font-Bold="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true">
                        <HeaderTemplate>
                            <div style="text-align: center;">
                                <div class="rotated">
                                    <p>CPL Plan<br />Year</p>
                                </div>
                            </div>
                        </HeaderTemplate>
                        <FilterTemplate>
                            <telerik:RadComboBox RenderMode="Lightweight" ID="RadComboBoxCatalogYear" DataSourceID="sqlCatalogYearFilter" DataTextField="CatalogYearShort"
                                DataValueField="CatalogYearShort" Width="25px" AppendDataBoundItems="true" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddlCatalogYear_SelectedIndexChanged" ToolTip="">
                                <Items>
                                    <telerik:RadComboBoxItem Text="" Value="0" />
                                </Items>
                            </telerik:RadComboBox>
                        </FilterTemplate>
                        <ItemTemplate>
                            <p style="text-align: center; margin: auto;" title="Please select &quot;Save Changes&quot; to update"><%# DataBinder.Eval(Container.DataItem, "CatalogYear") %></p>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadDropDownList RenderingMode="LightWeight" DropDownWidth="80px" style="scrollbar-gutter: stable;" runat="server" ID="rddlCatalogYear" DataSourceID="sqlCatalogYear" DataTextField="CatalogYearShort" DataValueField="ID" ToolTip="Please select &quot;Save Changes&quot; to update">
                            </telerik:RadDropDownList>
                        </EditItemTemplate>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn UniqueName="DocUpload" DataField="DocUpload" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" HeaderText="CPL Docs" AllowSorting="false" AllowFiltering="true" SortExpression="DocUpload" EnableHeaderContextMenu="true" Exportable="false" HeaderStyle-Font-Underline="true">
                        <HeaderTemplate>
                            <div style="text-align: center;">
                                <div class="rotated">
                                    CPL Docs
                                </div>
                            </div>
                        </HeaderTemplate>
                        <FilterTemplate>
                            <div style="text-align: center;">
                                <telerik:RadSwitch ID="rsUploaded" runat="server" Width="65px" OnCheckedChanged="rsChange_CheckedChanged">
                                    <ToggleStates>
                                        <ToggleStateOn Text="ON" />
                                        <ToggleStateOff Text="OFF" />
                                    </ToggleStates>
                                </telerik:RadSwitch>
                            </div>
                        </FilterTemplate>
                        <ItemTemplate>
                            <div style="text-align: center;">
                                <asp:LinkButton ID="btnCPLDoc" CommandName="UpdateStatus" CommandArgument="CPLDoc" runat="server" ToolTip="" ><i class="fa fa-check-circle" id="linkIconCPLDoc" aria-hidden="true" runat="server" style="font-size: 2em; color: #455A64;"></i></asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="EdPlan" UniqueName="EdPlan" Display="false" />
                    <telerik:GridTemplateColumn DataField="EdPlan" UniqueName="EdPlanExport" HeaderStyle-Width="1px" HeaderStyle-Font-Underline="true" HeaderStyle-Font-Bold="true" HeaderText="EdPlan" Exportable="true">
                        <ItemTemplate>
                            <asp:Label ID="lblEdPlan" runat="server" Text='<%# Convert.ToBoolean(Eval("EdPlan")) ? "Yes" : "No" %>'></asp:Label>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn SortExpression="EdPlan" UniqueName="EdPlanTemplate" DataField="EdPlan" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" HeaderText="EdPlan" AllowSorting="false" AllowFiltering="true" EnableHeaderContextMenu="true" Exportable="false" HeaderStyle-Font-Underline="true">
                        <HeaderTemplate>
                            <div style="text-align: center;">
                                <div class="rotated">
                                    EdPlan
                                </div>
                            </div>
                        </HeaderTemplate>
                        <FilterTemplate>
                            <div style="text-align: center;">
                                <telerik:RadSwitch ID="rsEdPlan" runat="server" Width="65px" OnCheckedChanged="rsChange_CheckedChanged">
                                    <ToggleStates>
                                        <ToggleStateOn Text="ON" />
                                        <ToggleStateOff Text="OFF" />
                                    </ToggleStates>
                                </telerik:RadSwitch>
                            </div>
                        </FilterTemplate>
                        <ItemTemplate>
                            <div style="text-align: center;">
                                <asp:LinkButton ID="btnEdPlan" CommandName="UpdateStatus" CommandArgument="EdPlan" runat="server" ToolTip=""><i class="fa fa-check-circle" id="linkIconEdPlan" aria-hidden="true" runat="server" style="font-size: 2em; color: #455A64;"></i></asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="GlobalCR" UniqueName="GlobalCR" Display="false" />
                    <telerik:GridTemplateColumn UniqueName="GlobalCRTemplate" DataField="GlobalCR" HeaderStyle-Width="60px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" AllowFiltering="false" HeaderText="Global CR" SortExpression="GlobalCR" AllowSorting="true" Display="false" EnableHeaderContextMenu="true" Exportable="false">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnGlobalCR" CommandName="UpdateStatus" CommandArgument="GlobalCR" runat="server" ToolTip=""><i class="fa fa-check-circle" id="linkIconGlobalCR" aria-hidden="true" runat="server" style="font-size: 2em; color: #455A64;"></i></asp:LinkButton>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="Analysis" UniqueName="Analysis" Display="false" />
                    <telerik:GridTemplateColumn DataField="Analysis" UniqueName="AnalysisExport" HeaderStyle-Width="1px" HeaderStyle-Font-Underline="true" HeaderStyle-Font-Bold="true" HeaderText="Analysis" Exportable="true">
                        <ItemTemplate>
                            <asp:Label ID="lblAnalysis" runat="server" Text='<%# Convert.ToBoolean(Eval("Analysis")) ? "Yes" : "No" %>'></asp:Label>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="AnalysisTemplate" DataField="Analysis" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" AllowFiltering="true" HeaderText="Analysis" SortExpression="Analysis" AllowSorting="false" EnableHeaderContextMenu="true" Exportable="false" HeaderStyle-Font-Underline="true">
                        <HeaderTemplate>
                            <div style="text-align: center;">
                                <div class="rotated">
                                    Analysis
                                </div>
                            </div>
                        </HeaderTemplate>
                        <FilterTemplate>
                            <div style="text-align: center;">
                                <telerik:RadSwitch ID="rsAnalysis" runat="server" Width="65px" OnCheckedChanged="rsChange_CheckedChanged">
                                    <ToggleStates>
                                        <ToggleStateOn Text="ON" />
                                        <ToggleStateOff Text="OFF" />
                                    </ToggleStates>
                                </telerik:RadSwitch>
                            </div>
                        </FilterTemplate>
                        <ItemTemplate>
                            <div style="text-align: center;">
                                <asp:LinkButton ID="btnAnalysis" CommandName="UpdateStatus" CommandArgument="Analysis" runat="server" ToolTip=""><i class="fa fa-check-circle" id="linkIconAnalysis" aria-hidden="true" runat="server" style="font-size: 2em; color: #455A64;"></i></asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="Applied" UniqueName="Applied" Display="false" />
                    <telerik:GridTemplateColumn UniqueName="AppliedTemplate" DataField="Applied" HeaderStyle-Width="60px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" AllowFiltering="false" HeaderText="CRs Revd" SortExpression="Applied" AllowSorting="true" Display="false" EnableHeaderContextMenu="true" Exportable="false">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnApplied" CommandName="UpdateStatus" CommandArgument="Applied" runat="server" ToolTip=""><i class="fa fa-check-circle" id="linkIconApplied" aria-hidden="true" runat="server" style="font-size: 2em; color: #455A64;"></i></asp:LinkButton>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="Counselor" UniqueName="Counselor" Display="false" />
                    <telerik:GridTemplateColumn DataField="Counselor" UniqueName="CounselorExport" HeaderStyle-Width="1px" HeaderStyle-Font-Underline="true" HeaderStyle-Font-Bold="true" HeaderText="Counselor" Exportable="true">
                        <ItemTemplate>
                            <asp:Label ID="lblCounselor" runat="server" Text='<%# Convert.ToBoolean(Eval("Counselor")) ? "Yes" : "No" %>'></asp:Label>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="CounselorTemplate" DataField="Counselor" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" AllowFiltering="true" HeaderText="Counselor" SortExpression="Counselor" AllowSorting="false" EnableHeaderContextMenu="true" Exportable="false" HeaderStyle-Font-Underline="true">
                        <HeaderTemplate>
                            <div style="text-align: center;">
                                <div class="rotated">
                                    Counselor
                                </div>
                            </div>
                        </HeaderTemplate>
                        <FilterTemplate>
                            <div style="text-align: center;">
                                <telerik:RadSwitch ID="rsCounselor" runat="server" Width="65px" OnCheckedChanged="rsChange_CheckedChanged">
                                    <ToggleStates>
                                        <ToggleStateOn Text="ON" />
                                        <ToggleStateOff Text="OFF" />
                                    </ToggleStates>
                                </telerik:RadSwitch>
                            </div>
                        </FilterTemplate>
                        <ItemTemplate>
                            <div style="text-align: center;">
                                <asp:LinkButton ID="btnCounselor" CommandName="UpdateStatus" CommandArgument="Counselor" runat="server" ToolTip=""><i class="fa fa-check-circle" id="linkIconCounselor" aria-hidden="true" runat="server" style="font-size: 2em; color: #455A64;"></i></asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="Student" UniqueName="Student" Display="false" Exportable="false" />
                    <telerik:GridTemplateColumn DataField="Student" UniqueName="StudentExport" HeaderStyle-Width="1px" HeaderStyle-Font-Underline="true" HeaderStyle-Font-Bold="true" HeaderText="Student" Exportable="true">
                        <ItemTemplate>
                            <asp:Label ID="lblStudent" runat="server" Text='<%# Convert.ToBoolean(Eval("Student")) ? "Yes" : "No" %>'></asp:Label>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="StudentTemplate" DataField="Student" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" AllowFiltering="true" HeaderText="Student" SortExpression="Student" AllowSorting="false" EnableHeaderContextMenu="true" Exportable="false" HeaderStyle-Font-Underline="true">
                        <HeaderTemplate>
                            <div style="text-align: center;">
                                <div class="rotated">
                                    Student
                                </div>
                            </div>
                        </HeaderTemplate>
                        <FilterTemplate>
                            <div style="text-align: center;">
                                <telerik:RadSwitch ID="rsStudent" runat="server" Width="65px" OnCheckedChanged="rsChange_CheckedChanged">
                                    <ToggleStates>
                                        <ToggleStateOn Text="ON" />
                                        <ToggleStateOff Text="OFF" />
                                    </ToggleStates>
                                </telerik:RadSwitch>
                            </div>
                        </FilterTemplate>
                        <ItemTemplate>
                            <div style="text-align: center;">
                                <asp:LinkButton ID="btnStudent" CommandName="UpdateStatus" CommandArgument="Student" runat="server" ToolTip=""><i class="fa fa-check-circle" id="linkIconStudent" aria-hidden="true" runat="server" style="font-size: 2em; color: #455A64;"></i></asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="Transcribed" UniqueName="Transcribed" Display="false" Exportable="false" />
                    <telerik:GridTemplateColumn DataField="Transcribed" UniqueName="TranscribedExport" HeaderStyle-Width="1px" HeaderStyle-Font-Underline="true" HeaderStyle-Font-Bold="true" HeaderText="Transcribed" Exportable="true">
                        <ItemTemplate>
                            <asp:Label ID="lblTranscribed" runat="server" Text='<%# Convert.ToBoolean(Eval("Transcribed")) ? "Yes" : "No" %>'></asp:Label>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="TranscribedTemplate" DataField="Transcribed" HeaderStyle-Width="90px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" AllowFiltering="true" HeaderText="Transcribed" SortExpression="Transcribed" AllowSorting="false" EnableHeaderContextMenu="true" Exportable="false" HeaderStyle-Font-Underline="true">
                        <HeaderTemplate>
                            <div style="text-align: center;">
                                <div class="rotated">
                                    Transcribed
                                </div>
                            </div>
                        </HeaderTemplate>
                        <FilterTemplate>
                            <div style="text-align: center;">
                                <telerik:RadSwitch ID="rsTranscribed" runat="server" Width="65px" OnCheckedChanged="rsChange_CheckedChanged">
                                    <ToggleStates>
                                        <ToggleStateOn Text="ON" />
                                        <ToggleStateOff Text="OFF" />
                                    </ToggleStates>
                                </telerik:RadSwitch>
                            </div>
                        </FilterTemplate>
                        <ItemTemplate>
                            <div style="text-align: center;">
                                <asp:LinkButton ID="btnTranscribed" CommandName="UpdateStatus" CommandArgument="Transcribed" runat="server" ToolTip=""><i class="fa fa-check-circle" id="linkIconTranscribed" aria-hidden="true" runat="server" style="font-size: 2em; color: #455A64;"></i></asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridDateTimeColumn ReadOnly="true" DataField="CreatedOn" DataType="System.DateTime" FilterControlAltText="Filter CreatedOn column" HeaderText="Date Added" SortExpression="CreatedOn" UniqueName="CreatedOn" DataFormatString="{0:MM/dd/yyyy}" AutoPostBackOnFilter="true" PickerType="DatePicker" FilterControlWidth="110px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="120px" HeaderStyle-Font-Bold="true" CurrentFilterFunction="EqualTo" ShowFilterIcon="false" HeaderStyle-Font-Underline="true" HeaderStyle-CssClass="grid-calendar">
                        <ItemStyle HorizontalAlign="Center" />
                    </telerik:GridDateTimeColumn>
                    <telerik:GridTemplateColumn UniqueName="TemplateColumn" HeaderStyle-Width="30px" ReadOnly="true" AllowFiltering="false">
                        <ItemTemplate>
                            <asp:LinkButton ID="lbDelete" ToolTip="Delete Student and all related information" CommandName="Delete" OnClientClick="javascript:if(!confirm('Are you sure you want to remove this student ? all uploaded documents will be deleted as well.')){return false;}" runat="server" CssClass="delete-button"><i class='fa fa-trash' style="color:red !important;"></i></asp:LinkButton>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                </Columns>
            </MasterTableView>
            <FooterStyle ForeColor="Maroon" HorizontalAlign="Right" />
        </telerik:RadGrid>
    </telerik:RadAjaxPanel>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
    <script type="text/javascript">
        //var blurred = false;
        //window.onblur = function () { blurred = true; };
        //window.onfocus = function () { blurred && (location.reload()); };
        function closeRadWindow() {
            $find("<%= RadAjaxPanel1.ClientID %>").ajaxRequest();
        }
        function showUploadConfirm() {

            $(".complete").show();
        }
        function OnClientFileUploaded(sender, args) {
            $('#btnComple').trigger('click');
        }
        function OnClientFilesUploaded(sender, args) {
            var elements = document.getElementsByClassName("loadingDiv");
            if (elements.length > 0) {
                var div = elements[0]; // Assuming there's only one element with the class "loadingDiv"
                div.style.display = 'block';
            }
        }
        function onRequestStart(sender, args) {
            if (args.get_eventTarget().indexOf("btnExcel") >= 0) {
                args.set_enableAjax(false);
                document.forms[0].target = "_blank";
            }
        }
        function CancelModalConfirm() {
            var wnd = $find("<%= modalConfirm.ClientID %>");
            wnd.close();
        }
        function filterRadGrid(radGridId, inputId) {
            var input, filter, table, tr, td, txtValue;
            input = document.getElementById(inputId);
            filter = input.value.toUpperCase();
            table = document.getElementById(radGridId);
            tr = table.getElementsByTagName("tr");

            for (var i = 0; i < tr.length; i++) {
                td = tr[i].getElementsByTagName("td");
                for (var j = 0; j < td.length; j++) {
                    if (td[j]) {
                        txtValue = td[j].textContent || td[j].innerText;
                        if (txtValue.toUpperCase().indexOf(filter) > -1) {
                            tr[i].style.display = "";
                            break;
                        } else {
                            tr[i].style.display = "none";
                        }
                    }
                }
            }
        }
        function onClientItemsRequesting(sender, eventArgs) {
            eventArgs.set_cancel(true);
        }
        document.addEventListener('DOMContentLoaded', function () {
            // Find the element with the classes 'ruButton' and 'ruBrowse'
            var uploadButton = document.querySelector('.ruButton.ruBrowse');

            if (uploadButton) {
                // Append the FontAwesome icon to the inner HTML of the button
                uploadButton.innerHTML = `<i class='fa fa-upload'></i>&nbsp;  ${uploadButton.innerHTML}`;
            }
        });

        function SaveChangesInGrid() {
            var grid = $find('<%=rgStudents.ClientID%>');
            var tableView = grid.get_masterTableView();
            var changed = (grid.get_batchEditingManager()._extractChangesString(tableView) === "") ? false : true;
            if (changed) {
                grid.get_batchEditingManager().saveChanges(tableView);
            } else {
                return false;
            }
            
        }

        function OnClientShowCreateArticulationCr(sender, args) {
            var viewportWidth = window.innerWidth;
            var viewportHeight = window.innerHeight;
            var desiredWidth = viewportWidth * 0.95;
            var desiredHeight = viewportHeight * 0.8;
            var minWidth = 1100;
            var minHeight = 720;
            sender.set_width(Math.max(minWidth, desiredWidth));
            sender.set_height(Math.max(minHeight, desiredHeight));
            sender.center();
        }

        function OnClientCloseCreateArticulationCr() {
            location.reload();
        }

        function OnClientCloseDuplicateStudent(sender, args) {
            location.href = location.href;
        }

    </script>
</asp:Content>
