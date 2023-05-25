<%@ Page Title="" Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="ExhibitList.aspx.cs" Inherits="ems_app.modules.cpl.ExhibitList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="h2">Credit for Prior Learning (CPL) Exhibits</p>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1" ClientEvents-OnRequestStart="onRequestStart">
        <asp:HiddenField ID="hfCollegeID" runat="server" ClientIDMode="Static" />
        <telerik:RadWindowManager ID="RadWindowManager1" runat="server" EnableViewState="false" Modal="false"></telerik:RadWindowManager>
        <h2>CPL Exhibits</h2>
        <%--<p class="alert alert-warning mt-3" style="text-align:center;font-weight:bold">*** Beta Release ***</p>--%>
        <br />
        <asp:SqlDataSource ID="sqlExhibits" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT T.Description, E.* FROM [dbo].[CPLExhibit] E JOIN [CPLExhibitType] T ON E.CPLType = T.ID WHERE E.CollegeID = @CollegeID" DeleteCommand="DELETE FROM [CPLExhibit] WHERE ID = @ID" DeleteCommandType="Text">
            <SelectParameters>
                <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeID" Type="Int32" />
            </SelectParameters>
            <DeleteParameters>
                <asp:Parameter Name="ID" Type="Int32" />
            </DeleteParameters>
        </asp:SqlDataSource>
        <telerik:RadGrid ID="rgCPLExhibits" runat="server" CellSpacing="-1" DataSourceID="sqlExhibits" AllowFilteringByColumn="False" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" GroupPanelPosition="Top" Width="100%" AllowAutomaticDeletes="true" OnItemCommand="rgCPLExhibits_ItemCommand">
            <ExportSettings ExportOnlyData="true" FileName="CPLExhibits" IgnorePaging="true" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Biff" OpenInNewWindow="true">
            </ExportSettings>
            <GroupingSettings CaseSensitive="false" />
            <ClientSettings AllowColumnsReorder="true" ReorderColumnsOnClient="true" EnableRowHoverStyle="true">
                <Selecting AllowRowSelect="True" EnableDragToSelectRows="false"></Selecting>
            </ClientSettings>
            <MasterTableView DataSourceID="sqlExhibits" DataKeyNames="ID" CommandItemDisplay="Top" PageSize="12" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true" CommandItemSettings-SaveChangesText="Save" EditFormSettings-EditColumn-EditText="Save">
                <CommandItemTemplate>
                    <div class="commandItems">
                        <telerik:RadButton runat="server" ID="btnMoveForward" ButtonType="StandardButton" NavigateUrl="Exhibits.aspx" Target="_blank" Text="MoveForward" ToolTip="Add new Exhibit">
                            <ContentTemplate>
                                <i class='fa fa-save'></i><span class="txtMoveForward"> Add Exhibit</span>
                            </ContentTemplate>
                        </telerik:RadButton>
                        <telerik:RadButton ID="btnExcel" runat="server" Text=" Export" ButtonType="StandardButton" CommandName="ExportToExcel" ToolTip="Click here to export Exhibits">
                            <ContentTemplate>
                                <i class='fa fa-file-excel-o'></i> Export to Excel
                            </ContentTemplate>
                        </telerik:RadButton>
                    </div>
                </CommandItemTemplate>
                <CommandItemSettings ShowExportToExcelButton="true" ShowAddNewRecordButton="false" ShowRefreshButton="false" />
                <Columns>
                    <telerik:GridBoundColumn DataField="ID" UniqueName="ID" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn SortExpression="Description" HeaderText="CPL Type" DataField="Description" UniqueName="Description" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" EmptyDataText="">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn SortExpression="AceID" HeaderText="MAP ID" DataField="AceID" UniqueName="AceID" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" EmptyDataText="">
                    </telerik:GridBoundColumn>
                    <telerik:GridDateTimeColumn DataField="TeamRevd" DataType="System.DateTime" FilterControlAltText="Filter TeamRevd column" HeaderText="TeamRevd Date" SortExpression="TeamRevd" UniqueName="TeamRevd" DataFormatString="{0:MM/dd/yyyy}" AutoPostBackOnFilter="true" PickerType="DatePicker" FilterControlWidth="110px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="120px" HeaderStyle-Font-Bold="true" CurrentFilterFunction="Between" EnableRangeFiltering="true" EnableHeaderContextMenu="false">
                        <ItemStyle HorizontalAlign="Center" />
                    </telerik:GridDateTimeColumn>
                    <telerik:GridBoundColumn SortExpression="CPLName" HeaderText="CPL Name" DataField="CPLName" UniqueName="CPLName" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" EmptyDataText="">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn SortExpression="UniformTitle" HeaderText="Uniform Title" DataField="UniformTitle" UniqueName="UniformTitle" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" EmptyDataText="">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn SortExpression="Revision" HeaderText="Revision" DataField="Revision" UniqueName="Revision" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" EmptyDataText="">
                    </telerik:GridBoundColumn>
                    <telerik:GridButtonColumn ButtonType="LinkButton" UniqueName="EditCommandColumn" HeaderStyle-HorizontalAlign="Center" CommandName="EditExhibit" ItemStyle-HorizontalAlign="Center" HeaderText="Edit" Text="Edit" Exportable="false">
                    </telerik:GridButtonColumn>
                    <telerik:GridButtonColumn ButtonType="FontIconButton" CommandName="Delete" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ConfirmDialogType="RadWindow" ConfirmText="Are you sure you want to delete this Exhibit ?" ConfirmTitle="Delete" HeaderStyle-Width="50px" HeaderText="Delete" Text="Delete" UniqueName="DeleteColumn" Exportable="false">
                        <HeaderStyle Width="50px" />
                    </telerik:GridButtonColumn>
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>
    </telerik:RadAjaxPanel>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
    <script>
        function onRequestStart(sender, args) {
            if (args.get_eventTarget().indexOf("btnExcel") >= 0) {
                args.set_enableAjax(false);
                document.forms[0].target = "_blank";
            }
        }
    </script>
</asp:Content>
