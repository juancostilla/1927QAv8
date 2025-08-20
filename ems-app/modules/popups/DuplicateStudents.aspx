<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DuplicateStudents.aspx.cs" Inherits="ems_app.modules.popups.DuplicateStudents" %>

<!DOCTYPE HTML>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Action Required</title>
    <!-- Bootstrap -->
    <link href="<%= this.ResolveUrl("~/Common/vendors/bootstrap/dist/css/bootstrap.min.css") %>" rel="stylesheet" />
    <!-- Font Awesome -->
    <link href="<%= this.ResolveUrl("~/Common/vendors/font-awesome/css/font-awesome.min.css") %>" rel="stylesheet" />
    <!-- Custom Theme Style -->
    <link href="<%= this.ResolveUrl("~/Common/build/css/custom.css") %>?v=<%=DateTime.Now.Ticks.ToString()%>" rel="stylesheet" />

    <script>
        function closeWindowWithoutReload() {
            GetRadWindow().close();
        }

        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow)
                oWindow = window.radWindow;
            else if (window.frameElement && window.frameElement.radWindow)
                oWindow = window.frameElement.radWindow;
            return oWindow;
        }
    </script>
    <telerik:RadStyleSheetManager id="RadStyleSheetManager1" runat="server" />
</head>
<body>
    <form id="form1" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server"></telerik:RadScriptManager>
        <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="rbApply">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rwDuplicateStudentPresubmission" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <telerik:RadWindowManager ID="RadWindowManager2" runat="server">
            <Windows>
                <telerik:RadWindow ID="rwDuplicateStudentPresubmission" ClientIDMode="Static" runat="server" Width="600px" Height="500px" Behaviors="Move, Resize" Modal="true" VisibleStatusbar="false" CenterIfModal="true" KeepInScreenBounds="true" VisibleOnPageLoad="False" NavigateUrl="~/modules/popups/DuplicateStudentsPresubmission.aspx" ReloadOnShow="true"/>
            </Windows>
        </telerik:RadWindowManager>

        <asp:HiddenField ID="hfVeteranID" runat="server" ClientIDMode="Static" />

        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1">
            <asp:Label ID="lblError" runat="server" ForeColor="Red" Font-Size="Small" Font-Bold="true" Visible="false"></asp:Label>
            <div class ="warning-message">
                We found potential duplicates. Please take action to proceed.
            </div>

            <div class="grid-container">
                <telerik:RadGrid ID="DuplicateStudentsGrid" runat="server" 
                    AutoGenerateColumns="false"
                    OnNeedDataSource="DuplicateStudentsGrid_NeedDataSource"
                    OnItemDataBound="DuplicateStudentsGrid_ItemDataBound"
                    MasterTableView-TableLayout="Fixed">

                    <MasterTableView>
                        <Columns>
                            <telerik:GridBoundColumn DataField="VeteranID" UniqueName="VeteranID" Display="false"></telerik:GridBoundColumn>

                            <telerik:GridTemplateColumn HeaderText="Potential duplicate(s)" DataField="PotentialDuplicate" UniqueName="PotentialDuplicate" HeaderStyle-Width="40%" ItemStyle-Width="40%">
                                <ItemTemplate>
                                    <div class="student-col">
                                        <%# Eval("PotentialDuplicate") %>
                                    </div>
                                    
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            
                            <telerik:GridTemplateColumn HeaderText="Selected student" DataField="SelectedStudent" UniqueName="SelectedStudent" HeaderStyle-Width="40%" ItemStyle-Width="40%">
                                <ItemTemplate>
                                    <div class="student-col">
                                        <%# Eval("SelectedStudent") %>
                                    </div>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="Action" UniqueName="Action" HeaderStyle-Width="20%" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <telerik:RadRadioButtonList runat="server" ID="rblOptions" AutoPostBack="false" CssClass="rblOptions">
                                        <Items>
                                            <telerik:ButtonListItem runat="server" Value="rbtnKeep" Text="Keep student as unique"></telerik:ButtonListItem>
                                            <telerik:ButtonListItem runat="server" Value="rbtnCombine" Text="Combine profiles"></telerik:ButtonListItem>
                                            <telerik:ButtonListItem runat="server" Value="rbtnDeletePotentialDuplicate" Text="Delete potential duplicate"></telerik:ButtonListItem>
                                            <telerik:ButtonListItem runat="server" Value="rbtnDeleteSelectedStudent" Text="Delete selected student"></telerik:ButtonListItem>
                                        </Items>
                                    </telerik:RadRadioButtonList>

                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                        </Columns>
                    </MasterTableView>

                    <ClientSettings EnablePostBackOnRowClick="false">
                        <Selecting AllowRowSelect="True" />
                        <ClientEvents OnGridCreated="onDataBound" />
                        <ClientEvents OnRowSelected="onRowSelected" />
                    </ClientSettings>
                </telerik:RadGrid>
            </div>

            <div class="action-buttons" runat="server" id="divActionButtons">
                <telerik:RadButton ID="rbCancel" runat="server" Text="Cancel" ButtonType="StandardButton" onClick="rbCancel_Click" CausesValidation="false" AutoPostBack="true"/>
                <telerik:RadButton ID="rbApply" runat="server" Text="Apply" ButtonType="StandardButton" Primary="true" onClick="rbApply_Click" CausesValidation="false" AutoPostBack="true"/>
            </div>
        </telerik:RadAjaxPanel>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>

        <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager1" runat="server">
            <Windows>
                <telerik:RadWindow ID="rwNotificationPopup" runat="server" Width="370px" Height="100px" Modal="true" VisibleOnPageLoad="False" Behaviors="None" VisibleStatusbar="false" VisibleTitlebar="false">
                    <ContentTemplate>
                        <div style="text-align: center; padding: 20px;">
                            <asp:Label ID="lblDeleted" runat="server" Text="Student deleted."></asp:Label><br />
                            <asp:Label ID="lblCountdown" runat="server" Text=""></asp:Label>
                        </div>
                    </ContentTemplate>
                </telerik:RadWindow>
            </Windows>
        </telerik:RadWindowManager>
        
    </form>
    
    <script type="text/javascript">
        function CloseModalWithRefresh() {
            setTimeout(function () {
                GetRadWindow().close();
                location.href = location.href;
            }, 0);
        }

        // Automatically closes window after 'seconds'
        function CloseParentWindow() {
            window.parent.onbeforeunload = null;

            var seconds = 5;
            document.getElementById("<%= lblCountdown.ClientID %>").innerHTML = "This page will automatically close in " + seconds + " seconds.";
            $find("<%= rwNotificationPopup.ClientID %>").show()
            var interval = setInterval(function () {
                seconds--;
                document.getElementById("<%= lblCountdown.ClientID %>").innerHTML = "This page will automatically close in " + seconds + " seconds.";

                if (seconds <= 0) {
                    clearInterval(interval);
                    window.parent.close();
                }
            }, 1000);
        }

        function onRowSelected(sender, eventArgs) {
            var masterTable = sender.get_masterTableView();
            var rows = masterTable.get_dataItems();

            for (var i = 0; i < rows.length; i++) {
                var row = rows[i].get_element();
                row.cells[1].classList.remove("highlighted-cell");
            }

            var selectedRow = eventArgs.get_item().get_element();
            selectedRow.cells[1].classList.add("highlighted-cell");
        }

        function onDataBound(sender, eventArgs) {
            var masterTable = sender.get_masterTableView();
            var rows = masterTable.get_dataItems();
            var row = rows[0].get_element();
            row.cells[1].classList.add("highlighted-cell");
        }

    </script>
    <style>
        .warning-message {
            color: rgb(182, 0, 0) !important;
            padding: 12px 24px !important;
            text-align: center !important;
            border-bottom: 1px solid #f1f1f1 !important;
            font-size: 22px !important;
        }
        .action-buttons {
            position: fixed !important;
            right: 20px !important;
            bottom: 20px !important;
            z-index: 10;
        }
        .rgSelectedRow {
            background-color: #fff !important;
        }
        .highlighted-cell {
            outline: 3px solid green !important;
            outline-offset: -2px;
        }
        .rblOptions .rbText{ 
            color: rgb(69, 90, 100) !important;
        }
        .RadGrid .rgRow td,
        .RadGrid .rgAltRow td {
            vertical-align: top;
        }

        .field-row {
            margin-bottom: 10px;
            display: flex;
            max-width: 100% !important;
        }
        .field-label {
            font-weight: 500;
            width: 30%;
            flex-shrink: 0;
            text-align: left;
        }
        .field-value {
            width: 70% !important;
            overflow-wrap: break-word !important;
        }
        .ace-ids {
            margin-top: 4px;
            display: block;
        }
        .ace-id {
            background-color: #f3f4f6;
            padding: 2px 6px;
            border-radius: 4px;
            font-size: 13px;
            margin-bottom: 4px;
            display: flex;
        }
        .mode-indicator {
            color: #6b7280;
            font-size: 13px;
        }
        .documents {
            margin-top: 15px;
            background-color: #f9fafb;
            padding: 10px;
            border-radius: 4px;
            margin-bottom: 15px;
        }
        .document-title {
            font-weight: 500;
            margin-bottom: 5px;
            font-size: 14px;
        }
        .document-item {
            font-size: 13px;
            color: #4b5563;
            margin-left: 10px;
        }
        .notes-section {
            margin-top: 5px;
            border-top: 1px dashed #e5e7eb;
            padding-top: 12px;
        }
        .notes-label {
            font-weight: 500;
            margin-bottom: 5px;
        }
        .notes-content {
            font-size: 13px;
            color: #4b5563;
            font-style: italic;
        }
        /*        first design*/
        .action-buttons{
            width: 100%;
            background-color: white;
            display: flex;
            justify-content: flex-end;
            flex-wrap: wrap;
            gap: 10px;
            padding: 10px;
            padding-right: 20px;
            margin-bottom: -20px;
            left: 0px;
        }

        body{
            overflow: hidden;
        }
        .RadAjaxPanel{
            height: 545px;
            overflow: auto;
        }


    </style>
    
</body>
</html>
