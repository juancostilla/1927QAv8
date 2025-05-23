<%@ Page Title="" Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="EventLog.aspx.cs" Inherits="ems_app.modules.security.EventLog" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
    <style>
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

        .sr-only {
          position: absolute;
          width: 1px;
          height: 1px;
          padding: 0;
          margin: -1px;
          overflow: hidden;
          clip: rect(0, 0, 0, 0);
          white-space: nowrap;
          border: 0;
        }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="h2">Map Error Tracking</p>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:SqlDataSource ID="sqlLogs" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" DeleteCommand="" SelectCommand="GetMAPErrorLogs" SelectCommandType="StoredProcedure"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlMetrics" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" DeleteCommand="" SelectCommand="GetMAPEventLogs" SelectCommandType="StoredProcedure"></asp:SqlDataSource>
    <telerik:RadWindowManager ID="RadWindowManager11" runat="server" OnClientClose="closeRadWindow" EnableViewState="false" AsyncPostBackTimeout="300" OnAsyncPostBackError="RadScriptManager11_AsyncPostBackError">
        <Windows>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalConfirm" runat="server" Title="" Width="550px" Height="250px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
                <ContentTemplate>
                    <div class="row">
                        <div class="col" style="text-align: center">
                            <p>
                                <h5>If this document has been reviewed and verified select OK. Warning: this action can not be undone</h5>
                            </p>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col" style="text-align: right">
                        </div>
                        <div class="col" style="text-align: left">
                            <telerik:RadButton ID="btnCancelConfirm" runat="server" Text="Cancel" OnClientClicked="CancelModalConfirm" AutoPostBack="false"></telerik:RadButton>
                        </div>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1">
        <asp:HiddenField runat="server" ID="hfUserID" />
        <asp:HiddenField runat="server" ID="hvFilterByFacultySubject" />
        <asp:HiddenField runat="server" ID="hvSelectedSubjects" />
        <input type="hidden" id="hvShowDisabled" name="hvShowDenied" runat="server" />
        <div class="row">
            <div class="col-12">
                <telerik:RadTabStrip ID="RadTabStrip1" runat="server" SelectedIndex="0" MultiPageID="RadMultiPage2" CausesValidation="false" OnTabClick="RadTabStrip1_TabClick">
                    <Tabs>
                        <telerik:RadTab Text="Error Tracking" Value="Tab1" PageViewID="rpvTab1"></telerik:RadTab>
                        <telerik:RadTab Text="metric Tracking" Value="Tab2" PageViewID="rpvTab2"></telerik:RadTab>
                        <telerik:RadTab Text="Map Reports" Value="Tab3" PageViewID="rpvTab3"></telerik:RadTab>
                    </Tabs>
                </telerik:RadTabStrip>
                <telerik:RadMultiPage ID="RadMultiPage2" runat="server" CssClass="RadMultiPage" SelectedIndex="0">

                    <telerik:RadPageView ID="rpvTab1" runat="server">
                        <telerik:RadGrid ID="rgLogs" runat="server" AllowFilteringByColumn="True" AllowPaging="True" AllowSorting="True" Culture="es-ES" DataSourceID="sqlLogs" Width="100%">
                            <ClientSettings EnablePostBackOnRowClick="true">
                                <Selecting AllowRowSelect="true" />
                                <ClientEvents OnFilterMenuShowing="FilteringMenu" />
                                <Scrolling AllowScroll="true" ScrollHeight="850px" />
                            </ClientSettings>
                            <ExportSettings HideStructureColumns="false" ExportOnlyData="True" OpenInNewWindow="True" IgnorePaging="True" Excel-AutoFitColumnWidth="AutoFitExpandOnly" FileName="ErrorTrackingEvents" Excel-WorksheetName="Users" Excel-Format="Xlsx">
                            </ExportSettings>
                            <GroupingSettings CaseSensitive="false" />
                            <MasterTableView AutoGenerateColumns="False" DataKeyNames="ApplicationLogId" DataSourceID="sqlLogs" PageSize="10" AllowSorting="true" AllowPaging="true" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true" CommandItemSettings-ShowExportToExcelButton="true" CommandItemSettings-ExportToExcelText="Export to Excel" CommandItemSettings-ShowAddNewRecordButton="false" CommandItemSettings-ShowRefreshButton="false" CommandItemDisplay="Top">
                                <Columns>
                                    <telerik:GridBoundColumn DataField="College" FilterControlAltText="Filter College where happened the event" HeaderText="College" SortExpression="College" UniqueName="College" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridDateTimeColumn DataField="Date" DataType="System.DateTime" FilterControlAltText="Filter Date column" HeaderText="Date/Time" SortExpression="effective_start_date" UniqueName="Date" DataFormatString="{0:MM/dd/yyyy hh:mm:ss tt}" AllowFiltering="true" AutoPostBackOnFilter="true" PickerType="DatePicker" FilterControlWidth="140px" HeaderStyle-Width="120px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">
                                    </telerik:GridDateTimeColumn>
                                    <telerik:GridBoundColumn DataField="UserMessage" FilterControlAltText="Filter UserMessage column" HeaderText="User Message" SortExpression="UserMessage" UniqueName="UserMessage" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="250px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="TrakingID" FilterControlAltText="Filter Traking ID column" HeaderText="Traking ID" SortExpression="TrakingID" UniqueName="TrakingID" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="250px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="exception" FilterControlAltText="Filter Details of Error column" HeaderText="Details of Error" SortExpression="exception" UniqueName="exception" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="70px" HeaderStyle-Width="70px" Display="true" FooterStyle-Width="70px" ItemStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                     <telerik:GridBoundColumn DataField="Menu" FilterControlAltText="Filter Module column" HeaderText="Module" SortExpression="Menu" UniqueName="Menu" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="ActionTaken" FilterControlAltText="Filter Action Taken column" HeaderText="Action Taken" SortExpression="ActionTaken" UniqueName="ActionTaken" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="UserName" FilterControlAltText="Filter User Name column" HeaderText="User Name" SortExpression="UserName" UniqueName="UserName" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="FullName" FilterControlAltText="Filter Full Name column" HeaderText="First/Last Name" SortExpression="FullName" UniqueName="FullName" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="UserEmail" FilterControlAltText="Filter User Email column" HeaderText="User Email" SortExpression="UserEmail" UniqueName="UserEmail" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="ApplicationLogId" FilterControlAltText="Filter Id column" HeaderText="Id" SortExpression="Id" UniqueName="Id" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="0px" HeaderStyle-Width="0px" Display="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Type" FilterControlAltText="Filter Type column" HeaderText="Type" SortExpression="Type" UniqueName="Type" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px" Display="false">
                                    </telerik:GridBoundColumn>

                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </telerik:RadPageView>

                    <telerik:RadPageView ID="rpvTab2" runat="server">
                        <telerik:RadGrid ID="rgMetrics" runat="server" AllowFilteringByColumn="True" AllowPaging="True" AllowSorting="True" Culture="es-ES" DataSourceID="SqlMetrics" Width="100%">
                            <ClientSettings EnablePostBackOnRowClick="true">
                                <Selecting AllowRowSelect="true" />
                                <ClientEvents OnFilterMenuShowing="FilteringMenu" />
                                <Scrolling AllowScroll="true" ScrollHeight="850px" />
                            </ClientSettings>
                            <ExportSettings HideStructureColumns="false" ExportOnlyData="True" OpenInNewWindow="True" IgnorePaging="True" Excel-AutoFitColumnWidth="AutoFitExpandOnly" FileName="MetricTrackingEvents" Excel-WorksheetName="Users" Excel-Format="Xlsx">
                            </ExportSettings>
                            <GroupingSettings CaseSensitive="false" />
                            <MasterTableView AutoGenerateColumns="False" DataKeyNames="ApplicationLogId" DataSourceID="SqlMetrics" PageSize="10" AllowSorting="true" AllowPaging="true" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true" CommandItemSettings-ShowExportToExcelButton="true" CommandItemSettings-ExportToExcelText="Export to Excel" CommandItemSettings-ShowAddNewRecordButton="false" CommandItemSettings-ShowRefreshButton="false" CommandItemDisplay="Top">
                                <Columns>
                                     <telerik:GridBoundColumn DataField="College" FilterControlAltText="Filter College where happened the event" HeaderText="College" SortExpression="College" UniqueName="College" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridDateTimeColumn DataField="Date" DataType="System.DateTime" FilterControlAltText="Filter Date/Time column" HeaderText="Date/Time" SortExpression="effective_start_date" UniqueName="Date" DataFormatString="{0:MM/dd/yyyy hh:mm:ss tt}" AllowFiltering="true" AutoPostBackOnFilter="true" PickerType="DatePicker" FilterControlWidth="140px" HeaderStyle-Width="120px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">
                                    </telerik:GridDateTimeColumn>
                                    <telerik:GridBoundColumn DataField="UserMessage" FilterControlAltText="Filter UserMessage column" HeaderText="User Message" SortExpression="UserMessage" UniqueName="UserMessage" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="250px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="TrakingID" FilterControlAltText="Filter Traking ID column" HeaderText="Traking ID" SortExpression="TrakingID" UniqueName="TrakingID" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="250px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="exception" FilterControlAltText="Filter Description column" HeaderText="Description" SortExpression="exception" UniqueName="exception" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="70px" HeaderStyle-Width="70px" Display="true" FooterStyle-Width="70px" ItemStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Type" FilterControlAltText="Filter Type column" HeaderText="Type" SortExpression="Type" UniqueName="Type" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Menu" FilterControlAltText="Filter Module column" HeaderText="Module" SortExpression="Menu" UniqueName="Menu" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="UserName" FilterControlAltText="Filter User Name column" HeaderText="User Name" SortExpression="UserName" UniqueName="UserName" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="FullName" FilterControlAltText="Filter Full Name column" HeaderText="First/Last Name" SortExpression="FullName" UniqueName="FullName" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="UserEmail" FilterControlAltText="Filter User Email column" HeaderText="User Email" SortExpression="UserEmail" UniqueName="UserEmail" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                      <telerik:GridBoundColumn DataField="ApplicationLogId" FilterControlAltText="Filter Id column" HeaderText="Id" SortExpression="Id" UniqueName="Id" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="0px" HeaderStyle-Width="0px" Display="false">
                                     </telerik:GridBoundColumn>

                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </telerik:RadPageView>
                    <telerik:RadPageView ID="rpvTab3" runat="server">
                        <asp:SqlDataSource ID="sqlCollegeList" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" runat="server" SelectCommandType="StoredProcedure" SelectCommand="GetSuperUserCollegeList">
                            <SelectParameters>
                                <asp:SessionParameter Name="UserID" SessionField="UserID" Type="Int32" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                        <div class="container-fluid px-4 py-3 bg-light">
                            <h1 class="sr-only">MAP Dashboard</h1>
                            <div class="row">
                                <div class="col-6">
                                    <div class="d-flex justify-content-between">
                                        <h2 class="mb-4 fw-bold">MAP Success Metrics</h2>
                                    </div>
                                </div>
                                <div class="col-6">
                                    <div class="d-flex justify-content-end">
                                        <div class="form-group">
                                        <label for="ctl00_ContentPlaceHolder1_rcbColleges_Input" class="mt-1 mb-1">Select College:</label>
                                        <telerik:RadComboBox ID="rcbColleges" DataSourceID="sqlCollegeList" 
                                            DataTextField="College" DataValueField="CollegeID" 
                                            Height="400px" Width="190px" DropDownAutoWidth="Enabled" 
                                            runat="server" AutoPostBack="true" CssClass="mt-1 mb-1" 
                                            Filter="Contains"
                                            MarkFirstMatch="true"
                                            HighlightTemplatedItems="false"
                                            ClearButton="true"
                                            AppendDataBoundItems="true" OnSelectedIndexChanged="rcbColleges_SelectedIndexChanged">
                                        </telerik:RadComboBox>
                                            </div>
                                    </div>
                                </div>
                            </div>

                            <!-- Module Metrics -->
                            <div class="row mb-4">
                                <div class="col">
                                    <h3 class="fw-bold">Module Metrics</h3>
                                </div>
                            </div>
                            <div class="row mb-4">
                                <div class="col-md-4 mb-3">
                                    <div class="card shadow-sm border-0 h-100">
                                        <div class="card-body">
                                            <small class="text-muted fw-bold">Avg. Time to Applied Credits</small>
                                            <h3 class="mt-2"><asp:Label ID="lblAvgAppliedCreditsDays" runat="server" Text="-" /></h3>
                                            <p class="text-muted small">Key velocity metric</p>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4 mb-3">
                                </div>
                                <div class="col-md-4 mb-3">
                                </div>
                            </div>

                            <!-- Articulations in Process -->
                            <div class="row mb-4">
                                <div class="col">
                                    <h3 class="fw-bold">Articulation in Process</h3>
                                </div>
                            </div>
                            <div class="row mb-2">
                                <div class="col-md-6 mb-3">
                                    <div class="card shadow-sm border-0 h-100">
                                        <div class="card-body">
                                            <h3 class="fw-bold mb-2">Single College: Articulations in Process</h3>
                                            <div class="row">
                                                <div class="col-5">
                                                    <div class="d-flex justify-content-between">
                                                        <small class="text-muted">Approved</small><div class="fw-bold"><asp:Label ID="lblTotalApprovedArticulationsSingleCollege" runat="server" Text="-" /></div>
                                                    </div>
                                                    <div class="d-flex justify-content-between">
                                                        <small class="text-muted">Pending</small><div class="fw-bold"><asp:Label ID="lblTotalPendingArticulationsSingleCollege" runat="server" Text="-" /></div>
                                                    </div>
                                                </div>
                                                <div class="col-2"></div>
                                                <div class="col-5">
                                                    <div class="d-flex justify-content-between">
                                                        <small class="text-muted">Denied</small><div class="fw-bold"><asp:Label ID="lblTotalDeniedArticulationsSingleCollege" runat="server" Text="-" /></div>
                                                    </div>
                                                    <div class="d-flex justify-content-between">
                                                        <small class="text-muted">Implemented</small><div class="fw-bold"><asp:Label ID="lblTotalImplementedArticulationsSingleCollege" runat="server" Text="-" /></div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6 mb-3">
                                    <div class="card shadow-sm border-0 h-100">
                                        <div class="card-body">
                                            <h3 class="fw-bold mb-2">Shared Curriculum: Articulations in Process</h3>
                                            <div class="row">
                                                <div class="col-5">
                                                    <div class="d-flex justify-content-between">
                                                        <small class="text-muted">Approved</small><div class="fw-bold"><asp:Label ID="lblTotalApprovedArticulationsSisterCollege" runat="server" Text="-" /></div>
                                                    </div>
                                                    <div class="d-flex justify-content-between">
                                                        <small class="text-muted">Pending</small><div class="fw-bold"><asp:Label ID="lblTotalPendingArticulationsSisterCollege" runat="server" Text="-" /></div>
                                                    </div>
                                                </div>
                                                <div class="col-2"></div>
                                                <div class="col-5">
                                                    <div class="d-flex justify-content-between">
                                                        <small class="text-muted">Denied</small><div class="fw-bold"><asp:Label ID="lblTotalDeniedArticulationsSisterCollege" runat="server" Text="-" /></div>
                                                    </div>
                                                    <div class="d-flex justify-content-between">
                                                        <small class="text-muted">Implemented</small><div class="fw-bold"><asp:Label ID="lblTotalImplementedArticulationsSisterCollege" runat="server" Text="-" /></div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row mb-4">
                                <div class="col-md-4 mb-3">
                                    <div class="card shadow-sm border-0 h-100">
                                        <div class="card-body">
                                            <small class="text-muted fw-bold">Total Articulations</small>
                                            <h3 class="mt-2"><asp:Label ID="lblTotalArticulations" runat="server" Text="-" /></h3>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4 mb-3">
                                </div>
                                <div class="col-md-4 mb-3">
                                </div>
                            </div>

                            <!-- Student Intake -->
                            <div class="row mb-4">
                                <div class="col">
                                    <h3 class="fw-bold">Student Intake Module</h3>
                                </div>
                            </div>
                            <div class="row mb-2">
                                <div class="col-md-4 mb-3">
                                    <div class="card shadow-sm border-0 h-100">
                                        <div class="card-body">
                                            <small class="text-muted">Total Students in MAP</small>
                                            <h3><asp:Label ID="lblTotalStudentsMAPFilterableMilitaryCPL" runat="server" Text="-" /></h3>
                                            <%--<p class="small text-muted">Military: 876<br>CPL: 371</p>--%>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4 mb-3">
                                    <div class="card shadow-sm border-0 h-100">
                                        <div class="card-body">
                                            <small class="text-muted">College with Highest Count</small>
                                            <div class="fw-bold"><asp:Label ID="lblCollegeWithHighestStudent" runat="server" Text="-" /></div>
                                            <%--<h3>Norco College</h3>--%>
                                            <%--<p class="small text-muted">Student Count: 412</p>--%>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4 mb-3">
                                    <div class="card shadow-sm border-0 h-100">
                                        <div class="card-body">
                                            <small class="text-muted">Total Applied Credit</small>
                                            <h3><asp:Label ID="lblTotalAppliedCredits" runat="server" Text="-" /></h3>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <!-- Upload Methods + Deleted/Updates -->
                            <div class="row mb-2">
                                <div class="col-md-4 mb-3">
                                    <div class="card shadow-sm border-0 h-100">
                                        <div class="card-body">
                                            <small class="text-muted mb-4">Student Upload Methods</small>
                                            <br />
                                            <div class="d-flex justify-content-between">
                                                <p class="mb-1"><b>Manual Upload:</b></p><asp:Label ID="lblTotalStudentUploadedbyManually" runat="server" Text="-" />
                                            </div>
                                            <div class="d-flex justify-content-between">
                                                <p class="mb-1"><b>Batch Upload:</b></p><asp:Label ID="lblTotalStudentUploadedbyBatch" runat="server" Text="-" />
                                            </div>
                                            <div class="d-flex justify-content-between">
                                                <p class="mb-1"><b>Public Upload:</b></p><asp:Label ID="lblTotalStudentUploadedbyPublic" runat="server" Text="-" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4 mb-3">
                                </div>
                            </div>

                            <!-- CPL Status Lifecycle -->
                            <div class="row mb-2">
                                <div class="col-12">
                                    <div class="card shadow-sm border-0">
                                        <div class="card-body">
                                            <h3 class="mb-3 fw-bold">CPL Status Lifecycle</h3>
                                            <div class="table-responsive">
                                                <table class="table table-bordered table-striped align-middle text-center">
                                                    <thead class="table-light">
                                                        <tr>
                                                            <th>Status</th>
                                                            <th>Student Count</th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        <asp:Repeater ID="rptCPLStatusLifecycle" runat="server">
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Eval("StatusLifecycleProcess") %></td>
                                                                    <td><%# Eval("StudentCount") %></td>
                                                                </tr>
                                                            </ItemTemplate>
                                                        </asp:Repeater>
                                                    </tbody>
                                                </table>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <!-- Student Trends -->
                            <div class="row mb-2">
                                <div class="col-12">
                                    <div class="card shadow-sm border-0">
                                        <div class="card-body">
                                            <h3 class="mb-3 fw-bold">Colleges by how many students were added by day, week, month and year</h3>
                                            <div class="table-responsive">
                                                <table class="table table-bordered table-striped align-middle text-center">
                                                    <thead class="table-light">
                                                        <tr>
                                                            <th>Period</th>
                                                            <th>Value</th>
                                                            <th>New Students</th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        <asp:Repeater ID="rptStudentsAddedByPeriod" runat="server">
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Eval("PeriodType") %></td>
                                                                    <td><%# Eval("PeriodValue") %></td>
                                                                    <td><%# Eval("StudentCount") %></td>
                                                                </tr>
                                                            </ItemTemplate>
                                                        </asp:Repeater>
                                                    </tbody>
                                                </table>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <!-- Email Metrics -->
                            <div class="row mb-4">
                                <div class="col">
                                    <h3 class="fw-bold">Email Metrics</h3>
                                </div>
                            </div>
                            <div class="row mb-2">
                                <div class="col-md-6 mb-3">
                                    <div class="card shadow-sm border-0 h-100">
                                        <div class="card-body">
                                            <small class="text-muted">Total emails sent</small>
                                            <h3><asp:Label ID="lblTotalemailsSent" runat="server" Text="-" /></h3>
                                            <%--<p class="small text-muted">Military: 876<br>CPL: 371</p>--%>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6 mb-3">
                                    <div class="card shadow-sm border-0 h-100">
                                        <div class="card-body">
                                            <small class="text-muted">Total emails that fail to send</small>
                                            <h3><asp:Label ID="lblTotalFailedEmails" runat="server" Text="-" /></h3>
                                            <%--<h3>Norco College</h3>--%>
                                            <%--<p class="small text-muted">Student Count: 412</p>--%>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <!-- Emails Sent By Users -->
                            <div class="row mb-4">
                                <div class="col-12">
                                    <div class="card shadow-sm border-0">
                                        <div class="card-body">
                                            <h3 class="mb-3 fw-bold">Emails Sent By Users</h3>
                                            <div class="table-responsive">
                                                <table class="table table-bordered table-striped align-middle text-center">
                                                    <thead class="table-light">
                                                        <tr>
                                                            <th>User</th>
                                                            <th>Email</th>
                                                            <th>Role</th>
                                                            <th>Total Sent</th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        <asp:Repeater ID="rptEmailsSentByUsers" runat="server">
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Eval("FirstName") %> <%# Eval("LastName") %> (<%# Eval("UserName") %>)</td>
                                                                    <td><%# Eval("Email") %></td>
                                                                    <td><%# Eval("RoleName") %></td>
                                                                    <td><%# Eval("TotalEmailSent") %></td>
                                                                </tr>
                                                            </ItemTemplate>
                                                        </asp:Repeater>
                                                    </tbody>
                                                </table>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                        </div>

                    </telerik:RadPageView>
                </telerik:RadMultiPage>



                <br />

            </div>
        </div>

    </telerik:RadAjaxPanel>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>

</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
    <script type="text/javascript">
        function CancelModalConfirm() {
          //  var wnd = $find("<%=modalConfirm.ClientID %>");
            //  wnd.close();
        }
    </script>
</asp:Content>
