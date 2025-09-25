<%@ Page Title="" Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="Student.aspx.cs" Inherits="ems_app.modules.military.Student"%>

<%@ Register Src="~/UserControls/students/MilitaryCredits.ascx" TagPrefix="uc1" TagName="MilitaryCredits" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
    <style>
        .scrollable-tooltip .rtContent {
            max-height: 250px !important; /* Set the desired height */
            max-width: 500px !important; /* Set the desired width */
            overflow-x: auto !important; /* Enable horizontal scrolling */
            overflow-y: auto !important; /* Enable vertical scrolling */
            white-space: nowrap !important; /* Prevent text wrapping */
        }

        .customRadWindow .rwContent {
            overflow: hidden !important;
   
        }
        .RadInput_Material input.riTextBox {
            color: #000 !important;
        }

        .RadGrid_Material .rgRow > td, .RadGrid_Material .rgAltRow > td, .RadGrid_Material .rgFooter > td, .RadGrid_Material .rgEditForm > td, .RadGrid_Material .rgEditRow > td, .RadGrid_Material .rgHoveredRow > td, .GridContextMenu_Material .rmContent .rgHCMClear {
            font-size: 13px !important;
        } 

        .RadGrid_Material .rgMasterTable > tbody .rgRow > td
        {
            font-size: 13px !important;
        }
        .RadGrid_Material .rgMasterTable > tbody .rgAltRow > td
        {
            font-size: 13px !important;
        }
            
        .RadLabel_Material {
            font-size: 13px !important;
            color: #455A64;
        }
        .credit-recommendation {
            font-size: 13px !important; 
            font-weight: normal !important;
            COLOR: inherit !important;
            width: 100px;
        }

        .btn-link {
            display: flex;
            justify-content: center;
        }

            .btn-link p {
                margin: 0;
            }

        .student-box {
            border: 5px solid lightgray;
            margin: 5px;
            padding: 10px;
            min-height: 250px;
        }

        .RadListView {
            overflow: auto;
            height: 180px;
            width: 100%;
            border-style: none !important;
        }

		.rtContent {
            display: -webkit-box !important;
            max-width: 300px !important;
            -webkit-line-clamp: 5 !important;
            -webkit-box-orient: vertical !important;
            white-space:unset !important;
            overflow: hidden !important;
            
        }
        .btnHiden,.hideElement {
            display:none !important;
        }
        .custom-tooltip {
            width:500px;
            position: absolute;
            background-color: white;
            color: black;
            padding: 10px;
            border-radius: 5px;
            border: 1px solid black;
            display: none;
            z-index: 1000;      
        }
        .flex-container {
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100%;
            width: 100%;
            flex-direction: column;
        }
        .RadGrid_Material .rgCommandCell {
            padding:10px !important;
        }

        .checkbox-inline {
            display: flex;
            align-items: center;
        }
        .checkbox-inline input[type="checkbox"] {
            margin-right: 10px;
        }
        .text-right {
            text-align: right;
        }

        .custom-success-notification {
            background-color:  #d4edda !important;
            background-color: #d4edda !important;
            border: 1px solid #c3e6cb !important;
            border-radius: 8px !important;
        }

        .custom-success-notification .rnContent {
            background-color: transparent !important;
            color: #155724 !important;
            padding: 12px 16px !important;
            display: flex !important;
            align-items: center !important;
            justify-content: center !important;
            line-height: 1.4 !important;
            border-radius: 6px !important;
        }

        .custom-success-notification .rnIcon {
            background-color: #28a745 !important;
            border-radius: 50% !important;
            color: white !important;
            width: 24px !important;
            height: 24px !important;
            display: inline-flex !important;
            align-items: center !important;
            justify-content: center !important;
            margin-right: 12px !important;
            flex-shrink: 0 !important;
            font-size: 12px !important;
        }

        .custom-success-notification .rnIcon:before {
            content: "✓" !important;
            font-weight: bold !important;
            font-size: 14px !important;
            color: white !important;
        }
        
        .custom-success-notification .rnTitleBar {
            display: none !important;
        }

        .tooltip-element {
            display: flex;               /* use flexbox */
            justify-content: center;     /* center horizontally */
            align-items: center;         /* center vertically */
            height: 100%;                /* ensure it uses full cell height */
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="h2" runat="server">Student/CPL Intake</p>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        .credit-recommendation-needsfurtherreview {
            COLOR: orange !important;
        }
        .commandItemsEligibleCredits .RadButton_Material.rbButton {
            font-size: 11px !important;
        }
    </style>
  <%--CPLPROCESS CODE===============================================================--%>
  <div id="cplLoader" style="display:none; position:fixed; top:50%; left:50%; transform:translate(-50%, -50%); z-index:9999; background-color:white; padding:20px;">
      <img src="/Common/build/images/loading.gif" alt="loading..." style="width:70px; height:70px;" />
  </div>

 
 <telerik:RadWindow RenderMode="Lightweight" ID="modalCPLProcess" runat="server" Title="Advance CPL Status to the Next Step" Width="600px" Height="800px" Modal="true" VisibleStatusbar="false" CenterIfModal="true" KeepInScreenBounds="true" NavigateUrl="~/modules/popups/CheckCPLProcessWorkFlow.aspx"  OnClientClose="onModalClose">
 </telerik:RadWindow>

 <telerik:RadButton runat="server" ID="btnHiddenPostback" Text="" OnClick="btnHiddenPostback_Click" AutoPostBack="true" Style="display: none;" />
 <%--CPLPROCESS CODE===============================================================--%>

 
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1" ClientEvents-OnRequestStart="onRequestStart">
        <AjaxSettings>
        <telerik:AjaxSetting>
            <UpdatedControls>
                <telerik:AjaxUpdatedControl ControlID="modalRepeatRecords" />
                <telerik:AjaxUpdatedControl ControlID="btnConfirmDuplicate" />
            </UpdatedControls>
        </telerik:AjaxSetting>
		</AjaxSettings>
    </telerik:RadAjaxPanel>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
    <asp:HiddenField ID="hfCollegeID" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfUserID" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfVeteranID" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="encrypVeteranID" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfJSTOrder" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfAceID2" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfTeamRevd" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfCriteria" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfCriteriaId" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfExistVeteran" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfExhibitID" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfExhibitText" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfCourseType" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfveteranEligibleID" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfOutlineID" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfUnits" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfDeleteId" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfDeleteCriteriaId" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfIDParent" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfIDCreditRecomendationsAdjust" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfEligibleCredits" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfNeedsFurtherReview" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfIsValidPDFFormat" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfHasChanges" runat="server" ClientIDMode="Static" Value="0" />
    <asp:HiddenField ID="hfDisplayingValidationPopup" runat="server" ClientIDMode="Static" Value="0" />
    <asp:HiddenField ID="hfSaveClicked" runat="server" ClientIDMode="Static" Value="0" />
    <asp:HiddenField ID="hfRepeatSelected" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfPotentialStudent" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfManualUnits" runat="server" ClientIDMode="Static"/>

    

    

    

    

    <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager1" runat="server" DestroyOnClose="true" EnableViewState="false" EnableShadow="true" InitialBehaviors="Close" OnClientClose="closeRadWindow" AsyncPostBackTimeout="300" OnAsyncPostBackError="RadScriptManager1_AsyncPostBackError">
        <Windows>
            <telerik:RadWindow ID="modalViewFile" runat="server" Modal="true" Width="1100px" Height="700px" KeepInScreenBounds="true" OnClientClose="onClientCloseHandler" VisibleStatusbar="false"/>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalDuplicateStudents" runat="server" Width="1100px" Height="650px" Modal="true" VisibleStatusbar="false" NavigateUrl="~/modules/popups/DuplicateStudents.aspx" CenterIfModal="true" KeepInScreenBounds="true" VisibleOnPageLoad="False" OnClientClose="onClientCloseDuplicateStudentPopup" Behaviors="Move, Resize" OnClientPageLoad="resizeWindowAfterGridLoads"></telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalUpload" runat="server" Width="720px" Height="240px" Behaviors="Close" Modal="true" OffsetElementID="main" Title="Upload Files" OnClientClose="OnClientCloseExclude" OnClientShow="onPopupShow">
            <ContentTemplate>
                <div class="row">
                    <div class="col-3">
                        <telerik:RadLabel ID="rlTypeDoctos" runat="server" Text="Select type file" Font-Bold="true"></telerik:RadLabel>
                    </div>
                    <div class="col-3">
                        <asp:SqlDataSource ID="sqlDocumentType1" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT [documenttypeid],[documenttypeDescription] FROM [dbo].[DocumentTypes]" SelectCommandType="Text"></asp:SqlDataSource>
                        <telerik:RadDropDownList ID="ddlDocumenttypeUpload" DataSourceID="sqlDocumentType1" DataTextField="documenttypeDescription" DataValueField="documenttypeid" runat="server" 
                            Width="100%" BackColor="#ffffe0" AppendDataBoundItems="true" OnClientItemSelected="OnClientSelectedFileIndexChanged">
                            <Items>
                                <telerik:DropDownListItem Text="Select Type" Value="0" />
                            </Items>
                        </telerik:RadDropDownList>
                    </div>
                    <div class="col-3">
                        <telerik:RadLabel ID="rlFileUpload" runat="server" Text="Select file" Font-Bold="true"></telerik:RadLabel>
                    </div>
                    <div class="col-3">
                        <asp:HiddenField ID="htypeDocto" runat="server" ClientIDMode="Static"/>
                        <telerik:RadAsyncUpload RenderMode="Lightweight" runat="server" ID="rauDocuments" AllowedFileExtensions=".doc,.docx,.xls,.xlsx,.pdf,.jpeg,.jpg,.png" OnClientAdded="OnClientAdded"
                            TargetFolder="" MultipleFileSelection="Disabled"
                            OnClientValidationFailed="validationFailed" OnFileUploaded="rauDocuments_FileUploaded" OnClientFileUploaded="OnClientFileUploaded" Localization-Select="Upload" ToolTip="Make sure to select the checkbox to upload a file">
                        </telerik:RadAsyncUpload>
                        <telerik:RadButton ID="btnUploadFire" runat="server" OnClick="btnUploadFire_Click" ClientIDMode="Static" AutoPostBack="true" CssClass="btnHiden" ></telerik:RadButton>
                    </div>
                </div>
                <div class="row">
                    <div class="col-12">
                        <label class="checkbox-inline">
                            <asp:CheckBox ID="confirmCheckbox" runat="server" OnCheckedChanged="ConfirmCheckbox_CheckedChanged"/>
                            To protect student privacy, I understand that it is good practice to redact personally identifiable information such as Social Security Number and Date of birth from all documents uploaded into MAP.
                        </label>
                    </div>
                </div>
            </ContentTemplate>
            </telerik:RadWindow>

            <telerik:RadWindow RenderMode="Lightweight" ID="modalConfirmation" runat="server" Title="CONFIRMATION" Width="400px" Height="250px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
                <ContentTemplate>
                    <div style="text-align: center; padding: 20px;">
                        <asp:Label ID="lblConfirmationMessage" runat="server" Text="Are you sure you want to set to Not Applicable the Combined Credit Recommendations?" />
                    </div>
                    <div style="display: flex; justify-content: center; gap: 20px; padding-top: 10px;">
                        <telerik:RadButton ID="RadButton5" runat="server" Text="Ok" OnClick="btnConfirm_Click" />
                        <telerik:RadButton ID="RadButton6" runat="server" Text="Cancel" OnClientClicked="function() {window.location.reload(); }" />

                    </div>
                </ContentTemplate>
            </telerik:RadWindow>

            <telerik:RadWindow RenderMode="Lightweight" ID="modalConfirmationUndo" runat="server" Title="CONFIRMATION" Width="400px" Height="250px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
                <ContentTemplate>
                    <div style="text-align: center; padding: 20px;">
                        <asp:Label ID="lblUndoConfirmationMessage" runat="server" Text="Are you sure you want to set the Combined Credit Recommendations to Applicable?" />
                    </div>
                    <div style="display: flex; justify-content: center; gap: 20px; padding-top: 10px;">
                        <telerik:RadButton ID="btnConfirmUndo" runat="server" Text="Ok" OnClick="btnConfirmUndo_Click" />
                        <telerik:RadButton ID="btnCancelUndo" runat="server" Text="Cancel" 
                            OnClientClicked="function() { window.location.reload(); }" />
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>


            <telerik:RadWindow RenderMode="Lightweight" ID="modalNotes" runat="server" Title="ADD/EDIT NOTES" Width="550px" Height="300px" Behaviors="Close" Modal="true" VisibleStatusbar="false" OnClientClose="OnClientCloseExclude">
                <ContentTemplate>
                    <telerik:RadTextBox RenderMode="Lightweight" runat="server" ID="txtNotes2" Width="515px" Height="180px" TextMode="MultiLine" Resize="None" EmptyMessage="" MaxLength="280" OnPreRender="modalNotesPreRender" oninput="updateNotesCharCountLbl(event)"></telerik:RadTextBox>
                    <div style="display: flex; justify-content:space-between; padding-top: 15px">
                        <asp:Label ID="lblModalNotesCharCount" runat="server"></asp:Label>
                        <telerik:RadButton ID="btnInsertNotes" runat="server" OnClick="btnInsertNotes_Click" Text="Save"></telerik:RadButton>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalPopup" runat="server" Title="Search Articulations" Width="500px" Height="780px" Modal="true" VisibleStatusbar="false" NavigateUrl="~/modules/popups/CreditRecommendations.aspx?SourceID=8" OnClientClose="OnClientCloseHandler" OnClientShow="OnClientShowHandler" CenterIfModal="true" KeepInScreenBounds="true">
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalExclude" runat="server" Title="Exclude Articulated Courses" Width="1000px" Height="620px" Modal="true" VisibleStatusbar="false" NavigateUrl="~/modules/popups/ExcludeArticulationCourses.aspx" OnClientClose="OnClientCloseExclude" >
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalPrint" runat="server" Title="Print CPL" Width="800px" Height="600px" Modal="true" VisibleStatusbar="false" OnClientClose="OnClientCloseExclude">
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalExhibitACE" runat="server" Title="Add/Remove ACE Credit Recommendation" Width="1080px" Height="600px" Modal="true" VisibleStatusbar="false" OnClientClose="OnClientCloseExclude">
                <ContentTemplate>
                    <h3 style="color:red;">Highlighted fields in the search results are articulated at your institution.</br>Search by exhibit ID, title, credit recommendation or keyword below:</h3>
                    <div class="row">
                        <div class="col-9">
                            <telerik:RadAutoCompleteBox ID="racbAceExhibitACE" runat="server" Width="100%" Filter="Contains" TextSettings-SelectionMode="Multiple" MinFilterLength="5" MaxResultCount="1000" DropDownHeight="200" DataSourceID="sqlAdvancedSearchACE"  DataTextField="FullCriteria" EmptyMessage="Search by exhibit ID, title, credit recommendation or keyword" DataValueField="CriteriaID" ClientIDMode="Static" AllowCustomEntry="false" HighlightFirstMatch="true" Delimiter="," AutoPostBack="false" ToolTip="" CssClass="acbCriteria"  BackColor="#ffffe0" DropDownWidth="1000px" OnClientEntryAdded="onEntryAdded" OnClientDropDownItemDataBound="AddRemoveExhibitClientDataBound"></telerik:RadAutoCompleteBox>
                            <asp:RequiredFieldValidator ID="rfvAceExhibitACE" runat="server" Display="Dynamic" ControlToValidate="racbAceExhibitACE" ValidationGroup="AddAceExhibit" ErrorMessage="* Required" ForeColor="Red" Font-Size="X-Small"></asp:RequiredFieldValidator>
                            <asp:SqlDataSource runat="server" ID="sqlAdvancedSearchACE" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" ProviderName="System.Data.SqlClient" 
                                SelectCommand="GetStudentAddAceCreditRecommendationList" 
                                SelectCommandType="StoredProcedure">
                                <SelectParameters>
                                    <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeID" Type="Int32" />
                                    <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="VeteranID" Type="Int32" />
                                </SelectParameters>
                            </asp:SqlDataSource>
                        </div>
                        <div class="col-3">
                            <asp:Button ID="btnAddAceExhibitACE" runat="server" Text="Add/Remove ACE Credit Recommendation" CssClass="btn" ValidationGroup="AddAceExhibit" OnClick="btnAddExhibitACE_Click" BackColor="#203864" ForeColor="White" />
                        </div>
                    </div>
                    <asp:SqlDataSource ID="sqlVeteranOccupationsACE" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" CancelSelectOnNullParameter="false"  
                        SelectCommand="SELECT ae.ID AS Id, REPLACE(
                                        CONCAT( ae.AceID, ' - ', 
				                            CASE WHEN ISNULL(aec.VersionNum, '') = '' THEN '' 
					                            ELSE CONCAT('V: ', aec.VersionNum, ' MCN: ', ISNULL(aec.CourseNumber, 'N/A')) END, 
				                            CASE WHEN ISNULL(aec.SkillLevel, '') = '' THEN '' 
					                            ELSE CONCAT('SK: ', aec.SkillLevel) 
				                            END,
				                            CASE WHEN ISNULL(aec.[Level], '') = '' THEN ''
					                            ELSE CONCAT(' LEV:', aec.[Level])
				                            END,
				                            ' - ', ae.Title, ' - ', aec.Criteria),
                                        ' -  - ', ' - ') AS Title,
	                                aec.CriteriaID as CriteriaID 
                                FROM VeteranACECourse vac 
                                    INNER JOIN VeteranCreditRecommendations vcr ON vac.ID = vcr.VeteranACECourseID
	                                INNER JOIN ACEExhibit ae ON vac.ExhibitID = ae.ID
	                                INNER JOIN ACEExhibitCriteria aec ON vcr.CriteriaID = aec.CriteriaID
	                            WHERE vac.ManuallyAdded = 1 
                                    AND ae.SourceID &lt;&gt; 4
                                    AND vac.VeteranId = @VeteranId">
                        <SelectParameters>
                            <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeId" Type="Int32" />
                            <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="VeteranId" Type="Int32" />
                        </SelectParameters> 
                    </asp:SqlDataSource>
                    <telerik:RadGrid ID="rgVeteranOccupationsACE" runat="server" AllowSorting="True" AllowAutomaticDeletes="true" AutoGenerateColumns="False" Culture="es-ES" DataSourceID="sqlVeteranOccupationsACE" AllowFilteringByColumn="false" AllowPaging="false" GroupingSettings-CaseSensitive="false" AllowAutomaticInserts="true" ShowHeader="false">
                        <ClientSettings AllowKeyboardNavigation="true">
                            <Selecting AllowRowSelect="true"></Selecting>
                            <ClientEvents />
                        </ClientSettings>
                        <MasterTableView Name="ParentGrid" DataSourceID="sqlVeteranOccupationsACE" PageSize="12" DataKeyNames="Id" CommandItemDisplay="None" CommandItemSettings-ShowAddNewRecordButton="true" EnableHierarchyExpandAll="true" AllowFilteringByColumn="false" CommandItemSettings-AddNewRecordText="Add an Occupation" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true">
                            <Columns>
                                <telerik:GridBoundColumn DataField="Id" UniqueName="Id" Display="false" ReadOnly="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="CriteriaID" UniqueName="CriteriaID" Display="false" ReadOnly="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="Title" UniqueName="Title" ReadOnly="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn UniqueName="TemplateColumn" HeaderStyle-Width="30px" ReadOnly="true" AllowFiltering="false">
                                    <ItemTemplate>
                                        <div class="btn btn-primary" onclick="ShowConfirmDeletedExhibits('<%#Eval("Id") %>', '<%#Eval("CriteriaID") %>' )"><i class="fa fa-trash" aria-hidden="true"></i> </div>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </ContentTemplate>
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalExhibit" runat="server" Title="Add/Remove MAP Exhibit" Width="1080px" Height="600px" Modal="true" VisibleStatusbar="false" OnClientClose="OnClientCloseExclude">
                <ContentTemplate>
                    <h3 style="color: red;">Highlighted fields in the search results are articulated at your institution.</br>Search by exhibit ID, title, or keyword below:</h3>
                    <div class="row">
                        <div class="col-10">
                            <telerik:RadAutoCompleteBox ID="racbAceExhibit" runat="server" Width="100%" Filter="Contains" TextSettings-SelectionMode="Multiple" MinFilterLength="3" MaxResultCount="200" DropDownHeight="200" DataSourceID="sqlAdvancedSearch" DataTextField="MAPAutoCompleteSearch" EmptyMessage="Search by exhibit ID, title or keyword" DataValueField="MAPAutoCompleteSearchID" ClientIDMode="Static" AllowCustomEntry="false" HighlightFirstMatch="true" Delimiter="," AutoPostBack="true" ToolTip="" CssClass="acbCriteria" BackColor="#ffffe0" DropDownWidth="1000px" OnClientDropDownItemDataBound="AddRemoveExhibitClientDataBound" OnClientEntryAdded="onEntryAdded"></telerik:RadAutoCompleteBox>
                            <asp:RequiredFieldValidator ID="rfvAceExhibit" runat="server" Display="Dynamic" ControlToValidate="racbAceExhibit" ValidationGroup="AddExhibit" ErrorMessage="* Required" ForeColor="Red" Font-Size="X-Small"></asp:RequiredFieldValidator>
                            <asp:SqlDataSource runat="server" ID="sqlAdvancedSearch" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" ProviderName="System.Data.SqlClient" 
                                SelectCommand="WITH CTE_MAPExhibit AS (
	                                                SELECT ae.ID,
                                                        ae.Title,
		                                                IsArticulated = CAST(CASE WHEN EXISTS (SELECT 1 FROM ViewActiveArticulations WHERE ExhibitID = ae.ID AND CollegeID = (SELECT CollegeId FROM Veteran v WHERE v.id = @VeteranId)) THEN 1 ELSE 0 END AS BIT),
		                                                IsStatewide = CAST(CASE WHEN EXISTS (SELECT 1 from CPLExhibitCollaborative WHERE ExhibitID = ae.ID AND CollaborativeID = 1) THEN 1 ELSE 0 END AS BIT),
		                                                TempAutoCompleteSearch = CONCAT(CONCAT(ae.AceID, ' '), ae.Title),
		                                                StateWide = CASE
                                                                    WHEN EXISTS (SELECT 1 from CPLExhibitCollaborative WHERE ExhibitID = ae.ID AND CollaborativeID = 1)
                                                                        THEN ' (Statewide)'
                                                                    ELSE ''
                                                                END,
		                                                Adopted = CASE
                                                                    WHEN ((SELECT COUNT(DISTINCT CollegeId) FROM ViewActiveArticulations WHERE ExhibitID = ae.ID) = 1) --Single college adopted
				                                                        THEN CONCAT(' adopted at ', (SELECT COUNT(DISTINCT CollegeId) FROM ViewActiveArticulations WHERE ExhibitID = ae.ID), ' college')
                                                                    WHEN ((SELECT COUNT(DISTINCT CollegeId) FROM ViewActiveArticulations WHERE ExhibitID = ae.ID) > 1) --Multiple college adopted
				                                                        THEN CONCAT(' adopted at ', (SELECT COUNT(DISTINCT CollegeId) FROM ViewActiveArticulations WHERE ExhibitID = ae.ID), ' colleges')
                                                                    ELSE '' -- No college adopted
                                                                END,
                                                        AdoptedAt = (SELECT COUNT(DISTINCT CollegeId) FROM ViewActiveArticulations WHERE ExhibitID = ae.ID)
	                                                FROM dbo.ACEExhibit ae
		                                                INNER JOIN LookupColleges c ON c.collegeid = ae.collegeid
	                                                WHERE ae.SourceID = 4 
		                                                AND ae.Status = 0 
		                                                AND (@isTestCollege = 1 OR (@isTestCollege = 0 AND c.TestCollege = 0))
		                                                AND ae.ID NOT IN (SELECT ExhibitID FROM VeteranAceCourse WHERE VeteranID = @VeteranId)
                                                )
                                                SELECT
	                                                cte.ID MAPAutoCompleteSearchID,
                                                    cte.Title,
                                                    cte.IsStatewide,
                                                    cte.IsArticulated,
                                                    cte.AdoptedAt,
	                                                MAPAutoCompleteSearch = CASE WHEN cte.IsArticulated = 1 THEN CONCAT('<div title=''Credit recommendation has been articulated.'' style=''display:inline-block;'' class=''articulated''></div> ', TempAutoCompleteSearch, StateWide, Adopted) ELSE CONCAT('<div style=''display:inline-block;''></div> ' , TempAutoCompleteSearch, StateWide, Adopted) END
                                                FROM CTE_MAPExhibit cte
                                                ORDER BY cte.IsArticulated DESC, cte.IsStatewide DESC, cte.AdoptedAt DESC, cte.Title, cte.ID DESC"
                                SelectCommandType="Text">
                                <SelectParameters>
                                    <asp:SessionParameter Name="isTestCollege" SessionField="isTestCollege" Type="Boolean" />
                                    <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="VeteranId" Type="Int32" />
                                </SelectParameters>
                            </asp:SqlDataSource>
                        </div>
                        <div class="col-2">
                            <asp:Button ID="btnAddAceExhibit" runat="server" Text="Add MAP Exhibit" CssClass="btn" Width="180px" ValidationGroup="AddExhibit" OnClick="btnAddExhibit_Click" BackColor="#203864" ForeColor="White" />
                        </div>
                    </div>
                    <asp:SqlDataSource ID="sqlVeteranOccupations" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" CancelSelectOnNullParameter="false"  
                       SelectCommand="SELECT ae.ID AS Id, c.College + ' / ' + ae.AceID + ' ' + ae.Title + ' V' + ae.VersionNumber AS Title 
	                                    FROM VeteranAceCourse vac
	                                        INNER JOIN ACEExhibit ae ON vac.ExhibitID = ae.ID
	                                        INNER JOIN LookupColleges c ON c.CollegeId = ae.CollegeId
                                        WHERE vac.VeteranId = @VeteranId
	                                        AND vac.CollegeId = @CollegeId
	                                        AND ae.SourceID = 4">
                        <SelectParameters>
                            <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeId" Type="Int32" />
                            <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="VeteranId" Type="Int32" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <telerik:RadGrid ID="rgVeteranOccupations" runat="server" AllowSorting="True" AllowAutomaticDeletes="true" AutoGenerateColumns="False" Culture="es-ES" DataSourceID="sqlVeteranOccupations" AllowFilteringByColumn="false" AllowPaging="false" GroupingSettings-CaseSensitive="false" AllowAutomaticInserts="true" ShowHeader="false">
                        <ClientSettings AllowKeyboardNavigation="true">
                            <Selecting AllowRowSelect="true"></Selecting>
                            <ClientEvents />
                        </ClientSettings>
                        <MasterTableView Name="ParentGrid" DataSourceID="sqlVeteranOccupations" PageSize="12" DataKeyNames="Id" CommandItemDisplay="None" CommandItemSettings-ShowAddNewRecordButton="true" EnableHierarchyExpandAll="true" AllowFilteringByColumn="false" CommandItemSettings-AddNewRecordText="Add an Occupation" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true">
                            <Columns>
                                <telerik:GridBoundColumn DataField="Id" UniqueName="Id" Display="false" ReadOnly="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="Title" UniqueName="Title" ReadOnly="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn UniqueName="TemplateColumn" HeaderStyle-Width="30px" ReadOnly="true" AllowFiltering="false">
                                    <ItemTemplate>
                                        <div class="btn btn-primary" onclick="ShowConfirmDeleteMAPExhibits('<%#Eval("Id") %>', '' )"><i class="fa fa-trash" aria-hidden="true"></i> </div>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                    <telerik:GridDropDownListColumnEditor ID="CEDropdown" DropDownStyle-Width="625px" runat="server" />
                </ContentTemplate>
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalNA" runat="server" Title="Not Applicable" Width="550px" Height="200px" Behaviors="Close" Modal="true" VisibleStatusbar="false" OnClientClose="OnClientCloseExclude">
                <ContentTemplate>
                    <div class="row">
                        <div class="col" style="text-align:center">
                            <p><h4>Which action do you want to apply?</h4></p>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col" style="text-align:left">
                            <telerik:RadButton ID="btnConfirm" runat="server" OnClientClicked="ShowConfirm" Text="All Students" AutoPostBack="false"></telerik:RadButton>
                        </div>
                        <div class="col" style="text-align:right">
                            <telerik:RadButton ID="btnNAOnlyOne" runat="server"  OnClick="btnNAOnlyOne_Click" Text="Only This Student"></telerik:RadButton>
                        </div>
                        <div class="col" style="text-align:right">
                            <telerik:RadButton ID="btnCancel" runat="server" Text="Cancel" OnClientClicked="CancelModalNA" AutoPostBack="false"></telerik:RadButton>
                        </div>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalConfirm" runat="server" Title="Not Applicable" Width="550px" Height="200px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
                <ContentTemplate>
                    <div class="row">
                        <div class="col" style="text-align:center">
                            <p><h4>Are you sure you want to apply this to all students?</h4></p>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col" style="text-align:right">
                            <telerik:RadButton ID="btnNAAll" runat="server" Text="Yes" OnClick="btnNAAll_Click"></telerik:RadButton>
                        </div>
                        <div class="col" style="text-align:left">
                            <telerik:RadButton ID="btnCancelConfirm" runat="server" Text="Cancel" OnClientClicked="CancelModalConfirm" AutoPostBack="false"></telerik:RadButton>
                        </div>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalApplicable" runat="server" Title="Make Applicable" Width="550px" Height="200px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
                <ContentTemplate>
                    <div class="row">
                        <div class="col" style="text-align:center">
                            <p><h4>Which action do you want to apply?</h4></p>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col" style="text-align:left">
                            <telerik:RadButton ID="btnConfirmAplicable" runat="server" OnClientClicked="ShowConfirmApplicable" Text="All Students" AutoPostBack="false"></telerik:RadButton>
                        </div>
                        <div class="col" style="text-align:right">
                            <telerik:RadButton ID="btnApplicableOnlyOne" runat="server"  OnClick="btnApplicableOnlyOne_Click" Text="Only This Student"></telerik:RadButton>
                        </div>
                        <div class="col" style="text-align:right">
                            <telerik:RadButton ID="btnCancelAplicable" runat="server" Text="Cancel" OnClientClicked="CancelModalApplicable" AutoPostBack="false"></telerik:RadButton>
                        </div>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalConfirmApplicable" runat="server" Title="Make Applicable" Width="550px" Height="200px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
                <ContentTemplate>
                    <div class="row">
                        <div class="col" style="text-align:center">
                            <p><h4>Are you sure you want to apply this to all students?</h4></p>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col" style="text-align:right">
                            <telerik:RadButton ID="btnApplicableAll" runat="server" Text="Yes" OnClick="btnApplicableAll_Click"></telerik:RadButton>
                        </div>
                        <div class="col" style="text-align:left">
                            <telerik:RadButton ID="btnCancelConfirmApplicable" runat="server" Text="Cancel" OnClientClicked="CancelModalConfirmApplicable" AutoPostBack="false"></telerik:RadButton>
                        </div>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalDefaultAreaCreditNotApplicable" runat="server" Title="Default Area Credit Not Applicable" Width="500px" Height="200px" Behaviors="Close" Modal="true" VisibleStatusbar="false" OnClientClose="refreshGrid" Visible="false">
                <ContentTemplate>
                    <div class="row" style="padding: 40px !important">
                        <div class="col" style="text-align:right">
                            <telerik:RadButton ID="BTNDefaultAreaCreditNotApplicable" runat="server" OnClick="btnDefaultAreaCreditNotApplicable" Text="OK" ValidationGroup="validateUnits" style="color: white; background-color: #203864">
                            </telerik:RadButton>
                        </div>
                        <div class="col" style="text-align:left">
                            <telerik:RadButton ID="btnCancelDefaulAreaCreditNotApplicable" runat="server" OnClientClicked="CancelModalDefaultAreaCreditNotApplicable" Text="Cancel" AutoPostBack="false">
                            </telerik:RadButton>
                        </div>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalReverseDefaultAreaCreditNotApplicable" runat="server" Title="Undo NA - Default Credit" Width="500px" Height="200px" Behaviors="Close" Modal="true" VisibleStatusbar="false" Visible="false">
                <ContentTemplate>
                    <div class="row" style="padding: 40px !important">
                        <div class="col" style="text-align:right">
                            <telerik:RadButton ID="BTNReverseDefaultAreaCreditNotApplicable" runat="server" OnClick="btnReverseDefaultAreaCreditNotApplicable" Text="Yes" style="color: white; background-color: #203864">
                            </telerik:RadButton>
                        </div>
                        <div class="col" style="text-align:left">
                            <telerik:RadButton ID="btnCancelReverseDefaultAreaCreditNotApplicable" runat="server" OnClientClicked="CancelModalReverseDefaultAreaCreditNotApplicable" Text="Cancel" AutoPostBack="false">
                            </telerik:RadButton>
                        </div>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalConfirmReverseElective" runat="server" Title="Make Applicable" Width="550px" Height="220px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
                <ContentTemplate>
                    <div class="row">
                        <div class="col" style="text-align:center">
                            <p><h4>Are you sure you want to reverse this elective articulation?</h4></p>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col" style="text-align:center">
                            <telerik:RadButton ID="btnReverseElective" runat="server" OnClick="btnReverseElective_Click" Text="Yes"></telerik:RadButton>
                        </div>
                        <div class="col" style="text-align:center">
                            <telerik:RadButton ID="btnCancelReverseElective" runat="server" Text="Cancel" OnClientClicked="CancelModalConfirmReverseElective" AutoPostBack="false"></telerik:RadButton>
                        </div>
                     </div>
                </ContentTemplate>
            </telerik:RadWindow>
           
            <telerik:RadWindow RenderMode="Lightweight" ID="modalElectiveUnits" runat="server" Title="Articulate as Elective" Width="550px" Height="350px" Behaviors="Close" Modal="true" VisibleStatusbar="false" OnClientClose="refreshGrid" OnClientBeforeShow = "validateRadTextBox" CssClass = "customRadWindow">
                <ContentTemplate>
                    <asp:SqlDataSource ID="sqlUnits" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT unit_id,unit FROM tblLookupUnits WHERE college_id = 1 AND CAST(unit AS float) <= @Units AND unit_id IN (SELECT unit_id FROM Course_IssuedForm WHERE college_id = @CollegeID AND subject_id = (SELECT subject_id FROM tblSubjects WHERE COLLEGE_ID = @CollegeID AND SUBJECT = 'CPL' and iselective = 1)) ORDER BY CAST(unit AS float) DESC" SelectCommandType="Text">
                        <SelectParameters>
                            <asp:ControlParameter Name="CollegeID" ControlID="hfCollegeID" PropertyName="value" Type="Int32" />
                            <asp:ControlParameter Name="Units" ControlID="hfUnits" PropertyName="value" Type="Double" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    
                    <div class="row">
                      
                             <p></p> 
                           
                            
                    </div.unit-range-note
                    <div class="row">
                        <div class="row">                                 
                             <div>Elective Subject:</div>
                             <telerik:RadComboBox ID="ddlElectiveSubject" runat="server"
                                DataSourceID="sqlElectiveSubjectsDropdown"
                                DataTextField="course"
                                DataValueField="outline_id"
                                AppendDataBoundItems="true"
                                EmptyMessage="-- Select Elective Course --"
                                EnableLoadOnDemand="false"
                                MarkFirstMatch="true"
                                AllowCustomText="false"
                                Width="320px"
                                CssClass="custom-radcombo"
                                RenderMode="Lightweight"
                                onClientSelectedIndexChanged="onElectiveChanged" 
                                 >
                            </telerik:RadComboBox>

                                               
                                           
                            <div class="unit-stepper">
                                <button type="button" onclick="adjustUnits(-0.25)">−</button>
                                <asp:TextBox ID="txtManualUnits" runat="server" CssClass="form-control" ReadOnly="true" />
                                <button type="button" onclick="adjustUnits(0.25)">+</button>
                                 
                            </div>
                            <div class="unit-range-note">Minimum 1.0 and Maximum 15.0</div>

                           
                        </div>
                        <asp:CompareValidator runat="server" ID="rfvUnits" ValidationGroup="validateUnits" ValueToCompare="0" Display="Dynamic" Operator="GreaterThan" ControlToValidate="txtManualUnits" ErrorMessage="* Required" ForeColor="Red" />
                    </div>
                        <asp:SqlDataSource ID="sqlElectiveSubjectsDropdown" runat="server"
                            ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
                            SelectCommand="select c.outline_id, concat(concat(s.subject,' '),c.course_title) as course from course_issuedform c  inner join tblsubjects s on s.subject_id = c.subject_id  where c.college_id = @CollegeID and c.coursetype = 3 and c.unit_id = 4 order by 2">
                            <SelectParameters>
                                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                    
                    <p></p>
                    <p></p>
                    <div class="row">
                        <div class="row">
                            <div>Notes (optional) :</div> 
                        
                            <telerik:RadTextBox RenderMode="Lightweight" runat="server" ID="radTextBoxNotes" Width="486px" Height="80px" CssClass="urlStyle2" TextMode="MultiLine" Resize="None" EmptyMessage="" Text=""></telerik:RadTextBox>
                        </div>
                    </div>
                    <div class="row" style="margin-top:-11px !important; margin-right: 33px !important;">
                        <div class="d-flex justify-content-end gap-2 mt-4">
                            <telerik:RadButton ID="btnCancelElectiveUnits" runat="server" Text="Cancel" OnClientClicked="CancelModalElectiveUnits" AutoPostBack="false"></telerik:RadButton>
                            <telerik:RadButton ID="btnElectiveUnits" runat="server" OnClick="btnElectiveUnits_Click" Text="Ok" ValidationGroup="validateUnits" CssClass="btn" BackColor="#203864" ForeColor="White" BorderStyle="Solid" BorderColor="White"></telerik:RadButton>
                        </div>
                    </div>
                    <div class="row">
                    <div class="col" style="text-align:center">
                      <telerik:RadLabel runat="server" ID="radLabelMessage" Text="" CssClass="urlStyle"></telerik:RadLabel>
                      </div>
                    </div>
                 </div>
                </ContentTemplate>
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalConfirmDeletedExhibits" runat="server" Title="Delete confirmation" Width="550px" Height="220px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
                <ContentTemplate>
                    <div class="row">
                        <div class="col" style="text-align: center">
                            <p>
                                <h4>Are you sure you want to remove this record?</h4>
                            </p>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col" style="text-align: right">
                            <telerik:RadButton ID="btnDeleteExhibit" runat="server" Text="Yes" OnClick="btnDeleteExhibit_Click" ></telerik:RadButton>
                        </div>
                        <div class="col" style="text-align: left">
                            <telerik:RadButton ID="btnCancelExhibit" runat="server" Text="Cancel" OnClientClicked="CancelModalConfirmExhibit" AutoPostBack="false"></telerik:RadButton>
                        </div>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalConfirmDeleteMAPExhibits" runat="server" Title="Delete confirmation" Width="550px" Height="220px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
                <ContentTemplate>
                    <div class="row">
                        <div class="col" style="text-align: center">
                            <p>
                                <h4>Are you sure you want to remove this record?</h4>
                            </p>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col" style="text-align: right">
                            <telerik:RadButton ID="btnDeleteMAPExhibit" runat="server" Text="Yes" OnClick="btnDeleteMAPExhibit_Click" ></telerik:RadButton>
                        </div>
                        <div class="col" style="text-align: left">
                            <telerik:RadButton ID="RadButton3" runat="server" Text="Cancel" OnClientClicked="CancelModalConfirmMAPExhibit" AutoPostBack="false"></telerik:RadButton>
                        </div>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>            
            <telerik:RadWindow RenderMode="Lightweight" ID="modalAdjustCredit" runat="server" Title="Add / Edit Adjust Credit Recomendation" Width="1080px" Height="600px" Modal="true" VisibleStatusbar="false">
                <ContentTemplate>
                    <div class="row">
                        <div class="col-10">
                            <h3>Please select all credit recommendations you wish to combine to articulate with a single college course.</h3>
                        </div>
                        <div class="col-2" style="text-align: left">
                            <button onclick="buttonClick();" CssClass="btn btnprimary" style="width:160px">Combine Credit Recomendation</button>
                            <asp:Button ID="btnAdjustCredit" ClientIDMode="Static" runat="server" Text="XXX" CssClass="btn btnHiden" OnClick="btnAdjustCredit_Click" />
                        </div>
                    </div>
                    <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"  
                        SelectCommand="GetVeteranCreditRecommendationsAdjusted" SelectCommandType="StoredProcedure" >
                        <SelectParameters>
                            <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="VeteranId" Type="Int32" />
                            <asp:ControlParameter ControlID="hfIDParent" PropertyName="Value" Name="IdParent" Type="Int32" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <telerik:RadGrid ID="rgAdjustCreditsRecomendation" runat="server" AllowSorting="True" AllowAutomaticDeletes="true" AutoGenerateColumns="False" DataSourceID="SqlDataSource2" AllowPaging="false" AllowAutomaticInserts="true" ShowHeader="true">
                        <ClientSettings></ClientSettings>
                        <MasterTableView Name="ParentGrid" DataSourceID="SqlDataSource2" PageSize="12" DataKeyNames="Id">
                            <Columns>
                                <telerik:GridBoundColumn DataField="ID" UniqueName="Id" Display="false"  ReadOnly="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn DataField="IsSelected" UniqueName="IsSelected">
                                     <ItemTemplate>
                                        <asp:CheckBox runat="server" ID="chkBoolean" Enabled="true" Checked='<%# Eval("IsSelected") %>' />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="CreditRecommendation" UniqueName="CreditRecommendation" HeaderText="Credit Recommendation" ReadOnly="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="Criteria" UniqueName="Criteria" HeaderText="Criteria" ReadOnly="true">
                                </telerik:GridBoundColumn>
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </ContentTemplate>
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalNAGroup" runat="server" Title="Not Applicable (NA) Credit Recommendations" Width="1080px" Height="600px" Modal="true" VisibleStatusbar="false" OnClientClose="refreshGrid" CenterIfModal="true" KeepInScreenBounds="true">
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalConfirmCPLDoc" runat="server" Title="" Width="600px" Height="250px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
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
                            <telerik:RadButton ID="btnConfirmCPLDoc" runat="server" Text="OK" OnClick="btnConfirmCPLDoc_Click"></telerik:RadButton>
                        </div>
                        <div class="col" style="text-align: left">
                            <telerik:RadButton ID="RadButton4" runat="server" Text="Cancel" OnClientClicked="CancelModalConfirmCPLDoc" AutoPostBack="false"></telerik:RadButton>
                        </div>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalRepeatRecords" runat="server" Title="" Width="900px" Height="600px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
                <ContentTemplate>
                    <div class="row">
                        <div class="col" style="text-align: center">
                            <p>
                                <h5>Duplicate records were detected<br /><br />
                                    Please select the one you would like to articulate with. The remaining <br />
                                    duplicate(s) will be set to Not Applicable.</h5>
                            </p>
                        </div>
                        <asp:SqlDataSource ID="sqlrgDuplicateRecs" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" CancelSelectOnNullParameter="false"  
                            SelectCommand="SELECT * FROM ( SELECT VeteranCreditRecommendationID,AceID,TeamRevd,Title,Criteria,CourseNumber,CourseVersion,Level,JSTOrder,1 as IsRepeat from [fn_GetEligibleCredits](@VeteranId,@CollegeId) e where VeteranCreditRecommendationID > 0 and Criteria = @Criteria ) as t order by AceID, Criteria;">																												   
                            <SelectParameters>
                                <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeId" Type="Int32" />
                                <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="VeteranId" Type="Int32" />
                                <asp:ControlParameter ControlID="hfRepeatSelected" PropertyName="Value" Name="Criteria" Type="String" />
                            </SelectParameters> 
                        </asp:SqlDataSource>
                        <telerik:RadGrid ID="rgDuplicateRecs" DataSourceID="sqlrgDuplicateRecs" runat="server" AutoGenerateColumns="false" AllowAutomaticUpdates="true" Width="100%" Height="350px" AllowSorting="True" AllowMultiRowSelection="false" AllowCustomPaging="true" >
                            <ClientSettings>
                                <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" ScrollHeight="230px" />
                                <Selecting AllowRowSelect="true" />
                                <ClientEvents OnRowSelecting="OnRepeatRecsRowSelecting" OnRowDeselecting="OnRepeatRecsRowDeselecting" />
                            </ClientSettings>
                            <MasterTableView>
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="rbColumnDuplicateRecs">
                                        <ItemTemplate>
                                            <telerik:RadRadioButton ID="rbDuplicateRec" runat="server" Text="" AutoPostBack="false" 
                                                OnClientCheckedChanged="rbDuplicateRecsCheckedChanged" 
                                                data-aceid='<%#DataBinder.Eval(Container.DataItem, "AceID")%>' 
                                                data-criteria='<%#DataBinder.Eval(Container.DataItem, "Criteria")%>' 
                                                data-teamrevd='<%#DataBinder.Eval(Container.DataItem, "TeamRevd")%>'
                                                data-jstorder='<%#DataBinder.Eval(Container.DataItem, "JSTOrder")%>'>
                                            </telerik:RadRadioButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="Criteria" HeaderText="Course" HeaderStyle-Width="256px" />
                                    <telerik:GridBoundColumn DataField="AceID" HeaderText="AceID" HeaderStyle-Width="90px" />
                                    <telerik:GridBoundColumn DataField="TeamRevd" HeaderText="Date" DataFormatString="{0:MM/dd/yyyy}" HeaderStyle-Width="120px" />
                                    <telerik:GridBoundColumn DataField="CourseNumber" HeaderText="Number" />
                                    <telerik:GridBoundColumn DataField="CourseVersion" HeaderText="Version" />
                                    <telerik:GridBoundColumn DataField="Level" HeaderText="Level" />
                                    <telerik:GridBoundColumn DataField="JSTOrder" HeaderText="JSTOrder" Visible="false"/>
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </div>
                    <div class="row">
                        <div class="col" style="text-align: left">
                            <telerik:RadButton ID="btnCancelDuplicate" runat="server" Text="Cancel" OnClientClicked="CancelModalDuplicate" AutoPostBack="false"></telerik:RadButton>
                        </div>
                        <div class="col" style="text-align: right">
                            <telerik:RadButton ID="btnConfirmDuplicate" ClientIDMode="Static" runat="server" Text="OK" OnClick="btnDoRecRepeat_Click" Enabled="false"></telerik:RadButton>
                        </div>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>

               <telerik:RadWindow RenderMode="Lightweight" ID="modalConfirmArticulate" runat="server" Title="" Width="550px" Height="250px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
                  <ContentTemplate>
                      <div class="row">
                          <div class="col" style="text-align: center">
                              <p>
                                  <h5>The units listed for this credit recommendation are already articulated. Are you sure you would like to add a course to this articulation?</h5>
                              </p>
                          </div>
                      </div>
                      <div class="row">
                          <div class="col" style="text-align: right">
                              <telerik:RadButton ID="btnConfirmArticulate" runat="server" Text="OK" OnClick="btnConfirmArticulate_Click"></telerik:RadButton>
                          </div>
                          <div class="col" style="text-align: left">
                              <telerik:RadButton ID="btnCancelConfirmArticulate" runat="server" Text="Cancel" OnClientClicked="CancelModalConfirm" AutoPostBack="false"></telerik:RadButton>
                          </div>
                      </div>
                  </ContentTemplate>
            </telerik:RadWindow>


               <telerik:RadWindow RenderMode="Lightweight" ID="modalDuplicateUpdating" runat="server" Title="" Width="600px" Height="250px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
               <ContentTemplate>
                   <div class="row">
                       <div class="col" style="text-align: center">
                           <p>
                               <h5>The student's first and last name already exist for another student. Do you want to keep them?</h5>
                           </p>
                       </div>
                   </div>
                   <div class="row">
                       <div class="col" style="text-align: right">
                           <telerik:RadButton ID="RadButton2" runat="server" Text="Update" OnClick="btnConfirmStudentUpdate_Click"></telerik:RadButton>
                       </div>
                       <div class="col" style="text-align: left">
                           <telerik:RadButton ID="RadButton7" runat="server" Text="Cancel" OnClientClicked="CancelModalConfirmUpdating" AutoPostBack="false"></telerik:RadButton>
                       </div>
                   </div>
               </ContentTemplate>
           </telerik:RadWindow>

        </Windows>
    </telerik:RadWindowManager>
    <telerik:RadNotification ID="rnStudent" runat="server" Position="Center" Width="650px" Height="430px" ShowCloseButton="true" ContentScrolling="Y" AutoCloseDelay="0"></telerik:RadNotification>
    <telerik:RadNotification ID="rnNotifications" runat="server" Position="Center" Width="450px" Height="250px" ShowCloseButton="false" ContentScrolling="Y" AutoCloseDelay="0">
        <ContentTemplate>
            <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>
        </ContentTemplate>
    </telerik:RadNotification>
    <telerik:RadNotification ID="rnSaveToast" runat="server" Position="TopRight" Width="250px" Height="50px" AutoCloseDelay="5000" EnableRoundedCorners="true" VisibleOnPageLoad="True" LoadContentOn="PageLoad" Animation="Fade" Skin="Default" ShowCloseButton="false" ContentIcon="ok" TitleIcon="" CssClass="custom-success-notification" OffsetX="-20" OffsetY="20"></telerik:RadNotification>
    <div class="row">
        <div class="col-12">
            <asp:Label ID="lblError" runat="server" Visible="false" CssClass="alert alert-danger"></asp:Label>
        </div>
    </div>
       <!-- STUDENT STATUS INFORMATION -->
    <div id="student_status_section" runat="server">
        <h2 class="section-header p-2 text-center">Student CPL Status</h2>
        <div class="row" style="white-space: nowrap">
            <div class="col text-center">
                 <p>1. CPL Docs Verified</p>
                <asp:Button runat="server" ID="btnCPLDoc" ClientIDMode="Static" Style="display: none" OnClick="btnCPLDoc_Click" />
                <div id="divCPLDoc" runat="server">
                    <asp:HiddenField ID="hfCPLDoc" runat="server" Value="0" ClientIDMode="Static"/>
                    <i class="fa fa-check-circle" aria-hidden="true" id="CPLIcon" runat="server" style="font-size: 2.5em; cursor: pointer;" onclick="openCPLWindow(document.getElementById('hfVeteranID').value,'CPLDoc',document.getElementById('hfCPLDoc').value)"></i>
                </div>
                <telerik:RadLabel ID="rlDocUpload" runat="server" Text=""></telerik:RadLabel>
            </div>
            <div class="col text-center" title="Student Educational Plan (SEP) created by counselor and major is designated.">
                <p>2. ED. Plan Created</p>
                <asp:Button runat="server" ID="btnEdPlan" ClientIDMode="Static" Style="display: none" OnClick="btnEdPlan_Click" />
                <div id="divEdPlan" runat="server">
                    <asp:HiddenField ID="hEdPlan" runat="server" Value="0" ClientIDMode="Static" />
                    <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2.5em; cursor: pointer;"  onclick="openCPLWindow(document.getElementById('hfVeteranID').value,'EdPlan',document.getElementById('hEdPlan').value)"></i>
                </div>
                <telerik:RadLabel ID="rlEdPlan" runat="server" Text=""></telerik:RadLabel>
            </div>
            <div class="col text-center hideElement" title="AREA E (JST/DD-214 or waived) credits have been verified via course catalog and applied.">
                <p>3. Global Credits Verified</p>
                <asp:Button runat="server" ID="btnGlobalCR" ClientIDMode="Static" Style="display: none" OnClick="btnGlobalCR_Click" />
                <div id="divGlobalCR" runat="server">
                    <asp:HiddenField ID="hGlobalCR" runat="server" Value="0" ClientIDMode="Static" />
                    <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2.5em; cursor: pointer;" onclick="document.getElementById('btnGlobalCR').click()"></i>
                </div>
                <div style="display:block;">
                    <telerik:RadLabel ID="rlGlobalCR" runat="server" Text=""></telerik:RadLabel>
                </div>
            </div>
            <div class="col text-center" title="All Credit Recommendations (CRs) have been acted upon (Implemented, Not Applicable, etc.)  ">
                <p>3. Analysis Completed</p>
                <asp:Button runat="server" ID="btnAnalysis" ClientIDMode="Static" Style="display: none" OnClick="btnAnalysis_Click" />
                <div id="divAnalysis" runat="server">
                    <asp:HiddenField ID="hAnalysis" runat="server" Value="0" ClientIDMode="Static" />
                    <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2.5em; cursor: pointer;" onclick="openCPLWindow(document.getElementById('hfVeteranID').value,'Analysis',document.getElementById('hAnalysis').value)"></i>
                </div>
                <telerik:RadLabel ID="rlAnalysis" runat="server" Text=""></telerik:RadLabel>
            </div>
            <div class="col text-center hideElement" title="Status of IMPLEMENTED articulations are accurate and true on student’s behalf.">
                <p>5. Credits Applied to CPL Plan</p>
                <asp:Button runat="server" ID="btnApplied" ClientIDMode="Static" Style="display: none" OnClick="btnApplied_Click" />
                <div id="divApplied" runat="server">
                    <asp:HiddenField ID="hApplied" runat="server" Value="0" ClientIDMode="Static" />
                    <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2.5em; cursor: pointer;" onclick="openCPLWindow(document.getElementById('hfVeteranID').value,'Applied',document.getElementById('hApplied').value)"></i>
                </div>
                <telerik:RadLabel ID="rlApplied" runat="server" Text=""></telerik:RadLabel>
            </div>
            <div class="col text-center" title="Counselor has reviewed ed. plan. Verifies all articulations (course, area, elective, global) are appropriate for SEP.  ">
                <p>4. Counselor Verified</p>
                <asp:Button runat="server" ID="btnCounselor" ClientIDMode="Static" Style="display: none" OnClick="btnCounselor_Click" />
                <div id="divCounselor" runat="server">
                    <asp:HiddenField ID="hCounselor" runat="server" Value="0" ClientIDMode="Static" />
                    <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2.5em; cursor: pointer;"  onclick="openCPLWindow(document.getElementById('hfVeteranID').value,'Counselor',document.getElementById('hCounselor').value)"></i>
                </div>
                <telerik:RadLabel ID="rlCounselor" runat="server" Text=""></telerik:RadLabel>
            </div>
            <div class="col text-center" title="Student given opportunity to ACCEPT/DENY/APPEAL CPL Plan.">
                <p>5. Student Verified</p>
                <asp:Button runat="server" ID="btnStudent" ClientIDMode="Static" Style="display: none" OnClick="btnStudent_Click" />
                <div id="divStudent" runat="server">
                    <asp:HiddenField ID="hStudent" runat="server" Value="0" ClientIDMode="Static"/>
                    <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2.5em; cursor: pointer;" onclick="openCPLWindow(document.getElementById('hfVeteranID').value,'Student',document.getElementById('hStudent').value)"></i>
                </div>
                <telerik:RadLabel ID="rlStudent" runat="server" Text=""></telerik:RadLabel>
            </div>
            <div class="col text-center" title="Awarded CPL in CPL Plan officially applied to official transcript and verified by A&R (successfully transferred on institutions ERP system).">
                <p>6. Transcribed</p>
                <asp:Button runat="server" ID="btnTranscribed" ClientIDMode="Static" Style="display: none" OnClick="btnTranscribed_Click" />
                <div id="divTranscribed" runat="server">
                    <asp:HiddenField ID="hTranscribed" runat="server" Value="0" ClientIDMode="Static"/>
                    <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2.5em; cursor: pointer;" onclick="document.getElementById('btnTranscribed').click()"></i>
                </div>
                <telerik:RadLabel ID="rlTranscribed" runat="server" Text=""></telerik:RadLabel>
            </div>

        </div>
    </div>
    <!-- STUDENT STATUS INFORMATION -->

    <!-- STUDENT INFORMATION -->
   <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbStudentInfo" Width="100%" CssClass="mb-2">
        <Items>
            <telerik:RadPanelItem Text="Student Information" Expanded="true" EnableTheming="false" ToolTip="" CssClass="bg-light">
                <HeaderTemplate>
                    <div class="d-flex justify-content-center align-items-center bg-primary">
                        <div class="col-12" style="color: #fff !important; font-size:20px; font-weight:400; text-align:center;margin-top:10px;">
                                Student Information
                           
                            <a class="rpExpandable" style="color: #fff !important; display:block; width:30px; float:right;">
                                <span class="rpExpandHandle" style="color: #fff !important;"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                            </a>
                        </div>
                    </div>
                    <div class="mt-2">
                        <asp:Label ID="lblAutoSaveInfo" runat="server" Visible="false" CssClass="alert alert-success"></asp:Label>
                        <asp:CustomValidator ID="cvStudentInformation" runat="server" Display="Dynamic" CssClass="alert alert-danger" ValidationGroup="StudentInformation" ErrorMessage="" OnServerValidate="cvStudentInformation_ServerValidate" ClientValidationFunction="cvStudentInformation_ClientValidate"></asp:CustomValidator>
                    </div>
                </HeaderTemplate>
     <ContentTemplate>
    <%--<h2 class="section-header p-2 text-center">Student Information</h2>--%>
    <div id="student_information_section" class="row">
        <div class="col-12">
            <div class="row">
                <div class="col-md-1 col-sm-2 d-flex justify-content-end align-items-center text-right">
                    <telerik:RadLabel ID="rlname" runat="server" Font-Bold="true" Text="First Name:"></telerik:RadLabel>
                </div>
                <div class="col-md-2 col-sm-4">
                    <asp:TextBox runat="server" ID="txtFirstName" CssClass="form-control" placeholder="Enter First Name (Required)" Width="100%" MaxLength="50" BackColor="#ffffe0" TabIndex="1"></asp:TextBox>
                    <asp:HiddenField ID="hfFirstName" runat="server" ClientIDMode="Static" />
                    <asp:RequiredFieldValidator ID="rfvFirstName" runat="server" Display="Dynamic" ValidationGroup="StudentInformation" ControlToValidate="txtFirstName" ErrorMessage="* Required" ForeColor="Red" Font-Size="X-Small"></asp:RequiredFieldValidator>
                </div>
                <div class="col-md-1 col-sm-2 d-flex justify-content-end align-items-center text-right">
                    <telerik:RadLabel ID="rlID" runat="server" Font-Bold="true" Text="ID #:"></telerik:RadLabel>
                </div>
                <div class="col-md-2 col-sm-4">
                    <asp:TextBox runat="server" ID="txtID" CssClass="form-control" placeholder="Enter ID" Width="100%" MaxLength="50" BackColor="#ffffe0" TabIndex="4" onkeyup="validateInput(this);"></asp:TextBox>
                    <asp:Label ID="lblErrorID" runat="server" Text="Registered ID" ForeColor="Red" Font-Size="X-Small" Visible="false"></asp:Label>
                    <asp:HiddenField ID="hfidn" runat="server" ClientIDMode="Static" />
                    <%--<asp:RequiredFieldValidator ID="rfvID" runat="server" Display="Dynamic" ControlToValidate="txtID" ValidationGroup="StudentInformation" ErrorMessage="* Required" ForeColor="Red" Font-Size="X-Small"></asp:RequiredFieldValidator>--%>
                </div>
                <div class="col-md-1 col-sm-2 d-flex justify-content-end  align-items-center text-right">
                    <telerik:RadLabel ID="rlCPLType" runat="server" Font-Bold="true" Text="CPL Type:"></telerik:RadLabel>
                </div>
                <div class="col-md-2 col-sm-4">
                    <asp:SqlDataSource ID="sqlCPLType" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT ID, CONCAT(CPLTypeDescription, ' (', CPLTypeCode, ')') AS CPLTypeDescription, CPLTypeCode FROM   dbo.CPLType where Active = 1 order by SortOrder"></asp:SqlDataSource>
                    <telerik:RadComboBox ID="ddlCPLType" DataSourceID="sqlCPLType" DataTextField="CPLTypeDescription" DataValueField="ID" runat="server" Width="100%" BackColor="#ffffe0" CheckBoxes="true" TabIndex="6">
                    </telerik:RadComboBox>
                </div>
                <div class="col-md-1 col-sm-2 d-flex justify-content-end align-items-center text-right">
                    <telerik:RadLabel ID="rllProgram" runat="server" Font-Bold="true" Text="Program of Study:"></telerik:RadLabel>
                </div>
                <div class="col-md-2 col-sm-4">
                    <asp:SqlDataSource ID="sqlPrograms" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select program_id, program + ' - ' + cast(coalesce(tblLookupDegreeType.short_degree,'') as varchar(50))  + ' - ' + cast(coalesce(description,'') as varchar(50)) as program from Program_IssuedForm LEFT join tblLookupDegreeType ON Program_IssuedForm.degree_id = tblLookupDegreeType.degree_id where Program_IssuedForm.college_id=@CollegeId and Program_IssuedForm.status = 0 order by program">
                        <SelectParameters>
                            <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeId" Type="Int32" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <telerik:RadComboBox ID="ddlProgram" DataSourceID="sqlPrograms" DataTextField="program" DataValueField="program_id" runat="server" Width="100%" BackColor="#ffffe0" CheckBoxes="true" TabIndex="8" Filter="Contains">
                    </telerik:RadComboBox>
                </div>
            </div>
            <div class="row">
                <div class="col-md-1 col-sm-2 d-flex justify-content-end align-items-center text-right">
                    <telerik:RadLabel ID="rlLastName" runat="server" Font-Bold="true" Text="Last Name:"></telerik:RadLabel>
                </div>
                <div class="col-md-2 col-sm-4">
                    <asp:TextBox runat="server" ID="txtLastName" CssClass="form-control" placeholder="Enter Last Name (Required)" Width="100%" MaxLength="50" BackColor="#ffffe0" TabIndex="2"></asp:TextBox>
                    <asp:HiddenField ID="hfLastName" runat="server" ClientIDMode="Static" />
                    <asp:RequiredFieldValidator ID="rfvLastName" runat="server" Display="Dynamic" ControlToValidate="txtLastName" ValidationGroup="StudentInformation" ErrorMessage="* Required" ForeColor="Red" Font-Size="X-Small"></asp:RequiredFieldValidator>
                </div>
                <div class="col-md-1 col-sm-2 d-flex justify-content-end align-items-center text-right">
                    <telerik:RadLabel ID="rlPhone" runat="server" Font-Bold="true" Text="Phone:"></telerik:RadLabel>
                </div>
                <div class="col-md-2 col-sm-4">
                    <asp:TextBox runat="server" ID="txtPhone" CssClass="form-control" placeholder="Enter phone" Width="100%" MaxLength="50" BackColor="#ffffe0" TabIndex="5"></asp:TextBox>
                </div>
                <div class="col-md-1 col-sm-2 d-flex justify-content-end align-items-center text-right">
                    <telerik:RadLabel ID="RadLabel1" runat="server" Font-Bold="true" Text="Learning Mode:"></telerik:RadLabel>                    
                </div>
                <div class="col-md-2 col-sm-4">
                    <asp:SqlDataSource ID="sqlModelLearning" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [CPLModeofLearning] WHERE Active = 1 ORDER BY SortOrder"></asp:SqlDataSource>
                    <telerik:RadComboBox ID="rcbModelLearning" DataSourceID="sqlModelLearning" CssClass="mb-3" DataTextField="CPLModeofLearningDescription" DataValueField="id" runat="server" Width="100%" DefaultMessage="" DropDownAutoWidth="Enabled" EmptyMessage="Select a Model of Learning" CheckBoxes="true" BackColor="#ffffe0">
                        <Items>
                            <telerik:RadComboBoxItem Text="" Value="" />
                        </Items>
                    </telerik:RadComboBox>   
                </div>
                <div class="col-md-1 col-sm-2 d-flex justify-content-end  align-items-center text-right">
                    <telerik:RadLabel ID="rlGoals" runat="server" Font-Bold="true" Text="Program Goals:"></telerik:RadLabel>
                </div>
                <div class="col-md-2 col-sm-4">
                    <telerik:RadComboBox ID="ddlGoals" runat="server" Width="100%" BackColor="#ffffe0" CheckBoxes="true" TabIndex="9">
                        <Items>
                            <telerik:RadComboBoxItem Text="Local AA/AS" Value="0" />
                            <telerik:RadComboBoxItem Text="ADT" Value="1" />
                            <telerik:RadComboBoxItem Text="CSU" Value="2" />
                            <telerik:RadComboBoxItem Text="UC" Value="3" />
                            <telerik:RadComboBoxItem Text="Certificate" Value="4" />
                            <telerik:RadComboBoxItem Text="Private" Value="5" />
                            <telerik:RadComboBoxItem Text="Career Advancement" Value="6" />
                            <telerik:RadComboBoxItem Text="Other" Value="7" />
                        </Items>
                    </telerik:RadComboBox>
                </div>
            </div>
            <div class="row">
                
                <div class="col-md-1 col-sm-2 d-flex justify-content-end align-items-center text-right">
                    <telerik:RadLabel ID="rlEmail" runat="server" Font-Bold="true" Text="Email:"></telerik:RadLabel>
                </div>
                <div class="col-md-2 col-sm-4">
                    <asp:TextBox runat="server" ID="txtEmail" CssClass="form-control" placeholder="Enter email" Width="100%" MaxLength="300" BackColor="#ffffe0" TabIndex="3"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="revEmail" runat="server" Display="Dynamic" ControlToValidate="txtEmail" ErrorMessage="Invalid Email Format" ForeColor="Red" Font-Size="X-Small" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ValidationGroup="StudentInformation"></asp:RegularExpressionValidator>
                    <%--<asp:RequiredFieldValidator ID="rfvEmail" runat="server" Display="Dynamic" ControlToValidate="txtEmail" ValidationGroup="StudentInformation" ErrorMessage="* Required" ForeColor="Red" Font-Size="X-Small"></asp:RequiredFieldValidator>--%>
                    <asp:Label ID="lblerrorEmail" runat="server" Text="Registered Email" ForeColor="Red" Font-Size="X-Small" Visible="false"></asp:Label>
                    <asp:HiddenField ID="hfEmail" runat="server" ClientIDMode="Static" />
                </div>

                <%--Catalog Year--%>
                <div class="col-md-1 col-sm-2 d-flex justify-content-end align-items-center text-right">
                    <telerik:RadLabel ID="rlCatalogYear" runat="server" Font-Bold="true" Text="Catalog Year:"></telerik:RadLabel>
                </div>
                <div class="col-md-2 col-sm-4">
                    <asp:SqlDataSource ID="sqlCatalogYear" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [LookupCatalogYear]"></asp:SqlDataSource>
                    <telerik:RadDropDownList ID="ddlCatalogYear" DataSourceID="sqlCatalogYear" DataTextField="CatalogYear" DataValueField="ID" runat="server" Width="100%" DefaultMessage="Select Year" BackColor="#ffffe0" TabIndex="7" AppendDataBoundItems="true"> 
                    </telerik:RadDropDownList>
                </div>

                <div class="col-md-1 col-sm-2 d-flex justify-content-end align-items-center text-right">
                    <telerik:RadLabel ID="rlBranch" runat="server" Font-Bold="true" Text="Branch:"></telerik:RadLabel>
                </div>
                <div class="col-md-2 col-sm-4">
                    <asp:SqlDataSource ID="sqlBranch" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [LookupService]"></asp:SqlDataSource>
                    <telerik:RadDropDownList ID="ddlBranch" DataSourceID="sqlBranch" DataTextField="Description" DataValueField="id" runat="server" Width="100%" DefaultMessage="Select Branch" BackColor="#ffffe0" TabIndex="7" AppendDataBoundItems="true" OnClientItemSelected="ddlBranch_OnClientItemSelected">
                    </telerik:RadDropDownList>                                     
                </div>
                <div class="col-md-1 col-sm-2 d-flex justify-content-end align-items-center text-right">
                    <telerik:RadLabel ID="rlTransfer" runat="server" Font-Bold="true" Text="Transfer Destination:"></telerik:RadLabel>
                </div>
                <div class="col-md-2 col-sm-4">
                    <asp:TextBox runat="server" ID="rtbTransferDestination" CssClass="form-control" placeholder="" Width="100%" MaxLength="150" BackColor="#ffffe0" TabIndex="10"></asp:TextBox>
                </div>
            </div>
            <div class="row">
                   <div class="col-md-1 col-sm-2 d-flex justify-content-end align-items-center text-right">
                       <telerik:RadLabel ID="RadLabel2" runat="server" Font-Bold="true" Text="Is Test Student:"></telerik:RadLabel>
                   </div>
                <div class="col-md-2 col-sm-4">
                    <telerik:RadSwitch ID="rsToggleTestStudent" runat="server" Checked="false" AutoPostBack="false">
                        <ToggleStates>
                            <ToggleStateOn Text="ON" />
                            <ToggleStateOff Text="OFF" />
                        </ToggleStates>
                    </telerik:RadSwitch>
                </div>
            </div>
            <%--                 <div class="row">
                    <div class="col-6 d-flex justify-content-end align-items-center">
                        <telerik:RadLabel ID="rlMidleName" runat="server" Font-Bold="true" Text="Middle Name:"></telerik:RadLabel>
                    </div>
                    <div class="col-6">
                        <asp:TextBox runat="server" ID="txtMiddleName" CssClass="form-control" placeholder="Enter Middle Name" Width="100%" MaxLength="50" BackColor="#ffffe0" TabIndex="2"></asp:TextBox>
                        <asp:HiddenField ID="hfMiddleName" runat="server" ClientIDMode="Static" />
                    </div>
                    <div class="col-6 d-flex justify-content-end align-items-center">
                        <telerik:RadLabel ID="rlOrigin" runat="server" Font-Bold="true" Text="Origin:"></telerik:RadLabel>
                    </div>
                    <div class="col-6">
                        <asp:SqlDataSource ID="sqlOrigin" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [VeteranOrigin]"></asp:SqlDataSource>
                        <telerik:RadDropDownList ID="ddlOrigin" DataSourceID="sqlOrigin" DataTextField="Description" DataValueField="id" runat="server" Width="100%" DefaultMessage="Select Origin" BackColor="#ffffe0" TabIndex="7" OnClientSelectedIndexChanged="OnClientSelectedIndexChanged" AppendDataBoundItems="true">
                            <Items>
                                <telerik:DropDownListItem Text="" Value="" />
                            </Items>
                        </telerik:RadDropDownList>
                    </div>
                </div> --%>
            <%-- <div class="row">
                    <div class="col-6 d-flex  d-flex justify-content-end  align-items-center">
                        <asp:SqlDataSource ID="sqlEducationalBenefits" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [EducationalBenefits]"></asp:SqlDataSource>
                        <telerik:RadLabel ID="rlBenefits" runat="server" Font-Bold="true" Text="Educational Benefits:"></telerik:RadLabel>
                    </div>
                    <div class="col-6">
                        <telerik:RadComboBox ID="rcbEducationalBenefits" DataSourceID="sqlEducationalBenefits" DataTextField="description" DataValueField="id" runat="server" BackColor="#ffffe0" Width="100%" DefaultMessage="Select Educational Benefits" DropDownAutoWidth="Enabled" OnClientSelectedIndexChanged="OnClientSelectedIndexChanged" AppendDataBoundItems="true">
                            <Items>
                                <telerik:RadComboBoxItem Text="" Value="" />
                            </Items>
                        </telerik:RadComboBox>
                    </div>
                    <div class="col-6 d-flex justify-content-end  align-items-center">
                        <telerik:RadLabel ID="rllProgram" runat="server" Font-Bold="true" Text="Program of Study:"></telerik:RadLabel>
                    </div>
                    <div class="col-6 d-flex justify-content-end">
                        <telerik:RadLabel ID="RadLabel3" runat="server" Font-Bold="true" Text="CPL Status:"></telerik:RadLabel>
                    </div>
                    <div class="col-6">
                        <asp:SqlDataSource ID="sqlCPLStatus" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [CPLStatus] ORDER BY RowOrder"></asp:SqlDataSource>
                        <telerik:RadDropDownList ID="rddlCPLStatus" DataSourceID="sqlCPLStatus" DataTextField="Description" DataValueField="ID" runat="server" Width="100%" DefaultMessage="Select Status" BackColor="#ffffe0" TabIndex="7" OnClientSelectedIndexChanged="OnClientSelectedIndexChanged" AppendDataBoundItems="true">
                            <Items>
                                <telerik:DropDownListItem Text="Select Status" Value="" />
                            </Items>
                        </telerik:RadDropDownList>
                    </div>
                </div> --%>
            <%-- <div style="padding-left: 20%;">
                    <telerik:RadLabel ID="rlReason" runat="server" Font-Bold="true" Text="Reason for visit:" Visible="false"></telerik:RadLabel>
                    <br />
                    <telerik:RadLabel ID="rlCheckApply" runat="server" Text="(Check all apply)" Font-Size="X-Small" Visible="false"></telerik:RadLabel>
                    <br />
                    <telerik:RadCheckBoxList runat="server" ID="ckblReason" AutoPostBack="false" Width="100%" CssClass="listCheck" TabIndex="8" Visible="false">
                        <ClientEvents OnSelectedIndexChanged="selectedIndexChanged" />
                        <Items>
                            <telerik:ButtonListItem Text="Counseling Appointment" Value="0" />
                            <telerik:ButtonListItem Text="General Inquiry" Value="1" />
                            <telerik:ButtonListItem Text="VA Statement of Responsibility" Value="2" />
                            <telerik:ButtonListItem Text="Educational Benefits Inquiry" Value="3" />
                            <telerik:ButtonListItem Text="Military Articulation Platform" Value="4" />
                            <telerik:ButtonListItem Text="Health Services" Value="5" />
                            <telerik:ButtonListItem Text="Tutoring" Value="6" />
                            <telerik:ButtonListItem Text="School Supplies/Materials" Value="7" />
                            <telerik:ButtonListItem Text="Computer/Printer" Value="8" />
                            <telerik:ButtonListItem Text="Homework/Study" Value="9" />
                            <telerik:ButtonListItem Text="Recreation" Value="10" />
                            <telerik:ButtonListItem Text="Others:" Value="11" />
                        </Items>
                    </telerik:RadCheckBoxList>

                </div>

                <telerik:RadTextBox ID="txtOtherDescription" runat="server" ClientIDMode="Static" MaxLength="200" Enabled="false"></telerik:RadTextBox>
            </div> --%>
        </div>
    </div>
    
    <!-- STUDENT INFORMATION -->

    
    <!-- UPLOAD DOCUMENTS NOTES AND NOTIFICATIONS -->
    <asp:Panel ID="pnlStudentDocuments" runat="server">
        <div class="row">
            <div class="col-xl-4 col-md-6 col-sm-12">
                <h3 class="m-2"><b>Documents (JST, Ed Plan, Cert, Portfolio, Etc.) :</b></h3>
                <div class="student-box">
                    <div class="RadListView">
                        <asp:SqlDataSource ID="sqlDocument" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT id, filename, ISNULL(VeteranDocuments.DocumentTypeID, 0) AS 'DocumentTypeID', DocumentTypes.DocumentTypeDescription, CASE WHEN VeteranDocuments.FileName IS NULL THEN '' ELSE RIGHT(VeteranDocuments.FileName, CHARINDEX('.', REVERSE(VeteranDocuments.FileName)) - 1) END AS FileExtension, CASE WHEN (VeteranDocuments.DocumentTypeID not in (1,9)) OR (IsRedacted = '0' AND VeteranDocuments.DocumentTypeID IN (1,9)) THEN 'shield' ELSE CASE WHEN (IsBlank = '1' AND VeteranDocuments.DocumentTypeID = 9) THEN 'file circle' ELSE 'shield check' END END AS Icon FROM VeteranDocuments left join DocumentTypes on DocumentTypes.DocumentTypeID = VeteranDocuments.DocumentTypeID where VeteranID = @veteranID and VeteranID <> 0 and VeteranID IS NOT NULL" SelectCommandType="Text">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="veteranid" Type="Int32" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                        <asp:SqlDataSource ID="sqlDocumentType" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT [documenttypeid],[documenttypeDescription] FROM [dbo].[DocumentTypes]" SelectCommandType="Text"></asp:SqlDataSource>
                        <asp:HiddenField ID="hDocumentIDDelete" runat="server" />
                        <telerik:RadListView ID="rlvDocuments" DataSourceID="sqlDocument" runat="server" RenderMode="Lightweight" DataKeyNames="id" AllowPaging="false" OnItemDataBound="rlvDocuments_ItemDataBound">
                            <ItemTemplate>
                                <fieldset class="fieldset itemFieldset">
                                    <div class="row">
                                        <div class="col-xxl-1 col-xl-1 col-lg-1 col-md-1 col-sm-1" style="display:contents;">
                                            <i class="<%# ((string)Eval("Icon").ToString().Trim() == "shield") ? "fa-regular fa-shield" : ((string)Eval("Icon").ToString().Trim() == "shield check") ? "fa-regular fa-shield-check" : "fa-solid fa-file-circle-exclamation"%>" aria-hidden="true" style="<%#((string)Eval("Icon").ToString().Trim() == "shield") || ((string)Eval("Icon").ToString().Trim() == "file circle") ? "color:black;font-size: 1.5em;" : "color:green;font-size: 1.5em;"%>" title="<%#((string)Eval("Icon").ToString().Trim() == "shield") ? "Unredacted" : ((string)Eval("Icon").ToString().Trim() == "shield check") ? "Redacted" : "No additional education is listed on the JST."%>"></i>
                                        </div>
                                        <div class="col-xxl-5 col-xl-11 col-lg-11 col-md-11 col-sm-11">
                                            <span style="font-size: 1em;"><%# Eval("filename") %></span>
                                        </div>
                                        <div class="col-xxl-3 col-xl-6 col-lg-6 col-md-6 col-sm-6">
                                            <div class="col-1 text-center" style="display:contents;">
                                                <asp:LinkButton ID="btnDownload" runat="server" ToolTip="Download/View file" OnClientClick=<%# Eval("id","javascript:window.open('/modules/popups/ConfirmDownload.aspx?ID={0}');return false;") %>> <i class="fa fa-download" aria-hidden="true" style="font-size: 1.5em; color:black"></i></asp:LinkButton>
                                                &nbsp;
                                            </div>
                                            <div class="col-1 text-center" style="display:contents;">
                                                <asp:LinkButton ID="btnDownload2" runat="server" ToolTip="Download/View file"><i class="fa fa-eye" id="iconEye" runat="server" aria-hidden="true" style="font-size: 1.7em; color: black"></i></asp:LinkButton>
                                                &nbsp;
                                            </div>
                                            <div class="col-sm-1 text-center" style="display:contents;">
                                                <asp:LinkButton ID="btnDelete" runat="server" ToolTip="Delete file" OnClientClick="javascript:if(!confirm('Are you sure you want to remove this file ?')){return false;}" OnClick="btnDelete_Click" CommandArgument='<%# Eval("id") %>'><i class="fa fa-trash" aria-hidden="true" style="font-size: 1.5em; color:black"></i></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-xxl-3 col-xl-6 col-lg-6 col-md-6 col-sm-6">
                                            <telerik:RadDropDownList ID="ddlDocumenttype" DataSourceID="sqlDocumentType" DataTextField="documenttypeDescription" DataValueField="documenttypeid" runat="server" Width="100%" BackColor="#ffffe0" OnSelectedIndexChanged="ddlDocumenttype_SelectedIndexChanged" AutoPostBack="true"  DefaultMessage='<%#Bind("id") %>' 
                                                AppendDataBoundItems="true" SelectedValue='<%#Bind("DocumentTypeID") %>' >
                                                <Items>
                                                    <telerik:DropDownListItem Text="" Value="0" />
                                                </Items>
                                            </telerik:RadDropDownList>
                                        </div>        
                                        <asp:HiddenField ID="DocumentID" runat="server" Value='<%# Eval("id") %>' />
                                    </div>
                                </fieldset>
                            </ItemTemplate>
                        </telerik:RadListView>
                    </div>
                    <telerik:RadButton ID="btnUpload" runat="server" Text="Upload" CssClass="btn" BackColor="#203864" ForeColor="White" BorderStyle="Solid" AutoPostBack="false" BorderColor="White" OnClientClicked="OpenWnd" />
                </div>
            </div>
            <div class="col-xl-4 col-md-6 col-sm-6">
                <h3 class="m-2"><b>Note Concerning Student Plan :</b></h3>
                <div class="student-box">
                    <telerik:RadTextBox RenderMode="Lightweight" runat="server" ID="txtNotes" Width="100%" Height="200px" TextMode="MultiLine" Resize="None" EmptyMessage="Example: Student requested appeal the decision to set the credit recommendation for 3 Hours Communication, which was listed as Not Applicable. Student is seeking course credit." ValidateRequestMode="Disabled"></telerik:RadTextBox><br />
                </div>
            </div>
            <div class="col-xl-4 col-md-6 col-sm-6">
                <h3 class="m-2"><b>Notifications :</b></h3>
                <div class="student-box">
                    <asp:SqlDataSource ID="sqlNofication" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetVeteranNotifications" SelectCommandType="StoredProcedure">
                        <SelectParameters>
                            <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="collegeid" Type="Int32" />
                            <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="veteranid" Type="Int32" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <telerik:RadListView ID="rlvNotifications" DataSourceID="sqlNofication" runat="server" RenderMode="Lightweight" DataKeyNames="Description" AllowPaging="false">
                        <ItemTemplate>
                            <fieldset class="fieldset itemFieldset">
                                <span style="padding-left: 30px; font-size: 13px;"><i class="fa fa-exclamation-triangle" aria-hidden="true" style="color: #ffef33"></i> <%# Eval("Description") %> </span>
                            </fieldset>
                        </ItemTemplate>
                    </telerik:RadListView>
                </div>
            </div>
        </div>
    </asp:Panel>
    <!-- UPLOAD DOCUMENTS NOTES AND NOTIFICATIONS -->

    <div class="row" style="margin-bottom: 10px !important;">
        <div class="col-1 text-left">
            <b>Opt Out</b>
            <telerik:RadSwitch runat="server" ID="rsbOptOut" Checked="false" AutoPostBack="true" OnCheckedChanged="rsbOptOut_CheckedChanged">
            </telerik:RadSwitch>
        </div>
        <!-- SAVE STUDENT -->
        <div class="col-3 text-right" style="margin-left: auto; text-align: right;">
                <telerik:RadButton ID="btnNewStudent" runat="server" Text="Save" CssClass="btn" Width="200px" OnClick="btnNewStudent_Click" ValidationGroup="StudentInformation" BackColor="#203864" ForeColor="White" BorderStyle="Solid" AutoPostBack="true" BorderColor="White" ClientIDMode="Static" />
                <asp:Button ID="btnUpdateGrid" runat="server" Text="Save" CssClass="btnHiden" OnClick="btnUpdateGrid_Click" AutoPostBack="true" ClientIDMode="Static" />
        </div>
        <!-- SAVE STUDENT -->
    </div>
    <!-- SAVE STUDENT -->
     </ContentTemplate>
     </telerik:RadPanelItem>
     </Items>
   </telerik:RadPanelBar>

    <!-- STUDENT SUMMARY -->
    <asp:Panel ID="pnlStudentSummary" runat="server" Visible="false">
    <h2 class="section-header p-2 text-center">Student Status</h2>
        <div class="row">
            <div class="col-2">
            </div>
            <div class="col-8">
                <div class="row">
                    <div class="col-3  d-flex justify-content-end">
                        <telerik:RadLabel ID="rlName2" runat="server" Font-Bold="true" Text="Name:"></telerik:RadLabel>
                    </div>
                    <div class="col-3">
                        <asp:TextBox runat="server" ID="txtName" CssClass="form-control" Text="" Width="100%" ReadOnly="true"></asp:TextBox>
                    </div>
                    <div class="col-3 d-flex justify-content-end">
                        <telerik:RadLabel ID="rlFinancial" runat="server" Font-Bold="true" Text="Financial Aid:"></telerik:RadLabel>
                    </div>
                    <div class="col-3">
                        <asp:DropDownList ID="ddlFinancial" runat="server" CssClass="form-control" Width="100%">
                            <asp:ListItem Value="0" Text="Incomplete" Selected="True" />
                            <asp:ListItem Value="1" Text="Completed" />
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="row">
                    <div class="col-3 d-flex justify-content-end">
                        <telerik:RadLabel ID="rlConseling" runat="server" Font-Bold="true" Text="Counseling Appt:"></telerik:RadLabel>
                    </div>
                    <div class="col-3">
                        <asp:DropDownList ID="ddlConseling" runat="server" CssClass="form-control" BackColor="#ffffe0" Width="100%">
                            <asp:ListItem Value="0" Text="Incomplete" Selected="True" />
                            <asp:ListItem Value="1" Text="Completed" />
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="row">
                    <div class="col-3 d-flex justify-content-end">
                        <telerik:RadLabel ID="rlOrientation" runat="server" Font-Bold="true" Text="Orientation:"></telerik:RadLabel>
                    </div>
                    <div class="col-3">
                        <asp:DropDownList ID="ddlOrientation" runat="server" CssClass="form-control" BackColor="#ffffe0" Width="100%">
                            <asp:ListItem Value="0" Text="Incomplete" Selected="True" />
                            <asp:ListItem Value="1" Text="Completed" />
                        </asp:DropDownList>
                    </div>

                </div>
                <div class="row">
                    <div class="col-3 d-flex justify-content-end">
                        <telerik:RadLabel ID="rlAssessment" runat="server" Font-Bold="true" Text="Assessment:"></telerik:RadLabel>
                    </div>
                    <div class="col-3">
                        <asp:DropDownList ID="ddlAssessment" runat="server" CssClass="form-control" BackColor="#ffffe0" Width="100%">
                            <asp:ListItem Value="0" Text="Incomplete" Selected="True" />
                            <asp:ListItem Value="1" Text="Completed" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-3 d-flex justify-content-end">
                        <telerik:RadLabel ID="rlJST2" runat="server" Font-Bold="true" Text="JST:"></telerik:RadLabel>
                    </div>
                    <div class="col-3">
                        <asp:DropDownList ID="ddlJST" runat="server" CssClass="form-control" Width="100%" Enabled="false">
                            <asp:ListItem Value="0" Text="Unsubmitted" Selected="True" />
                            <asp:ListItem Value="1" Text="Submitted" />
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="row">
                    <div class="col-3 d-flex justify-content-end">
                        <telerik:RadLabel ID="rlDD" runat="server" Font-Bold="true" Text="DD-214:"></telerik:RadLabel>
                    </div>
                    <div class="col-3">
                        <asp:DropDownList ID="ddlDD214" runat="server" CssClass="form-control" Width="100%" Enabled="false">
                            <asp:ListItem Value="0" Text="Unsubmitted" Selected="True" />
                            <asp:ListItem Value="1" Text="Submitted" />
                        </asp:DropDownList>
                    </div>
                </div>
            </div>
            <div class="col-2">
            </div>
        </div>

    </asp:Panel>
    <!-- STUDENT SUMMARY -->

    <!-- Eligible Credits -->
    <asp:Panel ID="pnlMilitaryCredits" runat="server">
        <telerik:RadNotification ID="rnElegibleCredits" runat="server" Position="Center" Width="400px" Height="200px"></telerik:RadNotification>
        <asp:SqlDataSource ID="sqlCourses" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT CIF.outline_id, CONCAT(S.subject,' ', CIF.course_number, ' - ', CIF.course_title) CourseDescription FROM Course_IssuedForm CIF JOIN tblSubjects S ON CIF.subject_id = S.subject_id WHERE CIF.status = 0 AND CIF.college_id = @CollegeId ORDER BY S.subject, CIF.course_number"
            SelectCommandType="Text">
            <SelectParameters>
                <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeId" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="sqlMilitaryCredits" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetEligibleCredits" SelectCommandType="StoredProcedure">
            <SelectParameters>
                <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeId" Type="Int32" />
                <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="VeteranId" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <h2 class="section-header p-2 text-center">Eligible Credits</h2>
        <asp:HiddenField ID="hfRowColor" runat="server" />
        <asp:HiddenField ID="hfAceID" runat="server" />
																		
        <p id="pInstructions" class="p-2" runat="server">Below are the credits for which the student is eligible. Some may already be articulated. For those that need an articulation click on action and choose the appropriate  option. </p>

        <div style="display:flex;align-items:start;justify-content:space-evenly;margin-bottom:20px;" id="divLegend" runat="server">
            <div style="padding:0px 15px;"><i class="fa fa-question-circle" aria-hidden="true" style="font-size: 2em;color:red;"></i></div>
            <div>Articulation not yet initiated<br /> with the credit<br /> recommendation.</div>
            <div style="padding:0px 5px;">
                <div><i class="fa-solid fa-not-equal" aria-hidden="true" style="font-size: 2em;color:orange;"></i></div>
            </div>
            <div>This credit recommendation was parsed from the JST. It is<br /> not an exact match to what is extracted from ACE Military<br /> Guide. Character misalignment. Must manually add the credit<br /> recommendation and set this one to NA.</div>
            <div style="padding:0px 15px;"><i class="fa-solid fa-not-equal" aria-hidden="true" style="font-size: 2em;color:red;"></i></div>
            <div>The exhibit ID/source are showing a different CPL type(s)<br /> and Learning mode(s) than what the student has <br />assigned. Please hover over this icon to see which <br />type (s)/mode(s) need to be added.</div>
            <div style="padding:0px 15px;"><i class="fa fa-exclamation-triangle" aria-hidden="true" style="font-size: 2em;color:yellow;text-shadow:1px;"></i></div>
            <div>Articulation pending action.</div>
            <div style="padding:0px 15px;">
                <span style="color: gray; font-size: 1.5em;"><strong>NA</strong></span>
            </div>
            <div>Not applicable to the <br />student's education plan.</div>
            <div style="padding:0px 15px;"><i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2em;color:green;"></i></div>
            <div>Articulation <br />implemented.</div>
        </div>
        <telerik:RadGrid ID="rgMilitaryCredits" runat="server" CellSpacing="-1" DataSourceID="sqlMilitaryCredits" Width="100%" AllowAutomaticUpdates="true" AllowSorting="true" ShowFooter="true" OnItemDataBound="rgMilitaryCredits_ItemDataBound" OnItemCommand="rgMilitaryCredits_ItemCommand" HeaderStyle-BorderColor="#CFD8DC" HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" OnPreRender="rgMilitaryCredits_OnPreRender" OnSortCommand="rgMilitaryCredits_SortCommand">        
            <GroupingSettings CaseSensitive="false" />
            <ClientSettings Resizing-AllowColumnResize="true" Resizing-ResizeGridOnColumnResize="true">
                <Scrolling AllowScroll="True" UseStaticHeaders="True" ScrollHeight=""/>
            </ClientSettings>
            <MasterTableView AutoGenerateColumns="False" DataSourceID="sqlMilitaryCredits" CommandItemDisplay="Top" PageSize="50" NoMasterRecordsText="No records to display" EnableNoRecordsTemplate="true" ShowHeadersWhenNoRecords="true" Column="false" AllowPaging="true" AlternateRowColor=true AlternatingItemStyle-BackColor="#CFD8DC" AllowMultiColumnSorting="true" PagerStyle-EnableAllOptionInPagerComboBox="true">
                <CommandItemTemplate>

                    <div class="commandItems commandItemsEligibleCredits">
                        <div class="row">
                            <div class="col-11 d-flex flex-wrap" style="float:left; row-gap: 10px;">
                                <telerik:RadButton runat="server" ID="btnViewCPLPlan" CommandName="ViewCPLPlan" Text="VIEW CPL PLAN"  ToolTip="" Font-Bold="true">
                                </telerik:RadButton>
                                <telerik:RadButton runat="server" ID="btnViewJST" CommandName="ViewJST" Text="VIEW JST" ToolTip=""  Font-Bold="true">
                                </telerik:RadButton>
                                <telerik:RadButton runat="server" ID="btnExhibitACE" CommandName="ExhibitACE" Text="ADD/REMOVE ACE CREDIT RECOMMENDATION" ToolTip=""  Font-Bold="true">
                                </telerik:RadButton>
                                <telerik:RadButton runat="server" ID="btnExhibitCPL" CommandName="ExhibitCPL" Text="ADD/REMOVE MAP EXHIBIT" ToolTip=""  Font-Bold="true">
                                </telerik:RadButton>
                                <telerik:RadButton runat="server" ID="btnNewExhibit" CommandName="NewExhibit" Text="CREATE NEW MAP EXHIBIT" ToolTip=""  Font-Bold="true">
                                </telerik:RadButton>
                            </div>
                            <div class="col-1" style="float:right;">
                                <telerik:RadButton runat="server" ID="btnRefresh" CommandName="Refresh" Text="REFRESH" ToolTip="">
                                </telerik:RadButton>
                            </div>
                        </div>
                    </div>
                </CommandItemTemplate>
                <NoRecordsTemplate>
                    <p>No records to display</p>
                </NoRecordsTemplate>
                <Columns>
                    <telerik:GridBoundColumn DataField="id" UniqueName="id" Display="false">
                    </telerik:GridBoundColumn>
                    
                    <telerik:GridBoundColumn DataField="VeteranCreditRecommendationID" UniqueName="VeteranCreditRecommendationID" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn UniqueName="Actions" HeaderText="ACTION" HeaderStyle-Width="120px" AllowFiltering="false" EnableHeaderContextMenu="false" Exportable="false" HeaderStyle-Font-Bold="true" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadDropDownList ID="ddlAction" runat="server" AppendDataBoundItems="true" Width="100%" AutoPostBack="True" OnSelectedIndexChanged="ddlAction_SelectedIndexChanged" CausesValidation="true" ValidationGroup="StudentInformation" DropDownAutoWidth="Enabled">
                                <Items>
                                    <telerik:DropDownListItem Text="ACTION" Value="0" />
                                    <telerik:DropDownListItem Text="Apply Credit" Value="1" />
                                    <telerik:DropDownListItem Text="Articulate as Course" Value="2" />
                                    <telerik:DropDownListItem Text="Articulate as Area" Value="3" />
                                    <telerik:DropDownListItem Text="Articulate as Elective" Value="4" />
                                    <telerik:DropDownListItem Text="Undo Elective" Value="5" />
                                    <telerik:DropDownListItem Text="Not Applicable (NA) Selected CR" Value="6" />
                                    <telerik:DropDownListItem Text="View Details" Value="7" />
                                    <telerik:DropDownListItem Text="Add/Edit Notes" Value="8" />
                                    <telerik:DropDownListItem Text="Make Applicable" Value="9" />
                                    <telerik:DropDownListItem Text="Exclude Articulated Courses" Value="11" />
                                    <telerik:DropDownListItem Text="Combine CRs" Value="12" />
                                    <telerik:DropDownListItem Text="Not Applicable (NA)" Value="13" />
                                    <telerik:DropDownListItem Text="Default Credit Not Applicable (NA)" Value="14" />
                                    <telerik:DropDownListItem Text="Undo NA - Default Credit" Value="15" />
  <%--                              <telerik:DropDownListItem Text="Adjust Credit Recomendation" Value="10" />--%>
                                </Items>
                            </telerik:RadDropDownList>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                     <telerik:GridBoundColumn UniqueName="CourseType" DataField="CourseType" SortExpression="CourseType" HeaderText="TYPE" AllowFiltering="False" HeaderStyle-Font-Bold="true" HeaderStyle-Width="120px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn UniqueName="RoleName" DataField="RoleName" SortExpression="RoleName" HeaderText="STATUS" AllowFiltering="False" HeaderStyle-Width="120px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn UniqueName="NonCredCollegeArticulation" DataField="NonCredCollegeArticulation" SortExpression="NonCredCollegeArticulation" HeaderText="ARTICULATING COLLEGES" AllowFiltering="False" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" HeaderStyle-Width="150px">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn UniqueName="NonCredCourseName" DataField="NonCredCourseName" SortExpression="NonCredCourseName" HeaderText="COLLEGE COURSE" AllowFiltering="False" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" HeaderStyle-Width="150px">
                    </telerik:GridBoundColumn>
                    <telerik:GridNumericColumn UniqueName="NonCredArticulatedUnits" DataField="NonCredArticulatedUnits" SortExpression="NonCredArticulatedUnits" HeaderText="HIGHEST POTENTIAL CREDITS" AllowFiltering="False" HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true" FilterControlWidth="60px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"  DataType="System.Double" DataFormatString="{0:###,##0.0}" EmptyDataText="" ReadOnly="true">
                    </telerik:GridNumericColumn>
                    <telerik:GridBoundColumn UniqueName="Criteria" DataField="Criteria" SortExpression="Criteria" HeaderText="CREDIT RECOMMENDATIONS (Units)" AllowFiltering="False" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px"  Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn UniqueName="CriteriaList" DataField="CriteriaList" SortExpression="CriteriaList" HeaderText="CREDIT RECOMMENDATIONS (Units)" AllowFiltering="False" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" HeaderStyle-Width="250px">
                    </telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn UniqueName="SelectedCreditRecommendation" HeaderText="Credit Recommendation" HeaderStyle-Font-Bold="true" HeaderStyle-Width="360px" AllowFiltering="true" EnableHeaderContextMenu="false" HeaderTooltip="All Credit Recommendations for an exhibit are grouped in rows." DataField="Criteria" SortExpression="Criteria" Display="false">
                        <ItemTemplate>
                            <telerik:RadTextBox ID="rtbCreditRecommendation" Width="100%" runat="server" Wrap="true" Text='<%# Bind("Criteria")%>' RenderMode="Lightweight"></telerik:RadTextBox>
                            <telerik:RadLabel CssClass="credit-recommendation" ID="rlCreditRecommendations" runat="server" Text='<%# Bind("Criteria")%>'></telerik:RadLabel>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn UniqueName="Course" DataField="Course" SortExpression="Course" HeaderText="COLLEGE COURSE" AllowFiltering="False" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" HeaderStyle-Width="200px" >
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn SortExpression="ExhibitTitle" HeaderText="EXHIBIT TITLE" DataField="ExhibitTitle"  UniqueName="ExhibitTitle" AllowFiltering="False" HeaderStyle-Width="200px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn SortExpression="ExhibitTitle" HeaderText="AceExhibit" DataField="AceExhibit"  UniqueName="AceExhibit" AllowFiltering="False" HeaderStyle-Width="200px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn UniqueName="ExhibitLink" SortExpression="AceExhibit" HeaderText="EXHIBIT" AllowFiltering="False" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" HeaderStyle-Width="150px">
                        <ItemTemplate>
                            <%--<asp:HyperLink NavigateUrl="javascript:showExhibitInfo();" runat="server" ID="hlExhibit" Text="" Font-Underline="true"></asp:HyperLink>--%>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    
                   

                   <telerik:GridBoundColumn UniqueName="Source" DataField="Source" SortExpression="Source" HeaderText="SOURCE" AllowFiltering="False" HeaderStyle-Font-Bold="true" HeaderStyle-Width="120px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn UniqueName="Level" DataField="Level" HeaderText="LEVEL" AllowFiltering="false" HeaderStyle-Width="70px" EnableHeaderContextMenu="false" HeaderStyle-Font-Bold="true" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" Display="false">
                    </telerik:GridBoundColumn>
                


                    <telerik:GridNumericColumn UniqueName="EligibleCredits" DataField="EligibleCredits" SortExpression="EligibleCredits" HeaderText="POTENTIAL CREDITS" AllowFiltering="False" HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true" FilterControlWidth="40px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" Aggregate="Sum" DecimalDigits="2" FooterAggregateFormatString="POTENTIAL CREDITS {0:###,##0.00}" FooterStyle-HorizontalAlign="Center" DataType="System.Double" DataFormatString="{0:###,##0.00}" EmptyDataText="" ReadOnly="true" HeaderTooltip="Available Value">
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn UniqueName="CreditsInReview" DataField="CreditsInReview" SortExpression="CreditsInReview" HeaderText="CREDITS IN REVIEW" AllowFiltering="False" HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true" FilterControlWidth="40px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" Aggregate="Sum" DecimalDigits="2" FooterAggregateFormatString="CREDITS IN REVIEW {0:###,##0.00}" FooterStyle-HorizontalAlign="Center" DataType="System.Double" DataFormatString="{0:###,##0.00}" EmptyDataText="" ReadOnly="true" HeaderTooltip="Available Value">
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn UniqueName="Units" DataField="Units" SortExpression="Units" HeaderText="APPLIED CREDITS" AllowFiltering="False" HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true" FilterControlWidth="40px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" Aggregate="Sum" DecimalDigits="2" FooterAggregateFormatString="APPLIED CREDITS {0:###,##0.00}" FooterStyle-HorizontalAlign="Center" DataType="System.Double" DataFormatString="{0:###,##0.00}" EmptyDataText="" ReadOnly="true" HeaderTooltip="Unit Value will be shown once either the Articulation or Elective has been created">
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn UniqueName="Transcribed" DataField="Transcribed" SortExpression="Transcribed" HeaderText="TRANSCRIBED CREDITS" AllowFiltering="False" HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true" FilterControlWidth="40px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" Aggregate="Sum" DecimalDigits="2" FooterAggregateFormatString="TRANSCRIBED CREDITS {0:###,##0.00}" FooterStyle-HorizontalAlign="Center" DataType="System.Double" DataFormatString="{0:###,##0.00}" EmptyDataText="" ReadOnly="true" HeaderTooltip="Unit Value will be shown once either the Articulation or Elective has been created">
                    </telerik:GridNumericColumn>
                    <telerik:GridTemplateColumn UniqueName="Notes" DataField="Notes" SortExpression="Notes" HeaderText="NOTES" AllowFiltering="False" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" HeaderStyle-HorizontalAlign="Center" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px">
                        <ItemTemplate>																					  				 
                            <div id="divNotes" class="tooltip-element" title='<%# DataBinder.Eval(Container, "DataItem.Notes")%>' >
                                <i class='fa fa-commenting fa-lg'></i>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="CplPlanStatus" SortExpression="CplPlanStatusOrder" HeaderText="CPL PLAN STATUS" AllowFiltering="False" AllowSorting="True" HeaderStyle-Width="80px" HeaderStyle-Font-Bold="true" HeaderStyle-HorizontalAlign="Center" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" ItemStyle-HorizontalAlign="Center" 
                        HeaderTooltip="Sorts articulations by their status: Implemented → In Progress → NA → Not Started. A second click reverses the order. A third click resets.">
                        <ItemTemplate>
                            <div id="divImplementation" runat="server" style="color: green">
                                <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2em;" title="Applied to CPL Plan"></i>
                            </div>
                            <div id="divOther" runat="server" style="color: #ffef33" title="In Process">
                                <i class="fa fa-exclamation-triangle" aria-hidden="true" style="font-size: 2em;"></i>
                            </div>
                            <div id="divNull" runat="server" style="color: red" title="Needs Action">
                                <i class="fa fa-question-circle" aria-hidden="true" style="font-size: 2em;"></i>
                            </div>
                            <div id="divNA" runat="server" style="color: gray; font-size: 1.5em;" title="Not Applicable">
                                <span><strong>NA</strong></span>
                            </div>
                            <div id="divExhibitMismatch" runat="server" style="color: red;">
                                <asp:Label ID="lblExhibitLevelExhibitMismatch" runat="server">
                                    <i class="fa-solid fa-not-equal" aria-hidden="true" style="font-size: 2em;"></i>
                                </asp:Label>
                                <telerik:RadToolTip RenderMode="Lightweight" ID="exhibitLevelExhibitMismatchTooltip" runat="server" 
                                    TargetControlID="lblExhibitLevelExhibitMismatch" RelativeTo="Element" 
                                    Position="MiddleLeft" RenderInPageRoot="true" ShowEvent="OnMouseOver" 
                                    HideEvent="LeaveTargetAndToolTip" AutoCloseDelay="0">
                                </telerik:RadToolTip>
                            </div>
                            <div id="divNoCriteriaID" runat="server" style="color: orange;">
                                <asp:Label ID="lblNoCriteriaID" runat="server">
                                    <i class="fa-solid fa-not-equal" aria-hidden="true" style="font-size: 2em;"></i>
                                </asp:Label>
                                <telerik:RadToolTip RenderMode="Lightweight" ID="rttNoCriteriaID" runat="server" 
                                    TargetControlID="lblNoCriteriaID" RelativeTo="Element" 
                                    Position="MiddleLeft" RenderInPageRoot="true" ShowEvent="OnMouseOver"
                                    HideEvent="LeaveTargetAndToolTip" AutoCloseDelay="0" 
                                    Text="The JST credit recommendation does not match the ACE credit recommendation. To articulate please manually add the ACE ID and credit recommendation or contact support.">
                                </telerik:RadToolTip>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn UniqueName="DNA" DataField="DNA" SortExpression="DNA" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn UniqueName="JSTOrder" DataField="JSTOrder" SortExpression="JSTOrder" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="ExistOtherColleges" UniqueName="ExistOtherColleges" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Elective" UniqueName="Elective" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="VeteranEligibleID" UniqueName="VeteranEligibleID" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="AceExhibitID" UniqueName="AceExhibitID" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="outline_id" EmptyDataText="" UniqueName="outline_id" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="AceID" UniqueName="AceID" Display="false" EmptyDataText="">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="TeamRevd" UniqueName="TeamRevd" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="StartDate" UniqueName="StartDate" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="EndDate" UniqueName="EndDate" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Title" UniqueName="Title" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="StageOrder" UniqueName="StageOrder" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="AceType" UniqueName="ArticulationType" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="AceType" UniqueName="EntityType" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="CourseType" UniqueName="CourseType" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Criteria2" UniqueName="Criteria2" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="CriteriaID" UniqueName="CriteriaID" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="IsRepeat" UniqueName="IsRepeat" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="CPLType" UniqueName="CPLType" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="LearningMode" UniqueName="LearningMode" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="InvalidCriteriaID" UniqueName="InvalidCriteriaID" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="CreditRecommendationNormalized" UniqueName="CreditRecommendationNormalized" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="VeteranCreditRecommendationIDList" UniqueName="VeteranCreditRecommendationIDList" Display="false">
                    </telerik:GridBoundColumn>
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>
        <br />
        <h2 class="mb-2" style="display:none">Applied Credits</h2>
        <asp:SqlDataSource ID="sqlSelected" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT DISTINCT a.ExhibitID, EC.id, ec.ArticulationID, ae.AceID, ae.TeamRevd, ae.AceType as EntityType, ae.StartDate, ae.EndDate, ec.outline_id, ae.Title,  CASE WHEN EC.DefaultAreaEGlobalCreditID IS NULL THEN Concat(ae.AceID , ' ' , ae.Title) ELSE 'Military Training' END AS AceExhibit, CASE WHEN [subject] IN('CSU GE','IGETC') THEN  course_title ELSE Concat([subject] , '-' , course_number , ' ' , course_title) END Course, CASE WHEN EC.DefaultAreaEGlobalCreditID IS NULL or EC.DefaultAreaEGlobalCreditID = 0  THEN CASE WHEN C.CourseType = 1 THEN cast(u.unit as float) ELSE (SELECT TOP 1 CASE WHEN ISNUMERIC( SUBSTRING(Criteria, 1, 1) ) = 1 THEN SUBSTRING(Criteria,PATINDEX('%[0-9]%', Criteria), (CASE WHEN PATINDEX('%[^0-9]%', STUFF(Criteria, 1, (PATINDEX('%[0-9]%', Criteria) - 1), '')) = 0 THEN LEN(Criteria) ELSE (PATINDEX('%[^0-9]%', STUFF(Criteria, 1, (PATINDEX('%[0-9]%', Criteria) - 1), ''))) - 1 END ) ) ELSE 0 END FROM ArticulationCriteria WHERE ArticulationID = A.ArticulationID AND ArticulationType = A.ArticulationType ) END ELSE cast(DAGU.unit as float) END  Units, case when ec.ArticulationID <> 0 then STUFF((SELECT distinct ',' + Criteria FROM ArticulationCriteria ac join Articulation art ON ac.ArticulationID = art.ArticulationID and ac.ArticulationType =art.ArticulationType where art.AceID = a.AceID AND art.TeamRevd = a.TeamRevd AND art.outline_id = a.outline_id  FOR XML PATH('') ), 1, 1, '') else ec.criteria end  Criteria , CASE WHEN (EC.DefaultAreaEGlobalCreditID IS NULL) THEN aes.ShortDescription ELSE 'DD-214/JST' END as 'Source' , case when ec.outline_id <> 0 then STUFF((SELECT distinct ',' + Criteria FROM ArticulationCriteria ac join Articulation art ON ac.ArticulationID = art.ArticulationID and ac.ArticulationType =art.ArticulationType where art.AceID = a.AceID AND art.TeamRevd = a.TeamRevd AND art.outline_id = a.outline_id  FOR XML PATH('') ), 1, 1, '') else ec.Criteria end SelectedCriteria, EC.DefaultAreaEGlobalCreditID FROM ElegibleCredits EC LEFT OUTER JOIN Articulation as a on EC.ArticulationID = a.id  LEFT OUTER JOIN Course_IssuedForm as c on c.outline_id = EC.outline_id  LEFT OUTER JOIN tblSubjects as s on s.subject_id = c.subject_id   LEFT OUTER JOIN tblLookupUnits u on c.unit_id = u.unit_id LEFT OUTER JOIN ACEExhibit ae on EC.AceExhibitID = AE.ID left outer join ACEExhibitSource aes on ae.SourceID = aes.Id LEFT OUTER JOIN DefaultAreaEGlobalCredit DAG ON EC.DefaultAreaEGlobalCreditID = DAG.ID LEFT OUTER JOIN tblLookupUnits DAGU ON DAG.Min_Unit_id = DAGU.unit_id WHERE EC.veteranid = @VeteranID order by EC.DefaultAreaEGlobalCreditID"
            SelectCommandType="Text">
            <SelectParameters>
                <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="VeteranId" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <telerik:RadGrid ID="rgSelected" runat="server" CellSpacing="-1" DataSourceID="sqlSelected" Width="100%" AllowAutomaticUpdates="true" PageSize="50" AllowSorting="true" MasterTableView-AllowMultiColumnSorting="true" ShowFooter="true" EnableLinqExpressions="false" AllowFilteringByColumn="false" AllowMultiRowSelection="true" OnItemCommand="rgSelected_ItemCommand" OnItemDataBound="rgSelected_ItemDataBound" Visible="false">
            <GroupingSettings CaseSensitive="false" />
            <ClientSettings>
                <Selecting AllowRowSelect="true" />
                <ClientEvents OnRowDblClick="RowDblClick"></ClientEvents>
            </ClientSettings>
            <MasterTableView AutoGenerateColumns="False" DataSourceID="sqlSelected" CommandItemDisplay="Top" PageSize="20" CommandItemSettings-ShowAddNewRecordButton="false" NoMasterRecordsText="No records to display" EnableNoRecordsTemplate="true" ShowHeadersWhenNoRecords="true" AllowFilteringByColumn="false" CommandItemSettings-ShowExportToExcelButton="true" AllowPaging="true" CommandItemSettings-ExportToExcelText="Export to Excel" EditFormSettings-EditColumn-Resizable="true">
                <CommandItemTemplate>
                    <div class="commandItems">
                        <telerik:RadButton runat="server" ID="RadButton1" ButtonType="StandardButton" Text="Delete" CommandName="Delete" ToolTip="Delete selected articulation(s)">
                            <ContentTemplate>
                                <i class='fa fa-trash'></i><span>Delete selected articulations</span>
                            </ContentTemplate>
                            <ConfirmSettings ConfirmText="Are you sure you want to Delete the selected articulations?" />
                        </telerik:RadButton>
                    </div>
                </CommandItemTemplate>
                <NoRecordsTemplate>
                    <p>No records to display</p>
                </NoRecordsTemplate>
                <Columns>
                    <telerik:GridClientSelectColumn UniqueName="selectCheckbox" HeaderStyle-Width="30px"></telerik:GridClientSelectColumn>
                    <telerik:GridTemplateColumn UniqueName="TemplateColumn" HeaderStyle-Width="190px" AllowFiltering="false" EnableHeaderContextMenu="false" Exportable="false" HeaderText="Action" HeaderStyle-Font-Bold="true" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <div class="d-flex align-items-center justify-content-center"></div>
                            <asp:LinkButton runat="server" ToolTip="Delete Articulation" CommandName="DeleteRow" ID="btnDeleteA" Text='' CssClass="btn btn-link m-2" Width="60px">
                                <p><i class="fa fa-trash" aria-hidden="true"></i></p>
                                <p>Delete</p>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="id" UniqueName="id" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="ExhibitID" UniqueName="ExhibitID" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="DefaultAreaEGlobalCreditID" UniqueName="DefaultAreaEGlobalCreditID" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="AceID" UniqueName="AceID" Display="false" EmptyDataText="">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="ArticulationID" UniqueName="ArticulationID" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="TeamRevd" UniqueName="TeamRevd" DataFormatString="{0:MM/dd/yyyy}" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="StartDate" UniqueName="StartDate" Display="false" DataFormatString="{0:MM/dd/yyyy}">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="EndDate" UniqueName="EndDate" Display="false" DataFormatString="{0:MM/dd/yyyy}">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Title" UniqueName="Title" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="EntityType" UniqueName="EntityType" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn SortExpression="AceExhibit" HeaderText="Exhibit" DataField="AceExhibit" UniqueName="AceExhibit" AllowFiltering="False" HeaderStyle-Width="240px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn UniqueName="ExhibitLink" HeaderText="Exhibit" SortExpression="Title" HeaderStyle-Width="200px" HeaderStyle-Font-Bold="true">
                        <ItemTemplate>
                            <asp:HyperLink NavigateUrl="javascript:showExhibitInfo();" runat="server" ID="HyperLink1" Text="" Font-Underline="true"></asp:HyperLink>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn SortExpression="Source" HeaderText="Exhibit Source" DataField="Source" UniqueName="Source" AllowFiltering="False" HeaderStyle-Width="50px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn SortExpression="Course" HeaderText="College Course" DataField="Course" UniqueName="Course" AllowFiltering="False" HeaderStyle-Width="200px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn SortExpression="Criteria" HeaderText="Credit Recommendations" DataField="Criteria" UniqueName="Criteria" AllowFiltering="False" HeaderStyle-Width="300px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px">
                    </telerik:GridBoundColumn>
                    <telerik:GridNumericColumn SortExpression="Units" HeaderText="Units" DataField="Units" UniqueName="Units" AllowFiltering="False" HeaderStyle-Width="80px" HeaderStyle-Font-Bold="true" FilterControlWidth="40px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" Aggregate="Sum" DecimalDigits="1" FooterAggregateFormatString="Total :{0:### ##0.0}" DataType="System.Double" DataFormatString="{0:### ##0.0}">
                    </telerik:GridNumericColumn>
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>
        <br />
    </asp:Panel>
    <!-- Eligible Credits -->
    <div class="row" style="display:none">
        <div class="col-12">
            <br />
            <h2 class="mb-2">Notes / Comments</h2>
            <telerik:RadEditor runat="server" ID="reNotes" ContentAreaMode="Div" NewLineMode="Br" EditModes="Design" Height="150px" Width="100%" RenderMode="Lightweight">
                <Tools>
                    <telerik:EditorToolGroup Tag="Formatting">
                        <telerik:EditorTool Name="Bold" />
                    </telerik:EditorToolGroup>
                </Tools>
                <Content>
                </Content>
                <TrackChangesSettings CanAcceptTrackChanges="False" />
            </telerik:RadEditor>
        </div>
    </div>
    <script>
        function cleanAlabel() {
            document.addEventListener("DOMContentLoaded", function () {
                const elementsWithTabindex = document.querySelectorAll('[tabindex="0"], [tabindex="-1"], [tabindex="1"]');
                const elements = Array.from(elementsWithTabindex);
                const links = document.querySelectorAll('a');
                const tdElements = document.querySelectorAll("td");
                const labels = document.querySelectorAll('.k-switch-label-on');

                elements.forEach((el, index) => {
                    el.removeAttribute('tabindex');
                });

                console.log("cleaaALabel");


                links.forEach((link, index) => {
                    const icon = link.querySelector('i');
                    const textVisible = link.textContent.trim();

                    if (icon && textVisible === "") {
                        const span = document.createElement('span');
                        span.textContent = ``;
                        span.style.color = 'blue';
                        icon.after(span);
                    } else if (!icon && textVisible === "") {
                        const span = document.createElement('span');
                        span.textContent = ``;
                        span.style.color = 'blue';
                        span.style.fontSize = '12px';
                        span.style.backgroundColor = '#FFFFFF';
                        link.appendChild(span);
                    }
                });

                tdElements.forEach(td => {
                    const text = td.textContent.toUpperCase();
                    if (
                        text.includes("POTENTIAL CREDITS") ||
                        text.includes("CREDITS IN REVIEW") ||
                        text.includes("APPLIED CREDITS") ||
                        text.includes("TRANSCRIBED CREDITS")
                    ) {
                        td.style.color = "#000000";
                        td.style.backgroundColor = "#FFFFFF";
                        td.style.fontWeight = "bold";
                    }
                });

                labels.forEach(label => {
                    label.style.color = '#000000';
                    label.style.backgroundColor = '#FFFFFF';
                    label.style.opacity = '1';
                    label.style.fontSize = '14px';
                });

            });
        }
    </script>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
    <style type="text/css">
    .urlStyle {
         color: red !important; 
    }

    .urlStyle2 {
      margin-left: -2px !important; 
      border: 1px solid #CFD8DC !important; 
    }
    </style>
    <style>
    .unit-stepper {  
        display: flex;
        align-items: center;
        border: 1px solid #ccc;
        border-radius: 4px;
        padding: 2px 6px;
        background-color: #fff;
        width: fit-content;
        margin-left: 12px;
    }

    .unit-stepper input {
        border: none;
        text-align: left;
        width: 62px;
        font-weight: 500;
        font-size: 14px;
        outline: none;
        background-color: transparent;
    }

    .unit-stepper button {
        border: none;
        background: none;
        font-size: 20px;
        padding: 0 10px;
        color: #444;
        cursor: pointer;
    }

    .unit-stepper button:hover {
        color: #000;			 
    }

    .unit-range-note {
        font-size: 10px;
        color: #888;
        margin-left: 318px;
        width: 240px;
        text-align: left;
        align-self: center;
        margin-top: 3px;
    }
</style>
    <style type="text/css">
     .toast-top-cancel {
        background: #f8d7da;           
        color: #721c24;                 
        padding: 18px 24px !important;
        font-size: 16px;
        font-weight: 500;
        border-radius: 8px;  
        box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
        border-left: 5px solid #dc3545;
        display: flex;
        align-items: center;
        gap: 10px;
        font-family: sans-serif;

        max-width: 300px;
        width: fit-content;
        position: fixed;
        top: 20px;
        right: 20px;
        z-index: 9999;
    }
    .toast-top-success {
       background: #d4edda;         
       color: #155724;                
       padding: 18px 24px !important;
       font-size: 16px;
       font-weight: 500;
       border-radius: 0px !important;   
       box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
       border-left: 5px solid #28a745;   
       display: flex;
       align-items: center;
       gap: 10px;
       font-family: sans-serif;

       max-width: 300px;
       width: fit-content;
       position: fixed;
       top: 20px;
       right: 20px;
       z-index: 9999;
    }
    .urlStyle {
         color: red !important; 
    }
    </style>
    <script type="text/jscript" src="https://cdn.jsdelivr.net/npm/toastify-js"></script>
    <script type="text/javascript">

        // #1253 - warn user if there are unsaved changes before leaving the page
        window.onbeforeunload = function () {
            if ($('#hfHasChanges').val() === '0') {
                return null;
            }

            // all tested browsers (chrome, edge, firefox) show a default message instead of the message below. Not sure if others may show this message.
            var confirmationMessage = 'This page has unsaved changes. If you leave before saving, your changes will be lost.';

            return confirmationMessage;
        };

        /* OPEN POPUP */
        function OpenWnd() {
            var wnd = $find("<%= modalUpload.ClientID %>");
            wnd.show();
        }

        /* ddlDocumenttype */
        function OnClientDropDownOpening(sender, eventArgs) {
            eventArgs.set_cancel(true);
        }

        /* STUDENT INFORMATION */
        function confirmCallbackFn(arg) {
            if (arg) //the user clicked OK
            {
                //__doPostBack("<%=btnNewStudent.UniqueID %>", "");
            } else {
                // 05/59/2024 - ls - tested this when making an unrelated change (#1253), it is not working, the hidden field value remains 1 on postback.
                $("#hfExistVeteran").val("");
            }
        }

        function onRequestStart(sender, args) {
            if (args.get_eventTarget().indexOf("rbExport") >= 0) {
                args.set_enableAjax(false);
                document.forms[0].target = "_blank";
            }
        }

        function callBackFn(arg) {
            //alert(arg);
        }

        /* UPDALOAD DOCUMENTS */
        function OnClientSelectedFileIndexChanged(sender, eventArgs) {
            $('#htypeDocto').val(eventArgs.get_item().get_value());
        }

        function OnClientAdded(sender, args) {
            $telerik.$(args.get_row()).find(".ruFileInput").attr("accept", sender.get_allowedFileExtensions());
        }

        function OnClientFileUploaded(sender, args) {
            $('#btnUploadFire').trigger('click');
        }
        function validationFailed(radAsyncUpload, args) {
            var $row = $(args.get_row());
            var erorMessage = getErrorMessage(radAsyncUpload, args);
            var span = createError(erorMessage);
            $row.addClass("ruError");
            $row.addClass("ruWrap");
            $row.append("<br/>");
            $row.append(span);
        }
        function getErrorMessage(sender, args) {
            var fileExtention = args.get_fileName().substring(args.get_fileName().lastIndexOf('.') + 1, args.get_fileName().length);
            if (args.get_fileName().lastIndexOf('.') != -1) {//this checks if the extension is correct
                if (sender.get_allowedFileExtensions().indexOf(fileExtention) == -1) {
                    return ("This file type is not supported.");
                }
            }
            else {
                return ("not correct extension.");
            }
        }

        function createError(erorMessage) {
            var input = '<span class="ruErrorMessage">' + erorMessage + ' </span>';
            return input;
        }

        function ShowConfirm() {
            var wnd = $find("<%= modalConfirm.ClientID %>");
            wnd.show();
        }
        function CancelModalNA() {
            var wnd = $find("<%= modalNA.ClientID %>");
            wnd.hide();
            refreshGrid();
        }
        function CancelModalConfirm() {
            var wnd = $find("<%= modalConfirm.ClientID %>");
            wnd.hide();
            refreshGrid();
        }
        function ShowConfirmApplicable() {
            var wnd = $find("<%= modalConfirmApplicable.ClientID %>");
            wnd.show();
        }
        function CancelModalApplicable() {
            var wnd = $find("<%= modalApplicable.ClientID %>");
            wnd.hide();
            refreshGrid();
        }
        function CancelModalConfirmApplicable() {
            var wnd = $find("<%= modalConfirmApplicable.ClientID %>");
            wnd.hide();
            refreshGrid();
        }
        function CancelModalConfirmReverseElective() {
            var wnd = $find("<%= modalConfirmReverseElective.ClientID %>");
            wnd.hide();
            refreshGrid();
        }
        function CancelModalElectiveUnits() {
            var wnd = $find("<%= modalElectiveUnits.ClientID %>");
            wnd.hide();
            refreshGrid();
        }
        function ShowConfirmDeletedExhibits(id, criteriaID) {
            $('#hfDeleteId').val(id);
            $('#hfDeleteCriteriaId').val(criteriaID);
            var wnd = $find("<%= modalConfirmDeletedExhibits.ClientID %>");
             wnd.show();
        }
        function CancelModalConfirmExhibit() {
            var wnd = $find("<%= modalConfirmDeletedExhibits.ClientID %>");
            wnd.hide();
            refreshGrid();
        }
        function CancelModalDuplicate() {
            var wnd = $find("<%= modalRepeatRecords.ClientID %>");
            wnd.close();
        }
        function buttonClick() {
            var grid = $find("<%= rgAdjustCreditsRecomendation.ClientID %>");
            var masterTableView = grid.get_masterTableView();
            var ids = '';

            masterTableView.get_dataItems().forEach(function (row) {
                var chk = row.findElement("chkBoolean");
                if (chk.checked) {
                    var cell = row.get_cell('Id');
                    var cellValue = cell.innerText;
                    ids = ids + cellValue + ',';
                }
            });

            $('#hfIDCreditRecomendationsAdjust').val(ids);

            $('#btnAdjustCredit').click();
        }
        function OnClientCloseHandler(sender, args) {
            sessionStorage.removeItem('selectedItems');
            $('#btnUpdateGrid').trigger('click');
        }
        function OnClientCloseExclude(sender, args) {
            var radGrid = $find("<%= rgMilitaryCredits.ClientID %>");
            radGrid.get_masterTableView().rebind();
        }
        function onClientCloseDuplicateStudentPopup(sender, args) {
            window.close();
        }

        function refreshGrid() {
            var radGrid = $find("<%= rgMilitaryCredits.ClientID %>");
            radGrid.get_masterTableView().rebind();
        }
        $(document).ready(function () {
            // hides icon if note is empty
            $('.tooltip-element').each(function () {
                var title = $(this).attr('title');

                if (!title) {
                    $(this).find('i').hide();
                }
            });

            $('.tooltip-element').hover(function () {
                var title = $(this).attr('title');

                if (!title) return;

                $(this).data('tooltipText', title).removeAttr('title');
                $('<div class="custom-tooltip"></div>')
                    .text(title)
                    .appendTo('body')
                    .fadeIn('slow');
            }, function () {
                $(this).attr('title', $(this).data('tooltipText'));
                $('.custom-tooltip').remove();
            }).mousemove(function (e) {
                var tooltipWidth = $('.custom-tooltip').outerWidth();
                var tooltipHeight = $('.custom-tooltip').outerHeight();
                var leftPos = e.pageX - tooltipWidth - 10; // Adjust for tooltip width and desired offset
                var topPos = e.pageY - tooltipHeight - 10; // Adjust for tooltip height and desired offset

                // Ensure tooltip does not go off-screen
                leftPos = leftPos < 0 ? 10 : leftPos;
                topPos = topPos < 0 ? 10 : topPos;

                $('.custom-tooltip').css({
                    top: topPos,
                    left: leftPos
                });
            });

            // #1253 - track changes to the form to auto-save student (initial load)
            $('#student_information_section :input').change(function () {
                $('#hfHasChanges').val('1');
            });
            // #1253 - track changes to the form to auto-save student (after postback)
            var requestManager = Sys.WebForms.PageRequestManager.getInstance();
            requestManager.add_endRequest(function () {
                $('#student_information_section :input').change(function () {
                    $('#hfHasChanges').val('1');
                    // hide message when the user makes changes so it will show again next time it is auto-saved
                    $('#<%=lblAutoSaveInfo.ClientID%>').hide();
                });
            })
        });

        // #1253 - changes to rad drop-down lists need to be handled separately from the other inputs because internally they don't use an input field, they just pure html.
        function ddlBranch_OnClientItemSelected(sender, args) {
            $('#hfHasChanges').val('1');
        }

        function ShowConfirmDeleteMAPExhibits(id) {
            $('#hfDeleteId').val(id);
            var wnd = $find("<%= modalConfirmDeleteMAPExhibits.ClientID %>");
            wnd.show();
        }
        function CancelModalConfirmMAPExhibit() {
            var wnd = $find("<%= modalConfirmDeleteMAPExhibits.ClientID %>");
            wnd.hide();
            refreshGrid();
        }

        function validateRadTextBox(sender, args) {
            var courseType = document.getElementById('hfCourseType').value;
            var radLabel = document.getElementById('<%= radLabelMessage.ClientID %>');
            var modal = $find('<%= modalElectiveUnits.ClientID %>'); 
            // Checks if RadTextBox is empty
            
              
        }

        function refreshPage(sender, args) {
            window.location.reload(true);
            args.set_cancel(true);
        }

        function closeModalSaveNotification(sender, args) {
            $('#rnNotifications').modal('hide');
        }

        function onEntryAdded(sender, eventArgs) {
            var entry = eventArgs.get_entry();
            var value = entry.get_text(); // Assuming you want to manipulate the text. Use get_value() if you need to manipulate the value instead.

            // Regular expression to match <div> tags and their contents
            var regex = /<div[^>]*>(.*?)<\/div>/g;

            // Replace all occurrences of <div> tags and their contents with an empty string
            var newValue = value.replace(regex, '');


            // Update the entry's text. Use set_value(newValue) if you need to update the value instead.
            entry.set_text(newValue);
        }

        function CancelModalDefaultAreaCreditNotApplicable() {
            var wnd = $find("<%= modalDefaultAreaCreditNotApplicable.ClientID %>");
            wnd.hide();
            refreshGrid();
        }
        function CancelModalReverseDefaultAreaCreditNotApplicable() 
        {
            var wnd = $find("<%= modalReverseDefaultAreaCreditNotApplicable.ClientID %>");
            wnd.hide();
            refreshGrid();
        }
        function refreshPageManuallyAdded(sender, args) {
            window.onbeforeunload = null;
            var hiddenFieldValue = document.getElementById('encrypVeteranID').value;
            var currentUrl = new URL(window.location.href);
            var searchParams = new URLSearchParams(currentUrl.search);

            searchParams.set('VeteranID', hiddenFieldValue);
            currentUrl.search = searchParams.toString();

            window.location.href = currentUrl.toString();
            if (args && typeof args.set_cancel === 'function') {
                args.set_cancel(true);
            }
        }
        function CancelModalConfirmCPLDoc() {
            var wnd = $find("<%= modalConfirmCPLDoc.ClientID %>");
             wnd.close();
        }

        function CancelModalConfirmUpdating() {
            var wnd = $find("<%= modalDuplicateUpdating.ClientID %>");
             wnd.close();
         }

        // #1253 - show error if there are any client validation errors on the page; if there are none, the rest of the validation will be performed server-side
        function cvStudentInformation_ClientValidate(source, args) {
            if (Page_IsValid) {
                args.IsValid = true;
            }
            else {
                // need to individually check validators that can have client-side errors, because if the custom validator is displayed, it will return that the page is invalid and disable the save button
                // If more validators that could have client-side errors are added in the future, need to add them here.
                if ($('#<%=rfvFirstName.ClientID%>').is(':hidden') && $('#<%=rfvLastName.ClientID%>').is(':hidden') && $('#<%=revEmail.ClientID%>').is(':hidden')) {
                    args.IsValid = true;
                }
                else {
                    args.IsValid = false;
                }
            }
        }

        function onPopupShow() {
            var checkbox = document.getElementById('<%= confirmCheckbox.ClientID %>');
            var uploadButton = $find('<%= rauDocuments.ClientID %>');
            checkbox.checked = false; // Ensure checkbox is unchecked by default
            uploadButton.set_enabled(false); // Disable upload button by default

            checkbox.addEventListener('change', function () {
                uploadButton.set_enabled(checkbox.checked);
            });
        }

        function ConfirmDuplicateRecs(JSTOrder) {
            $('#hfJSTOrder').val(JSTOrder);
            $('#btnDoRepeatItemNA').trigger('click');
        }

        function rbDuplicateRecsCheckedChanged(sender, args) {
            if (args.get_checked() == true) {
                let radioButton = sender.get_element();

                $('#hfAceID2').val(radioButton.getAttribute('data-aceid'));
                $('#hfCriteria').val(radioButton.getAttribute('data-criteria'));
                $('#hfTeamRevd').val(radioButton.getAttribute('data-teamrevd'));
                $('#hfJSTOrder').val(radioButton.getAttribute('data-jstorder'));

                let currentRow = $telerik.$(radioButton).closest('tr')[0];

                if (currentRow) {
                    let table = $telerik.$(currentRow).closest('table')[0];

                    if (table && table.control) {
                        let masterTable = table.control;
                        masterTable.selectItem(currentRow)
                    }
                }
            }
            $find('btnConfirmDuplicate').set_enabled(true);
        }

        function OnRepeatRecsRowSelecting(sender, args) {

            if (args.get_domEvent().type && args.get_domEvent().type == "click") {
                args.set_cancel(true);
            }
            $find('btnConfirmDuplicate').set_enabled(true);
        }

        function OnRepeatRecsRowDeselecting(sender, args) {

            if (args.get_domEvent().type && args.get_domEvent().type == "click") {
                args.set_cancel(true);
            } else {
                let radioButton = $telerik.findControl(args.get_gridDataItem().get_cell("rbColumnDuplicateRecs"), "rbDuplicateRec");
                radioButton.set_checked(false);
            }
            $find('btnConfirmDuplicate').set_enabled(true);
        }

        function updateNotesCharCountLbl(event) {
            var notesTextArea = document.getElementById('<%= txtNotes2.ClientID %>');
            var notesCharCountLbl = document.getElementById('<%= lblModalNotesCharCount.ClientID %>');
            var remainingChars = notesTextArea.maxLength - notesTextArea.value.length;
            notesCharCountLbl.innerText = remainingChars + "/" + notesTextArea.maxLength + " Characters Remain";
        }

       function openPopupWindow(url) {
            var oWnd = $find("<%= modalViewFile.ClientID %>");
            oWnd.setUrl(url);
            oWnd.show();
        }

        function onClientCloseHandler(oWnd, args) {
            var oWnd = document.getElementById('<%= modalViewFile.ClientID %>');
            oWnd.close();
        }
        function convertToCamelCase(inputElement) {
            
        }

        function validateInput(inputElement) {
            inputElement.value = inputElement.value.replace(/[^a-zA-Z0-9 ]/g, '');
        }

        //CPLPROCESS CODE===============================================================

        function openCPLWindow(veteranIDStep, CompletedStep, processValidateColumn) {

            sessionStorage.setItem('CPLProcessAction', 'False');
            var processValidate = processValidateColumn == "1" ? "True" : "False";
            if (processValidate == "False") {
                var oWnd = $find("<%= modalCPLProcess.ClientID %>");
                oWnd.setSize(600, 550);
                oWnd.setUrl("../popups/CheckCPLProcessWorkFlow.aspx?veteranIDStep=" + veteranIDStep + "&CompletedStep=" + CompletedStep + "&processValidateColumn=" + processValidate);
                oWnd.show();
                return false;
            } else {
                switch (CompletedStep) {
                    case "CPLDoc":
                        document.getElementById('btnCPLDoc').click();
                        break;
                    case "EdPlan":
                        document.getElementById('btnEdPlan').click();
                        break;
                    case "Analysis":
                        document.getElementById('btnAnalysis').click();
                        break;
                    case "Applied":
                        document.getElementById('btnApplied').click();
                        break;
                    case "Counselor":
                        document.getElementById('btnCounselor').click();
                        break;
                    case "Student":
                        document.getElementById('btnStudent').click();
                        break;
                }

                const duration = 3000;
                setTimeout(() => {
                    showCancelToast();
                }, duration);
            }
        }

        function createToast(icon, message) {
            const container = document.createElement("div");

            const iconEl = document.createElement("span");
            iconEl.textContent = icon;
            iconEl.style.fontSize = "20px";

            const textEl = document.createElement("span");
            textEl.textContent = message;

            container.appendChild(iconEl);
            container.appendChild(textEl);
            return container;
        }
    
        function onModalClose(sender, args) {
            document.getElementById('<%= btnHiddenPostback.ClientID %>').click();
            const CPLProcessAction = sessionStorage.getItem('CPLProcessAction');
            if (CPLProcessAction == "True") {
                setTimeout(() => {
                    showSuccessToast();
                }, 2000);
            }
        }


        function showCancelToast() {
            const duration = 3000;
            Toastify({
                node: createToast("❌", "Canceled confirmation."),
                duration: duration,
                gravity: "top",
                position: "right",
                className: "toast-top-cancel"

            }).showToast();
        }

        function showSuccessToast() {
            const duration = 3000;
            Toastify({
                node: createToast("✅", "Successfully confirmed!"),
                duration: duration,
                gravity: "top",
                position: "right",
                className: "toast-top-success"
            }).showToast();
        }

        function showSuccessToast_Process() {
            setTimeout(() => {
                showSuccessToast();
            }, 1000);
        }

        function showCancelToast_Process() {
            setTimeout(() => {
                showCancelToast();
            }, 1000);
        }

        function centerModalAndShowLoader(sender, args) {
            sender.center(); 
        }

        function centerRadWindow() {
            var wnd = $find("<%= modalCPLProcess.ClientID %>");
            if (wnd && wnd.isVisible()) {
                wnd.center();
            }
        }

        window.addEventListener("resize", centerRadWindow);
        window.addEventListener("scroll", centerRadWindow);
        //CPLPROCESS CODE===============================================================
    </script>

    <script type="text/javascript">
        // List of popups to which sizing will be applied
        var allowedPopups = ["modalPopup"];

        function sendPopupSize() {
            var screenWidth = window.innerWidth || document.documentElement.clientWidth || document.body.clientWidth;
            var screenHeight = window.innerHeight || document.documentElement.clientHeight || document.body.clientHeight;

            // Find all `iframe` in the page
            var popups = document.querySelectorAll("iframe");

            popups.forEach(function (popupIframe) {
                if (allowedPopups.includes(popupIframe.name) && popupIframe.contentWindow) {
                    popupIframe.contentWindow.postMessage({
                        type: "resizePopup",
                        width: screenWidth,
                        height: screenHeight
                    }, "*");
                }
            });
        }

        // Listen to size requests for any allowed popups
        window.addEventListener("message", function (event) {
            if (event.data === "requestSize") {
                sendPopupSize();
            }
        });

        // Send the size to the open popups each time `resize` is done.
        window.addEventListener("resize", sendPopupSize);

        function resizeWindowAfterGridLoads() {
            var oWnd = $find("<%= modalDuplicateStudents.ClientID %>");
            var iframe = oWnd.get_contentFrame();
            if (iframe && iframe.contentWindow && iframe.contentWindow.document.body) {
                var newHeight = iframe.contentWindow.document.body.scrollHeight;
                if (newHeight > 560 && newHeight < 725) {
                    oWnd.set_height(newHeight + 55);
                }
                else if (newHeight > 740) {
                    oWnd.set_height(780);
                }
            }
            oWnd.center();
        }

    </script>

     <script type="text/javascript">
         function adjustUnits(delta) {
             var txt = document.getElementById('<%= txtManualUnits.ClientID %>');
             var hidden = document.getElementById('<%= hfManualUnits.ClientID %>');
             var current = parseFloat(txt.value) || 0;

             current = Math.max(1, Math.min(15, current + delta));
             txt.value = current.toFixed(2);
             hidden.value = current.toFixed(2);
         }

         function AddRemoveExhibitClientDataBound(sender, args) {
             var item = args.get_item();
             var text = item.get_text();

             // Timeout needed for some reason. If there is no timeout, item.get_element is null
             if (text.includes("Credit recommendation has been articulated.")) {
                setTimeout(function () {
                    item.get_element().style.backgroundColor = "LightCyan";
                }, 10);
             }
         }

         function pageLoad() {
             // Disable OK by default when the modal opens
             var okButton = $find("<%= btnElectiveUnits.ClientID %>");
        if (okButton) {
            okButton.set_enabled(false);
        }
    }

    function onElectiveChanged(sender, args) {
        var selectedItem = sender.get_selectedItem();
        var okButton = $find("<%= btnElectiveUnits.ClientID %>");

        if (okButton) {
            if (selectedItem && selectedItem.get_value() && selectedItem.get_value() !== "") {
                // Enable if user picked a valid elective
                okButton.set_enabled(true);
            } else {
                // Otherwise keep disabled
                okButton.set_enabled(false);
            }
        }
    }
     </script>

</asp:Content>
