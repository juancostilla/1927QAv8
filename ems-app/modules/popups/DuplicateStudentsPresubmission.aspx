<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DuplicateStudentsPresubmission.aspx.cs" Inherits="ems_app.modules.popups.DuplicateStudentsPresubmission" %>

<!DOCTYPE HTML>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Conflicts Found</title>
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
        <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server"></telerik:RadAjaxManager>

        <asp:HiddenField ID="hfVeteranID" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfDuplicateVeteranID" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfdDuplicateRowCount" runat="server" ClientIDMode="Static" />

        <asp:Label ID="lblError" runat="server" ForeColor="Red" Font-Size="Small" Font-Bold="true" Visible="false"></asp:Label>
        <div class="alert-message">
            Select the correct information to update the student profile.
        </div>

        <telerik:RadGrid ID="rgConflicts" runat="server" 
            AutoGenerateColumns="false"
            OnNeedDataSource="rgConflicts_NeedDataSource"
            OnItemDataBound="rgConflicts_ItemDataBound"
            OnPreRender="rgConflicts_PreRender"
            MasterTableView-TableLayout="Fixed">
            <MasterTableView>
                <Columns>

                    <telerik:GridBoundColumn DataField="Field" UniqueName="Field" Display="true" HeaderText="Field" HeaderStyle-Width="20%"></telerik:GridBoundColumn>

                    <telerik:GridTemplateColumn UniqueName="DuplicateStudent" HeaderStyle-Width="40%" HeaderStyle-CssClass="header-name">
                        <ItemTemplate>
                            <div class="field-value selectStudent">
                                <%# Eval("DuplicateStudent") %>
                            </div>
                            <div class="field-radio-button">
                                <asp:RadioButton ID="DuplicateFieldGroup" runat="server" GroupName="FieldGroup" />
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    
                    <telerik:GridTemplateColumn UniqueName="SelectedStudent" HeaderStyle-Width="40%" HeaderStyle-CssClass="header-name">
                        <ItemTemplate>
                            <div class="field-value">
                                <%# Eval("SelectedStudent") %>
                            </div>
                            <div class="field-radio-button">
                                <asp:RadioButton ID="SelectedFieldGroup" runat="server" GroupName="FieldGroup" />
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                </Columns>
            </MasterTableView>

            <ClientSettings>

            </ClientSettings>
        </telerik:RadGrid>

        <div class="notes-and-buttons">
          <div class="notes">
            *Note: Documents from both students will be added into the combined profile.
          </div>  
          <div class="action-buttons" runat="server" id="divActionButtons">
            <telerik:RadButton ID="rbCancel" runat="server" Text="Cancel" ButtonType="StandardButton" onClick="rbCancel_Click" CausesValidation="false" AutoPostBack="true"/>
            <telerik:RadButton ID="rbApply" runat="server" Text="Update" ButtonType="StandardButton" Primary="true" onClick="rbApply_Click" CausesValidation="false" AutoPostBack="true"/>
          </div>
        </div>


    </form>
    <script type="text/javascript">

        function resizeWindow() {
            var win = window.radWindow || (window.frameElement && window.frameElement.radWindow);

            var totalRows = document.querySelectorAll('.selectStudent').length;
            var hiddenRows = document.querySelectorAll('#rgConflicts tr[style*="display:none"]').length;

            var count = totalRows - hiddenRows;

            if (count > 6) { count = 6 }
            if (win) {
                height = (53 * count) + 240;
                win.setSize(600, height)
            }
        }
        Sys.Application.add_load(resizeWindow);
    </script>
    <style>
        html, body {
            margin: 0;
            padding: 0;
            overflow: auto;
        }
        .notes-and-buttons {
            padding: 10px;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }

        .action-buttons {
            right: 20px !important;
            bottom: 20px !important;
            z-index: 10;
        }
        .field-value, .field-radio-button {
            overflow-wrap: break-word !important;
            max-width: fit-content;
            white-space: normal;
            text-align: center;
            margin-left: auto;
            margin-right: auto;
        }
        .header-name {
            text-align: center !important;
        }
        .alert-message {
            background-color: #fff8e1;
            border-left: 4px solid #ffc107;
            padding: 12px 15px;
            margin: 10px;
            font-size: 14px;
            line-height: 1.5;
        }
        .notes {
            width: 60% !important;
            text-align: center;
        }
    </style>
</body>
</html>
