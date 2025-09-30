<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreditRecommendations.aspx.cs" Inherits="ems_app.modules.popups.CreditRecommendations" %>

<%@ Register Src="~/UserControls/ChangeAmbassadorRole.ascx" TagPrefix="uc1" TagName="ChangeAmbassadorRole" %>
<%@ Register Src="~/UserControls/ConfirmCreateArticulation.ascx" TagPrefix="uc1" TagName="ConfirmCreateArticulation" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Create Articulation</title>
    <!-- Bootstrap -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.0/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-KyZXEAg3QhqLMpG8r+8fhAXLRk2vvoC2f3B09zVXn8CA5QIVfZOJ3BCsw2P0p/We" crossorigin="anonymous" />
    <!-- Font Awesome -->
    <script src="https://use.fontawesome.com/6c4529ef90.js"></script>
    <!-- Custom Theme Style -->
    <link href="<%= this.ResolveUrl("~/Common/build/css/custom.css") %>?v=<%=DateTime.Now.Ticks.ToString()%>" rel="stylesheet" />
    <style>
        .criteria-body {
            position: relative;
            height: 400px;
            overflow: auto;
        }

        html .RadUpload_Material .ruSelectWrap .ruBrowse {
            height: 20px !important;
        }

        .RadWindow_Material .rwContent {
            overflow: hidden !important;
        }

        .advancedSearchContainer {
            background-color: #f1f1f1;
        }

        .table caption {
            caption-side: top;
            font-weight: bold;
        }

        .ruBrowse::before {
            content: "\e133" !important;
            font: 16px/1 "WebComponentsIcons" !important;
            vertical-align: -2px;
        }

        .RadButton,
        .RadAsyncUpload {
            display: inline-block;
        }
        .alert {
            margin:5px 0;
        }
        .badge-secondary {
            font-size:11px !important;
            font-weight:normal !important;
        }
        .circle-btn {
            border-radius: 50% !important;
            width: 32px;
            height: 32px;
            padding: 0;
            text-align: center;
            line-height: 32px;
            font-size: 18px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            background-color: whitesmoke;
            border-color: whitesmoke;
        }
/*        .RadGrid .rgDetailTable thead {
            position: fixed;
            top: 120px;
        }

        .RadGrid .rgDetailTable tbody {
            border: 1px solid red;
            padding-top: 500px;
        }


        #rgCreditRecommendations_ctl00__0 {
            position: fixed;
            width: 64%;
            background-color: white;
        }

        #rgCreditRecommendations_ctl00__0 .myClass {
            width: 90%;
        }

        .RadGrid .rgDetailTable thead tr th:nth-child(17) {
            width:320px;
        }
        .RadGrid_Material .rgDetailTable {
            margin:70px 0 !important;
        }*/
        .RadButton_Material.k-switch {
            height: fit-content !important;
        }
        .alert-dismissible .btn-close {
        width: auto;
        margin: 0 !important;
        height: auto;
        font-size: 9px !important;
        padding: 1rem 1rem !important;
        }
        .hidden-label {
            display: none !important;
        }
        #rgCreditRecommendations_ctl00_Header .myClass {
            font-size: 18px !important;
        }
        #rgCreditRecommendations_ctl00__0 .myClass {
            font-size: 16px !important;
        }        
        .scrollable-div {
            height: 467px;
            overflow: auto;
            display: none;
            border: 1px solid #ccc;
        }

        .highlight {
            background-color: yellow;
            font-weight: bold;
        }
        #rgCreditRecommendations_GridHeader{
            margin-right: 0px !important;
        }
    </style>
    <style>
    .unit-stepper{
      display:inline-flex; align-items:center;
      border:1px solid #CFD8DC; border-radius:6px;
      padding:0 6px; background:#fff;
    }
    .unit-stepper .unit-input{
      border:0; width:64px; text-align:center;
      background:transparent; pointer-events:none; font-weight:600;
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
        font-size: 16px;
        color: #888;
        margin-left: -8px;
        text-align: left;
        align-self: center;
        margin-top: 3px;
    }
</style>
    <script type="text/javascript">
        // #1255 - these scripts need to be in the header in order to be available for calling from the code behind in a startup script
        function closeWindowWithoutReload() {
            GetRadWindow().close();
        }

        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow)
                oWindow = window.radWindow;
            else if (window.frameElement && window.frameElement.radWindow)
                oWindow = window.frameElement.radWindow;
            return oWindow;
        }
    </script>
