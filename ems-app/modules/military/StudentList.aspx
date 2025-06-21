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
        #mcrLoadingIcon{
            display: flex;
            justify-content: center;
            align-items: center;
            width:100%;
            height:100%;
            position:fixed;
            z-index:9999;
            background: rgba(0, 0, 0, 0.25) no-repeat center center;
        }      
        .lds-roller,
        .lds-roller div,
        .lds-roller div:after {
          box-sizing: border-box;
        }
        .lds-roller {
          display: inline-block;
          position: relative;
          width: 80px;
          height: 80px;
        }
        .lds-roller div {
          animation: lds-roller 1.2s cubic-bezier(0.5, 0, 0.5, 1) infinite;
          transform-origin: 40px 40px;
        }
        .lds-roller div:after {
          content: " ";
          display: block;
          position: absolute;
          width: 7.2px;
          height: 7.2px;
          border-radius: 50%;
          background: white;
          margin: -3.6px 0 0 -3.6px;
        }
        .lds-roller div:nth-child(1) {
          animation-delay: -0.036s;
        }
        .lds-roller div:nth-child(1):after {
          top: 62.62742px;
          left: 62.62742px;
        }
        .lds-roller div:nth-child(2) {
          animation-delay: -0.072s;
        }
        .lds-roller div:nth-child(2):after {
          top: 67.71281px;
          left: 56px;
        }
        .lds-roller div:nth-child(3) {
          animation-delay: -0.108s;
        }
        .lds-roller div:nth-child(3):after {
          top: 70.90963px;
          left: 48.28221px;
        }
        .lds-roller div:nth-child(4) {
          animation-delay: -0.144s;
        }
        .lds-roller div:nth-child(4):after {
          top: 72px;
          left: 40px;
        }
        .lds-roller div:nth-child(5) {
          animation-delay: -0.18s;
        }
        .lds-roller div:nth-child(5):after {
          top: 70.90963px;
          left: 31.71779px;
        }
        .lds-roller div:nth-child(6) {
          animation-delay: -0.216s;
        }
        .lds-roller div:nth-child(6):after {
          top: 67.71281px;
          left: 24px;
        }
        .lds-roller div:nth-child(7) {
          animation-delay: -0.252s;
        }
        .lds-roller div:nth-child(7):after {
          top: 62.62742px;
          left: 17.37258px;
        }
        .lds-roller div:nth-child(8) {
          animation-delay: -0.288s;
        }
        .lds-roller div:nth-child(8):after {
          top: 56px;
          left: 12.28719px;
        }
        @keyframes lds-roller {
          0% {
            transform: rotate(0deg);
          }
          100% {
            transform: rotate(360deg);
          }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="h2" runat="server">Student/CPL Intake</p>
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
            <telerik:RadWindow RenderMode="Lightweight" ID="createCourseCreditRecommendationArticulation" runat="server" Title="Search Articulations" Width="1100px" Height="720px" Modal="true" VisibleStatusbar="false" CenterIfModal="true" KeepInScreenBounds="true" NavigateUrl="~/modules/popups/CreditRecommendations.aspx?Source=MAP" OnClientShow="OnClientShowCreateArticulationCr" OnClientClose="OnClientCloseCreateArticulationCr">
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="createAreaCreditRecommendationArticulation" runat="server" Title="Search Articulations" Width="1100px" Height="720px" Modal="true" VisibleStatusbar="false" CenterIfModal="true" KeepInScreenBounds="true" NavigateUrl="~/modules/popups/CreditRecommendations.aspx?Source=MAP&AreaCredit=true" OnClientShow="OnClientShowCreateArticulationCr" OnClientClose="OnClientCloseCreateArticulationCr">
            </telerik:RadWindow>
                <telerik:RadWindow RenderMode="Lightweight" ID="rwSelectExhibitByTitle" runat="server" Title="Popup" Width="1100px" Height="720px" Modal="true" VisibleStatusbar="false" CenterIfModal="true" KeepInScreenBounds="true" NavigateUrl="~/modules/popups/OcupationExhibitsStudents.aspx">
            </telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>

      <%--CPLPROCESS CODE===============================================================--%>
 <div id="cplLoader" style="display:none; position:fixed; top:50%; left:50%; transform:translate(-50%, -50%); z-index:9999; background-color:white; padding:20px;">
    <img src="/Common/build/images/loading.gif" alt="loading..." style="width:70px; height:70px;" />
</div>

  <telerik:RadWindow RenderMode="Lightweight" ID="modalCPLProcess" runat="server" Title="Advance CPL Status to the Next Step" Width="600px" Height="500px" Modal="true" VisibleStatusbar="false" CenterIfModal="true" KeepInScreenBounds="true" NavigateUrl="~/modules/popups/CheckCPLProcessWorkFlow.aspx" OnClientClose="onModalClose">
  </telerik:RadWindow>
 
  <telerik:RadButton runat="server" ID="btnHiddenPostback" Text="" OnClick="btnHiddenPostback_Click" AutoPostBack="true" Style="display: none;" />
   <%--CPLPROCESS CODE===============================================================--%>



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
        <asp:HiddenField ID="hfStudentListTotalsQueryInfo" runat="server" />
        <div class="row text-center">
            <h2 class="d-block w-100 m-4"><strong>Credit For Prior Learning Student Log</strong></h2>
        </div>
        <div class="row">
            <div class="col-xl-3 col-md-1 col-sm-1">
            </div>
            <div class="col-xl-6 col-md-10 col-sm-10" style="display:flex; justify-content:center; align-items:center; gap:5px;">
                <telerik:RadButton RenderMode="Lightweight" runat="server" Width="220px" ID="rbUploadCPLDoc" OnClick="rbUploadCPLDoc_Click" Primary="true" Text="" ToolTip="">
                    <ContentTemplate>
                        <i class='fa fa-upload'></i> Upload JSTs 
                    </ContentTemplate>
                </telerik:RadButton>		   
                <telerik:RadLinkButton RenderMode="Lightweight" runat="server" Width="220px" ID="RadButton1" Primary="true" Text="" Target="_blank" NavigateUrl="../military/Student.aspx?VeteranID=0" >
                    <ContentTemplate>
                        <i class='fa fa-plus-square-o'></i> Manually Add Student 
                    </ContentTemplate>
                </telerik:RadLinkButton>
                <telerik:RadButton RenderMode="Lightweight" runat="server" Style="white-space: nowrap;" Width="240px" ID="rbUpload" Primary="true" Text="" OnClick="rbUpload_Click" ToolTip="Click here to upload a .csv file listing the students to be loaded into MAP. Further instructions will follow after clicking this button.">
                    <ContentTemplate>
                        <i class='fa fa-user-plus'></i> Upload Multiple Students 
                    </ContentTemplate>
                </telerik:RadButton>
            </div>
            <div class="col-xl-3 col-md-1 col-sm-1">
            </div>
        </div>
        <%--<div class="row text-center" style="padding-top:10px !important;">
            <p style="margin-bottom: 0px;">MAP redacts students PII (SSN and DOB) from original JST PDF files. Original JSTs can be dowloaded <a href="https://jst.doded.mil/jst/" target="_blank" style="color:blue; text-decoration:underline;">here.</a></p>	
        </div>--%>
        <div id="divCompleteUpload" class="row col-md-12 complete" style="display: none;" runat="server">
            <asp:Label ID="lblUploadDisclosure" CssClass="red bold" runat="server"></asp:Label>
            <telerik:RadButton ID="btnComple" runat="server" OnClick="btnCompleteUpload_Click" Text="Complete Upload" Skin="Material" Width="180px" Font-Bold="true" BackColor="#203864" ForeColor="White" Font-Size="15px" CssClass="btnHiden" ClientIDMode="Static"></telerik:RadButton>
        </div>
							 
        <div id="pnlUploadCPLDoc" runat="server" style="display:flex; margin-top: 20px !important; padding-left: 15px !important; width:100%; margin:0 auto;">
			  
            <div class="row">
                <div class="col-12">
                    <p style="font-weight:bold; width:100%; text-align:center;">
                        MAP makes every effort to redact some PII (SSN and DOB) from JSTs specifically, but due to variable JST formats uploaded, redactions cannot be guaranteed.<br />
                        All files are encrypted in transit and at rest, and are only available within your institution's instance of MAP.<br />
                        It is the responsibility of your institution to verify that files uploaded and saved to a student record follow your institutions data usage guidelines.<br />
                        Original JSTs can be downloaded <a href="https://jst.doded.mil/jst/" target="_blank" style="color:blue; text-decoration:underline;">here.</a>
                    </p>
                    <telerik:RadAsyncUpload RenderMode="Lightweight" runat="server" ID="AsyncUpload1" Localization-Select="<i class='fa fa-upload'></i>&nbsp; Upload" Font-Bold="true" 
                        AllowedFileExtensions="pdf" data-clientFilter="application/pdf" OnClientAdded="OnClientAdded"
                        OnClientFilesSelected="showUploadConfirm" OnClientFileUploaded="OnClientFileUploaded" OnClientFilesUploaded="OnClientFilesUploaded"
                        MultipleFileSelection="Automatic" ToolTip="" >
                    </telerik:RadAsyncUpload>    
                    <div id="loadingDiv" class="loadingDiv" runat="server" style="display: none; width:340px; margin:0 auto;">
                        <img src="../../Common/images/hb.gif" alt="loading div" height="95" width="340" />
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-12 d-flex justify-content-center align-items-end">
                    <telerik:RadButton RenderMode="Lightweight" runat="server" ID="rbCloseUploadCPLDoc" OnClick="rbCloseUploadCPLDoc_Click" Text="Cancel" Width="100px"></telerik:RadButton>
                </div>
            </div>
        </div>
        <br />
        <!-- BATCH UPLOAD -->
        <div id="pnlUpload" runat="server" style="display:flex; margin-top: 20px; width:100%; margin:0 auto;">
            <div class="row">
                    <div runat="server">
                        <uc1:UploadStudents runat="server" ID="ucUploadStudents" OnFileUploaded="UploadStudents_FileUploaded" />
                    </div>
                    <div style="display:flex; justify-content: center; margin-bottom: 5px; margin-top: 15px;">
                        <telerik:RadButton RenderMode="Lightweight" runat="server" ID="rbCloseUpload" Text="Close" Width="80px" OnClick="rbCloseUpload_Click"></telerik:RadButton>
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
                                    <span class="rpExpandHandle"><i class="fa fa-angle-down"></i></span>
                                </a>
                            </div>
                        </div>
                    </HeaderTemplate>
                    <ContentTemplate>
                        <div style="width:100%;height:100%;">
                            <div id="mcrLoadingIcon" class="container-loading" style="position: absolute; top: 50%; left: 50%; transform: translate(-50%, -50%);">
                                <div class="lds-roller element"><div></div><div></div><div></div><div></div><div></div><div></div><div></div><div></div></div>
                            </div>
                            <iframe title="Credit Recommendations" src="MostCommonRecommendationsTable.aspx" width="100%" height="425" frameborder="0" scrolling="yes" onload="hideLoadingIcon(); adjustIframeHeight(this);"></iframe>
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
        <asp:HiddenField ID="_CPLDocsStatus" runat="server" Value="" />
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
                <Selecting AllowRowSelect="True" EnableDragToSelectRows="False"/>
                <Scrolling AllowScroll="True" ScrollHeight=""/>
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
                    <telerik:GridClientSelectColumn UniqueName="selectSingleJst" HeaderStyle-Width="25px"  ></telerik:GridClientSelectColumn>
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
                                <asp:LinkButton runat="server" CommandName="btnPublicUpload" ID="btnPublicUpload" Text='<i class="fa fa-map-marker" style="font-size: 1.5em;"></i>' Visible="false" Enabled="false" ToolTip="This is a prospective student. To confirm this student attends your college, please add their student ID." />
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="CPL Plan" AllowFiltering="false" HeaderStyle-Width="45px" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="10px" ReadOnly="true" HeaderStyle-Font-Bold="true" HeaderTooltip="View and export student's MAP CPL Summary Report." EnableHeaderContextMenu="true" Exportable="false" HeaderStyle-Font-Underline="true">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="ViewMilitarCredits" ID="btnViewMilitarCredits" ToolTip="View CPL Summary Report" Text='<i class="fa fa-file-text-o" style="font-size: 1.5em;"></i>' />
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Edit" AllowFiltering="false" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="40px" ItemStyle-Width="10px" ReadOnly="true" HeaderStyle-Font-Bold="true" HeaderTooltip="Edit student." Exportable="false">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="btnEditStudent" ID="btnEditStudent" ToolTip="Edit CPL Student" Text='<i class="fa-regular fa-pen-to-square" style="font-size: 1.5em;"></i>' />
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
                    <telerik:GridNumericColumn ReadOnly="true" DataField="HighestPotentialCredits" UniqueName="HighestPotentialCredits" HeaderText="Highest Potential Credits" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="EqualTo" HeaderStyle-HorizontalAlign="Center" DataFormatString="{0:###,##0.0}" Aggregate="Sum" DecimalDigits="1" FooterAggregateFormatString="{0:###,##0.0}" HeaderStyle-Width="100px" FilterControlWidth="40px" FooterStyle-HorizontalAlign="Center" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderTooltip="Highest Potential Credits" EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true" SortExpression="EligibleCredits">
                    </telerik:GridNumericColumn>
                    <telerik:GridTemplateColumn 
                        DataField="CollegeCount" 
                        UniqueName="CollegeCount" 
                        HeaderText="Articulating Colleges" 
                        HeaderStyle-Font-Bold="true"
                        HeaderStyle-HorizontalAlign="Center" 
                        ItemStyle-HorizontalAlign="Center" 
                        HeaderStyle-Width="80px"
                        SortExpression=""
                        FilterControlWidth="40px"
                        AutoPostBackOnFilter="true"
                        CurrentFilterFunction="EqualTo"
                        HeaderTooltip="Number of articulating colleges"
                        EnableHeaderContextMenu="true"
                        HeaderStyle-Font-Underline="true"
                        Aggregate="Sum"
                        FooterAggregateFormatString="{0:###,##0}"
                        FooterStyle-HorizontalAlign="Center"
                        AllowSorting="false"
                        >
    
                        <ItemTemplate>
                            <asp:Label 
                                runat="server" 
                                Text='<%# Eval("CollegeCount", "{0:###,##0}") %>' 
                                ToolTip='<%# Convert.ToInt32(Eval("CollegeCount")) == 0 
                                            ? "No articulating colleges found" 
                                            : "Implemented by " + Eval("PotentialColleges") %>' />
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>

                    <telerik:GridNumericColumn ReadOnly="true" DataField="EligibleCredits" UniqueName="EligibleCredits" HeaderText="Potential Credits" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="EqualTo" HeaderStyle-HorizontalAlign="Center" DataFormatString="{0:###,##0.0}" Aggregate="Sum" DecimalDigits="1" FooterAggregateFormatString="{0:###,##0.0}" HeaderStyle-Width="80px" FilterControlWidth="40px" FooterStyle-HorizontalAlign="Center" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderTooltip="Projected Credits Attainable Based on Current Approvals." EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true" SortExpression="EligibleCredits">
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn ReadOnly="true" DataField="CreditsInReview" UniqueName="CreditsInReview" HeaderText="Credits in Review" HeaderStyle-Font-Bold="true"  AutoPostBackOnFilter="true" CurrentFilterFunction="EqualTo" Aggregate="Sum" DataFormatString="{0:###,##0.0}" DecimalDigits="1" FooterAggregateFormatString="{0:###,##0.0}" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="80px" FilterControlWidth="40px" FooterStyle-HorizontalAlign="Center" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderTooltip="Credits that have associated active or implemented articulations." EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true" SortExpression="CreditsInReview">
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn ReadOnly="true" DataField="AppliedCredits" UniqueName="AppliedCredits" HeaderText="Applied Credits" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="EqualTo" HeaderStyle-HorizontalAlign="Center" Aggregate="Sum" DataFormatString="{0:###,##0.0}" DecimalDigits="1" FooterAggregateFormatString="{0:###,##0.0}" HeaderStyle-Width="80px" FooterStyle-HorizontalAlign="Center" FilterControlWidth="40px" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderTooltip="Credits that have been identified as ready for transcription." EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true" SortExpression="AppliedCredits">
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn ReadOnly="true" DataField="TranscribedCredits" UniqueName="TranscribedCredits" HeaderText="Transcribed Credits" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="EqualTo" HeaderStyle-HorizontalAlign="Center" Aggregate="Sum" DataFormatString="{0:###,##0.0}" DecimalDigits="1" FooterAggregateFormatString="{0:###,##0.0}" HeaderStyle-Width="80px" FooterStyle-HorizontalAlign="Center" FilterControlWidth="40px" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderTooltip="Credits that have been identified as ready for transcription." EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true" SortExpression="TranscribedCredits">
                    </telerik:GridNumericColumn>
                    <%--<telerik:GridBoundColumn DataField="AppliedCreditsColor" UniqueName="AppliedCreditsColor" HeaderText="Applied Credits Color" HeaderStyle-Font-Bold="true" Display="false">
                    </telerik:GridBoundColumn>--%>
                    <telerik:GridBoundColumn ReadOnly="true" DataField="Email" UniqueName="Email" HeaderStyle-Width="120px" HeaderText="Email" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="true" HeaderStyle-Font-Underline="true">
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
                        <%--<HeaderTemplate>
                            <div style="text-align: center;">
                                <div class="rotated">
                                    <p>CPL Plan<br />Year</p>
                                </div>
                            </div>
                        </HeaderTemplate>--%>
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
                        <%--<HeaderTemplate>
                            <div style="text-align: center;">
                                <div class="rotated">
                                    CPL Docs
                                </div>
                            </div>
                        </HeaderTemplate>--%>
                        <FilterTemplate>
                            <div style="text-align: center;">
                                <%--<telerik:RadSwitch ID="rsUploaded" runat="server" Width="65px" OnCheckedChanged="rsChange_CheckedChanged">
                                    <ToggleStates>
                                        <ToggleStateOn Text="ON" />
                                        <ToggleStateOff Text="OFF" />
                                    </ToggleStates>
                                </telerik:RadSwitch>--%>
                                <telerik:RadComboBox 
                                    ID="rcbUploaded" 
                                    runat="server" 
                                    width="45px"
                                    DropDownAutoWidth="Enabled"
                                    AutoPostBack="true"
                                    OnSelectedIndexChanged="rsChange_CheckedChanged">
                                    <Items>
                                        <telerik:RadComboBoxItem Text="All" Value="" />
                                        <telerik:RadComboBoxItem Text="Verified" Value="1" />
                                        <telerik:RadComboBoxItem Text="Incomplete" Value="4" />
                                        <telerik:RadComboBoxItem Text="Modified JST" Value="3" />
                                        <telerik:RadComboBoxItem Text="Needs Review" Value="2" />
                                    </Items>
                                </telerik:RadComboBox>
                            </div>
                        </FilterTemplate>
                        <ItemTemplate>
                            <div style="text-align: center;">
                                <asp:LinkButton ID="btnCPLDoc" CommandName="UpdateStatus" CommandArgument="CPLDoc" runat="server"  OnClientClick='<%# string.Format("openCPLWindow({0}, \"CPLDoc\", \"{1}\");", Eval("ID"), Eval("CPLDoc")) %>' ToolTip="" ><i class="fa fa-check-circle" id="linkIconCPLDoc" runat="server" style="font-size: 2em; color: #455A64;"></i></asp:LinkButton>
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
                        <%--<HeaderTemplate>
                            <div style="text-align: center;">
                                <div class="rotated">
                                    EdPlan
                                </div>
                            </div>
                        </HeaderTemplate>--%>
                        <FilterTemplate>
                            <div style="text-align: center;">
                                <%--<telerik:RadSwitch ID="rsEdPlan" runat="server" Width="65px" OnCheckedChanged="rsChange_CheckedChanged">
                                    <ToggleStates>
                                        <ToggleStateOn Text="ON" />
                                        <ToggleStateOff Text="OFF" />
                                    </ToggleStates>
                                </telerik:RadSwitch>--%>
                                <telerik:RadComboBox 
                                    ID="rcbEdPlan" 
                                    runat="server" 
                                    width="45px"
                                    DropDownAutoWidth="Enabled"
                                    AutoPostBack="true"
                                    OnSelectedIndexChanged="rsChange_CheckedChanged">
                                    <Items>
                                        <telerik:RadComboBoxItem Text="All" Value="" />
                                        <telerik:RadComboBoxItem Text="Verified" Value="true" />
                                        <telerik:RadComboBoxItem Text="Incomplete" Value="false" />
                                    </Items>
                                </telerik:RadComboBox>
                            </div>
                        </FilterTemplate>
                        <ItemTemplate>
                            <div style="text-align: center;">
                                <asp:LinkButton ID="btnEdPlan" CommandName="UpdateStatus" CommandArgument="EdPlan" runat="server" OnClientClick='<%# string.Format("openCPLWindow({0}, \"EdPlan\", \"{1}\");", Eval("ID"), Eval("EdPlan")) %>' ToolTip=""><i class="fa fa-check-circle" id="linkIconEdPlan" runat="server" style="font-size: 2em; color: #455A64;"></i></asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="GlobalCR" UniqueName="GlobalCR" Display="false" />
                    <telerik:GridTemplateColumn UniqueName="GlobalCRTemplate" DataField="GlobalCR" HeaderStyle-Width="60px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" AllowFiltering="false" HeaderText="Global CR" SortExpression="GlobalCR" AllowSorting="true" Display="false" EnableHeaderContextMenu="true" Exportable="false">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnGlobalCR" CommandName="UpdateStatus" CommandArgument="GlobalCR" runat="server" ToolTip=""><i class="fa fa-check-circle" id="linkIconGlobalCR" runat="server" style="font-size: 2em; color: #455A64;"></i></asp:LinkButton>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="Analysis" UniqueName="Analysis" Display="false" />
                    <telerik:GridTemplateColumn DataField="Analysis" UniqueName="AnalysisExport" HeaderStyle-Width="1px" HeaderStyle-Font-Underline="true" HeaderStyle-Font-Bold="true" HeaderText="Analysis" Exportable="true">
                        <ItemTemplate>
                            <asp:Label ID="lblAnalysis" runat="server" Text='<%# Convert.ToBoolean(Eval("Analysis")) ? "Yes" : "No" %>'></asp:Label>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="AnalysisTemplate" DataField="Analysis" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" AllowFiltering="true" HeaderText="Analysis" SortExpression="Analysis" AllowSorting="false" EnableHeaderContextMenu="true" Exportable="false" HeaderStyle-Font-Underline="true">
                        <%--<HeaderTemplate>
                            <div style="text-align: center;">
                                <div class="rotated">
                                    Analysis
                                </div>
                            </div>
                        </HeaderTemplate>--%>
                        <FilterTemplate>
                            <div style="text-align: center;">
                                <%--<telerik:RadSwitch ID="rsAnalysis" runat="server" Width="65px" OnCheckedChanged="rsChange_CheckedChanged">
                                    <ToggleStates>
                                        <ToggleStateOn Text="ON" />
                                        <ToggleStateOff Text="OFF" />
                                    </ToggleStates>
                                </telerik:RadSwitch>--%>
                                <telerik:RadComboBox 
                                    ID="rcbAnalysis" 
                                    runat="server" 
                                    width="45px"
                                    DropDownAutoWidth="Enabled"
                                    AutoPostBack="true"
                                    OnSelectedIndexChanged="rsChange_CheckedChanged">
                                    <Items>
                                        <telerik:RadComboBoxItem Text="All" Value="" />
                                        <telerik:RadComboBoxItem Text="Verified" Value="true" />
                                        <telerik:RadComboBoxItem Text="Incomplete" Value="false" />
                                    </Items>
                                </telerik:RadComboBox>
                            </div>
                        </FilterTemplate>
                        <ItemTemplate>
                            <div style="text-align: center;">
                                <asp:LinkButton ID="btnAnalysis" CommandName="UpdateStatus" CommandArgument="Analysis" OnClientClick='<%# string.Format("openCPLWindow({0}, \"Analysis\", \"{1}\");", Eval("ID"), Eval("Analysis")) %>' runat="server" ToolTip=""><i class="fa fa-check-circle" id="linkIconAnalysis" runat="server" style="font-size: 2em; color: #455A64;"></i></asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="Applied" UniqueName="Applied" Display="false" />
                    <telerik:GridTemplateColumn UniqueName="AppliedTemplate" DataField="Applied" HeaderStyle-Width="60px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" AllowFiltering="false" HeaderText="CRs Revd" SortExpression="Applied" AllowSorting="true" Display="false" EnableHeaderContextMenu="true" Exportable="false">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnApplied" CommandName="UpdateStatus" CommandArgument="Applied"  OnClientClick='<%# string.Format("openCPLWindow({0}, \"Applied\", \"{1}\");", Eval("ID"), Eval("Applied")) %>' runat="server" ToolTip=""><i class="fa fa-check-circle" id="linkIconApplied" runat="server" style="font-size: 2em; color: #455A64;"></i></asp:LinkButton>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="Counselor" UniqueName="Counselor" Display="false" />
                    <telerik:GridTemplateColumn DataField="Counselor" UniqueName="CounselorExport" HeaderStyle-Width="1px" HeaderStyle-Font-Underline="true" HeaderStyle-Font-Bold="true" HeaderText="Counselor" Exportable="true">
                        <ItemTemplate>
                            <asp:Label ID="lblCounselor" runat="server" Text='<%# Convert.ToBoolean(Eval("Counselor")) ? "Yes" : "No" %>'></asp:Label>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="CounselorTemplate" DataField="Counselor" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" AllowFiltering="true" HeaderText="Counselor" SortExpression="Counselor" AllowSorting="false" EnableHeaderContextMenu="true" Exportable="false" HeaderStyle-Font-Underline="true">
                        <%--<HeaderTemplate>
                            <div style="text-align: center;">
                                <div class="rotated">
                                    Counselor
                                </div>
                            </div>
                        </HeaderTemplate>--%>
                        <FilterTemplate>
                            <div style="text-align: center;">
                                <%--<telerik:RadSwitch ID="rsCounselor" runat="server" Width="65px" OnCheckedChanged="rsChange_CheckedChanged">
                                    <ToggleStates>
                                        <ToggleStateOn Text="ON" />
                                        <ToggleStateOff Text="OFF" />
                                    </ToggleStates>
                                </telerik:RadSwitch>--%>
                                <telerik:RadComboBox 
                                    ID="rcbCounselor" 
                                    runat="server" 
                                    width="45px"
                                    DropDownAutoWidth="Enabled"
                                    AutoPostBack="true"
                                    OnSelectedIndexChanged="rsChange_CheckedChanged">
                                    <Items>
                                        <telerik:RadComboBoxItem Text="All" Value="" />
                                        <telerik:RadComboBoxItem Text="Verified" Value="true" />
                                        <telerik:RadComboBoxItem Text="Incomplete" Value="false" />
                                    </Items>
                                </telerik:RadComboBox>
                            </div>
                        </FilterTemplate>
                        <ItemTemplate>
                            <div style="text-align: center;">
                                <asp:LinkButton ID="btnCounselor" CommandName="UpdateStatus" CommandArgument="Counselor" OnClientClick='<%# string.Format("openCPLWindow({0}, \"Counselor\", \"{1}\");", Eval("ID"), Eval("Counselor")) %>' runat="server" ToolTip=""><i class="fa fa-check-circle" id="linkIconCounselor" runat="server" style="font-size: 2em; color: #455A64;"></i></asp:LinkButton>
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
                        <%--<HeaderTemplate>
                            <div style="text-align: center;">
                                <div class="rotated">
                                    Student
                                </div>
                            </div>
                        </HeaderTemplate>--%>
                        <FilterTemplate>
                            <div style="text-align: center;">
                                <%--<telerik:RadSwitch ID="rsStudent" runat="server" Width="65px" OnCheckedChanged="rsChange_CheckedChanged">
                                    <ToggleStates>
                                        <ToggleStateOn Text="ON" />
                                        <ToggleStateOff Text="OFF" />
                                    </ToggleStates>
                                </telerik:RadSwitch>--%>
                                <telerik:RadComboBox 
                                    ID="rcbStudent" 
                                    runat="server" 
                                    width="45px"
                                    DropDownAutoWidth="Enabled"
                                    AutoPostBack="true"
                                    OnSelectedIndexChanged="rsChange_CheckedChanged">
                                    <Items>
                                        <telerik:RadComboBoxItem Text="All" Value="" />
                                        <telerik:RadComboBoxItem Text="Verified" Value="true" />
                                        <telerik:RadComboBoxItem Text="Incomplete" Value="false" />
                                    </Items>
                                </telerik:RadComboBox>
                            </div>
                        </FilterTemplate>
                        <ItemTemplate>
                            <div style="text-align: center;">
                               <asp:LinkButton ID="btnStudent" CommandName="UpdateStatus" CommandArgument="Student" OnClientClick='<%# string.Format("openCPLWindow({0}, \"Student\", \"{1}\");", Eval("ID"), Eval("Student")) %>' runat="server" ToolTip=""><i class="fa fa-check-circle" id="linkIconStudent" runat="server" style="font-size: 2em; color: #455A64;"></i></asp:LinkButton>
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
                        <%--<HeaderTemplate>
                            <div style="text-align: center;">
                                <div class="rotated">
                                    Transcribed
                                </div>
                            </div>
                        </HeaderTemplate>--%>
                        <FilterTemplate>
                            <div style="text-align: center;">
                                <%--<telerik:RadSwitch ID="rsTranscribed" runat="server" Width="65px" OnCheckedChanged="rsChange_CheckedChanged">
                                    <ToggleStates>
                                        <ToggleStateOn Text="ON" />
                                        <ToggleStateOff Text="OFF" />
                                    </ToggleStates>
                                </telerik:RadSwitch>--%>
                                <telerik:RadComboBox 
                                    ID="rcbTranscribed" 
                                    runat="server" 
                                    width="45px"
                                    DropDownAutoWidth="Enabled"
                                    AutoPostBack="true"
                                    OnSelectedIndexChanged="rsChange_CheckedChanged">
                                    <Items>
                                        <telerik:RadComboBoxItem Text="All" Value="" />
                                        <telerik:RadComboBoxItem Text="Verified" Value="true" />
                                        <telerik:RadComboBoxItem Text="Incomplete" Value="false" />
                                    </Items>
                                </telerik:RadComboBox>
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
    <script>

    </script>

</asp:Content>
<asp:Content ID="mostCommonCreditRecommendationIframe" ContentPlaceHolderID="cphScriptsHead" runat="server">
    <!-- Attached to main.Master page to preload necessary scripts for the mcr iframe so it is available -->
    <script>
        function openCreateCourseCreditRecommendationArticulation() {
            var wnd = $find("<%= createCourseCreditRecommendationArticulation.ClientID %>");
            wnd.show();
        }
        function openCreateAreaCreditRecommendationArticulation() {
            var wnd = $find("<%= createAreaCreditRecommendationArticulation.ClientID %>");
            wnd.show();
        }
        function rebindStudentIntakeGrid() {
            var masterTable = $find("<%= rgStudents.ClientID %>").get_masterTableView();
            masterTable.rebind();
        }
        function hideLoadingIcon() {
            document.getElementById('mcrLoadingIcon').style.display = 'none';
        }
        function adjustIframeHeight(iframe) {
            iframe.style.height = iframe.contentWindow.document.body.scrollHeight + 'px';
        }
        function openRadWindowSelectExhibitByTitle(encodedTitle) {
            var oWindow = $find("<%= rwSelectExhibitByTitle.ClientID %>");
            if (oWindow) {
                var url = "<%= ResolveUrl("~/modules/popups/OcupationExhibitsStudents.aspx") %>?Title=" + encodedTitle;
                oWindow.set_navigateUrl(url); // Establece la URL correctamente
                oWindow.show();
            }
        }
        function cleanAlabel() {
            document.addEventListener("DOMContentLoaded", function () {
                const links = document.querySelectorAll('a');
                const botonesSubmit = document.querySelectorAll('button[type="submit"]');
                const labels = document.querySelectorAll('.k-switch-label-on');
                const labelsOFF = document.querySelectorAll('.k-switch-label-off');
                const infoDivs = document.querySelectorAll('.rgWrap.rgInfoPart');
                const elementsWithTabindex = document.querySelectorAll('[tabindex="0"], [tabindex="-1"]');
                const elements = Array.from(elementsWithTabindex);
                const allElements = document.querySelectorAll("*");
                const rgPager = document.querySelectorAll('.rgPagerLabel');
                const elementsWithAriaLabel = document.querySelectorAll('[aria-label]');

                const pclcSpan2 = document.getElementById("PageFooter_CompanyName1_lblCompanyName");
                console.log("Total pclcSpan:", pclcSpan2.length);
                console.log("Total elementsWithAriaLabel in the DOM:", elementsWithAriaLabel.length);


                const checkboxes = document.querySelectorAll('input[type="checkbox"]');
                let counter = 1;

                const textInputs = document.querySelectorAll('input[type="text"]');
                const headers = document.querySelectorAll('th.rgHeader, th.rcViewSel');

                //elementsWithAriaLabel.forEach(function (element) {
                //    element.removeAttribute('aria-label');
                //});


                headers.forEach((th, index) => {
                    const hasContent = th.textContent.trim() !== "";
                    const hasAria = th.hasAttribute("aria-label") && th.getAttribute("aria-label").trim() !== "";

                    if (!hasContent && !hasAria) {

                        const headerText = `Column ${index + 1}`;
                        th.setAttribute("aria-label", headerText);
                        th.style.position = "relative"; // para el span sr-only
                        const srSpan = document.createElement("span");
                        srSpan.textContent = headerText;
                        srSpan.style.position = "absolute";
                        srSpan.style.width = "1px";
                        srSpan.style.height = "1px";
                        srSpan.style.padding = "0";
                        srSpan.style.margin = "-1px";
                        srSpan.style.overflow = "hidden";
                        srSpan.style.clip = "rect(0 0 0 0)";
                        srSpan.style.whiteSpace = "nowrap";
                        th.appendChild(srSpan);
                    }
                });

                textInputs.forEach(function (input, index) {
                    const hasLabel = document.querySelector(`label[for="${input.id}"]`);
                    const hasAria = input.hasAttribute("aria-label") || input.hasAttribute("aria-labelledby");

                    if (!hasLabel && !hasAria) {
                        const autoLabel = `Input field ${index + 1}`;
                        input.setAttribute("aria-label", autoLabel);
                    }
                });


                checkboxes.forEach(function (checkbox) {
                    const hasAria = checkbox.hasAttribute("aria-label") || checkbox.hasAttribute("aria-labelledby");
                    const hasLabel = document.querySelector(`label[for="${checkbox.id}"]`);

                    if (!hasAria && !hasLabel && checkbox.id) {
                        const span = document.createElement("span");
                        const labelId = `autoLabelCheckbox${counter}`;
                        span.id = labelId;
                        span.textContent = `Option ${counter}`;
                      
                        span.style.position = "absolute";
                        span.style.width = "1px";
                        span.style.height = "1px";
                        span.style.overflow = "hidden";
                        span.style.clip = "rect(0 0 0 0)";
                        span.style.whiteSpace = "nowrap";

                        checkbox.setAttribute("aria-labelledby", labelId);
                        checkbox.parentNode.insertBefore(span, checkbox);
                        counter++;
                    }
                });


                allElements.forEach(el => {
                    const style = window.getComputedStyle(el);
                    if (style.textDecorationLine === 'underline') {
                        el.style.textDecoration = 'none';
                    }
                });

                rgPager.forEach(div => {
                    div.style.color = '#000000';
                    div.style.backgroundColor = '#ffffff';
                    div.style.fontSize = '14px';
                    div.style.fontWeight = 'normal';

                    const strongTags = div.querySelectorAll('strong');
                    strongTags.forEach(str => {
                        str.style.color = '#000';
                        str.style.fontWeight = 'bold';
                    });
                })

                elements.forEach((el, index) => {
                    el.removeAttribute('tabindex');
                });


                infoDivs.forEach(div => {
                    div.style.color = '#000000';
                    div.style.backgroundColor = '#ffffff';
                    div.style.fontSize = '14px';
                    div.style.fontWeight = 'normal';

                    const strongTags = div.querySelectorAll('strong');
                    strongTags.forEach(str => {
                        str.style.color = '#0057B7';
                        str.style.fontWeight = 'bold';
                    });
                });


                labels.forEach(label => {
                    label.style.color = '#000000';
                    label.style.backgroundColor = '#FFFFFF';
                    label.style.opacity = '1';
                    label.style.fontSize = '14px';
                });

                labelsOFF.forEach(label => {
                    label.style.color = '#000000';
                    label.style.backgroundColor = '#FFFFFF';
                    label.style.opacity = '1';
                    label.style.fontSize = '14px';
                });


                botonesSubmit.forEach((btn, index) => {
                    const texto = btn.textContent.trim();

                    if (texto === "") {
                        btn.textContent = `.`;
                        btn.style.color = '#FFFFFF';
                        btn.style.backgroundColor = '#203864';
                        btn.style.padding = '5px 10px';
                    }
                });

                links.forEach((link, index) => {
                    const icono = link.querySelector('i');
                    const textVisible = link.textContent.trim();

                    if (icono && textVisible === "") {
                        const span = document.createElement('span');
                        span.textContent = ` .`;
                        span.style.color = '#000000';
                        icono.after(span);
                    } else if (!icono && textVisible === "") {
                        const span = document.createElement('span');
                        span.textContent = `.`;
                        span.style.color = '#FFFFFF';
                        span.style.fontSize = '12px';
                        link.appendChild(span);
                    }
                });

            });
        }

    </script>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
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
    </style>
    <script type="text/jscript" src="https://cdn.jsdelivr.net/npm/toastify-js"></script>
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

        function OnClientAdded(sender, args) {
            var allowedMimeTypes = $telerik.$(sender.get_element()).attr("data-clientFilter");
            $telerik.$(args.get_row()).find(".ruFileInput").attr("accept", allowedMimeTypes);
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

        // #1757 - call function to get the footers when the page loads
        $(document).ready(function () {
            getStudentListFooters();
        });

        // #1757 - call function to get the footers on partial postbacks
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(getStudentListFooters);

        // #1757 - use ajax to call web method in page to get the totals for the footer
        function getStudentListFooters() {
            //console.log(JSON.stringify($('#<%=hfStudentListTotalsQueryInfo.ClientID%>').val()));
            $.ajax({
                type: "POST",
                url: "<%= ResolveUrl("~/modules/military/StudentList.aspx/GetStudentListTotals") %>",
                async: true,
                data: '{ queryInfoJson: ' + JSON.stringify($("#<%=hfStudentListTotalsQueryInfo.ClientID%>").val()) + '}',
                contentType: "application/json",
                dataType: "json",
                success: function (response) {
                    var studentListTotals = response.d;
                    updateStudentListFooters(studentListTotals);
                },
                error: function (xhr, status, error) {
                    console.error("Error fetching student list totals:", error);
                    // set the footer values to blank
                    const emptyStudentListTotals = {
                        EligibleCredits: "Error",
                        CreditsInReview: "Error",
                        AppliedCredits: "Error",
                        TranscribedCredits: "Error"
                    };
                    updateStudentListFooters(emptyStudentListTotals);
                }
            });
        }

        // #1757 - update the footer of the grid with the totals
        function updateStudentListFooters(studentListTotals) {
            // if the value is null, it means we should not update the totals as they will be calculated by the radgrid
            if (studentListTotals == null) {
                return;
            }

            var masterTableView = $find('<%=rgStudents.ClientID%>').get_masterTableView();
            var footer = $(masterTableView.get_element()).find(".rgFooter")[0];

            var cellEligibleCredits = masterTableView._getCellByFooterColumnUniqueNameFromTableRowElement(footer, "EligibleCredits");
            $(cellEligibleCredits).text(studentListTotals.EligibleCredits);

            var cellCreditsInReview = masterTableView._getCellByFooterColumnUniqueNameFromTableRowElement(footer, "CreditsInReview");
            $(cellCreditsInReview).text(studentListTotals.CreditsInReview);

            var cellAppliedCredits = masterTableView._getCellByFooterColumnUniqueNameFromTableRowElement(footer, "AppliedCredits");
            $(cellAppliedCredits).text(studentListTotals.AppliedCredits);

            var cellTranscribedCredits = masterTableView._getCellByFooterColumnUniqueNameFromTableRowElement(footer, "TranscribedCredits");
            $(cellTranscribedCredits).text(studentListTotals.TranscribedCredits);
        }

        //CPLPROCESS CODE===============================================================

        function openCPLWindow(veteranIDStep, CompletedStep, processValidateColumn) {
            sessionStorage.setItem('CPLProcessAction', 'False');
            if (processValidateColumn == "False") {
                var oWnd = $find("<%= modalCPLProcess.ClientID %>");
                oWnd.setSize(600, 550);
                oWnd.setUrl("../popups/CheckCPLProcessWorkFlow.aspx?veteranIDStep=" + veteranIDStep + "&CompletedStep=" + CompletedStep + "&processValidateColumn=" + processValidateColumn);
                oWnd.show();
                return false;
            } else {
                showCancelToast_Process();
            }
        }

        function showSuccessToast_Process() {
            setTimeout(() => {
                showSuccessToast();
            }, 3000);
        }

        function showCancelToast_Process() {
            setTimeout(() => {
                showCancelToast();
            }, 3000);
        }

        function showSuccessToast() {
            const duration = 5000;
            Toastify({
                node: createToast("✅", "Successfully confirmed!"),
                duration: duration,
                gravity: "top",
                position: "right",
                className: "toast-top-success"

            }).showToast();
        }

        function showCancelToast(){
            const duration = 5000;
            Toastify({
                node: createToast("❌", "Canceled confirmation."),
                duration: duration,
                gravity: "top",
                position: "right",
                className: "toast-top-cancel"

            }).showToast();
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
                showSuccessToast_Process();
            }
        }

  <%--   function centerModalAndShowLoader(sender, args) {
         sender.center(); 
     }

     function centerRadWindow() {
            var wnd = $find("<%= modalCPLProcess.ClientID %>");
            if (wnd && wnd.isVisible()) {
                wnd.center();
            }
        }

        window.addEventListener("resize", centerRadWindow);
        window.addEventListener("scroll", centerRadWindow);--%>

  
        //CPLPROCESS CODE===============================================================
    </script>
</asp:Content>
