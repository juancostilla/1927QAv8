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
        .input-filter {
            background-color: lightyellow !important;
            border: none !important;
            margin-bottom: 5px !important;
            width: 100% !important;
            height: 30px;
            padding: 15px;
        }
        .RadGrid_Material .rgMasterTable {
            border: none !important;
        }
        .RadAutoCompleteBox_Material .racTokenList {
            border-bottom: 1px solid #CFD8DC !important;
        }
        .RadAutoCompleteBox_Material .racTokenList:before {
            border:none !important;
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
            margin-bottom: -25px !important;
        }
        .rddlItem {
            text-align: center;
        }
        .hideStarIcon {
            visibility: hidden;
        }
        /* revert link coloring on lnkCreditRecommendation */
        .RadGrid_Material .rgRow > td > a,
        .RadGrid_Material .rgAltRow > td > a {
            color: #455A64 !important;
        }
    </style>
    <script>
        // refresh page to have racbSelectedCred resize properly
        window.addEventListener('resize', function () {
            location.reload();
        });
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
        <div class="commandItemToolbar">
            <input type="text" id="txtFilterCreditRecommendation" onkeyup="filterRadGrid('rgCreditRecs','txtFilterCreditRecommendation')" placeholder="Search by Credit Recommendation..." class="input-filter" />
        </div>
        <telerik:RadGrid ID="rgCreditRecs" runat="server" AutoGenerateColumns="false" DataSourceID="sqlCreditRecommendations" OnItemCommand="Filter_ItemCommand" Width="100%" ClientIDMode="Static" Height="270px" AllowSorting="True" AllowMultiRowSelection="true" OnPreRender="rgCreditRecs_OnPreRender" MasterTableView-SkinID="Default">
            <ClientSettings>
                <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" ScrollHeight="230px" />
            </ClientSettings>
            <MasterTableView ShowFooter="false" CommandItemDisplay="None" GridLines="Horizontal" AllowFilteringByColumn="false">
                <Columns>
                    <telerik:GridBoundColumn DataField="CreditRecommendation" UniqueName="CreditRecommendation" Display="false"></telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn UniqueName="CreditRecommendationLink" HeaderText="Credit Recommendation" DataField="CreditRecommendation" ReadOnly="true" ItemStyle-HorizontalAlign="Left" SortExpression="CreditRecommendation" HeaderStyle-Width="225px">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" ToolTip='Click here to filter Students by Credit Recommendation' CommandName="FilterArticulations" CommandArgument="CreditRecommendation" ID="lnkCreditRecommendation" Text='<%# DataBinder.Eval(Container, "DataItem.CreditRecommendation") %>' CssClass="no-link-style"/>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn DataField="CollegeRecordCount" UniqueName="CollegeRecordCount" HeaderText="College Count" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="125px">
                        <ItemTemplate>
                            <telerik:RadLabel ID="rlCollegeRecordCount" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.CollegeRecordCount") %>'></telerik:RadLabel>
                            <telerik:RadToolTip RenderMode="Lightweight" ID="rttCollegesImplementCreditRecommendation" runat="server" 
                                TargetControlID="rlCollegeRecordCount" RelativeTo="Element" 
                                Position="MiddleRight" RenderInPageRoot="true" ShowEvent="OnMouseOver" 
                                HideEvent="LeaveTargetAndToolTip" AutoCloseDelay="0" Text='<%# DataBinder.Eval(Container, "DataItem.CollegeRecordCountString") %>'>
                            </telerik:RadToolTip>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="RecordCount" HeaderStyle-Width="125px" HeaderText="Student Count" UniqueName="RecordCount" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right"></telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn HeaderText="Actions" UniqueName="ArticulateActions">
                        <HeaderStyle Width="250px" HorizontalAlign="Center"/>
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