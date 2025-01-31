<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreditRecommendationsMultipleNA.aspx.cs" Inherits="ems_app.modules.popups.ShowCreditRecomendation" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
    <!-- Bootstrap -->
    <link href="<%= this.ResolveUrl("~/Common/vendors/bootstrap/dist/css/bootstrap.min.css") %>" rel="stylesheet" />
    <!-- Font Awesome -->
    <link href="<%= this.ResolveUrl("~/Common/vendors/font-awesome/css/font-awesome.min.css") %>" rel="stylesheet" />
    <!-- Custom Theme Style -->
    <link href="<%= this.ResolveUrl("~/Common/build/css/custom.css") %>?v=<%=DateTime.Now.Ticks.ToString()%>" rel="stylesheet" />
    <style>
        .RadWindow_Material .rwTitleBar .rwTitleWrapper {
            display: none !important;
        }
    </style>
</head>
<body style="background-color: #fff;">
    <div style="padding: 15px !important;">
        <form id="form1" runat="server">
            <asp:HiddenField ID="hfVeteranID" runat="server" ClientIDMode="Static" />
            <asp:HiddenField ID="hfVeteranCreditRecommendationID" runat="server" ClientIDMode="Static" />
            <asp:HiddenField ID="hfAceID" runat="server" ClientIDMode="Static" />
            <asp:HiddenField ID="hfCreditRecommendation" runat="server" ClientIDMode="Static" />
            <telerik:RadScriptManager ID="RadScriptManager1" runat="server"></telerik:RadScriptManager>
            <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1">
                <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager3" runat="server" DestroyOnClose="true" EnableViewState="false" EnableShadow="true" InitialBehaviors="Close">
                </telerik:RadWindowManager>
            </telerik:RadAjaxPanel>
            <div class="row">
                <div class="col-md-9">
                    <h3 id="warning-message"></h3>
                </div>
                <div class="col-md-3" style="display: flex; justify-content: right; padding-right: 5px;">
                    <asp:Button ID="btnAddNA" runat="server" Text="Save" CssClass="btn" Width="100px" OnClick="btnAddNA_Click" BackColor="#203864" ForeColor="White" ToolTip="This feature will SET the selected credit recommendations to NA. Not Selected credit recommendations will NOT be set to NA." />
                </div>
            </div>
            <asp:SqlDataSource ID="sqlSearchNA" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
                SelectCommand="GetSearchNA" SelectCommandType="StoredProcedure">
                <SelectParameters>
                    <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="VeteranId" Type="Int32" />
                    <asp:ControlParameter ControlID="hfVeteranCreditRecommendationID" PropertyName="Value" Name="CriteriaID" Type="Int32" />
                    <asp:ControlParameter ControlID="hfAceID" PropertyName="Value" Name="AceID" Type="String" />
                    <asp:ControlParameter ControlID="hfCreditRecommendation" PropertyName="Value" Name="CreditRecommendation" Type="String" />
                </SelectParameters>
            </asp:SqlDataSource>
            <div class="row">
                <div class="col-md-12">
                    <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
                        SelectCommand="GetSearchNA" SelectCommandType="StoredProcedure">
                        <SelectParameters>
                            <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="VeteranId" Type="Int32" />
                            <asp:ControlParameter ControlID="hfVeteranCreditRecommendationID" PropertyName="Value" Name="CriteriaID" Type="Int32" />


                        </SelectParameters>
                    </asp:SqlDataSource>
                    <telerik:RadGrid ID="radGroupNA" runat="server" AllowSorting="True" AutoGenerateColumns="False" DataSourceID="sqlSearchNA" OnItemDataBound="radGroupNA_ItemDataBound" Height="450px">
                        <ClientSettings AllowKeyboardNavigation="true">
                            <Selecting AllowRowSelect="true"></Selecting>
                            <Scrolling AllowScroll="True" UseStaticHeaders="True" />
                            <ClientEvents />
                        </ClientSettings>
                        <MasterTableView Name="ParentGrid" ClientDataKeyNames="CriteriaID" DataSourceID="sqlSearchNA" PageSize="12" DataKeyNames="ID" AllowMultiColumnSorting="true">
                            <Columns>
                                <telerik:GridBoundColumn DataField="ID" UniqueName="ID" Display="false" ReadOnly="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="CreditType" UniqueName="CourseType" Display="false" ReadOnly="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="CriteriaID" UniqueName="CriteriaID" Display="false" ReadOnly="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn DataField="DNA" UniqueName="DNA" HeaderStyle-Width="30px">
                                    <HeaderTemplate>
                                        <asp:CheckBox runat="server" ID="chkSelectAll" onclick="toggleSelectAll(this);" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox runat="server" ID="chkBoolean" Enabled="true" Checked='<%# Eval("DNA") %>' onclick="checkedChanged(this);"/>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn SortExpression="CreditRecommendation" DataField="CreditRecommendation" UniqueName="CreditRecommendation" Display="true" HeaderText="Credit Recommendation" ReadOnly="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn SortExpression="AceID" DataField="AceID" UniqueName="AceID" Display="true" HeaderText="Exhibit ID" HeaderStyle-Width="120px" ReadOnly="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn HeaderText="Course" UniqueName="Description" SortExpression="Course">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td style="padding: 5px;"><%# Eval("Course") %></td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn SortExpression="CreditType" DataField="CreditType" UniqueName="CreditType" Display="true" HeaderText="Type " ReadOnly="true" HeaderStyle-Width="100px">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn SortExpression="RoleName" DataField="RoleName" UniqueName="RoleName" Display="true" HeaderText="Stage" ReadOnly="true" HeaderStyle-Width="100px">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn SortExpression="MilitaryCourseNumber" DataField="MilitaryCourseNumber" UniqueName="MilitaryCourseNumber" Display="true" HeaderText="Exhibit Course Number" ReadOnly="true" HeaderStyle-Width="110px">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn SortExpression="CourseVersion" DataField="CourseVersion" UniqueName="CourseVersion" Display="true" HeaderText="Course Version" HeaderStyle-Width="70px" ReadOnly="true">
                                </telerik:GridBoundColumn>

                                <telerik:GridTemplateColumn UniqueName="CplPlanStatus" HeaderText="CPL PLAN STATUS" AllowFiltering="False" HeaderStyle-Width="80px" HeaderStyle-Font-Bold="true" HeaderStyle-HorizontalAlign="Center" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <div id="divImplementation" runat="server" style="color: green">
                                            <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2em;" title="Applied to CPL Plan"></i>
                                        </div>
                                        <div id="divOther" runat="server" style="color: #ffef33" title="In Process">
                                            <i class="fa fa-exclamation-triangle" aria-hidden="true" style="font-size: 2em;"></i>
                                        </div>
                                        <div id="divNull" runat="server" style="color: red" title="Needs Action">
                                            <i class="fa fa-question-circle" aria-hidden="true" style="font-size: 2em;"></i>
                                        </div>
                                        <div id="divNA" runat="server" style="color: gray; font-size: 1.5em;" title="Not Applicable">
                                            <span><strong>NA</strong></span>
                                        </div>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </div>
            </div>
            <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
        </form>
    </div>
    <script>
        function alertCallBackFn(arg) {
        }

        function toggleSelectAll(chkBox) {
            var grid = $find('<%= radGroupNA.ClientID %>'); // get the client-side RadGrid object
            var masterTableView = grid.get_masterTableView();
            var rows = masterTableView.get_dataItems();

            for (var i = 0; i < rows.length; i++) {
                var row = rows[i];
                var rowCheckBox = row.findElement("chkBoolean");

                var hasMatch = false;
                for (var j = 0; j < rows.length; j++) {
                    if (rows[j].getDataKeyValue("CriteriaID") == row.getDataKeyValue("CriteriaID") && i != j && rows[j].getDataKeyValue("CriteriaID") !== "") {
                        hasMatch = true;
                    }
                }
                if (chkBox.checked) {
                    rowCheckBox.checked = true;
                } else if (hasMatch) {
                    rowCheckBox.checked = true;
                    var warningMessage = document.getElementById("warning-message");
                    warningMessage.innerText = "There are duplicate credit recommendations. Only one of each duplicate can be unchecked at a time.";
                } else {
                    rowCheckBox.checked = false;
                }
            }
        }

        function onRadAlertClose(arg) {
            if (arg) { // If 'OK' is clicked on the alert
                // Close the popup
                GetRadWindow().close();

                // Refresh the parent page
                GetRadWindow().BrowserWindow.location.reload();
            }
        }

        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow) oWindow = window.radWindow;
            else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
            return oWindow;
        }

        function checkedChanged(chkBox) {
            var dataItems = $find("<%=radGroupNA.ClientID%>").get_masterTableView().get_dataItems();
            var rowIndex = chkBox.closest("tr").rowIndex - 1; // -1 because offset due to header
            var changedRow = dataItems[rowIndex]

            var checkedMatchingItemCount = 0;
            var hasMatch = false;
            for (var i = 0; i < dataItems.length; i++) {
                // if the criteria id matches and it not the same item
                if (dataItems[i].getDataKeyValue("CriteriaID") == changedRow.getDataKeyValue("CriteriaID") && i != rowIndex && dataItems[i].getDataKeyValue("CriteriaID") != "") {
                    // if the matching row is checked add to counter
                    hasMatch = true;
                    if (dataItems[i].findElement("chkBoolean").checked) {
                        checkedMatchingItemCount += 1
                    }
                }
            }
            // if there are no items that are matching, set the check box to true and create the popup
            if (checkedMatchingItemCount == 0 && hasMatch) {
                chkBox.checked = true;
                var warningMessage = document.getElementById("warning-message");
                warningMessage.innerText = "This is a duplicate credit recommendation. Only one of the duplicates can be unchecked at a time.";
            }
            else {
                var warningMessage = document.getElementById("warning-message");
                warningMessage.innerText = "";
            }
        }
    </script>
    <style>
        #warning-message {
            color: red;
        }
    </style>
</body>
</html>