</head>
<body style="background-color: #fff;">
    <form id="form1" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" EnablePartialRendering="true"></telerik:RadScriptManager>
        <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server"></telerik:RadAjaxManager>
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1">
            <telerik:RadToolTip runat="server" ID="RadToolTip1" Width="480px" Height="100px" OffsetX="-50" OffsetY="-50" IsClientID="false" EnableViewState="true" ShowCallout="false" RenderInPageRoot="true" RelativeTo="BrowserWindow" ContentScrolling="Auto" Position="BottomRight" Animation="Fade" HideEvent="ManualClose">
                <p id="divMsgs" runat="server">
                    <asp:Label ID="Label1" runat="server" EnableViewState="true" Font-Bold="True">
                    </asp:Label>
                    <asp:Label ID="Label2" runat="server" EnableViewState="true" Font-Bold="True">
                    </asp:Label>
                </p>
            </telerik:RadToolTip>
            <div class="row" style="padding: 20px;">
                <asp:HiddenField ID="hfAdvancedSarch" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfACECourseAdvancedSearch" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfSelectedCourse" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfSelectedCondition" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfCreditRecommendationsCount" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfSelectedCriteria" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfExcludeArticulationOverYears" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfUnits" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfUnitsID" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfUnitsMax" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfUnitsMin" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfAceExhibitID" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfCourseType" runat="server" ClientIDMode="Static" />
                <asp:Panel ID="pnlCriteriaPackage" runat="server">
                    <div class="row">
                        <div class="col-12">
                            <telerik:RadButton ID="rbEditCriteriaPackage" runat="server" Text="Edit" Width="80px" OnClick="rbEditCriteriaPackage_Click" CausesValidation="false" AutoPostBack="true" CssClass="m-3" Visible="false"></telerik:RadButton>
                        </div>
                    </div>
                </asp:Panel>
                <div class="row">
                    <div class="col-lg-3 col-md-6 col-12">
                        <div id="pnlSelectCourse" runat="server">
                            <telerik:RadComboBox ID="rcbCourses" DataSourceID="sqlCourses" DataTextField="CourseDescription" DataValueField="outline_id" MaxHeight="200px" Width="100%" EmptyMessage="Select College Course..." AllowCustomText="false" ToolTip="Search for a college course (i.e. BUS 10) " runat="server" MarkFirstMatch="true" Filter="Contains" DropDownAutoWidth="Enabled" Label="Course : " AutoPostBack="true" Font-Bold="true" OnSelectedIndexChanged="rcbCourses_SelectedIndexChanged" OnClientSelectedIndexChanged="onCourseChanged" OnClientLoad="onCourseChanged" BackColor="#ffffe0" AppendDataBoundItems="true">
                                <Items>
                                    <telerik:RadComboBoxItem Text="" Value="" />
                                </Items>
                            </telerik:RadComboBox>
                            <asp:Panel ID="pnlDisclaimer" runat="server" Width="100%" CssClass="alert alert-warning" Text="" Visible="false" ClientIDMode="Static">
                                <i class='fa fa-exclamation-triangle' aria-hidden='true'></i> Area credits must be configured by your MAP Ambassador within the Ambassador's Module. 
                            </asp:Panel>
                            <asp:SqlDataSource runat="server" ID="sqlCourses" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" ProviderName="System.Data.SqlClient" SelectCommand="sp_SearchCourses" SelectCommandType="StoredProcedure">
                                <SelectParameters>
                                    <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                                    <asp:ControlParameter ControlID="hfCourseType" PropertyName="Value" Name="CourseType" Type="Int32" />
                                    <asp:Parameter Name="All" DbType="Int32" DefaultValue="1" />
                                </SelectParameters>
                            </asp:SqlDataSource>
                            <asp:RequiredFieldValidator runat="server" CssClass="alert alert-warning" ControlToValidate="rcbCourses" ErrorMessage="Please select a course." Display="Dynamic" ValidationGroup="CriteriaValidation" EnableClientScript="true" />
                        </div>
                        <asp:SqlDataSource ID="sqlCoursesDetails" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="PCCCourseDataSelect" SelectCommandType="StoredProcedure">
                            <SelectParameters>
                                <asp:ControlParameter Name="outline_id" ControlID="rcbCourses" PropertyName="SelectedValue" Type="Int32" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                        <!-- Unit List Using College ID = 1 Norco by default -->
                        <asp:SqlDataSource ID="sqlUnits" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT unit_id, unit FROM tblLookupUnits WHERE college_id = 1 AND TRY_CONVERT(DECIMAL(10,2), unit) > 0 AND TRY_CONVERT(DECIMAL(10,2), unit) * 2 = FLOOR(TRY_CONVERT(DECIMAL(10,2), unit) * 2) AND CHARINDEX('.', unit) > 0 AND TRY_CONVERT(FLOAT, unit) <= @Units AND unit_id <> 6 ORDER BY TRY_CONVERT(FLOAT, unit) DESC" SelectCommandType="Text">
                        <SelectParameters>
                            <%--<asp:ControlParameter Name="CollegeID" ControlID="hfCollegeID" PropertyName="value" Type="Int32" />--%>
                            <asp:ControlParameter Name="Units" ControlID="hfUnits" PropertyName="value" Type="Double" />
                        </SelectParameters>
                        </asp:SqlDataSource>
                        <asp:Repeater ID="rptCourseDetails" runat="server" DataSourceID="sqlCoursesDetails" OnItemDataBound="rptCourseDetails_ItemDataBound">
                            <ItemTemplate>
                                <div class="row">
                                    <div class="col-3"><b>Course :</b></div>
                                    <div class="col-9"><%# String.Concat(Eval("_Subject"), " ", Eval("_CourseNumber")) %></div>
                                    <div class="col-3"><b>Title :</b></div>
                                    <div class="col-9"><%# Eval("_CourseTitle") %></div>
                                    <div id="rowUnitStepper" runat="server" visible="false" class="row">
                                      <div class="col-3"><b>Units :</b></div>
                                      <div class="col-9">
                                        <div class="unit-stepper">
                                          <button type="button" 
                                                  onclick="adjustUnitsLabel(this, -0.25)">−</button>

                                          <asp:TextBox ID="txtStepperUnits" runat="server"
                                                       CssClass="unit-input" ReadOnly="true" />

                                          <button type="button" 
                                                  onclick="adjustUnitsLabel(this, 0.25)">+</button>
                                        </div>

                                        
                                      </div>
                                      <asp:Label ID="lblMinMaxUnitsMessage" class="unit-range-note" runat="server" Visible="true">Minimum 1.0 and Maximum 15.0 </asp:Label>
                                    </div>

                                    <div id="rowUnitStatic" runat="server" class="row">
                                      <div class="col-3"><b>Units :</b></div>
                                      <div class="col-9">
                                        <div style="max-width:200px; display:flex; align-items:center;">
                                          <asp:Label ID="lblUnitsStatic" runat="server" />
                                        </div>
                                      </div>
                                    </div>

                                    <div class="col-3"><b>Division :</b></div>
                                    <div class="col-9"><%# Eval("_Division") %></div>
                                    <div class="col-12"><b>Catalog Description :</b></div>
                                    <div class="col-12"><%# Eval("_CatalogDescription") %></div>
                                    <div class="col-12"><b>Taxonomy of Program Code (TOP CODE) :</b></div>
                                    <div class="col-12"><%# Eval("_TopsCode") %></div>
                                </div>
                            </ItemTemplate>
                            <FooterTemplate>
                            </FooterTemplate>
                        </asp:Repeater>
                        <telerik:RadGrid ID="rgCourses" runat="server" EnableViewState="false" AllowPaging="False" AllowSorting="False" AutoGenerateColumns="False" Culture="es-ES" EnableHeaderContextMenu="False" Width="100%" AllowFilteringByColumn="False" GroupingSettings-CaseSensitive="false" MasterTableView-GroupLoadMode="Client" DataSourceID="sqlCoursesSLOs" Skin="Material" GroupHeaderItemStyle-Font-Bold="true">
                            <GroupingSettings CollapseAllTooltip="Collapse all groups" />
                            <ClientSettings EnableAlternatingItems="false">
                            </ClientSettings>
                            <MasterTableView DataKeyNames="outline_id" DataSourceID="sqlCoursesSLOs" NoMasterRecordsText="There are no records to display.">
                                <NoRecordsTemplate>
                                    <div>
                                        There are no records to display.
                                    </div>
                                </NoRecordsTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="outline_id" UniqueName="outline_id" Display="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="slodescription" HeaderText="Student Learning Outcomes" SortExpression="slodescription" UniqueName="slodescription" HeaderStyle-Font-Bold="true">
                                    </telerik:GridBoundColumn>
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                        <asp:SqlDataSource runat="server" ID="sqlCoursesSLOs" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" ProviderName="System.Data.SqlClient" SelectCommand="GetCourseSLOs" SelectCommandType="StoredProcedure">
                            <SelectParameters>
                                <asp:ControlParameter Name="OutlineIDs" ControlID="rcbCourses" PropertyName="SelectedValue" Type="Int32" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                    </div>
                    <div class="col-lg-9 col-md-12 col-12 mt-3">
                        <div class="row">
                            <div class="col-lg-7 col-md-6 col-12" style="padding: 0px !important">
                            </div>
                            <div class="col-lg-5 col-md-12 col-12" style="padding: 0px !important">
                                <div class="col-7" style="padding: 0px !important">
                                    <asp:RangeValidator ID="rvSelectedItems" ControlToValidate="tbSelectedItems" MinimumValue="1" MaximumValue="2147483647" Type="Integer" Text="Please select at least an Exhibit per Credit Recommendation(s)" runat="server" CssClass="alert alert-danger" ErrorMessage="Please select a Recommendation Criteria" Display="Dynamic" ValidationGroup="CriteriaValidation" EnableClientScript="true" />
                                </div>
                                <div class="col-12 d-flex justify-content-end" style="padding: 0px !important">
                                    <telerik:RadLabel ID="rlExclude" runat="server" Text="Exclude Exhibits over "></telerik:RadLabel>
                                    <telerik:RadSwitch ID="rsExclude" runat="server" Width="65px" AutoPostBack="true" Checked="false" OnCheckedChanged="rsExclude_CheckedChanged">
                                        <ToggleStates>
                                            <ToggleStateOn Text="Yes" />
                                            <ToggleStateOff Text="No" />
                                        </ToggleStates>
                                    </telerik:RadSwitch>
                                </div>
                                <div class="col-12 d-flex justify-content-end" style="padding: 0px !important">
                                    <telerik:RadLabel ID="rlInclude" runat="server" Text="Include MAP Exhibits"></telerik:RadLabel>
                                    <telerik:RadSwitch ID="rsInclude" runat="server" Width="65px" AutoPostBack="true" Checked="false" OnCheckedChanged="rsInclude_CheckedChanged">
                                        <ToggleStates>
                                            <ToggleStateOn Text="Yes" />
                                            <ToggleStateOff Text="No" />
                                        </ToggleStates>
                                    </telerik:RadSwitch>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-7 col-md-6 col-12 mt-3" style="padding: 5px !important">
                                <div class="d-none" style="display: none;">
                                    <asp:TextBox ID="tbSelectedItems" runat="server" ClientIDMode="Static" Text="0" />
                                </div>                        

                                <telerik:RadGrid ID="rgCreditRecommendations" runat="server" EnableViewState="false" AllowPaging="False" AllowSorting="False" AutoGenerateColumns="False" Culture="es-ES" EnableHeaderContextMenu="False" Width="100%" AllowFilteringByColumn="True" GroupingSettings-CaseSensitive="false" MasterTableView-GroupLoadMode="Client" DataSourceID="sqlCriteriaGroup" Skin="Material" Height="510px" AllowMultiRowSelection="true" EnableHierarchyExpandAll="false" MasterTableView-HierarchyDefaultExpanded="true" OnItemDataBound="rgCreditRecommendations_ItemDataBound" OnPreRender="rgCreditRecommendations_PreRender" MasterTableView-ExpandCollapseColumn-Visible="true">
                                    <GroupingSettings CollapseAllTooltip="Collapse all groups" />
                                    <ClientSettings EnableAlternatingItems="false" Scrolling-UseStaticHeaders="true">
                                        <Selecting AllowRowSelect="true" EnableDragToSelectRows="true" UseClientSelectColumnOnly="true" />
                                        <Scrolling AllowScroll="True" UseStaticHeaders="True" />
                                        <ClientEvents OnGridCreated="GridCreated" OnRowClick="toggleSelection" OnRowDblClick="RowDblClickHighlightCriteria" OnRowSelected="RowSelected" OnRowDeselected="RowSelected" OnRowSelecting="RowSelecting"/>
                                    </ClientSettings>
                                  <MasterTableView Name="Master" DataKeyNames="Criteria" DataSourceID="sqlCriteriaGroup" HierarchyLoadMode="Client" CommandItemDisplay="None" AllowFilteringByColumn="false" ItemStyle-Font-Bold="true" AlternatingItemStyle-Font-Bold="true" HierarchyDefaultExpanded="true" >
                                      <CommandItemSettings ShowExportToWordButton="False"
                                            ShowAddNewRecordButton="False" ShowRefreshButton="False" ShowExportToExcelButton="True" />
                                        <DetailTables>
                                            <telerik:GridTableView Name="ChildGridDetails" DataKeyNames="Criteria" ClientDataKeyNames="CriteriaID" DataSourceID="sqlCriteriaDetails" Width="100%" runat="server" CommandItemDisplay="None" AllowFilteringByColumn="false" CommandItemSettings-ShowAddNewRecordButton="false" HeaderStyle-Font-Bold="true" AllowAutomaticUpdates="True" HierarchyLoadMode="Client" AllowSorting="true" AllowMultiColumnSorting="true" HierarchyDefaultExpanded="true">
                                                <ParentTableRelation>
                                                    <telerik:GridRelationFields DetailKeyField="Criteria" MasterKeyField="Criteria"></telerik:GridRelationFields>
                                                </ParentTableRelation>
                                                <Columns>
                                                    <telerik:GridBoundColumn DataField="ExhibitID" UniqueName="ExhibitID" Display="false" HeaderStyle-Width="80px">
                                                    </telerik:GridBoundColumn>                                           
                                                    <telerik:GridBoundColumn DataField="AceType" UniqueName="EntityType" Display="false" HeaderStyle-Width="80px">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn DataField="Occupation" UniqueName="Occupation" Display="false" HeaderStyle-Width="80px">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn DataField="CriteriaID" UniqueName="CriteriaID" Display="false" HeaderStyle-Width="80px">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn DataField="Criteria" UniqueName="Criteria" Display="false" HeaderStyle-Width="80px">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn DataField="Criteria" UniqueName="SelectedCriteria" Display="false" HeaderStyle-Width="80px">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridClientSelectColumn UniqueName="selectCheckbox" HeaderStyle-Width="30px"></telerik:GridClientSelectColumn>
                                                    <telerik:GridBoundColumn DataField="AceID" HeaderText="Exhibit ID" SortExpression="AceID" UniqueName="AceID" HeaderStyle-Font-Bold="true" HeaderStyle-Width="105px">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn DataField="AceType" UniqueName="AceType" Display="false" HeaderStyle-Width="80px">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn DataField="AceTypeDesc" UniqueName="AceTypeDesc" Display="true" HeaderText="Source" HeaderStyle-Width="50px">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridDateTimeColumn DataField="TeamRevd" DataType="System.DateTime" DataFormatString="{0:MM/dd/yyyy}"
                                                        HeaderText="Team Revd" SortExpression="TeamRevd" UniqueName="TeamRevd" HeaderStyle-Font-Bold="true" HeaderStyle-Width="90px" AllowFiltering="true" CurrentFilterFunction="GreaterThan" AutoPostBackOnFilter="false" FilterControlWidth="80px">
                                                    </telerik:GridDateTimeColumn>
                                                    <telerik:GridDateTimeColumn DataField="StartDate" UniqueName="StartDate" Display="false" DataFormatString="{0:MM/dd/yyyy}" HeaderStyle-Width="80px" />
                                                    <telerik:GridDateTimeColumn DataField="EndDate" UniqueName="EndDate" Display="false" DataFormatString="{0:MM/dd/yyyy}" HeaderStyle-Width="80px" />
                                                    <telerik:GridDateTimeColumn DataField="VersionNumber" UniqueName="VersionNumber" HeaderText="Version" AllowFiltering="false" HeaderStyle-Width="55px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" />
                                                    <telerik:GridBoundColumn DataField="ExhibitDate" HeaderStyle-Width="90px" HeaderText="Exhibit Date" AllowFiltering="false" SortExpression="ExhibitDate" UniqueName="ExhibitDate" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" EnableHeaderContextMenu="false">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn DataField="Title" Display="false" HeaderText="Title" SortExpression="Title" UniqueName="Title" HeaderStyle-Font-Bold="true" HeaderStyle-Width="250px">
                                                    </telerik:GridBoundColumn>
                                                    <%--<telerik:GridBoundColumn DataField="ExhibitDisplay" HeaderText="Exhibit Display" SortExpression="ExhibitDisplay" UniqueName="ExhibitDisplay" HeaderStyle-Font-Bold="true" Display="false">
                                                    </telerik:GridBoundColumn>--%>
                                                    <telerik:GridTemplateColumn UniqueName="ExhibitLink" HeaderText="Title" SortExpression="Title" HeaderStyle-Width="250px" >
                                                        <ItemTemplate>
                                                            <asp:HyperLink runat="server" ID="hlExhibit" Text="" Font-Underline="true"></asp:HyperLink>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>   
                                                    <telerik:GridBoundColumn DataField="CourseNumber" UniqueName="CourseNumber" HeaderText="Course Num" AllowFiltering="false" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" />
                                                    <telerik:GridBoundColumn DataField="Level" UniqueName="Level" HeaderText="Level" AllowFiltering="false" HeaderStyle-Width="55px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" />
                                                    <telerik:GridBoundColumn DataField="SkillLevel" UniqueName="SkillLevel" HeaderText="Skill Level" AllowFiltering="false" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" />
                                                </Columns>
                                            </telerik:GridTableView>
                                        </DetailTables>
                                        <Columns>
                                            <telerik:GridTemplateColumn UniqueName="Condition" HeaderText="" HeaderStyle-Width="95px" Display="false">
                                                <ItemTemplate>
                                                    <telerik:RadComboBox ID="rcbCondition" runat="server" Width="80px" DropDownAutoWidth="Enabled" ToolTip="Use the & / Or condition to indicate the credit recommendations relationship that justifies this articulation" Font-Bold="true">
                                                        <Items>
                                                    
                                                            <telerik:RadComboBoxItem Value="1" Text="&" />
                                                            <telerik:RadComboBoxItem Value="2" Text="Or" />
                                                        </Items>
                                                    </telerik:RadComboBox>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>                                          
                                            <telerik:GridBoundColumn DataField="CriteriaDescription" HeaderText="Credit Recommendation" SortExpression="CriteriaDescription" UniqueName="CriteriaDescription" HeaderStyle-Font-Bold="true" Display="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Criteria" FilterControlAltText="Filter Criteria column" HeaderText="Credit Recommendation" SortExpression="Criteria" UniqueName="Criteria" HeaderStyle-Font-Bold="true" ReadOnly="true" ItemStyle-Font-Bold="true" ItemStyle-CssClass="myClass" HeaderStyle-Font-Size="20" HeaderStyle-CssClass="myClass">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Occurances" HeaderText="Occurences" SortExpression="Occurances" UniqueName="Occurances" HeaderStyle-Font-Bold="true" ItemStyle-Font-Bold="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" Display="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridDropDownColumn DataField="Condition" FilterControlAltText="Filter Condition column" HeaderText="&/or" SortExpression="Condition" UniqueName="Condition" DataSourceID="sqlConditions" ListTextField="ConditionSymbol" EmptyListItemValue="" ListValueField="id" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" AllowFiltering="false" Visible="false"  EnableHeaderContextMenu="false">
                                            </telerik:GridDropDownColumn>
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>


                                <asp:SqlDataSource runat="server" ID="sqlCriteriaGroup" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" ProviderName="System.Data.SqlClient" SelectCommand="GetCriteriaGroup" CancelSelectOnNullParameter="false" SelectCommandType="StoredProcedure">
                                    <SelectParameters>
                                        <asp:ControlParameter Name="SelectedCriteria" DbType="String" ControlID="hfSelectedCriteria" PropertyName="Value" />
                                        <asp:ControlParameter Name="outline_id" Type="String" ControlID="hfSelectedCourse" PropertyName="Value" />
                                        <asp:ControlParameter ControlID="hfExcludeArticulationOverYears" DbType="Int32" Name="ExcludeArticulationOverYears" PropertyName="Value" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                                <asp:SqlDataSource runat="server" ID="sqlCriteriaDetails" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" ProviderName="System.Data.SqlClient" SelectCommand="GetCriteriaDetails" SelectCommandType="StoredProcedure" CancelSelectOnNullParameter="false">
                                    <SelectParameters>
                                        <asp:Parameter Name="Criteria" DbType="String" />
                                        <asp:ControlParameter Name="outline_id" Type="String" ControlID="hfSelectedCourse" PropertyName="Value" />
                                        <asp:ControlParameter ControlID="hfExcludeArticulationOverYears" DbType="Int32" Name="ExcludeArticulationOverYears" PropertyName="Value" />
                                        <asp:SessionParameter Name="SelectedAceID" SessionField="SelectedAceID" Type="String" ConvertEmptyStringToNull="true" />
                                        <asp:SessionParameter Name="SelectedAceExhibitID" SessionField="SelectedAceExhibitID" Type="String" ConvertEmptyStringToNull="true"  />
                                        <asp:SessionParameter Name="SelectedCriteriaID" SessionField="SelectedCriteriaID" Type="Int32" ConvertEmptyStringToNull="true"  />
                                        <asp:Parameter Name="Source" Type="Int32" DefaultValue="1" /> 
                                    </SelectParameters>
                                </asp:SqlDataSource>
                                <asp:SqlDataSource runat="server" ID="sqlConditions" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" ProviderName="System.Data.SqlClient" SelectCommand="select * from tblLookupConditions" CancelSelectOnNullParameter="false"></asp:SqlDataSource>
                                <div class="row mt-1">
                                    <div class="col-4">
                                        <h3 style="display:none;" class="mb-3 mt-3">Notes : </h3>
                                    </div>
                                    <div class="col-8 d-flex justify-content-center">
                                        <telerik:RadAsyncUpload Localization-Select="Upload Document(s)" Visible="false" RenderMode="Lightweight" runat="server" ID="AsyncUpload1" MultipleFileSelection="Disabled" Width="200px" />
                                        <telerik:RadProgressArea RenderMode="Lightweight" runat="server" Visible="false" ID="RadProgressArea1" />
                                    </div>
                                </div>
                       
                            </div>
                            <div class="col-lg-5 col-md-12 col-12 mt-3" style="padding: 5px !important">                                
                                <telerik:RadLabel ID="rlSelectedCRiteria" Font-Bold="true" runat="server" CssClass="hidden-label"></telerik:RadLabel>
                                <div class="text-center p-2" style="background: #F1F1F1; color: #455A64; font-size: 18px; border: 1px solid #CFD8DC; z-index: 9999;">
                                    Exhibit Information
                                </div>
                                <div class="text-center mt-2" id="defaultMessage">
                                    Click an exhibit title to view this information
                                </div>                        
                                <div class="text-center scrollable-div" id="exhibitDetails">
                                    show info exhibit
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div>
                     <div class="row mt-1 d-flex justify-content-end">
                         <telerik:RadTextBox ID="rtbNotes" runat="server" InputType="Text" TextMode="MultiLine" Visible="false" Rows="4" Skin="Metro" Width="100%"></telerik:RadTextBox>
                         <telerik:RadButton ID="rbFinish" runat="server" Text="Articulate" Width="120px" Primary="true" ValidationGroup="CriteriaValidation" CausesValidation="true" AutoPostBack="false" CssClass="m-3" OnClientClicked="rbFinish_ClientClicked"></telerik:RadButton>
                         <telerik:RadButton ID="rbClose" runat="server" Text="Cancel" Width="80px" OnClick="rbClose_Click" CausesValidation="false" AutoPostBack="true" CssClass="m-3"></telerik:RadButton>
                     </div>
                </div>
            </div>
            <telerik:RadNotification RenderMode="Lightweight" ID="rnMessage" runat="server" Text="" Position="TopCenter" AutoCloseDelay="2000" Width="350" Height="110" Title="Notification" EnableRoundedCorners="false">
            </telerik:RadNotification>

            
            <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager1" runat="server">
                <Windows>
                    <telerik:RadWindow RenderMode="Lightweight" ID="modalConfirm" runat="server" Title="" Width="550px" Height="300px" Behaviors="None" Modal="true" VisibleStatusbar="false">
                        <ContentTemplate>
                            <uc1:ChangeAmbassadorRole runat="server" id="ucChangeAmbassadorRole" />
                        </ContentTemplate>
                    </telerik:RadWindow>
                    <telerik:RadWindow RenderMode="Lightweight" ID="rwConfirmCreateArticulation" runat="server" Title="" Width="550px" Height="300px" Behaviors="None" Modal="true" VisibleStatusbar="false">
                        <ContentTemplate>
                            <uc1:ConfirmCreateArticulation runat="server" id="ucConfirmCreateArticulation" />
                        </ContentTemplate>
                    </telerik:RadWindow>
                    <telerik:RadWindow ID="rwArticulationPresubmission" runat="server" Modal="true" Width="800px" Height="650px" Behaviors="Move, Resize" KeepInScreenBounds="true" VisibleStatusbar="false" Title="Pre-submission Validation"/>
                </Windows>
            </telerik:RadWindowManager>
            <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager2" runat="server">
            </telerik:RadWindowManager>
        </telerik:RadAjaxPanel>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
    </form>
    <!-- jQuery -->
    <!-- jQuery -->
    <script src="<%= this.ResolveUrl("~/Common/vendors/jquery/dist/jquery.min.js") %>"></script>
    <!-- Bootstrap -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.0/dist/js/bootstrap.bundle.min.js" integrity="sha384-U1DAWAznBHeqEIlVSCgzq+c9gqGAJn5c/t99JyeKa9xxaYpSvHU5awsuZVVFIhvj" crossorigin="anonymous"></script>
    <!-- Custom Theme Scripts -->
    <script src="<%= this.ResolveUrl("~/Common/js/main.js") %>?ver=<%=DateTime.Now.Ticks.ToString()%>"></script>
    
    <script>
        sessionStorage.setItem('selectedItems', JSON.stringify(null));
        function RowSelecting(sender, args) {
            if (args.get_tableView().get_name() == "ChildGridCriteria" || args.get_tableView().get_name() == "Master") {
                args.set_cancel(true)
            }
        }

        function RowSelected(sender, args) {
            var grid = sender;
            let selected = grid.get_selectedItems();
            document.getElementById('<%=tbSelectedItems.ClientID %>').value = selected.length;
        }

        function SelectedIndexChanged(sender, args) {
            StoreSelectedItems();
        }

        function StoreSelectedItems() {
            var selected = $find("<%=rgCreditRecommendations.ClientID%>").get_detailTables()[0].get_selectedItems();
            var selectedItems = [];

            for (var i = 0; i < selected.length; i++) {
                var item = selected[i];
                var dataKeyValue = item.getDataKeyValue("CriteriaID");
                selectedItems.push(dataKeyValue);
            }
            sessionStorage.setItem('selectedItems', JSON.stringify(selectedItems));
        }

        function SelectAllItems() {
            var dataItems = $find("<%=rgCreditRecommendations.ClientID%>").get_detailTables()[0].get_dataItems();

            for (var i = 0; i < dataItems.length; i++) {
                var item = dataItems[i];
                item.set_selected(1);
            }
        }

        function restoreSelectedItems() {
            var dataItems = $find("<%=rgCreditRecommendations.ClientID%>").get_detailTables()[0].get_dataItems();
            var sessionStorageSelectedItems = sessionStorage.getItem('selectedItems');
            if (sessionStorageSelectedItems !== null && sessionStorageSelectedItems !== 'null') {
                var selectedItems = JSON.parse(sessionStorageSelectedItems);
                for (var i = 0; i < dataItems.length; i++) {
                    var item = dataItems[i];
                    if (selectedItems.includes(item.getDataKeyValue("CriteriaID"))) {
                        item.set_selected(1);
                    }
                    else {
                        item.set_selected(0);
                    }
                }
            }
        }

        function CloseModal() {
            // GetRadWindow().close();
            setTimeout(function () {
                GetRadWindow().close();
            }, 0);
        }
        function toggleSelection(sender, args) {
            args.get_gridDataItem().set_selected(!args.get_gridDataItem().get_selected());
        }
        function GridCreated(sender, eventArgs) {
            ////gets the main table scrollArea HTLM element
            //var scrollArea = document.getElementById(sender.get_element().id + "_GridData");
            ////var row = sender.get_masterTableView().get_selectedItems()[0];
            //var MasterTable = sender.get_masterTableView();
            //var row = MasterTable.get_dataItems()[0];
            //var selectedItem = row.get_nestedViews()[0].get_selectedItems()[0];

            ////if the position of the selected row is below the viewable grid area
            //if (selectedItem) {
            //    if ((selectedItem.get_element().offsetTop - scrollArea.scrollTop) + selectedItem.get_element().offsetHeight + 20 > scrollArea.offsetHeight) {
            //        //scroll down to selected row
            //        scrollArea.scrollTop = scrollArea.scrollTop + ((selectedItem.get_element().offsetTop - scrollArea.scrollTop) +
            //            selectedItem.get_element().offsetHeight - scrollArea.offsetHeight) + selectedItem.get_element().offsetHeight;
            //    }
            //    //if the position of the the selected row is above the viewable grid area
            //    else if ((selectedItem.get_element().offsetTop - scrollArea.scrollTop) < 0) {
            //        //scroll the selected row to the top
            //        scrollArea.scrollTop = selectedItem.get_element().offsetTop;
            //    }
            //}
        }

        // #1255 - show the ConfirmCreateArticulation user control
        function rbFinish_ClientClicked(sender, args) {
            if (!Page_IsValid) {
                return;
            }
            $find('<%=rwConfirmCreateArticulation.ClientID%>').show();
            $find('<%=rwArticulationPresubmission.ClientID%>').show();
        }

    </script>

    
