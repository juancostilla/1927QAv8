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
                <telerik:RadTabStrip ID="RadTabStrip1" runat="server" SelectedIndex="0" MultiPageID="RadMultiPage2" CausesValidation="false">
                    <Tabs>
                        <telerik:RadTab Text="Error Tracking" Value="Tab1" PageViewID="rpvTab1"></telerik:RadTab>
                        <telerik:RadTab Text="metric Tracking" Value="Tab2" PageViewID="rpvTab2"></telerik:RadTab>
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
