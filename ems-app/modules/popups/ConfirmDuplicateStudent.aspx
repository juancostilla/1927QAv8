<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ConfirmDuplicateStudent.aspx.cs" Inherits="ConfirmDuplicateStudent" %>

<!DOCTYPE html>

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
</head>
<body style="background-color: #fff;">
    <form id="form1" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server"></telerik:RadScriptManager>    
        <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server"></telerik:RadAjaxManager>
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1">
            <telerik:RadToolTip runat="server" ID="RadToolTip1" Width="480px" Height="100px" OffsetX="-50" OffsetY="-50" IsClientID="false" EnableViewState="true" ShowCallout="false" RenderInPageRoot="true" RelativeTo="BrowserWindow" ContentScrolling="Auto" Position="BottomRight" Animation="Fade" HideEvent="ManualClose">
                <p id="divMsgs" runat="server">
                    <asp:Label ID="Label1" runat="server" EnableViewState="true" Font-Bold="True">
                    </asp:Label>
                    <asp:Label ID="Label2" runat="server" EnableViewState="true" Font-Bold="True">
                    </asp:Label>
                </p>
            </telerik:RadToolTip>

            <div class ="warning-message">
                <p style="color: #d9534f; text-align: center; font-size: 16px;">
                We found potential duplicate students, please decide how to proceed
                by taking action on one or more rows.
                </p>
            </div>

            <div class="note" >
                <div id="exactDuplicates" runat="server">Note: The following student(s) were exact duplicates and no new profile was created: </div>
            </div>

            <telerik:RadGrid ID="DuplicateStudentsGrid" runat="server" ClientDataKeyNames="StudentSessionID" AutoGenerateColumns="false" OnNeedDataSource="DuplicateStudentsGrid_NeedDataSource" OnItemDataBound="DuplicateStudentsGrid_ItemDataBound" OnDetailTableDataBind="DuplicateStudentsGrid_DetailTableDataBind">
                <MasterTableView DataKeyNames="StudentSessionID" HierarchyLoadMode="Client" HierarchyDefaultExpanded="true">
                    <Columns>
                        <telerik:GridBoundColumn DataField="StudentSessionID" UniqueName="StudentSessionID" Display="false">
                        </telerik:GridBoundColumn>
                        <telerik:GridTemplateColumn>
                            <ItemTemplate>
                                <p><strong><%# Eval("FirstName") %> <%# Eval("LastName") %></strong></p>
                            </ItemTemplate>                  
                        </telerik:GridTemplateColumn>
                    </Columns>

                    <DetailTables>
                        <telerik:GridTableView DataKeyNames="VeteranID">
                            <Columns>
                                <telerik:GridBoundColumn DataField="VeteranID" UniqueName="VeteranID" Display="false"></telerik:GridBoundColumn>

                                <telerik:GridTemplateColumn HeaderText="Existing student(s)" ItemStyle-CssClass="student-info-container" HeaderStyle-Width="25%">
                                    <ItemTemplate>
                                        <div class="student-info">
                                            <div class="basic-info">
                                                <p id="first-name">First name: <%# Eval("FirstName") %></p>
                                                <p id="last-name">Last name: <%# Eval("LastName") %></p>
                                                <p id="existing-email">Email: <%# Eval("ExistingEmail") %></p>
                                                <p id="existing-cpl-type">CPL Type: <%# Eval("ExistingCPLType") %></p>
                                                <p id="existing-student-id">Student ID: <%# Eval("ExistingStudentID") %></p>
                                                <p id="existing-branch">Branch: <%# Eval("ExistingBranch") %></p>
                                                <p id="date-created">Date created: <%# Eval("ExistingDateCreated") %></p>
                                            </div>
                                            <div class="ace-id-container" style="<%# string.IsNullOrEmpty(Eval("ExistingACEIds").ToString()) ? "display:none !important;" : "" %>">
                                                <p>First 3 ACE IDs on JST:</p>
                                                <p class="ace-ids"><%# Eval("ExistingACEIds") %></p>
                                            </div>
                                        </div>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderText="Newly uploaded student(s)" ItemStyle-CssClass="student-info-container" HeaderStyle-Width="25%">
                                    <ItemTemplate>
                                        <div class="student-info">
                                            <div class="basic-info">
                                                <p id="first-name">First name: <%# Eval("FirstName") %></p>
                                                <p id="last-name">Last name: <%# Eval("LastName") %></p>
                                                <p id="new-email">Email: <%# Eval("NewEmail") %></p>
                                                <p id="new-cpl-type">CPL Type: <%# Eval("NewCPLType") %></p>
                                                <p id="new-student-id">Student ID: <%# Eval("NewStudentID") %></p>
                                                <p id="new-branch">Branch: <%# Eval("NewBranch") %></p>
                                            </div>
                                            
        
                                            <div class="ace-id-container" style="<%# string.IsNullOrEmpty(Eval("NewACEIds").ToString()) ? "display:none !important;" : "" %>">
                                                <p>First 3 ACE IDs on JST:</p>
                                                <p class="ace-ids"><%# Eval("NewACEIds") %></p>
                                            </div>
                                        </div>      
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderText="" HeaderStyle-Width="25%">
                                    <ItemTemplate>
                                        <div id="RadioButtons" class="student-radio-buttons">
                                            <div class="radio-item">
                                                <div class="radio-label">Cancel uploading new student</div>
                                                <telerik:RadRadioButton runat="server" ID="CancelRadioButton" AutoPostBack="false" OnClientClicked="toggleRadios"></telerik:RadRadioButton>
                                            </div>

                                            <div class="radio-item">
                                                <div class="radio-label">Overwrite existing student with new student</div>
                                                <telerik:RadRadioButton runat="server" ID="OverwriteRadioButton" AutoPostBack="false" OnClientClicked="toggleRadios"></telerik:RadRadioButton>
                                            </div>

                                            <div class="radio-item">
                                                <div class="radio-label">Create new profile</div>
                                                <telerik:RadRadioButton runat="server" ID="CreateRadioButton" AutoPostBack="false" OnClientClicked="toggleRadios"></telerik:RadRadioButton>
                                            </div>
                                        </div>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                            </Columns>
                        </telerik:GridTableView>
                    </DetailTables>
                </MasterTableView>
            </telerik:RadGrid>

            <div class="action-buttons">
                <telerik:RadButton ID="rbCancel" runat="server" Text="Cancel" ButtonType="StandardButton" onClick="rbCancel_Click" CausesValidation="false" AutoPostBack="true"/>
                <telerik:RadButton ID="rbApply" runat="server" Text="Apply" ButtonType="StandardButton" Primary="true" onClick="rbApply_Click" CausesValidation="false" AutoPostBack="true"/>
            </div>
        </telerik:RadAjaxPanel>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
    </form>
    <script type="text/javascript">
        //Put JavaScript code here.

        function CloseModalWithRefresh() {
            // GetRadWindow().close();
            setTimeout(function () {
                GetRadWindow().close();
                location.href = location.href;
            }, 0);
        }

        function CloseModalLoadNewStudent(studentHash) {
            //GetRadWindow().close();
            window.parent.onbeforeunload = null;
            window.parent.location.href = `../military/Student.aspx?VeteranID=${studentHash}`;
        }

        function toggleButtonClicked(sender, args) {
            if (sender.get_checked()) {
                // Apply a custom class or inline style when checked
                sender.get_element().classList.add('checked-state');
                sender.get_element().classList.remove('unchecked-state');
            } else {
                // Apply a custom class or inline style when unchecked
                sender.get_element().classList.add('unchecked-state');
                sender.get_element().classList.remove('checked-state');
            }
        }

        function toggleRadios(sender, args) {
            var classList = sender._cssClass;
            var classArray = classList.split(' ');
            var selectedClass = classArray[1];
            var radioGroup = $telerik.$("." + selectedClass);

            radioGroup.each(function (index, element) {
                var radioButton = element.control;
                if (radioButton !== sender) {
                    radioButton.set_checked(false);
                }
            })
        }
    </script>
    <style>
        .action-buttons {
            display: flex !important;
            justify-content: flex-end !important;
            padding: 0 20px !important;
        }
        .note {
            margin: 20px 0;
            font-size: 1em;
            color: #666;
        }
        .student-info p {
            width: auto !important;
        }
        .student-info {
            text-align: start !important;
            display: flex !important;
        }
        .student-info-container {
            text-align: left !important;
            vertical-align: top !important;
            padding: 0 !important;
        }
        .ace-id-container {
            text-align: center !important;
        }
        .ace-ids {
            margin: 0 !important;
        }
        .warning-message {
            padding: 10px 0 0 0;
        }
        .student-radio-buttons {
            display: flex !important;
            justify-content: center;
            text-align: center;
        }
        .rgExpandCol {
            display: none !important;
        }


    </style>
</body>
</html>
