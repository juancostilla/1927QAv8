<%@ Page Title="" Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="TOSAdmin.aspx.cs" Inherits="ems_app.modules.security.TOSAdmin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
    <style>
        .RadPdfViewer {
            height: 75vh !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="h2">Terms of Service Tracking</p>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:SqlDataSource ID="sqlTOSLogs" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" DeleteCommand="" SelectCommand="GetTOSLogs" SelectCommandType="StoredProcedure"></asp:SqlDataSource>
    
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1">
        <asp:HiddenField runat="server" ID="hfUserID" />
        <asp:HiddenField runat="server" ID="hvFilterByFacultySubject" />
        <asp:HiddenField runat="server" ID="hvSelectedSubjects" />
        <input type="hidden" id="hvShowDisabled" name="hvShowDenied" runat="server" />
        <div class="row">
            <div class="col-12">
                <telerik:RadTabStrip ID="RadTabStrip1" runat="server" SelectedIndex="0" MultiPageID="RadMultiPage2" CausesValidation="false">
                    <Tabs>
                        <telerik:RadTab Text="TOS Tracking Logs" Value="Tab1" PageViewID="rpvTab1"></telerik:RadTab>
                        <telerik:RadTab Text="Review Current Terms of Service" Value="Tab1" PageViewID="rpvTab2"></telerik:RadTab>
                    </Tabs>
                </telerik:RadTabStrip>
                <telerik:RadMultiPage ID="RadMultiPage2" runat="server" CssClass="RadMultiPage" SelectedIndex="0">

                    <telerik:RadPageView ID="rpvTab1" runat="server">
                        <telerik:RadGrid ID="rgLogs" runat="server" AllowFilteringByColumn="True" AllowPaging="True" AllowSorting="True" Culture="es-ES" DataSourceID="sqlTOSLogs" Width="100%">
                            <ClientSettings EnablePostBackOnRowClick="false">
                                <Selecting AllowRowSelect="true" />
                                <ClientEvents OnFilterMenuShowing="FilteringMenu" />
                                <Scrolling AllowScroll="true" ScrollHeight="850px" />
                            </ClientSettings>
                            <ExportSettings HideStructureColumns="false" ExportOnlyData="True" OpenInNewWindow="True" IgnorePaging="True" Excel-AutoFitColumnWidth="AutoFitExpandOnly" FileName="ErrorTrackingEvents" Excel-WorksheetName="Users" Excel-Format="Xlsx">
                            </ExportSettings>
                            <GroupingSettings CaseSensitive="false" />
                            <MasterTableView AutoGenerateColumns="False" DataKeyNames="UserTOSAcceptanceID" DataSourceID="sqlTOSLogs" PageSize="10" AllowSorting="true" AllowPaging="true" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true" CommandItemSettings-ShowExportToExcelButton="true" CommandItemSettings-ExportToExcelText="Export to Excel" CommandItemSettings-ShowAddNewRecordButton="false" CommandItemSettings-ShowRefreshButton="false" CommandItemDisplay="Top">
                                <Columns>
                                    <telerik:GridBoundColumn DataField="UserTOSAcceptanceID" FilterControlAltText="Filter Acceptance ID" HeaderText="Acceptance ID" SortExpression="UserTOSAcceptanceID" UniqueName="UserTOSAcceptanceID" CurrentFilterFunction="Contains" AutoPostBackOnFilter="false" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="College" FilterControlAltText="Filter College" HeaderText="College" SortExpression="College" UniqueName="College" CurrentFilterFunction="Contains" AutoPostBackOnFilter="false" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="UserID" FilterControlAltText="Filter User ID" HeaderText="User ID" SortExpression="UserID" UniqueName="UserID" CurrentFilterFunction="Contains" AutoPostBackOnFilter="false" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="UserName" FilterControlAltText="Filter UserName" HeaderText="User Name" SortExpression="UserName" UniqueName="UserName" CurrentFilterFunction="Contains" AutoPostBackOnFilter="false" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridDateTimeColumn DataField="Timestamp" DataType="System.DateTime" FilterControlAltText="Filter Date column" HeaderText="Date/Time" SortExpression="Timestamp" UniqueName="Timestamp" DataFormatString="{0:MM/dd/yyyy HH:mm:ss}" AllowFiltering="true" AutoPostBackOnFilter="false" PickerType="DatePicker" FilterControlWidth="140px" HeaderStyle-Width="120px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">
                                    </telerik:GridDateTimeColumn>
                                    <telerik:GridBoundColumn DataField="TOSVersion" FilterControlAltText="Filter TOS Version" HeaderText="TOS Version" SortExpression="TOSVersion" UniqueName="TOSVersion" CurrentFilterFunction="Contains" AutoPostBackOnFilter="false" ReadOnly="true" FilterControlWidth="250px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </telerik:RadPageView>

                    <telerik:RadPageView ID="rpvTab2" runat="server">
                        <telerik:RadPdfViewer runat="server" ID="RadPdfViewer1" RenderMode="Lightweight" Width="100%" Scale="1.25">
                        </telerik:RadPdfViewer>
                    </telerik:RadPageView>
                </telerik:RadMultiPage>

            </div>
        </div>

    </telerik:RadAjaxPanel>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>

</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/pdf.js/2.2.2/pdf.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/pdf.js/2.2.2/pdf.worker.js"></script>
    <script type="text/javascript">
        window.pdfjsLib.GlobalWorkerOptions.workerSrc = 'https://cdnjs.cloudflare.com/ajax/libs/pdf.js/2.2.2/pdf.worker.js';
    </script>
</asp:Content>
