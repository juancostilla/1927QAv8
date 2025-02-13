<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MostCommonRecommendationsTable.aspx.cs" Inherits="MostCommonRecommendationsTable" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title></title>
    <!-- Bootstrap -->
    <link href="<%= this.ResolveUrl("~/Common/vendors/bootstrap/dist/css/bootstrap.min.css") %>" rel="stylesheet" />
    <!-- Font Awesome 6.2.1 -->
    <link href="<%= this.ResolveUrl("~/Common/vendors/fontawesome/css/all.css") %>" rel="stylesheet"/>
    <!-- FA styles for unicode icons -->
    <link href="<%= this.ResolveUrl("~/Common/styles/fontawesomeicons.css") %>" rel="stylesheet"/>
    <!-- Custom Theme Style -->
    <link href="<%= this.ResolveUrl("~/Common/build/css/custom.css") %>?v=<%=DateTime.Now.Ticks.ToString()%>" rel="stylesheet" />
    <style>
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
        .table-responsive .RadGrid_Material .rgRow > td > a,.table-responsive  .RadGrid_Material .rgAltRow > td > a, .RadGrid_Material .rgFooter > td > a, .RadGrid_Material .rgEditForm > td > a, .RadGrid_Material .rgEditRow > td > a, .RadGrid_Material .rgHoveredRow > td > a {
            color: #455A64 !important;
        }
        .RadUpload .ruInputs {
            text-align:center !important; 
        }
        /* revert link coloring on lnkCreditRecommendation */
        .RadGrid_Material .rgRow > td > a,
        .RadGrid_Material .rgAltRow > td > a {
            color: #455A64 !important;
        }
        /* removes white space above scroll bar when using static headers for radgrid */
        #rgCreditRecommendations_GridHeader {
            margin-right: 0px !important;
        }
    </style>
    <script>
        function onClientItemsRequesting(sender, eventArgs) {
            eventArgs.set_cancel(true);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
        <Scripts>
        </Scripts>
    </telerik:RadScriptManager>
    <div>
        <asp:SqlDataSource ID="sqlCreditRecommendations" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="spVeteransCreditRecommendationsSummary" SelectCommandType="StoredProcedure">
            <SelectParameters>
                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" DbType="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <telerik:RadGrid ID="rgCreditRecommendations" runat="server" DataSourceID="sqlCreditRecommendations" AutoGenerateColumns="false" OnPreRender="rgCreditRecs_OnPreRender" OnItemCommand="rgCreditRecommendations_ItemCommand" AllowFilteringByColumn="true" AllowMultiRowSelection="true" AllowPaging="true" PageSize="100" Height="315px">
            <ClientSettings>
                <Scrolling AllowScroll="True" UseStaticHeaders="true"/>
            </ClientSettings>
            <GroupingSettings CaseSensitive="false"/>
            <MasterTableView AllowFilteringByColumn="true" AllowSorting="true">
                <PagerStyle PageSizeControlType="None" />
                <Columns>
                    <telerik:GridBoundColumn DataField="CreditRecommendation" UniqueName="CreditRecommendation" Display="false"></telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn DataField="CreditRecommendation" UniqueName="CreditRecommendationLink" HeaderText="Credit Recommendation" ReadOnly="true" ItemStyle-HorizontalAlign="Left" SortExpression="CreditRecommendation" HeaderStyle-Width="300px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" ShowFilterIcon="false" FilterControlWidth="100%">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" ToolTip='Click here to filter Students by Credit Recommendation' ID="lnkCreditRecommendation" Text='<%# DataBinder.Eval(Container, "DataItem.CreditRecommendation") %>' CommandName="FilterArticulations" CommandArgument="CreditRecommendation"/>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn DataField="CollegeRecordCount" UniqueName="CollegeRecordCount" HeaderText="College Count" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="100px" AllowFiltering="false" SortExpression="CollegeRecordCount">
                        <ItemTemplate>
                            <telerik:RadLabel ID="rlCollegeRecordCount" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.CollegeRecordCount") %>'></telerik:RadLabel>
                            <telerik:RadToolTip RenderMode="Lightweight" ID="rttCollegesImplementCreditRecommendation" runat="server" 
                                TargetControlID="rlCollegeRecordCount" RelativeTo="Element" 
                                Position="MiddleRight" RenderInPageRoot="true" ShowEvent="OnMouseOver" 
                                HideEvent="LeaveTargetAndToolTip" AutoCloseDelay="0" Text='<%# DataBinder.Eval(Container, "DataItem.CollegeRecordCountString") %>'>
                            </telerik:RadToolTip>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="RecordCount" HeaderStyle-Width="100px" HeaderText="Student Count" UniqueName="RecordCount" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" AllowFiltering="false"></telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn HeaderText="Actions" UniqueName="ArticulateActions" AllowFiltering="false" AllowSorting="false">
                        <HeaderStyle Width="200px" HorizontalAlign="Center"/>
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
    </form>
</body>
</html>