<script type="text/javascript">
    var idcr = null;
    // Function to update tooltips for the expand/collapse icons
    function updateExpandCollapseTooltips() {

        var expandCollapseButtons = document.querySelectorAll('.rgExpand, .rgCollapse');


        expandCollapseButtons.forEach(function (button) {
            if (button.classList.contains('rgExpand')) {
                button.title = "Associated Exhibits";
            } else if (button.classList.contains('rgCollapse')) {
                button.title = "Associated Exhibits";
            }
        });
    }

    // Execute the function after the grid has been created
    function GridCreated(sender, args) {
        updateExpandCollapseTooltips();
        if (sessionStorage.getItem('selectedItems') == 'null') {
            SelectAllItems();
            StoreSelectedItems();
        }
        restoreSelectedItems();
    }

    // Ensure tooltips are updated whenever the page or partial postback is loaded
    Sys.Application.add_load(function () {
        updateExpandCollapseTooltips();
    });

    function getNormalizedText(element) {
        return Array.from(element.childNodes)
            .map(node => node.textContent.trim()) // Get text without removing HTML elements
            .join(" ") // Joining the complete text without losing structure
            .replace(/\s+/g, " ") // Normalize spaces
            .trim();
    }

    function setHighlight(element) {
        const clickedText = element.textContent.trim().toLowerCase();
        const creditReco = document.querySelectorAll("li.credit-rec");

        creditReco.forEach(td => {
            const value = getNormalizedText(td);
            const valueToLowerCase = getNormalizedText(td).toLowerCase();

            if (valueToLowerCase.endsWith(clickedText)) {
                const isHighlighted = td.classList.toggle("highlighted");

                if (isHighlighted) {
                    // Highlight only the exact text within the div
                    const highlightedText = value.replace(
                        new RegExp(`(${clickedText})`, "gi"),
                        '<span class="highlight">$1</span>'
                    );
                    td.innerHTML = highlightedText;

                    td.innerHTML = highlightedText;
                } else {
                    td.style.fontWeight = "";
                    td.textContent = clickedText;
                }
            }
        });
    }

    function setHighlightCR(event) {
        const tdElements = document.querySelectorAll("td.myClass");

        tdElements.forEach((td) => {
            setHighlight(td);
        });
    }

    function adjustPopupSize(width, height) {
        var oWindow = window.frameElement.radWindow;
        oWindow.setSize(width * 0.95, height * 0.95);
        oWindow.center();
    }

    function adjustUnitsLabel(btn, delta) {
        var $c = $(btn).closest('.unit-stepper');
        var $box = $c.find('.unit-input');

        var current = parseFloat($box.val() || $('#hfUnits').val() || "0");
        var minV = parseFloat($('#hfUnitsMin').val() || "1");
        var maxV = parseFloat($('#hfUnitsMax').val() || "15");

        var next = Math.round((current + delta) * 100) / 100; // step .25
        if (next < minV || next > maxV) return;

        $box.val(next.toFixed(2));       // visible value between − / +
        $('#hfUnits').val(next.toFixed(2)); // hidden value used on submit
    }

    // Detect if it is in a `RadWindow` and request size from the parent
    document.addEventListener("DOMContentLoaded", function () {
        // CreditRecommendations.aspx opened as a popup.
        if (window !== window.parent) {
            window.parent.postMessage("requestSize", "*");
        }
    });

    // Receive size from home page (if applicable)
    window.addEventListener("message", function (event) {
        if (event.data.type === "resizePopup") {
            adjustPopupSize(event.data.width, event.data.height);
        }
    }, false);

    // Receive size from home page (if applicable)
    window.addEventListener("message", function (event) {
        if (event.data.type === "resizePopup") {
            adjustPopupSize(event.data.width, event.data.height);
        }
    }, false);


    function parseUnitsFromText(t) {
        var m = /Units\s*:\s*([0-9]+(?:\.[0-9]+)?)/i.exec(t || "");
        return m ? parseFloat(m[1]) : null;
    }

    // Normalize to your step and clamp to min/max
    function normalizeUnits(v, min, max, step) {
        var n = parseFloat(v);
        if (isNaN(n)) n = min;
        n = Math.round(n / step) * step;
        if (max) n = Math.min(max, n);
        n = Math.max(min, n);
        return Math.round(n * 100) / 100;
    }

    function getTopUnitsBox() {
        // finds the top stepper textbox if it exists
        return document.querySelector('input[id$="txtManualUnits"]');
    }

    function onCourseChanged(sender) {
        var combo = sender;
        var text = combo.get_text();
        var u = parseUnitsFromText(text);
        if (u == null) return;

        var val = u.toFixed(2);

        var topBox = getTopUnitsBox();
        if (topBox) topBox.value = val;

        // update the label inside the repeater (if present)
        document.querySelectorAll('span[id$="unitsLabel"]').forEach(function (el) {
            el.textContent = val;
        });

        var hfU = document.getElementById("<%=hfUnits.ClientID%>");
        if (hfU) hfU.value = val;
    }

    function adjustUnits(delta) {
        var hfU = document.getElementById("<%=hfUnits.ClientID%>");
  var min  = parseFloat(document.getElementById("<%=hfUnitsMin.ClientID%>").value || "0");
    var max = parseFloat(document.getElementById("<%=hfUnitsMax.ClientID%>").value || "0");
    var step = 0.25;

    var cur = parseFloat(hfU && hfU.value ? hfU.value : "0");
    var next = normalizeUnits(cur + delta, min, max, step);

    var topBox = getTopUnitsBox();
    if (topBox) topBox.value = next.toFixed(2);

    document.querySelectorAll('span[id$="unitsLabel"]').forEach(function (el) {
        el.textContent = next.toFixed(2);
    });

    if (hfU) hfU.value = next.toFixed(2);

    selectCourseVariantByUnits(next); // keeps the RadComboBox selection in sync
}
</script>

</body>
</html>