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
                        <telerik:GridTemplateColumn HeaderText="Existing student(s)">
                            <ItemTemplate>
                                <div class="student-info">
                                    <p>Date created: <%# Eval("ExistingDateCreated") %></p>
                                    <p>First name: <%# Eval("FirstName") %></p>
                                    <p>Last name: <%# Eval("LastName") %></p>
                                    <p>Email: <%# Eval("ExistingEmail") %></p>
                                    <p>CPL Type: <%# Eval("ExistingCPLType") %></p>
                                    <p>Student ID: <%# Eval("ExistingStudentID") %></p>
                                    <p>Branch: <%# Eval("ExistingBranch") %></p>
                                
                                    <div class="ace-ids">
                                        First 3 ACE IDs on JST:<br />
                                        <%# Eval("ExistingACEIds") %>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Newly uploaded student(s)">
                            <ItemTemplate>
                                <div class="student-info">
                                    <p></p>
                                    <p>First name: <%# Eval("FirstName") %></p>
                                    <p>Last name: <%# Eval("LastName") %></p>
                                    <p>Email: <%# Eval("NewEmail") %></p>
                                    <p>CPL Type: <%# Eval("NewCPLType") %></p>
                                    <p>Student ID: <%# Eval("NewStudentID") %></p>
                                    <p>Branch: <%# Eval("NewBranch") %></p>
                                
                                    <div class="ace-ids">
                                        First 3 ACE IDs on JST:<br />
                                        <%# Eval("NewACEIds") %>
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
            
            <div class="footer-note">
                <em>Note: The following student(s) were exact duplicates and no new profile was created:</em>
            </div>

            <div class="action-buttons">
                <telerik:RadButton ID="CancelButton" runat="server" Text="Cancel" ButtonType="StandardButton" />
                <telerik:RadButton ID="ApplyButton" runat="server" Text="Apply" ButtonType="StandardButton" Primary="true" />
            </div>
        </telerik:RadAjaxPanel>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
    </form>
    <script type="text/javascript">
        //Put JavaScript code here.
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
    </style>
</body>
</html>
