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
        /* fix ajax loading to include the filter autocomplete boxes */
        #racbSelectedCred {
            display: flex;
            align-items:center !important;
        }
        label.racLabel {
            margin-top: 10px !important;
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
        #rgCreditRecommendations_GridHeader, #rgExhibits_GridHeader, #rgProgramGoals_GridHeader, #rgTransferDestinations_GridHeader {
            margin-right: 0px !important;
        }
        /* accounts for headers moving from removing the white space above scroll bar to center */
        th.rgHeader a {
/*            margin-right: 15px !important;*/
        }
        /* restyle ddlArticulationOptions default message text */
        span.rddlFakeInput.rddlDefaultMessage {
            font-style: normal !important;
            color: #455A64 !important;
            opacity: 1 !important;
        }
        /* place temporary spacing above tables for consistency */
        .hide-toggles {
            visibility: hidden;
        }
        /* styling for articulation status */
        .badge {
            font-weight: normal !important;
            font-size: 13px;
        }
        .grid-badge {
          display: inline-block;
          font-size: 13px;
          font-weight: normal;
          padding: 3px 6px;
          border: 2px solid transparent;
          min-width: 10px;
          line-height: 1;
          color: #000;
          text-align: center;
          white-space: nowrap;
          vertical-align: middle;
          border-radius: 4px;
          width:90px;
        }
        .grid-badge.grid-badge-success {
          background-color: #02980a
        }
        .grid-badge.grid-badge-warning {
          background-color: #ffd304
        }
        .grid-badge.grid-badge-danger {
          background-color: #ce0202
        }
        .grid-badge.grid-badge-outlined {
          background-color: transparent
        }
        .grid-badge.grid-badge-outlined.grid-badge-success {
          border-color: #02980a;
          /*color: #1b7100;*/
        }
        .grid-badge.grid-badge-outlined.grid-badge-warning {
          border-color: #ffd304;
          /*color: #c69601;*/
        }
        .grid-badge.grid-badge-outlined.grid-badge-danger {
          border-color: #ce0202;
          /*color: #910000;*/
        }
        #racbSelectedCred, #racbSelectedExhibit, #racbProgramGoal, #racbTransferDestination {
            margin: 5px 0px -10px 0px !important;
        }
        /* to vertically center the mccr radio button toggle to the label */
        #rrblToggleCreditRecommendation, #rrblToggleMapExhibits {
            margin: auto 0px !important;
        }
        .rddlList .rddlItem {
            text-align: left !important;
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
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1" >
            <div style="display:flex;gap:1rem;padding:1rem;">
                <div style="flex:1;">
                    <asp:SqlDataSource ID="sqlCreditRecommendations" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="spVeteransCreditRecommendationsSummary" SelectCommandType="StoredProcedure">
                        <SelectParameters>
                            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" DbType="Int32" />
                            <asp:SessionParameter Name="FilterByCollege" SessionField="FilterByCollegeMCCR" DbType="Boolean" DefaultValue="true" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <div style="display:flex;margin-bottom:5px;">
                        <telerik:RadLabel ID="rlToggleCreditRecommendation" Text="Display ACE military credit recommendations for students at: " runat="server"></telerik:RadLabel>
                        <telerik:RadRadioButtonList runat="server" ID="rrblToggleCreditRecommendation" OnSelectedIndexChanged="rrblToggleCreditRecommendation_SelectedIndexChanged" Direction="Horizontal">
                            <Items>
                                <telerik:ButtonListItem Text="My College" Selected="true" Value="1" />
                                <telerik:ButtonListItem Text="All Colleges" Value="0"/>
                            </Items>
                        </telerik:RadRadioButtonList>
                    </div>
                    <telerik:RadGrid ID="rgCreditRecommendations" runat="server" DataSourceID="sqlCreditRecommendations" AutoGenerateColumns="false" OnPreRender="rgCreditRecs_OnPreRender" OnItemCommand="Filter_ItemCommand" AllowFilteringByColumn="true" AllowMultiRowSelection="true" AllowPaging="true" PageSize="100" Height="315px">
                        <ClientSettings>
                            <Scrolling AllowScroll="True" UseStaticHeaders="true"/>
                        </ClientSettings>
                        <GroupingSettings CaseSensitive="false"/>
                        <MasterTableView AllowFilteringByColumn="true" AllowSorting="true">
                            <PagerStyle PageSizeControlType="None" />
                            <Columns>
                                <telerik:GridBoundColumn DataField="CreditRecommendation" UniqueName="CreditRecommendation" Display="false"></telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn DataField="CreditRecommendation" UniqueName="CreditRecommendationLink" HeaderText="Military Credit Recommendations" ReadOnly="true" ItemStyle-HorizontalAlign="Left" SortExpression="CreditRecommendation" HeaderStyle-Width="300px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" ShowFilterIcon="false" FilterControlWidth="100%">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ToolTip='Click here to filter Students by Credit Recommendation' ID="lnkCreditRecommendation" Text='<%# DataBinder.Eval(Container, "DataItem.CreditRecommendation") %>' CommandName="FilterArticulations" CommandArgument="CreditRecommendation"/>
                                        <telerik:RadToolTip RenderMode="Lightweight" ID="rttCreditRecommendationStats" runat="server" 
                                            TargetControlID="lnkCreditRecommendation" RelativeTo="Element" 
                                            Position="MiddleRight" RenderInPageRoot="true" ShowEvent="OnMouseOver" 
                                            HideEvent="LeaveTargetAndToolTip" AutoCloseDelay="0" Text='<%# DataBinder.Eval(Container, "DataItem.CreditRecommendationStatsString") %>'>
                                        </telerik:RadToolTip>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn DataField="CollegeRecordCount" UniqueName="CollegeRecordCount" HeaderText="College Count" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="125px" AllowFiltering="false" SortExpression="CollegeRecordCount" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <telerik:RadLabel ID="rlCollegeRecordCount" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.CollegeRecordCount") %>'></telerik:RadLabel>
                                        <telerik:RadToolTip RenderMode="Lightweight" ID="rttCollegesImplementCreditRecommendation" runat="server" 
                                            TargetControlID="rlCollegeRecordCount" RelativeTo="Element" 
                                            Position="MiddleRight" RenderInPageRoot="true" ShowEvent="OnMouseOver" 
                                            HideEvent="LeaveTargetAndToolTip" AutoCloseDelay="0" Text='<%# DataBinder.Eval(Container, "DataItem.CollegeRecordCountString") %>'>
                                        </telerik:RadToolTip>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="RecordCount" HeaderStyle-Width="125px" HeaderText="Student Count" UniqueName="RecordCount" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" AllowFiltering="false"></telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn HeaderText="Actions" UniqueName="ArticulateActions" AllowFiltering="false" AllowSorting="false">
                                    <HeaderStyle Width="250px" HorizontalAlign="Center"/>
                                    <ItemTemplate>
                                        <div style="display:flex;align-items:center;">
                                            <telerik:RadLabel ID="rlCollegeArticulateCreditRecommendation" runat="server">
                                                <%# DataBinder.Eval(Container.DataItem, "LowestActiveArticulationStatus") %>
                                            </telerik:RadLabel>
                                            <telerik:RadToolTip RenderMode="Lightweight" ID="rttCollegeArticulateCreditRecommendation" runat="server" 
                                                TargetControlID="rlCollegeArticulateCreditRecommendation" RelativeTo="Element" 
                                                Position="MiddleRight" RenderInPageRoot="true" ShowEvent="OnMouseOver" 
                                                HideEvent="LeaveTargetAndToolTip" AutoCloseDelay="0" Text='<%# DataBinder.Eval(Container, "DataItem.CollegeArticulateCourseAreaString") %>'>
                                            </telerik:RadToolTip>
                                            <telerik:RadDropDownList ID="ddlArticulationOptions" runat="server" Width="100%" AutoPostBack="true" OnSelectedIndexChanged="ddlArticulationOptions_OnSelectedIndexChanged" RenderMode="Lightweight" DefaultMessage="QUICK ADOPT" CssClass="left-align-options">
                                                <Items>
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
                    <telerik:RadAutoCompleteBox ID="racbSelectedCred" Label="Filter:" TextSettings-SelectionMode="Multiple" EmptyMessage="" runat="server" Delimiter="|" BorderStyle="None" Width="100%" OnEntryRemoved="racbSelectedCred_EntryRemoved" OnClientRequesting="onClientItemsRequesting">
                    </telerik:RadAutoCompleteBox>
                </div>
                <div style="flex:1;">
                    <asp:SqlDataSource ID="sqlExhibits" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetVeteranExhibits" SelectCommandType="StoredProcedure" CancelSelectOnNullParameter="false">
                        <SelectParameters>
                            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" DbType="Int32" />
                            <asp:SessionParameter Name="FilterByCollege" SessionField="FilterByCollegeCPLExhibits" DbType="Boolean" DefaultValue="true" />
                            <asp:SessionParameter Name="FilterCPLTypeID" SessionField="FilterCPLTypeIDCPLExhibits" DbType="Int32" ConvertEmptyStringToNull="true" />
                            <asp:SessionParameter Name="FilterCPLCollaborativeID" SessionField="FilterCPLCollaborativeIDCPLExhibits" DbType="Int32" ConvertEmptyStringToNull="true" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <asp:SqlDataSource ID="sqlExhibitCPLTypeList" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT ID, CPLTypeDescription FROM CPLType WHERE Active = 1 ORDER BY SortOrder"></asp:SqlDataSource>
                    <asp:SqlDataSource ID="SqlExhibitCollaborativeList" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT ID, [Description] FROM CPLCollaborative WHERE Active = 1 ORDER BY SortOrder"></asp:SqlDataSource>
                    <div style="display:flex;gap:1rem;margin-bottom:5px;">
                        <div style="display:flex;">
                            <telerik:RadLabel ID="rlToggleMapExhibits" Text="Display MAP exhibits at: " runat="server"></telerik:RadLabel>
                            <telerik:RadRadioButtonList runat="server" ID="rrblToggleMapExhibits" Direction="Horizontal" OnSelectedIndexChanged="rrblToggleMapExhibits_SelectedIndexChanged">
                                <Items>
                                    <telerik:ButtonListItem Text="My College" Selected="true" Value="1" />
                                    <telerik:ButtonListItem Text="All Colleges" Value="0"/>
                                </Items>
                            </telerik:RadRadioButtonList>
                        </div>
                        <div style="display:flex;">
                            <telerik:RadLabel ID="rlExhibitCPLTypeList" Text="CPL Type: " runat="server"></telerik:RadLabel>
                            <telerik:RadDropDownList runat="server" ID="rddlExhibitCPLTypeList" DataSourceID="sqlExhibitCPLTypeList" DataTextField="CPLTypeDescription" DataValueField="ID" OnSelectedIndexChanged="rddlExhibitCPLTypeList_SelectedIndexChanged" AutoPostBack="true" AppendDataBoundItems="true">
                                <Items>
                                    <telerik:DropDownListItem Text="All" Value="" />
                                </Items>
                            </telerik:RadDropDownList>
                        </div>
                        <div style="display:flex;">
                            <telerik:RadLabel ID="rlExhibitCollaborativeList" Text="Collaborative: " runat="server"></telerik:RadLabel>
                            <telerik:RadDropDownList runat="server" ID="rddlExhibitCollaborativeList" DataSourceID="SqlExhibitCollaborativeList" DataTextField="Description" DataValueField="ID" OnSelectedIndexChanged="rddlExhibitCollaborativeList_SelectedIndexChanged" AutoPostBack="true" AppendDataBoundItems="true"> 
                                <Items>
                                    <telerik:DropDownListItem Text="All" Value="" />
                                </Items>
                            </telerik:RadDropDownList>
                        </div>
                    </div>
                    <telerik:RadGrid ID="rgExhibits" runat="server" DataSourceID="sqlExhibits" AutoGenerateColumns="false" AllowFilteringByColumn="true" AllowMultiRowSelection="true" AllowPaging="true" PageSize="100" Height="315px" OnItemCommand="Filter_ItemCommand" OnPreRender="rgExhibits_PreRender">
                        <ClientSettings>
                            <Scrolling AllowScroll="True" UseStaticHeaders="true"/>
                        </ClientSettings>
                        <GroupingSettings CaseSensitive="false"/>
                        <MasterTableView AllowFilteringByColumn="true" AllowSorting="true">
                            <PagerStyle PageSizeControlType="None" />
                            <Columns>
                                <telerik:GridBoundColumn DataField="Title" UniqueName="Title" Display="false"></telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn DataField="Title" UniqueName="TitleLink" HeaderText="MAP Exhibits" ReadOnly="true" ItemStyle-HorizontalAlign="Left" SortExpression="Title" HeaderStyle-Width="300px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" ShowFilterIcon="false" FilterControlWidth="100%">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ToolTip='Click here to filter Students by Exhibit' CommandName="FilterArticulations" CommandArgument="Exhibit" ID="lnkExhibit" Text='<%# DataBinder.Eval(Container, "DataItem.Title") %>' />
                                        <telerik:RadToolTip RenderMode="Lightweight" ID="rttExhibitStats" runat="server" 
                                            TargetControlID="lnkExhibit" RelativeTo="Element" 
                                            Position="MiddleRight" RenderInPageRoot="true" ShowEvent="OnMouseOver" 
                                            HideEvent="LeaveTargetAndToolTip" AutoCloseDelay="0" Text='<%# DataBinder.Eval(Container, "DataItem.ExhibitStatsString") %>'>
                                        </telerik:RadToolTip>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="AceID" UniqueName="AceID" HeaderText="MAP ID" HeaderStyle-Width="125px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" CurrentFilterFunction="Contains" ShowFilterIcon="false" FilterControlWidth="100%" AutoPostBackOnFilter="true"></telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn DataField="CollegeRecordCount" HeaderStyle-Width="100px" HeaderText="College Count" UniqueName="CollegeCount" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" AllowFiltering="false" SortExpression="CollegeRecordCount">
                                    <ItemTemplate>
                                        <telerik:RadLabel ID="rlCollegeRecordCountExhibit" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.CollegeRecordCount") %>'></telerik:RadLabel>
                                        <telerik:RadToolTip RenderMode="Lightweight" ID="rttCollegeRecordCountExhibit" runat="server" 
                                            TargetControlID="rlCollegeRecordCountExhibit" RelativeTo="Element" 
                                            Position="MiddleRight" RenderInPageRoot="true" ShowEvent="OnMouseOver" 
                                            HideEvent="LeaveTargetAndToolTip" AutoCloseDelay="0" Text='<%# DataBinder.Eval(Container, "DataItem.CollegeRecordCountString") %>'>
                                        </telerik:RadToolTip>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="StudentsCount" HeaderStyle-Width="100px" HeaderText="Student Count" UniqueName="StudentsCount" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" AllowFiltering="false"></telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn HeaderText="Action" UniqueName="ArticulateAction" AllowFiltering="false" AllowSorting="false">
                                    <HeaderStyle Width="250px" HorizontalAlign="Center"/>
                                    <ItemStyle HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <div style="display:flex;align-items:center;">
                                            <telerik:RadLabel ID="rlCollegeArticulateExhibit" runat="server">
                                                <%# DataBinder.Eval(Container.DataItem, "LowestActiveArticulationStatus") %>
                                            </telerik:RadLabel>
                                            <telerik:RadToolTip RenderMode="Lightweight" ID="rttCollegeArticulateExhibit" runat="server" 
                                                TargetControlID="rlCollegeArticulateExhibit" RelativeTo="Element" 
                                                Position="MiddleRight" RenderInPageRoot="true" ShowEvent="OnMouseOver" 
                                                HideEvent="LeaveTargetAndToolTip" AutoCloseDelay="0" Text='<%# DataBinder.Eval(Container, "DataItem.CollegeArticulateCourseAreaString") %>'>
                                            </telerik:RadToolTip>
                                            <telerik:RadButton RenderMode="Lightweight" ID="rbExhibitArticulate" runat="server" Text="QUICK ADOPT" AutoPostBack="true" OnClick="rbExhibitArticulate_Click" Width="100%"></telerik:RadButton>
                                        </div>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                    <telerik:RadAutoCompleteBox ID="racbSelectedExhibit" Label="" TextSettings-SelectionMode="Multiple" EmptyMessage="" runat="server" BorderStyle="None" Width="100%" OnEntryRemoved="racbSelectedExhibit_EntryRemoved" OnClientRequesting="onClientItemsRequesting" Delimiter="|">
                    </telerik:RadAutoCompleteBox>
                </div>
<%--                <div style="flex:1;">
                    <asp:SqlDataSource ID="sqlProgramGoals" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommandType="StoredProcedure" SelectCommand="GetProgramGoalsSummary">
                        <SelectParameters>
                            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" DbType="Int32" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <telerik:RadLabel ID="rlToggleProgramGoal" Text="Show All Records" runat="server" CssClass="hide-toggles"></telerik:RadLabel>
                    <telerik:RadSwitch ID="rsToggleProgramGoal" runat="server" CssClass="hide-toggles"></telerik:RadSwitch>
                    <telerik:RadGrid ID="rgProgramGoals" runat="server" DataSourceID="sqlProgramGoals" AutoGenerateColumns="false" AllowFilteringByColumn="true" AllowMultiRowSelection="true" AllowPaging="true" PageSize="100" Height="315px" OnItemCommand="Filter_ItemCommand" OnPreRender="rgProgramGoals_PreRender">
                        <ClientSettings>
                            <Scrolling AllowScroll="True" UseStaticHeaders="true"/>
                        </ClientSettings>
                        <GroupingSettings CaseSensitive="false"/>
                        <MasterTableView AllowFilteringByColumn="true" AllowSorting="true">
                            <PagerStyle PageSizeControlType="None" />
                            <Columns>
                                <telerik:GridBoundColumn DataField="GoalDescription" UniqueName="GoalDescription" Display="false"></telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn UniqueName="programGoalLink" HeaderText="Program Goal" DataField="GoalDescription" ReadOnly="true" ItemStyle-HorizontalAlign="Left" SortExpression="GoalDescription" HeaderStyle-Width="100px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" ShowFilterIcon="false" FilterControlWidth="100%">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ToolTip='Click here to filter Students by Program Goal' CommandName="FilterArticulations" CommandArgument="ProgramGoal" ID="lnkProgramGoal" Text='<%# DataBinder.Eval(Container, "DataItem.GoalDescription") %>' />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="Count" HeaderStyle-Width="75px" HeaderText="Student Count" UniqueName="Count" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" AllowFiltering="false"></telerik:GridBoundColumn>
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                    <telerik:RadAutoCompleteBox ID="racbProgramGoal" Label="" EmptyMessage="" runat="server" BorderStyle="None" Width="100%" OnEntryRemoved="racbProgramGoal_EntryRemoved" OnClientRequesting="onClientItemsRequesting">
                    </telerik:RadAutoCompleteBox>
                </div>
                <div style="flex:1;">
                    <asp:SqlDataSource ID="sqlTransferDestinations" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetVeteranTransferDestinationSummary" SelectCommandType="StoredProcedure">
                        <SelectParameters>
                            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" DbType="Int32" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <telerik:RadLabel ID="rlToggleTranferDestination" Text="Show All Records" runat="server" CssClass="hide-toggles"></telerik:RadLabel>
                    <telerik:RadSwitch ID="rsToggleTranferDestination" runat="server" CssClass="hide-toggles"></telerik:RadSwitch>
                    <telerik:RadGrid ID="rgTransferDestinations" runat="server" DataSourceID="sqlTransferDestinations" AutoGenerateColumns="false" AllowFilteringByColumn="true" AllowMultiRowSelection="true" AllowPaging="true" PageSize="100" Height="315px" OnItemCommand="Filter_ItemCommand" OnPreRender="rgTransferDestinations_PreRender">
                        <ClientSettings>
                            <Scrolling AllowScroll="True" UseStaticHeaders="true"/>
                        </ClientSettings>
                        <GroupingSettings CaseSensitive="false"/>
                        <MasterTableView AllowFilteringByColumn="true" AllowSorting="true">
                            <PagerStyle PageSizeControlType="None" />
                            <Columns>
                                <telerik:GridBoundColumn DataField="TransferDestination" UniqueName="TransferDestination" Display="false"></telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn UniqueName="TransferDestinationLink" HeaderText="Transfer Destination" DataField="TransferDestination" ReadOnly="true" ItemStyle-HorizontalAlign="Left" SortExpression="TransferDestination" HeaderStyle-Width="200px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" ShowFilterIcon="false" FilterControlWidth="100%">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ToolTip='Click here to filter Students by TransferDestination' CommandName="FilterArticulations" CommandArgument="TransferDestination" ID="lnkTransferDestination" Text='<%# DataBinder.Eval(Container, "DataItem.TransferDestination") %>' />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="Count" HeaderText="Student Count" UniqueName="Count" HeaderStyle-Width="75px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" AllowFiltering="false"></telerik:GridBoundColumn>
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                    <telerik:RadAutoCompleteBox ID="racbTransferDestination" Label="" EmptyMessage="" runat="server" BorderWidth="0" BorderStyle="None" Width="100%" OnEntryRemoved="racbSelectedTransferDestination_EntryRemoved" OnClientRequesting="onClientItemsRequesting">
                    </telerik:RadAutoCompleteBox>
                </div>--%>
            </div>
        </telerik:RadAjaxPanel>
    </form>
</body>
    <script type="text/javascript">
        function openChildTab(url) {
            window.open(url, "_blank");
        }
    </script>
</html>