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

            <telerik:RadGrid ID="DuplicateStudentsGrid" runat="server" AutoGenerateColumns="false" OnNeedDataSource="DuplicateStudentsGrid_NeedDataSource">
                <MasterTableView>
                    <Columns>
                        <telerik:GridTemplateColumn DataField="StudentSessionID" UniqueName="StudentSessionID" Display="false" HeaderStyle-Width="80px">
                            <ItemTemplate>
                                <asp:Label ID="lblStudentSessionID" runat="server" Text='<%# ((Dictionary<string,object>)Container.DataItem)["StudentSessionID"] %>' />
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Existing student(s)" ItemStyle-CssClass="student-info-container">
                            <ItemTemplate>
                                <div class="student-info">
                                    <p id="date-created">Date created: <%# ((Dictionary<string,object>)Container.DataItem)["ExistingDateCreated"].ToString() %></p>
                                    <p id="first-name">First name: <%# ((Dictionary<string,object>)Container.DataItem)["FirstName"].ToString() %></p>
                                    <p id="last-name">Last name: <%# ((Dictionary<string,object>)Container.DataItem)["LastName"].ToString() %></p>
                                    <p id="existing-email">Email: <%# ((Dictionary<string,object>)Container.DataItem)["ExistingEmail"].ToString() %></p>
                                    <p id="existing-cpl-type">CPL Type: <%# ((Dictionary<string,object>)Container.DataItem)["ExistingCPLType"].ToString() %></p>
                                    <p id="existing-student-id">Student ID: <%# ((Dictionary<string,object>)Container.DataItem)["ExistingStudentID"].ToString() %></p>
                                    <p id="existing-branch">Branch: <%# ((Dictionary<string,object>)Container.DataItem)["ExistingBranch"].ToString() %></p>
                                
                                    <div id="existing-ace-ids" class="ace-ids">
                                        First 3 ACE IDs on JST:<br />
                                        <%# ((Dictionary<string,object>)Container.DataItem)["ExistingACEIds"].ToString() %>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Newly uploaded student(s)" ItemStyle-CssClass="student-info-container">
                            <ItemTemplate>
                                <div class="student-info">
                                    <p></p>
                                    <p id="first-name">First name: <%# ((Dictionary<string,object>)Container.DataItem)["FirstName"].ToString() %></p>
                                    <p id="last-name">Last name: <%# ((Dictionary<string,object>)Container.DataItem)["LastName"].ToString() %></p>
                                    <p id="new-email">Email: <%# ((Dictionary<string,object>)Container.DataItem)["NewEmail"].ToString() %></p>
                                    <p id="new-cpl-type">CPL Type: <%# ((Dictionary<string,object>)Container.DataItem)["NewCPLType"].ToString() %></p>
                                    <p id="new-student-id">Student ID: <%# ((Dictionary<string,object>)Container.DataItem)["NewStudentID"].ToString() %></p>
                                    <p id="new-branch">Branch: <%# ((Dictionary<string,object>)Container.DataItem)["NewBranch"].ToString() %></p>
                                
                                    <div id="new-ace-ids" class="ace-ids">
                                        First 3 ACE IDs on JST:<br />
                                        <%# ((Dictionary<string,object>)Container.DataItem)["NewACEIds"].ToString() %>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Action">
                            <ItemTemplate>
                                <div class="action-radio-group">
                                    <telerik:RadRadioButtonList ID="ActionRadioList" runat="server" AutoPostBack="false" CssClass="action-options">
                                        <Items>
                                            <telerik:ButtonListItem Text="Cancel uploading new student" Value="cancel" />
                                            <telerik:ButtonListItem Text="Overwrite existing student" Value="overwrite" />
                                            <telerik:ButtonListItem Text="Create new profile" Value="create" />
                                        </Items>
                                    </telerik:RadRadioButtonList>
                                </div>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
            
            <div class="footer-note" >
                <div id="exactDuplicates" runat="server">Note: The following student(s) were exact duplicates and no new profile was created: </div>
            </div>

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
    </script>
    <style>
        .action-options {
            display: flex;
            flex-direction: row !important;
            gap: 20px;
            flex-wrap: wrap;
        }
        .action-options label {
            display: block;
            margin-bottom: 5px;
        }
        .footer-note {
            margin: 20px 0;
            font-size: 0.9em;
            color: #666;
        }
        .student-info p {
            height: 20px !important;
        }
        .student-info {
            text-align: start !important;
            display: block !important;
        }
        .student-info-container {
            text-align: left !important;
            vertical-align: top !important;
        }
    </style>
</body>
</html>
