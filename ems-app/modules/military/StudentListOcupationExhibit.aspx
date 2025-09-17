<%@ Page Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="StudentListOcupationExhibit.aspx.cs" Inherits="ems_app.modules.military.StudentListOcupationExhibit" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Adopt Industry Certifications</title>
    <!-- FA styles for unicode icons -->
    <link href="<%= this.ResolveUrl("~/Common/styles/fontawesomeicons.css") %>" rel="stylesheet" />
    <!-- Custom Theme Style -->
    <link href="<%= this.ResolveUrl("~/Common/build/css/custom.css") %>?v=<%=DateTime.Now.Ticks.ToString()%>" rel="stylesheet" />
    <style>
        .hideStarIcon {
            visibility: hidden;
        }

        .highlight {
            background-color: yellow;
            font-weight: bold;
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
          width:125px;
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
        /* restyle ddlArticulationOptions default message text */
        span.rddlFakeInput.rddlDefaultMessage {
            font-style: normal !important;
            color: #455A64 !important;
            opacity: 1 !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="h2" runat="server">Adopt Industry Certifications</p>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
    <telerik:RadWindow RenderMode="Lightweight" ID="createCourseCreditRecommendationArticulation" runat="server" Title="Search Articulations" Width="1000px" Height="720px" Modal="true" VisibleStatusbar="false" CenterIfModal="true" KeepInScreenBounds="true" NavigateUrl="~/modules/popups/CreditRecommendations.aspx?Source=MAP" OnClientShow="OnClientShowCreateArticulationCr" OnClientClose="OnClientCloseCreateArticulationCr">
    </telerik:RadWindow>
    <telerik:RadWindow RenderMode="Lightweight" ID="createAreaCreditRecommendationArticulation" runat="server" Title="Search Articulations" Width="1000px" Height="720px" Modal="true" VisibleStatusbar="false" CenterIfModal="true" KeepInScreenBounds="true" NavigateUrl="~/modules/popups/CreditRecommendations.aspx?Source=MAP&AreaCredit=true" OnClientShow="OnClientShowCreateArticulationCr" OnClientClose="OnClientCloseCreateArticulationCr">
    </telerik:RadWindow>
    <telerik:RadAjaxPanel ID="RadAjaxPanelStudentList" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1">
        <asp:SqlDataSource ID="sqlVeteranExhibitByTitleAndAceID" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" ProviderName="System.Data.SqlClient" SelectCommand="GetVeteranExhibitByTitle" SelectCommandType="StoredProcedure">
            <SelectParameters>
                <asp:Parameter Name="Title" Type="String" />
                <asp:Parameter Name="AceID" Type="String" />
                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <div class="row">
            <div class="col-lg-7 col-md-7 col-sm-7 col-12 col-xs-12">
                <telerik:RadButton runat="server" ID="btnToggleAll" Text="Expand All" Primary="true" CssClass="btn btn-primary" OnClick="btnToggleAll_Click" />
            </div>
            <div class="col-lg-5 col-md-5 col-sm-5 col-12 col-xs-12">
                <asp:LinkButton runat="server" class="btn btn-secondary" style="background-color: #ffffff !important; color: #000000 !important;" ToolTip="Close" ID="btnClose" OnClientClick="closeCurrentTab();" Width="80px" Height="35px" Text='CLOSE' />&nbsp;
            </div>
        </div>
        <div class="row">
            <div class="col-lg-7 col-md-7 col-sm-7 col-12 col-xs-12">
                <telerik:RadGrid ID="rgExhibits" runat="server" CellSpacing="-1" DataSourceID="sqlVeteranExhibitByTitleAndAceID" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" Width="100%" 
                    ActiveItemStyle-BackColor="#99ccff" OnPreRender="rgExhibits_PreRender">
                    <GroupingSettings CaseSensitive="false" />
                    <ClientSettings AllowColumnsReorder="false" ReorderColumnsOnClient="true" EnableRowHoverStyle="true">
                    </ClientSettings>
                    <MasterTableView DataSourceID="sqlVeteranExhibitByTitleAndAceID" DataKeyNames="ExhibitID" CommandItemDisplay="None" PageSize="10" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true">

                        <CommandItemTemplate>                            
                        </CommandItemTemplate>
                        <Columns>
                            <telerik:GridBoundColumn DataField="ExhibitID" UniqueName="ExhibitID" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="AceID" HeaderText="Exhibit Id" DataField="AceID" HeaderStyle-Width="120px" UniqueName="AceID" Display="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="Title" HeaderText="Exhibit Title" DataField="Title" HeaderStyle-Width="120px" UniqueName="Title" AutoPostBackOnFilter="true" EmptyDataText="">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="VersionNumber" HeaderText="Version Number" DataField="VersionNumber" UniqueName="VersionNumber" EmptyDataText="" HeaderStyle-Width="120px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            </telerik:GridBoundColumn>           
                            <telerik:GridBoundColumn SortExpression="CPLType" HeaderText="CPL Type" DataField="CPLType" UniqueName="CPLType" EmptyDataText="" HeaderStyle-Width="120px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            </telerik:GridBoundColumn>  
                            <telerik:GridBoundColumn SortExpression="Collaborative" HeaderText="Collaborative" DataField="Collaborative" UniqueName="Collaborative" EmptyDataText="" HeaderStyle-Width="120px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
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
                                <telerik:RadGrid ID="rgCoursesArticulated" runat="server" CellSpacing="-1" DataSourceID="sqlVeteranExhibitsByExhibitId" AllowFilteringByColumn="False" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" Width="100%">

                                    <GroupingSettings CaseSensitive="false" />
                                    <MasterTableView DataSourceID="sqlVeteranExhibitsByExhibitId" DataKeyNames="CriteriaID" CommandItemDisplay="None" PageSize="12" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HierarchyLoadMode="Client">
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="ExhibitID" UniqueName="ExhibitID" Display="false" ReadOnly="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridTemplateColumn HeaderText="Actions" UniqueName="ArticulateActions" AllowFiltering="false" AllowSorting="false">
                                                <HeaderStyle Width="150px" HorizontalAlign="Center" />
                                                <ItemTemplate>
                                                    <div style="display: flex; align-items: center;">
                                                        <telerik:RadDropDownList ID="ddlArticulationOptions" runat="server" Width="100%" AutoPostBack="true" DefaultMessage="ACTION"
                                                            OnSelectedIndexChanged="ddlArticulationOptions_OnSelectedIndexChanged" RenderMode="Lightweight">
                                                            <Items>
                                                                <telerik:DropDownListItem Text="Articulate as Course" Value="Course" />
                                                                <telerik:DropDownListItem Text="Articulate as Area" Value="Area" />
                                                            </Items>
                                                        </telerik:RadDropDownList>
                                                    </div>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn Display="false" SortExpression="CriteriaID" HeaderText="CriteriaID" DataField="CriteriaID" UniqueName="CriteriaID" AllowFiltering="false" EnableHeaderContextMenu="false" HeaderStyle-Width="80px">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Criteria" UniqueName="Criteria" Display="false" ReadOnly="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridTemplateColumn SortExpression="Criteria" HeaderText="Credit Recommendation" UniqueName="CriteriaColumn" AllowFiltering="false" EnableHeaderContextMenu="false" HeaderStyle-Width="200px">
                                                <ItemTemplate>
                                                    <span style="cursor: pointer; color: blue; text-decoration: underline;"
                                                        onclick="setValueCriteriaToSpan('<%# Eval("Criteria") %>');showExhibitInfo('<%# Eval("ExhibitID") %>', '<%# Eval("Criteria") %>', '<%# Eval("CriteriaID") %>', 'noshow')">
                                                        <%# Eval("Criteria") %>
                                                    </span>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn SortExpression="CourseNumber" HeaderText="Course Number" DataField="CourseNumber" UniqueName="CourseNumber" EmptyDataText="" HeaderStyle-Width="120px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn SortExpression="Level" HeaderText="Level" DataField="Level" UniqueName="Level" EmptyDataText="" HeaderStyle-Width="120px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn SortExpression="SkillLevel" HeaderText="Skill Level" DataField="SkillLevel" UniqueName="SkillLevel" EmptyDataText="" HeaderStyle-Width="120px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridTemplateColumn HeaderText="Articulation Status" UniqueName="ArticulateActions2" AllowFiltering="false" AllowSorting="false">
                                                <HeaderStyle Width="60px" HorizontalAlign="Center" />
                                                <ItemTemplate>
                                                    <div style="display: flex; align-items: center;">
                                                        <telerik:RadLabel ID="rlCollegeArticulateCreditRecommendation" runat="server">
                                                            <%# DataBinder.Eval(Container.DataItem, "LowestActiveArticulationStatus") %>
                                                        </telerik:RadLabel>
                                                        <telerik:RadToolTip RenderMode="Lightweight" ID="rttCollegeArticulateCreditRecommendation" runat="server" 
                                                            TargetControlID="rlCollegeArticulateCreditRecommendation" RelativeTo="Element" 
                                                            Position="MiddleRight" RenderInPageRoot="true" ShowEvent="OnMouseOver" 
                                                            HideEvent="LeaveTargetAndToolTip" AutoCloseDelay="0" Text='<%# DataBinder.Eval(Container, "DataItem.CollegeArticulateCourseAreaString") %>'>
                                                        </telerik:RadToolTip>
                                                    </div>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </div>
                        </NestedViewTemplate>
                    </MasterTableView>
                </telerik:RadGrid>
                <span id="valueCriteria" name="valueCriteria" class="textCriteria" style="display: none"></span>
            </div>
            <div class="col-lg-5 col-md-5 col-sm-5 col-12 col-xs-12">
                <div class="text-center p-2" style="background: #F1F1F1; color: #455A64; font-size: 18px; border: 1px solid #CFD8DC; z-index: 9999;">
                    Exhibit Information
                </div>
                <div class="text-center mt-2" id="defaultMessage">
                    Click a credit recommendation to view this information
                </div>
                <div class="text-center scrollable-div" id="exhibitDetails">

                </div>
            </div>
        </div>
    </telerik:RadAjaxPanel>
    <%--</form>--%>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
    <!-- jQuery -->
    <script src="<%= this.ResolveUrl("~/Common/vendors/jquery/dist/jquery.min.js") %>"></script>
    <!-- Custom Theme Scripts -->
    <script src="<%= this.ResolveUrl("~/Common/js/main.js") %>?ver=<%=DateTime.Now.Ticks.ToString()%>"></script>
    <script type="text/javascript">
        window.onload = function () {
            const urlParams = new URLSearchParams(window.location.search);
            const title = urlParams.get('Title');
            //if (title) {
            //    document.title = decodeURIComponent(title);
            //}
        };
        function closeCurrentTab() {
            // Closes the child tab
            window.close();
            // Reloads the containing window (one level above the iframe)
            if (window.opener && window.opener.parent) {
                window.opener.parent.location.reload();
            }
        }
        function openCreateCourseCreditRecommendationArticulation() {
            var wnd = $find("<%= createCourseCreditRecommendationArticulation.ClientID %>");
            wnd.show();
        }
        function openCreateAreaCreditRecommendationArticulation() {
            var wnd = $find("<%= createAreaCreditRecommendationArticulation.ClientID %>");
            wnd.show();
        }
    </script>
    <script type="text/javascript">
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

        function setValueCriteriaToSpan(element) {
            var spanCriteria = document.querySelector('.textCriteria');
            if (spanCriteria) {
                spanCriteria.innerHTML = element;
            }
        }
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

                if (valueToLowerCase.startsWith(clickedText)) {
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
            const tdElements = document.querySelectorAll(".textCriteria");
            
            tdElements.forEach((td) => {
                setHighlight(td);
            });
        }
    </script>
</asp:Content>

