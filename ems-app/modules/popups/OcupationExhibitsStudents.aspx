<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OcupationExhibitsStudents.aspx.cs" Inherits="ems_app.modules.popups.OcupationExhibitsStudents" ValidateRequest="false" %>

<%--<%@ Register Src="~/UserControls/ExhibitInformation.ascx" TagPrefix="uc" TagName="OccupationInformation"  %>--%>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Exhibits Information</title>
    <!-- Bootstrap -->
    <link href="<%= this.ResolveUrl("~/Common/vendors/bootstrap/dist/css/bootstrap.min.css") %>" rel="stylesheet" />
    <!-- Font Awesome -->
    <link href="<%= this.ResolveUrl("~/Common/vendors/font-awesome/css/font-awesome.min.css") %>" rel="stylesheet" />
    <!-- Custom Theme Style -->
    <link href="<%= this.ResolveUrl("~/Common/build/css/custom.css") %>?v=<%=DateTime.Now.Ticks.ToString()%>" rel="stylesheet" />
    <style>
        hr {
            border: none !important;
            display: none !important;
        }

            hr:first-child, h2:first-child {
                display: none !important;
            }
    </style>
</head>
<body style="background-color: #fff;">
    <%--<div style="padding: 15px !important;">
        <form id="form1" runat="server">
            <telerik:RadScriptManager ID="RadScriptManager1" runat="server"></telerik:RadScriptManager>
            <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1">
                <div class="row context">
                    <uc:OccupationInformation ID="OccupationInformationControl" runat="server"></uc:OccupationInformation>
                </div>

            </telerik:RadAjaxPanel>
            <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
        </form>
    </div>--%>
    <form id="form1" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" EnablePartialRendering="true"></telerik:RadScriptManager>
        <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server"></telerik:RadAjaxManager>
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1">
            <asp:SqlDataSource ID="sqlVeteranExhibitByTitle" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" ProviderName="System.Data.SqlClient" SelectCommand="GetVeteranExhibitByTitle" SelectCommandType="StoredProcedure">
                <SelectParameters>
                    <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                    <%--<asp:Parameter Name="CollegeID" Type="Int32" DefaultValue="1" />--%>
                    <asp:Parameter Name="Title" Type="String" DefaultValue="Basic Combat Training" />
                </SelectParameters>
            </asp:SqlDataSource>
            <%--<asp:SqlDataSource ID="sqlVeteranExhibitsByExhibitId" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" ProviderName="System.Data.SqlClient" SelectCommand="GetVeteranExhibitsByExhibitId" SelectCommandType="StoredProcedure">
                <SelectParameters>
                    <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                    <asp:Parameter Name="ExhibitId" Type="Int32" DefaultValue="" />
                    <asp:ControlParameter ControlID="lblID" PropertyName="Text" Type="String" Name="ExhibitID" />
                </SelectParameters>
            </asp:SqlDataSource>--%>
            <div class="row">
                <div class="col-lg-12 col-md-12 col-12 col-xs-12">
                    <telerik:RadGrid ID="rgExhibits" runat="server" CellSpacing="-1" DataSourceID="sqlVeteranExhibitByTitle" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" Width="100%" ActiveItemStyle-BackColor="#99ccff">
                        <GroupingSettings CaseSensitive="false" />
                        <ClientSettings AllowColumnsReorder="false" ReorderColumnsOnClient="true" EnableRowHoverStyle="true">
                            <%--<Selecting AllowRowSelect="True" EnableDragToSelectRows="false"></Selecting>--%>
                            <%--<Scrolling AllowScroll="True" UseStaticHeaders="True" />--%>
                        </ClientSettings>
                        <MasterTableView DataSourceID="sqlVeteranExhibitByTitle" DataKeyNames="ExhibitID" CommandItemDisplay="None" PageSize="10" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true">

                            <Columns>
                                <telerik:GridBoundColumn DataField="ExhibitID" UniqueName="ExhibitID" Display="false">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn SortExpression="AceID" HeaderText="AceID" DataField="AceID" HeaderStyle-Width="120px" UniqueName="AceID" Display="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn SortExpression="Title" HeaderText="Exhibit Title" DataField="Title" HeaderStyle-Width="120px" UniqueName="Title" AutoPostBackOnFilter="true" EmptyDataText="">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn SortExpression="VersionNumber" HeaderText="Version Number" DataField="VersionNumber" UniqueName="VersionNumber" EmptyDataText="" HeaderStyle-Width="120px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                </telerik:GridBoundColumn>
                            </Columns>
                            <NestedViewTemplate>
                                <asp:Label ID="lblID" Font-Bold="true" Font-Italic="true" Text='<%# Eval("ExhibitID") %>' runat="server" Visible="false" />

                                <div class="row">
                                    <asp:SqlDataSource ID="sqlVeteranExhibitsByExhibitId" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetVeteranExhibitsByExhibitId" SelectCommandType="StoredProcedure">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="lblID" PropertyName="Text" Type="String" Name="ExhibitId" />
                                            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                                        </SelectParameters>
                                    </asp:SqlDataSource>
                                    <%--<h3 class="m-2">College Course(s) Articulated To This Exhibit</h3>--%>
                                    <telerik:RadGrid ID="rgCoursesArticulated" runat="server" CellSpacing="-1" DataSourceID="sqlVeteranExhibitsByExhibitId" AllowFilteringByColumn="False" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" Width="100%">

                                        <GroupingSettings CaseSensitive="false" />
                                        <ClientSettings EnableRowHoverStyle="true">
                                            <%--<Selecting AllowRowSelect="True" EnableDragToSelectRows="false"></Selecting>--%>
                                        </ClientSettings>
                                        <MasterTableView DataSourceID="sqlVeteranExhibitsByExhibitId" DataKeyNames="CriteriaID" CommandItemDisplay="None" PageSize="12" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HierarchyLoadMode="Client">
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="ExhibitID" UniqueName="ExhibitID" Display="false" ReadOnly="true">
                                                </telerik:GridBoundColumn>                                                
                                                <telerik:GridTemplateColumn HeaderText="Actions" UniqueName="ArticulateActions" AllowFiltering="false" AllowSorting="false">
                                                    <HeaderStyle Width="60px" HorizontalAlign="Center" />
                                                    <ItemTemplate>
                                                        <div style="display: flex; align-items: center;">
                                                            <%--<telerik:RadLabel ID="rlCollegeArticulateCreditRecommendation" runat="server" CssClass='<%# !Convert.IsDBNull(DataBinder.Eval(Container.DataItem, "CollegeArticulateCourseAreaString")) && !string.IsNullOrEmpty((string)DataBinder.Eval(Container.DataItem, "CollegeArticulateCourseAreaString")) ? "" : "hideStarIcon" %>'>
                                                                <i class="fa-solid fa-star"></i>
                                                            </telerik:RadLabel>
                                                            <telerik:RadToolTip RenderMode="Lightweight" ID="rttCollegeArticulateCreditRecommendation" runat="server"
                                                                TargetControlID="rlCollegeArticulateCreditRecommendation" RelativeTo="Element"
                                                                Position="MiddleRight" RenderInPageRoot="true" ShowEvent="OnMouseOver"
                                                                HideEvent="LeaveTargetAndToolTip" AutoCloseDelay="0" Text='<%# DataBinder.Eval(Container, "DataItem.CollegeArticulateCourseAreaString") %>'>
                                                            </telerik:RadToolTip>--%>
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
                                                <telerik:GridBoundColumn Display="false" SortExpression="CriteriaID" HeaderText="CriteriaID" DataField="CriteriaID" UniqueName="CriteriaID" AllowFiltering="false" EnableHeaderContextMenu="false" HeaderStyle-Width="80px">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn SortExpression="Criteria" HeaderText="Credit Recommendation" DataField="Criteria" UniqueName="Criteria" AllowFiltering="false" EnableHeaderContextMenu="false" HeaderStyle-Width="200px">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn SortExpression="ArticulationStatus" HeaderText="Articulation Status" DataField="ArticulationStatus" UniqueName="ArticulationStatus" AllowFiltering="false" EnableHeaderContextMenu="false" HeaderStyle-Width="80px">
                                                </telerik:GridBoundColumn>
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </div>
                            </NestedViewTemplate>
                        </MasterTableView>
                    </telerik:RadGrid>
                </div>
            </div>
        </telerik:RadAjaxPanel>
    </form>
    <!-- jQuery -->
    <script src="<%= this.ResolveUrl("~/Common/vendors/jquery/dist/jquery.min.js") %>"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/mark.js/8.11.1/jquery.mark.es6.js"></script>
    <script>
        window.addEventListener('load',
            function () {
                GetRadWindow().center();
                GetRadWindow().set_keepInScreenBounds(true);
                GetRadWindow().show();
            }, false);
        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow)
                oWindow = window.radWindow;
            else if (window.frameElement && window.frameElement.radWindow)
                oWindow = window.frameElement.radWindow;
            return oWindow;
        }
        $(document).ready(function () {
            //const queryString = window.location.search;
            //const urlParams = new URLSearchParams(queryString);
            //const criteria = urlParams.get('AdvancedSearch')
            ////var criteriaArray = criteria.split(',');
            //$("div.context").mark(criteria, {
            //    "separateWordSearch": false,
            //    "ignoreJoiners": true,
            //    "acrossElements": true
            //});
        });


    </script>
    <script type="text/javascript">
        window.onload = function () {
            const urlParams = new URLSearchParams(window.location.search);
            const title = urlParams.get('Title');
            if (title) {
                document.title = decodeURIComponent(title);
            }
        };
    </script>
</body>
</html>


