<%@ Page Title="" Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="ems_app.modules.security.Users" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
    <style>
        .ambassador-details .RadLabel_Material {
            padding-bottom: 8px;
            font-size: 11px !important;
            display: block;
            font-weight: normal;
        }



        .ambassador-details label {
            display: block;
            margin-top: 10px;
            font-weight: bold;
            color: #607D8B;
        }

        .ambassador-details a {
            color: darkblue;
            font-size: 11px !important;
        }

        .role-tooltip {
            display: flex;
            align-items: end;
        }

        .role-tooltip label {
            margin-right: 4px;
        }
        .rad-checkbox {
            display: flex !important;
            align-items: center !important;
            gap: 8px; /* Espaciado entre checkbox y texto */
        }

        .rad-checkbox input {
            width: auto !important;
            height: auto !important;
            margin: 0 !important;
        }

        

        .RadGrid_Material .rgRow > td > a, .RadGrid_Material .rgAltRow > td > a {
            color: #455A64 !important;
        }

        /* Status dropdown styling */
        .status-dropdown {
            min-width: 90px !important;
            width: 90px !important;
        }

        .status-dropdown .rddlInput {
            text-overflow: clip !important;
            white-space: nowrap !important;
            overflow: visible !important;
            width: 100% !important;
        }

        .status-dropdown .rddlDropDown {
            min-width: 90px !important;
        }

        /* Ensure dropdown text is fully visible */
        .RadDropDownList .rddlInput {
            padding-right: 20px !important;
        }

        /*.RadCheckBox {
            display: flex !important;
            flex-direction: column !important;
            align-items: center !important;
        }*/

        /* screen smaller than 992px */
        @media (max-width: 991.98px) {
            .RadCheckBox {
                display: flex !important;
                flex-direction: column !important;
                align-items: center !important;
            }

            .user-checkbox {
                justify-content: center !important;
                text-align: center;
            }
        }

        /* screen larger than 992px */
        @media (min-width: 992px) {
            .RadCheckBox {
                display: inline-flex !important;
                flex-direction: row !important;
                align-items: center !important;
            }

            .RadCheckBox label {
                display: inline !important;
                margin-left: 6px;
            }

            .user-checkbox {
                justify-content: flex-start !important;
                text-align: left;                
            }
        }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="h2">Users</p>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:SqlDataSource ID="sqlUserSubjects" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" DeleteCommand="DELETE FROM [UserSubjects] WHERE [Id] = @Id" InsertCommand="IF NOT EXISTS (SELECT 1 FROM [UserSubjects] WHERE [UserID] = @UserID AND [SubjectID] = @SubjectID) BEGIN INSERT INTO [UserSubjects] ([UserID], [SubjectID]) VALUES (@UserID, @SubjectID) END"  SelectCommand="SELECT US.*, S.subject FROM [UserSubjects] US JOIN tblSubjects S ON US.SubjectID = S.subject_id WHERE (US.[UserID] = @UserID)" UpdateCommand="UPDATE [UserSubjects] SET [UserID] = @UserID, [SubjectID] = @SubjectID WHERE [Id] = @Id">
        <DeleteParameters>
            <asp:Parameter Name="Id" Type="Int32" />
        </DeleteParameters>
        <InsertParameters>
            <asp:ControlParameter Name="UserID" ControlID="hfUserID" PropertyName="Value" Type="Int32" />
            <asp:Parameter Name="SubjectID" Type="Int32" />
        </InsertParameters>
        <SelectParameters>
            <asp:ControlParameter Name="UserID" ControlID="hfUserID" PropertyName="Value" Type="Int32" />
        </SelectParameters>
        <UpdateParameters>
            <asp:ControlParameter Name="UserID" ControlID="hfUserID" PropertyName="Value" Type="Int32" />
            <asp:Parameter Name="SubjectID" Type="Int32" />
            <asp:Parameter Name="Id" Type="Int32" />
        </UpdateParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="sqlUserRoles" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" DeleteCommandType="StoredProcedure" DeleteCommand="spROLES_USER_Delete" InsertCommandType="Text" InsertCommand="IF NOT EXISTS (SELECT * FROM ROLES_USER WHERE UserID = @UserID AND RoleID = @RoleID) BEGIN INSERT INTO ROLES_USER(UserID, RoleID, DefaultRole) VALUES (@UserID, @RoleID, @DefaultRole) END SET @InsertedID = SCOPE_IDENTITY()" SelectCommandType="StoredProcedure" SelectCommand="spROLES_USER_GetByUserID" OnInserted="sqlUserRoles_Inserted">
        <DeleteParameters>
            <asp:Parameter Name="RoleUserId" Type="Int32" />
        </DeleteParameters>
        <InsertParameters>
            <asp:ControlParameter Name="UserID" ControlID="hfUserID" PropertyName="Value" Type="Int32" />
            <asp:Parameter Name="RoleID" Type="Int32" />
            <asp:Parameter Name="DefaultRole" Type="Boolean" DefaultValue="false" />
            <asp:Parameter Name="InsertedID" Type="Int32" Direction="Output"></asp:Parameter>
        </InsertParameters>
        <SelectParameters>
            <asp:ControlParameter Name="UserID" ControlID="hfUserID" PropertyName="Value" Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="sqlUserAvailableRoles" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommandType="StoredProcedure" SelectCommand="spROLES_USER_GetRolesByUserID">
        <SelectParameters>
            <asp:ControlParameter Name="UserID" ControlID="hfUserID" PropertyName="Value" Type="Int32" />
            <asp:SessionParameter Name="ApplicationID" SessionField="ApplicationID" Type="Int32" />
            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="sqlUsers" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" DeleteCommand="DELETE FROM [TBLUSERS] WHERE [UserID] = @UserID" SelectCommand="GetMAPUsers" SelectCommandType="StoredProcedure">
        <DeleteParameters>
            <asp:Parameter Name="UserID" Type="Int32" />
        </DeleteParameters>
        <SelectParameters>
            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" DefaultValue="1" />
            <asp:SessionParameter Name="ApplicationID" SessionField="ApplicationID" Type="Int32" DefaultValue="1" />
            <asp:ControlParameter Name="facultyUsers" ControlID="hvFilterByFacultySubject" PropertyName="Value" Type="Int32" DefaultValue="0" />
            <asp:ControlParameter Name="subjectList" ControlID="hvSelectedSubjects" PropertyName="Value" Type="String" DefaultValue="0" />
            <asp:ControlParameter Name="ShowDisabled" ControlID="hvShowDisabled" PropertyName="Value" Type="Boolean" DefaultValue="False" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="sqlRoles" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT 0 as RoleID, '' as RoleName UNION ALL SELECT R.RoleID, RoleName FROM [ROLES] r LEFT OUTER JOIN Stages S ON R.RoleID = S.RoleId WHERE r.ApplicationID  = @ApplicationID and r.[CollegeID] = @CollegeID AND (@HideImplementation = 0 OR (@HideImplementation = 1 AND ISNULL(S.[ORDER],0) <> 4 ))" CancelSelectOnNullParameter="false">
        <SelectParameters>
            <asp:SessionParameter Name="ApplicationID" SessionField="ApplicationID" Type="Int32" />
            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
            <asp:Parameter Name="HideImplementation" Type="Boolean" DefaultValue="false" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="sqlAdditionalRoles" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT R.* FROM [ROLES] r LEFT OUTER JOIN Stages S ON R.RoleID = S.RoleId WHERE r.ApplicationID  = @ApplicationID and r.[CollegeID] = @CollegeID AND (@HideImplementation = 0 OR (@HideImplementation = 1 AND ISNULL(S.[ORDER],0) <> 4 )) AND (r.IsAdditionalRole = 1 OR (r.IsAdditionalRole = 0 AND (R.RoleID NOT IN (SELECT RoleID FROM TBLUSERS WHERE UserID = @UserID) AND R.RoleID IN (SELECT RoleID FROM ROLES_USER WHERE UserID = @UserID)))) ORDER BY r.RoleName" CancelSelectOnNullParameter="false">
        <SelectParameters>
            <asp:SessionParameter Name="ApplicationID" SessionField="ApplicationID" Type="Int32" />
            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
            <asp:Parameter Name="HideImplementation" Type="Boolean" DefaultValue="false" />
            <asp:ControlParameter Name="UserID" ControlID="hfUserID" PropertyName="Value" Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="sqlSubjects" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select * from tblSubjects where college_id = @CollegeID order by subject">
        <SelectParameters>
            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1">
        <asp:HiddenField runat="server" ID="hfUserID" />
        <asp:HiddenField runat="server" ID="hvFilterByFacultySubject" />
        <asp:HiddenField runat="server" ID="hvSelectedSubjects" />
        <input type="hidden" id="hvShowDisabled" name="hvShowDenied" runat="server" />
        <div class="row">
            <div class="col-12 col-md-9">
                <telerik:RadTabStrip RenderMode="Lightweight" ID="RadTabStrip2" runat="server" EnableDragToReorder="true" MultiPageID="RadMultiPage2" SelectedIndex="0">
                    <Tabs>
                        <telerik:RadTab Text="College Roles"></telerik:RadTab>
                    </Tabs>
                </telerik:RadTabStrip>
                <telerik:RadMultiPage ID="RadMultiPage2" runat="server" CssClass="RadMultiPage" SelectedIndex="0">
                    <telerik:RadPageView ID="RadPageView2" runat="server" Style="overflow: hidden">
                        <div class="row" style="padding-top: 5px !important;">
                            <div class="col-4 d-flex justify-content-start align-items-center">
                                <telerik:RadCheckBox ID="rcbFilterBySubject" runat="server" Text="Filter Faculty Users by Subject(s)" AutoPostBack="true" OnCheckedChanged="rcbFilterBySubject_CheckedChanged" ToolTip=""></telerik:RadCheckBox>
                                <asp:Panel ID="pnlSubjects" runat="server" Font-Bold="true">
                                    <telerik:RadComboBox ID="rcbSubjectsFilter" Text="" Label="Select a subject(s) : " runat="server" DataSourceID="sqlSubjects" DataTextField="subject" DataValueField="subject_id" AutoPostBack="true" CheckBoxes="true" Width="100%" AppendDataBoundItems="true" Filter="Contains" RenderMode="Lightweight" ToolTip="Please select the Subject(s) to list the discipline faculty users" DropDownAutoWidth="Enabled" EnableCheckAllItemsCheckBox="true" OnSelectedIndexChanged="rcbSubjectsFilter_SelectedIndexChanged" Font-Bold="true">
                                    </telerik:RadComboBox>
                                </asp:Panel>
                            </div>
                            <div class="col-4 d-flex justify-content-center align-items-center">
                                <div class="form-group">
                                    <asp:LinkButton ID="lbNewUser" Visible="false" OnClick="rbNewUser_Click" CssClass="btn btn-default" runat="server"><i class='fa fa-plus-circle'></i> Add New User</asp:LinkButton>
                                    <telerik:RadButton ID="RadButton1" CssClass="btn btn-default" runat="server" OnClick="rbNewUser_Click" Text="Add New User" Primary="true">
                                        <Icon PrimaryIconCssClass="rbAdd"></Icon>
                                    </telerik:RadButton>
                                </div>
                            </div>
                            <div class="col-4 d-flex justify-content-end align-items-center">
                                <div style="margin-right: 10px;">
                                    <telerik:RadLabel ID="rlShowDisabled" Text="Hide Inactive Users " runat="server"></telerik:RadLabel>
                                    <telerik:RadSwitch ID="rsShowDisbled" runat="server" Width="65px" AutoPostBack="true" Checked="false" OnCheckedChanged="rsShowDisbled_CheckedChanged">
                                        <ToggleStates>
                                            <ToggleStateOn Text="On" Value="true" />
                                            <ToggleStateOff Text="Off" Value="false" />
                                        </ToggleStates>
                                    </telerik:RadSwitch>
                                </div>
                            </div>
                        </div>
                        <div class="row" style="padding-top: 5px !important;">
                            <div class="col-8 d-flex justify-content-end align-items-center">
                                <div class="form-group">
                                    <asp:Label ID="lblUserMessage" runat="server" />
                                </div>
                            </div>
                        </div>
                        <div style="width: 100%; overflow-x: auto; overflow-y: hidden;">
                            <telerik:RadGrid ID="rgUsers" runat="server" AllowFilteringByColumn="True" AllowPaging="True" AllowSorting="True" Culture="es-ES" DataSourceID="sqlUsers" OnItemCommand="rgUsers_ItemCommand" OnPreRender="rgUsers_PreRender" OnItemDataBound="rgUsers_ItemDataBound" Width="100%">
                                <ClientSettings EnablePostBackOnRowClick="false">
                                    <Selecting AllowRowSelect="false" />
                                    <ClientEvents OnFilterMenuShowing="FilteringMenu" />
                                    <%--<Scrolling AllowScroll="true" ScrollHeight="680px" />--%>
                                </ClientSettings>
                                <ExportSettings HideStructureColumns="false" ExportOnlyData="True" OpenInNewWindow="True" IgnorePaging="True" Excel-AutoFitColumnWidth="AutoFitAll" FileName="Users" Excel-WorksheetName="Users" Excel-Format="Xlsx">
                                </ExportSettings>
                                <GroupingSettings CaseSensitive="false" />
                                <MasterTableView AutoGenerateColumns="False" DataKeyNames="UserID" DataSourceID="sqlUsers" PageSize="10" AllowSorting="true" AllowPaging="true" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true" CommandItemSettings-ShowExportToExcelButton="true" CommandItemSettings-ExportToExcelText="Export to Excel" CommandItemSettings-ShowAddNewRecordButton="false" CommandItemSettings-ShowRefreshButton="false" CommandItemDisplay="Top">
                                    <SortExpressions>
                                        <telerik:GridSortExpression FieldName="Status" SortOrder="Ascending" />
                                    </SortExpressions>
                                    <Columns>
                                        <%--<telerik:GridButtonColumn CommandName="EditUser" Text="Edit" ButtonType="PushButton" UniqueName="EditColumn" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderText="Action">
                                            <ItemStyle CssClass="edit-button-column" />
                                        </telerik:GridButtonColumn>--%>
                                        <telerik:GridTemplateColumn HeaderText="Edit" AllowFiltering="false" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="40px" ItemStyle-Width="10px" ReadOnly="true" HeaderStyle-Font-Bold="true" Exportable="false">
                                            <ItemTemplate>
                                                <asp:LinkButton runat="server" CommandName="EditUser" ID="btnEditUser" ToolTip="Edit User" CausesValidation="false">
                                                    <i class="fa fa-edit" style="font-size: 1.5em; color: #455A64;"></i>
                                                </asp:LinkButton>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <%--<telerik:GridBoundColumn DataField="Status" FilterControlAltText="Filter Status column" HeaderText="Status" SortExpression="Status" UniqueName="Status" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px">
                                        </telerik:GridBoundColumn>--%>
                                        <telerik:GridTemplateColumn HeaderText="Status" UniqueName="Status" SortExpression="Status" 
                                            HeaderStyle-Width="100px" AllowFiltering="true" CurrentFilterFunction="Contains" 
                                            AutoPostBackOnFilter="true" FilterControlWidth="80px" HeaderStyle-Font-Bold="true">
                                            <ItemTemplate>
                                                <telerik:RadDropDownList ID="ddlStatus" runat="server" AutoPostBack="true" 
                                                    OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" 
                                                    SelectedValue='<%# GetUserActiveStatus(Eval("UserID")) ? "1" : "0" %>'
                                                    Width="90px" RenderMode="Lightweight">
                                                    <Items>
                                                        <telerik:DropDownListItem Text="Active" Value="1" />
                                                        <telerik:DropDownListItem Text="Inactive" Value="0" />
                                                    </Items>
                                                </telerik:RadDropDownList>
                                            </ItemTemplate>
                                            <FilterTemplate>
                                                <telerik:RadComboBox ID="RadComboBoxStatus" Width="90px" Height="150px" 
                                                    AppendDataBoundItems="true" 
                                                    SelectedValue='<%# ((GridItem)Container).OwnerTableView.GetColumn("Status").CurrentFilterValue %>'
                                                    runat="server" OnClientSelectedIndexChanged="StatusFilterIndexChanged">
                                                    <Items>
                                                        <telerik:RadComboBoxItem Text="All" Value="" />
                                                        <telerik:RadComboBoxItem Text="Active" Value="Active" />
                                                        <telerik:RadComboBoxItem Text="Inactive" Value="Inactive" />
                                                    </Items>
                                                </telerik:RadComboBox>
                                                <telerik:RadScriptBlock ID="RadScriptBlockStatus" runat="server">
                                                    <script type="text/javascript">
                                                        function StatusFilterIndexChanged(sender, args) {
                                                            var tableView = $find('<%# ((GridItem)Container).OwnerTableView.ClientID %>');
                                                            tableView.filter("Status", args.get_item().get_value(), "EqualTo");
                                                        }
                                                    </script>
                                                </telerik:RadScriptBlock>
                                            </FilterTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridDateTimeColumn ReadOnly="true" DataField="Updated" DataType="System.DateTime" FilterControlAltText="Filter Updated column" HeaderText="Updated" SortExpression="Updated" UniqueName="Updated" DataFormatString="{0:M/d/yy}" AutoPostBackOnFilter="true" PickerType="DatePicker" FilterControlWidth="70px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="80px" HeaderStyle-Font-Bold="true" CurrentFilterFunction="EqualTo" ShowFilterIcon="false">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridBoundColumn DataField="UserName" FilterControlAltText="Filter UserName column" HeaderText="Username" SortExpression="UserName" UniqueName="UserName" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="70px" HeaderStyle-Width="90px">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="FullName" FilterControlAltText="Filter Name column" HeaderText="Name" SortExpression="FullName" UniqueName="FullName" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="100px" HeaderStyle-Width="120px">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Email" FilterControlAltText="Filter Email column" HeaderText="Email" SortExpression="Email" UniqueName="Email" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" HeaderStyle-Width="150px" ReadOnly="true" FilterControlWidth="120px">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Title" FilterControlAltText="Filter Title column" HeaderText="Title" SortExpression="Title" UniqueName="Title" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="100px" HeaderStyle-Width="120px">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="CollegeRoles" HeaderText="College Roles" UniqueName="CollegeRoles" Display="true" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" Exportable="true" HeaderStyle-Width="120px" FilterControlWidth="100px">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridDropDownColumn UniqueName="RoleID" DataField="RoleID" HeaderText="Primary Role"
                                            HeaderStyle-Width="110px" DataSourceID="sqlRoles" ListTextField="RoleName" ListValueField="RoleID">
                                            <FilterTemplate>
                                                <telerik:RadComboBox ID="RadComboBoxRoles" DataSourceID="sqlRoles" DataTextField="RoleName"
                                                    DataValueField="RoleID" Height="150px" Width="150px" AppendDataBoundItems="true" SelectedValue='<%# ((GridItem)Container).OwnerTableView.GetColumn("RoleID").CurrentFilterValue %>'
                                                    runat="server" OnClientSelectedIndexChanged="RoleIndexChanged">
                                                    <Items>
                                                        <telerik:RadComboBoxItem Text="All" />
                                                    </Items>
                                                </telerik:RadComboBox>
                                                <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">
                                                    <script type="text/javascript">
                                                        function RoleIndexChanged(sender, args) {
                                                            var tableView = $find('<%# ((GridItem)Container).OwnerTableView.ClientID %>');
                                                            tableView.filter("RoleID", args.get_item().get_value(), "EqualTo");
                                                        }
                                                    </script>
                                                </telerik:RadScriptBlock>
                                            </FilterTemplate>
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridBoundColumn DataField="Roles" HeaderText="Additional" UniqueName="AdditionalRoles" Display="true" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" Exportable="true" HeaderStyle-Width="100px" FilterControlWidth="80px">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Subjects" HeaderText="Subjects" UniqueName="Subjects" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" Exportable="true" HeaderStyle-Width="100px" FilterControlWidth="80px">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridCheckBoxColumn DataField="StudentInquiry" HeaderText="Student" UniqueName="StudentInquiry" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridCheckBoxColumn DataField="MAPInitiative" HeaderText="MAP" UniqueName="MAPInitiative" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridCheckBoxColumn DataField="AllowNotifications" HeaderText="Notify" UniqueName="AllowNotifications" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridBoundColumn DataField="UserID" DataType="System.Int32" FilterControlAltText="Filter UserID column" HeaderText="User ID" ReadOnly="True" SortExpression="UserID" UniqueName="UserID" Display="false" Exportable="false">
                                        </telerik:GridBoundColumn>
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </div>
                    </telerik:RadPageView>
                </telerik:RadMultiPage>
                <br />

            </div>
            <div class="col-12 col-md-3">
                <div class="panel-heading">
                </div>
                <div class="panel-body">
                    <telerik:RadTabStrip RenderMode="Lightweight" ID="RadTabStrip1" runat="server" EnableDragToReorder="true" MultiPageID="RadMultiPage1" SelectedIndex="0">
                        <Tabs>
                            <telerik:RadTab ID="rtUserInfoTab" Text="User Information"></telerik:RadTab>
                        </Tabs>
                    </telerik:RadTabStrip>
                    <telerik:RadMultiPage ID="RadMultiPage1" runat="server" CssClass="RadMultiPage" SelectedIndex="0">
                        <telerik:RadPageView ID="RadPageView1" runat="server" Style="overflow: hidden">
                            <asp:Panel ID="pnlUser" runat="server" DefaultButton="rbUpdate">
                                <div class="form-group" style="margin-top: 10px;">
                                    <div class="row">
                                        <div class="col-sm-4">
                                            <label style="font-weight: bold;">First Name *</label>
                                        </div>
                                        <div class="col-sm-8">
                                            <telerik:RadTextBox ID="rtFirstName" runat="server" Width="100%"></telerik:RadTextBox>
                                            <asp:RequiredFieldValidator ID="rfvFirstName" runat="server" ControlToValidate="rtFirstName" ErrorMessage="* Required Field" ValidationGroup="UserData" CssClass="text-danger" Display="Dynamic" />
                                        </div>
                                    </div>
        
                                    <div class="row" style="margin-top: 10px;">
                                        <div class="col-sm-4">
                                            <label style="font-weight: bold;">Last Name *</label>
                                        </div>
                                        <div class="col-sm-8">
                                            <telerik:RadTextBox ID="rtLastName" runat="server" Width="100%"></telerik:RadTextBox>
                                            <asp:RequiredFieldValidator ID="rfvLastName" runat="server" ControlToValidate="rtLastName" ErrorMessage="* Required Field" ValidationGroup="UserData" CssClass="text-danger" Display="Dynamic" />
                                        </div>
                                    </div>
        
                                    <div class="row" style="margin-top: 10px;">
                                        <div class="col-sm-4">
                                            <label style="font-weight: bold;">Username *</label>
                                        </div>
                                        <div class="col-sm-8">
                                            <telerik:RadTextBox ID="rtUserName" runat="server" Width="100%"></telerik:RadTextBox>
                                            <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="rtUserName" ErrorMessage="* Required Field" ValidationGroup="UserData" CssClass="text-danger" Display="Dynamic" />
                                        </div>
                                    </div>
        
                                    <div class="row" style="margin-top: 10px;">
                                        <div class="col-sm-4">
                                            <label style="font-weight: bold;">Email *</label>
                                        </div>
                                        <div class="col-sm-8">
                                            <telerik:RadTextBox ID="rtbEmail" InputType="Email" runat="server" Width="100%"></telerik:RadTextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="rtbEmail" ErrorMessage="* Required Field" ValidationGroup="UserData" CssClass="text-danger" Display="Dynamic" />
                                        </div>
                                    </div>
        
                                    <div class="row" style="margin-top: 10px;">
                                        <div class="col-sm-4">
                                            <label style="font-weight: bold;">Title *</label>
                                        </div>
                                        <div class="col-sm-8">
                                            <telerik:RadTextBox ID="rtTitle" runat="server" Width="100%"></telerik:RadTextBox>
                                            <asp:RequiredFieldValidator ID="rfvTitle" runat="server" ControlToValidate="rtTitle" ErrorMessage="* Required Field" ValidationGroup="UserData" CssClass="text-danger" Display="Dynamic" />
                                        </div>
                                    </div>
        
                                    <div class="row" style="margin-top: 10px;">
                                        <div class="col-sm-4">
                                            <label style="font-weight: bold;">College Roles</label>
                                        </div>
                                        <div class="col-sm-8">
                                            <telerik:RadComboBox ID="rcbCollegeRoles" runat="server" Width="100%" Culture="es-ES" EmptyMessage="Select college roles" CheckBoxes="true" EnableCheckAllItemsCheckBox="true" Filter="Contains">
                                                <Items>
                                                    <telerik:RadComboBoxItem Text="Primary Ambassador" Value="AMBASSADOR" />
                                                    <telerik:RadComboBoxItem Text="Lead Initiator" Value="INITIATOR" />
                                                    <telerik:RadComboBoxItem Text="Faculty" Value="FACULTY_MEMBER" />
                                                    <telerik:RadComboBoxItem Text="Faculty Lead" Value="FACULTY" />
                                                    <telerik:RadComboBoxItem Text="Lead Articulation Officer" Value="ARTICULATION" />
                                                    <telerik:RadComboBoxItem Text="Lead Evaluator" Value="EVALUATOR" />
                                                    <telerik:RadComboBoxItem Text="VPAA" Value="VPAA" />
                                                    <telerik:RadComboBoxItem Text="VPSS" Value="VPSS" />
                                                    <telerik:RadComboBoxItem Text="School Certifying Official" Value="SCO" />
                                                    <telerik:RadComboBoxItem Text="Primary SCO" Value="SCO" />
                                                    <telerik:RadComboBoxItem Text="SCO" Value="SCO" />
                                                    <telerik:RadComboBoxItem Text="Veteran Rep/Counselor" Value="VETERAN_COUNSELOR" />
                                                    <telerik:RadComboBoxItem Text="Lead Veteran Rep/Counselor" Value="VETERAN_COUNSELOR" />
                                                    <telerik:RadComboBoxItem Text="Primary Contact" Value="CONTACT" />
                                                    <telerik:RadComboBoxItem Text="CPL Counselor" Value="CPL_COUNSELOR_MEMBER" />
                                                    <telerik:RadComboBoxItem Text="Lead CPL Counselor" Value="CPL_COUNSELOR" />
                                                    <telerik:RadComboBoxItem Text="CPL Counselor Contact" Value="CPL_COUNSELOR_MEMBER" />
                                                    <telerik:RadComboBoxItem Text="CPL Coordinator" Value="CPL_COORDINATOR" />
                                                    <telerik:RadComboBoxItem Text="Lead CPL Coordinator" Value="CPL_COORDINATOR" />
                                                    <telerik:RadComboBoxItem Text="Academic Senate President" Value="SENATE" />
                                                    <telerik:RadComboBoxItem Text="College President" Value="COLLEGE_PRESIDENT" />
                                                    <telerik:RadComboBoxItem Text="Lead Curriculum Specialist" Value="CURRICULUM" />
                                                    <telerik:RadComboBoxItem Text="Registrar" Value="REGISTRAR" />
                                                    <telerik:RadComboBoxItem Text="Lead Student Services Coordinator" Value="STUDENT_SERVICES" />
                                                    <telerik:RadComboBoxItem Text="Associate Dean" Value="ASSOCIATE_DEAN" />
                                                    <telerik:RadComboBoxItem Text="Department Chair" Value="DEPARTMENT_CHAIR" />
                                                </Items>
                                            </telerik:RadComboBox>
                                        </div>
                                    </div>
        
                                    <div class="row" style="margin-top: 10px;">
                                        <div class="col-sm-4">
                                            <label style="font-weight: bold;">Primary Role *</label>
                                        </div>
                                        <div class="col-sm-8">
                                            <telerik:RadComboBox ID="rcbRoles" runat="server" Width="100%" Culture="es-ES" EmptyMessage="Select primary role" DataSourceID="sqlRoles" DataTextField="RoleName" DataValueField="RoleID"></telerik:RadComboBox>
                                            <asp:RequiredFieldValidator ID="rfvPrimaryRole" runat="server" ControlToValidate="rcbRoles" ErrorMessage="* Required Field" ValidationGroup="UserData" CssClass="text-danger" Display="Dynamic" InitialValue="" />
                                        </div>
                                    </div>
        
                                    <div class="row" style="margin-top: 10px;">
                                        <div class="col-sm-4">
                                            <label style="font-weight: bold;">Additional Roles</label>
                                        </div>
                                        <div class="col-sm-8">
                                            <telerik:RadComboBox ID="rcbAdditionalRoles" runat="server" Width="100%" Culture="es-ES" EmptyMessage="Select additional roles" DataSourceID="sqlAdditionalRoles" DataTextField="RoleName" DataValueField="RoleID" CheckBoxes="true" EnableCheckAllItemsCheckBox="true" Filter="Contains"></telerik:RadComboBox>
                                        </div>
                                    </div>
        
                                    <div class="row" style="margin-top: 10px;">
                                        <div class="col-sm-4">
                                            <label style="font-weight: bold;">Subjects</label>
                                        </div>
                                        <div class="col-sm-8">
                                            <telerik:RadComboBox ID="rcbUserSubjects" runat="server" Width="100%" Culture="es-ES" EmptyMessage="Select subjects" DataSourceID="sqlSubjects" DataTextField="subject" DataValueField="subject_id" CheckBoxes="true" EnableCheckAllItemsCheckBox="true" Filter="Contains"></telerik:RadComboBox>
                                        </div>
                                    </div>
        
                                    <div class="row" style="margin-top: 15px;">
                                        <div class="col-sm-12">
                                            <telerik:RadCheckBox ID="rchkStudentInquiry" runat="server" Text="Student inquiry recipient (for public upload and CPL landing page)" AutoPostBack="false" CausesValidation="false" />
                                        </div>
                                    </div>
        
                                    <div class="row" style="margin-top: 10px;">
                                        <div class="col-sm-12">
                                            <telerik:RadCheckBox ID="rchkMAPInitiative" runat="server" Text="MAP initiative outreach contact" AutoPostBack="false" CausesValidation="false" />
                                        </div>
                                    </div>
        
                                    <div class="row" style="margin-top: 10px;">
                                        <div class="col-sm-12">
                                            <telerik:RadCheckBox ID="rchkAutomaticNotification" AutoPostBack="false" runat="server" CausesValidation="false" Text="Allow articulation email notifications" />
                                        </div>
                                    </div>
        
                                    <div class="row" style="margin-top: 10px;">
                                        <div class="col-sm-12">
                                            <telerik:RadCheckBox ID="rchkActive" AutoPostBack="false" runat="server" CausesValidation="false" Text="Active user" />
                                        </div>
                                    </div>

                                    <!-- Hidden fields for backward compatibility -->
                                    <div style="display: none;">
                                        <telerik:RadTextBox ID="rtPassword" runat="server" Width="100%" MaxLength="15"></telerik:RadTextBox>
                                        <telerik:RadCheckBox ID="rchkWelcome" AutoPostBack="false" runat="server" CausesValidation="false" Text="Show Self-Guided Training" />
                                        <telerik:RadCheckBox ID="rchkSuperUser" Visible="false" AutoPostBack="false" runat="server" CausesValidation="false" Text="Super User" />
                                        <telerik:RadCheckBox ID="rchkDistrictAdministrator" Visible="false" AutoPostBack="false" runat="server" CausesValidation="false" Text="District Administrator" />
                                        <telerik:RadCheckBox ID="rchkEnable2FAForTesting" AutoPostBack="true" runat="server" CausesValidation="false" Text="Enable 2FA for Testing" />
                                    </div>

                                    <div class="row" style="margin-top: 20px;">
                                        <div class="col-sm-6" style="text-align: center">
                                            <telerik:RadButton ID="rbCancel" CssClass="btn btn-secondary" runat="server" Text="Cancel" OnClientClicked="function() { return false; }"></telerik:RadButton>
                                        </div>
                                        <div class="col-sm-6" style="text-align: center">
                                            <telerik:RadButton ID="rbSave" CssClass="btn btn-primary" runat="server" OnClick="rbSave_Click" Text="Save" ValidationGroup="UserData" Primary="true"></telerik:RadButton>
                                            <telerik:RadButton ID="rbUpdate" CssClass="btn btn-primary" runat="server" OnClick="rbUpdate_Click" Text="Save" ValidationGroup="UserData"></telerik:RadButton>
                                        </div>
                                    </div>
                                </div>

                                <!-- Legacy panels for backward compatibility -->
                                <asp:Panel ID="Panel1" runat="server" Visible="false" style="display: none;">
                                    <telerik:RadGrid ID="RadGrid1" runat="server" AllowAutomaticDeletes="True" AllowAutomaticInserts="True" AllowSorting="True" AutoGenerateColumns="False" DataSourceID="sqlUserRoles" GroupPanelPosition="Top" MasterTableView-EditFormSettings-EditColumn-HeaderStyle-Width="50px" MasterTableView-NoMasterRecordsText="No additional roles" OnItemInserted="rgUserRoles_ItemInserted" OnItemDeleted="rgUserRoles_ItemDeleted" Visible="false">
                                    </telerik:RadGrid>
                                </asp:Panel>
                                <asp:Panel ID="Panel2" runat="server" Visible="false" style="display: none;">
                                    <telerik:RadGrid ID="RadGrid2" runat="server" AllowAutomaticDeletes="True" AllowAutomaticInserts="True" AllowAutomaticUpdates="True" AllowSorting="True" AutoGenerateColumns="False" AutoGenerateEditColumn="True" DataSourceID="sqlUserSubjects" GroupPanelPosition="Top" MasterTableView-EditFormSettings-EditColumn-HeaderStyle-Width="50px" MasterTableView-NoMasterRecordsText="No subjects" OnItemInserted="rgUserSubjects_ItemInserted" OnItemDeleted="rgUserSubjects_ItemDeleted" OnPreRender="rgUserSubjects_PreRender" Visible="false">
                                    </telerik:RadGrid>
                                </asp:Panel>
    
                                <!-- Hidden legacy buttons -->
                                <div style="display: none;">
                                    <telerik:RadButton ID="rbResend" CssClass="btn btn-default" runat="server" OnClick="rbResend_Click" Text="Resend Credentials" ValidationGroup="UserData"></telerik:RadButton>
                                    <telerik:RadButton ID="rbResetPassword" CssClass="btn btn-default" Font-Size="10px" Visible="false" runat="server" OnClick="rbResetPassword_Click" Text="Reset Password"></telerik:RadButton>
                                </div>
                            </asp:Panel>
                                <asp:Panel ID="pnlUserRoles" runat="server" Visible="false">
                                    <h3 style="text-align: center">Additional Roles assigned to this user :</h3>
                                    <telerik:RadGrid ID="rgUserRoles" runat="server" AllowAutomaticDeletes="True" AllowAutomaticInserts="True" AllowSorting="True" AutoGenerateColumns="False" DataSourceID="sqlUserRoles" GroupPanelPosition="Top" MasterTableView-EditFormSettings-EditColumn-HeaderStyle-Width="50px" MasterTableView-NoMasterRecordsText="No additional roles" OnItemInserted="rgUserRoles_ItemInserted" OnItemDeleted="rgUserRoles_ItemDeleted">
                                        <MasterTableView CommandItemDisplay="Top" DataKeyNames="RoleUserID" DataSourceID="sqlUserRoles" CommandItemSettings-ShowRefreshButton="false" CommandItemSettings-CancelChangesText="Cancel" CommandItemSettings-SaveChangesText="Save" CommandItemSettings-AddNewRecordText="Add">
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="RoleUserID" UniqueName="RoleUserID" DataType="System.Int32" ReadOnly="true" Display="false">
                                                </telerik:GridBoundColumn>
                                        <telerik:GridDropDownColumn DataField="RoleID" DataSourceID="sqlAdditionalRoles" FilterControlAltText="Filter RoleID column" HeaderText="Role" UniqueName="RoleID" ListTextField="RoleName" ListValueField="RoleID" HeaderStyle-Font-Bold="true">
                                                </telerik:GridDropDownColumn>
                                                <telerik:GridCheckBoxColumn UniqueName="DefaultRole" DataField="DefaultRole" HeaderText="Default Role" Display="false" DefaultInsertValue="false" ReadOnly="true">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridButtonColumn CommandName="Delete" Text="Delete" ConfirmDialogType="RadWindow" ConfirmText="Are you sure want to delete this User Role ?" HeaderStyle-Width="50px" UniqueName="DeleteColumn"></telerik:GridButtonColumn>
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                    <br />
                                </asp:Panel>
                                <asp:Panel ID="pnlUserSubjects" runat="server" Visible="false">
                                    <h3 style="text-align: center">Assigned subjects for faculty users</h3>
                                    <telerik:RadGrid ID="rgUserSubjects" runat="server" AllowAutomaticDeletes="True" AllowAutomaticInserts="True" AllowAutomaticUpdates="True" AllowSorting="True" AutoGenerateColumns="False" AutoGenerateEditColumn="True" DataSourceID="sqlUserSubjects" GroupPanelPosition="Top" MasterTableView-EditFormSettings-EditColumn-HeaderStyle-Width="50px" MasterTableView-NoMasterRecordsText="No subjects" OnItemInserted="rgUserSubjects_ItemInserted" OnItemDeleted="rgUserSubjects_ItemDeleted" OnPreRender="rgUserSubjects_PreRender">
                                        <MasterTableView CommandItemDisplay="Top" DataKeyNames="id" DataSourceID="sqlUserSubjects" EditMode="Batch" CommandItemSettings-ShowRefreshButton="false" CommandItemSettings-CancelChangesText="Cancel" CommandItemSettings-SaveChangesText="Save" CommandItemSettings-AddNewRecordText="Add">
                                            <BatchEditingSettings EditType="Row" />
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="ID" FilterControlAltText="Filter id column" HeaderText="id" SortExpression="id" UniqueName="id" DataType="System.Int32" ReadOnly="True" Display="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="UserID" FilterControlAltText="Filter UserID column" HeaderText="UserID" SortExpression="UserID" UniqueName="UserID" DataType="System.Int32" ReadOnly="True" Display="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridTemplateColumn HeaderText="Subject" UniqueName="SubjectID" DataField="SubjectID">
                                                    <ItemTemplate>
                                                        <%# Eval("subject") %>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <telerik:RadDropDownList RenderMode="Lightweight" ID="SubjectIDDropDown" runat="server" DataTextField="subject" DataValueField="subject_id">
                                                        </telerik:RadDropDownList>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridButtonColumn CommandName="Delete" Text="Delete" ConfirmDialogType="RadWindow" ConfirmText="Are you sure want to delete this Subject ?" HeaderStyle-Width="50px" UniqueName="DeleteColumn"></telerik:GridButtonColumn>
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </asp:Panel>

                        </telerik:RadPageView>
                    </telerik:RadMultiPage>
                </div>
            </div>
        </div>
        <div class="row">
            <telerik:RadTabStrip RenderMode="Lightweight" ID="tsVersions" runat="server" EnableDragToReorder="true" MultiPageID="rmpVersions" SelectedIndex="0">
                <Tabs>
                    <telerik:RadTab Text="Contact Log"></telerik:RadTab>
                </Tabs>
            </telerik:RadTabStrip>
            <telerik:RadMultiPage ID="rmpVersions" runat="server" CssClass="RadMultiPage" SelectedIndex="0">
                <telerik:RadPageView ID="rpvCurrentVersion" runat="server" Style="overflow: hidden">
                    <asp:SqlDataSource runat="server" ID="sqlAmbassador" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetMAPCohort" SelectCommandType="StoredProcedure">
                        <SelectParameters>
                            <asp:SessionParameter Name="CollegeName" SessionField="College" Type="String" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <asp:Repeater ID="rptAmbassador" runat="server" DataSourceID="sqlAmbassador">
                        <HeaderTemplate>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div class="row ambassador-details" style="height: 325px; overflow-y: auto;">
                                <!-- MAP WORKFLOW SECTION -->
                                <div class="col">
                                    <h2 id="headerMapWorkflow" style="font-size: 18px !important; padding: 10px 0; text-decoration-line: underline; text-decoration-thickness: 3px;" runat="server">MAP Workflow <span style="font-size: 13px !important;"><i class='fa fa-question-circle'></i></span></h2>
                                    <telerik:RadToolTip ManualClose="true" ID="rttHeaderMapWorkflow" TargetControlID="headerMapWorkflow" runat="server" Text="The workflow consists of users who have an active role assignment within MAP.  This list can help keep record of the primary user in each role. There are 5 user types to which a person can be assigned: Ambassador, Initiator, Faculty, Articulation Officer, Implementation. Multiple people can be placed in each role. To assign user roles, visit the User module under Settings within the Main Menu." Width="500px" Position="MiddleRight"></telerik:RadToolTip>
                                    <div class="role-tooltip">
                                        <label>MAP Ambassador</label>                                    
                                        <asp:Label runat="server" ID="iconMAPAmbassador" Text="<i class='fa fa-question-circle'></i>" />
                                        <telerik:RadToolTip ManualClose="true" ID="rttMAPAMbassador" TargetControlID="iconMAPAmbassador" runat="server" Text="The MAP Ambassador is the lead for the college MAP team. This role serves as the main point of contact with the statewide MAP Initiative Team and coordinator for the local college team. This role develops general knowledge of all MAP designated roles and tasks. The MAP Ambassador stays in contact with MAP Initiative Team to discuss updates, plans, training opportunities, and generate new ideas to maximize CPL for students." Width="550px" Position="MiddleRight"></telerik:RadToolTip>
                                    </div>
                                    <telerik:RadLabel ID="rlMapAmbassador" runat="server" Text='<%# FormatContactInfo(Eval("LEAD_MANAGER"), Eval("LEAD_MANAGER_EMAIL")) %>'></telerik:RadLabel>
                                    <div class="role-tooltip">
                                        <label>Lead Initiator</label>   
                                        <asp:Label runat="server" ID="iconInitiator" Text="<i class='fa fa-question-circle'></i>" />
                                        <telerik:RadToolTip ManualClose="true" ID="rttInitiator" TargetControlID="iconInitiator" runat="server" Text="Not all colleges have an Initiator assigned to this role. Some rely on a counselor, articulation officer, or A&R staff for this function. Whether it is an initiator or counselor or otherwise, the role plays a key part in the success of the MAP process. The Initiator relies on their expertise in creating equivalencies to use MAP to link (or map) college courses with the appropriate credit recommendations. In MAP, these linkages are called Articulation Recommendations (ARs). Once an AR is created, it is automatically forwarded in the approval queue to the next approver (faculty in most cases)." Width="550px" Position="MiddleRight"></telerik:RadToolTip>
                                    </div>
                                    <telerik:RadLabel ID="rlLeadInitiator" runat="server" Text='<%# FormatContactInfo(Eval("LEAD_INITIATOR"), Eval("LEAD_INITIATOR_EMAIL")) %>'></telerik:RadLabel>
                                    <div class="role-tooltip">
                                        <label>Faculty Lead</label>
                                        <asp:Label runat="server" ID="iconFaculty" Text="<i class='fa fa-question-circle'></i>" />
                                        <telerik:RadToolTip ManualClose="true" ID="rttFaculty" TargetControlID="iconFaculty" runat="server" Text="Not all colleges will have a MAP Faculty Lead assigned to this role. Instead, some colleges may divide the responsibilities among several Faculty Discipline Approvers.  Whether it is a MAP Faculty Lead or otherwise, the role is vitally important to ensure academic integrity of the approval process. The MAP Faculty Lead works with colleagues from a variety of disciplines to help them understand the MAP approval process for Military Credit for Prior Learning (MilCPL) and other Credit for Prior Learning (CPL). The overall goal is to build understanding and support for MilCPL and CPL while assisting faculty approvers to complete (or adopt) articulations for all possible courses at the college. " Width="550px" Position="MiddleRight"></telerik:RadToolTip>
                                    </div>
                                    <telerik:RadLabel ID="rlFacultyLead" runat="server" Text='<%# FormatContactInfo(Eval("FACULTY_LEAD"), Eval("FACULTY_LEAD_EMAIL")) %>'></telerik:RadLabel>
                                    <div class="role-tooltip">
                                        <label>Articulation Officer</label>
                                        <asp:Label runat="server" ID="iconArticulationOfficer" Text="<i class='fa fa-question-circle'></i>" />
                                        <telerik:RadToolTip ManualClose="true" ID="rttArticulationOffier" TargetControlID="iconArticulationOfficer" runat="server" Text="Not all colleges have an Articulation Officer assigned to this role. Some colleges may choose to bypass this step in the 4-tier approval process; others may assign a counselor to add notes to articulation decisions in MAP.  Whether it is an articulation officer or a counselor or otherwise, the role is important to ensure that all transfer considerations are noted on approved articulations. The Articulation Officer reviews faculty approved articulations and adds notes or considerations with respect to transferability of the articulated credit. These notes are available to counselors and initiators as they apply CPL to student records." Width="550px" Position="MiddleRight"></telerik:RadToolTip>
                                    </div>
                                    <telerik:RadLabel ID="rlArticulationOfficer" runat="server" Text='<%# FormatContactInfo(Eval("ARTICULATION_OFFICER"), Eval("ARTICULATION_OFFICER_EMAIL")) %>'></telerik:RadLabel>
                                </div>
                                <!-- VETERANS RESOURCE SECTION -->
                                <div class="col">
                                    <h2 id="headerVeteranResource" style="font-size: 18px !important; padding: 10px 0; text-decoration-line: underline; text-decoration-thickness: 3px;" runat="server">Veterans Resource <span style="font-size: 13px !important;"><i class='fa fa-question-circle'></i></span></h2>
                                    <telerik:RadToolTip ManualClose="true" ID="rttHeaderVeteranResource" TargetControlID="headerVeteranResource" runat="server" Text="These representatives are the heart of military CPL at your campus. These contacts know the veteran student population and understand the skill sets they possess upon enrollment. Regarding articulation, these MAP team members are a vital resource in translating military learning to course credits." Width="500px" Position="MiddleRight"></telerik:RadToolTip>
                                    <div class="role-tooltip">
                                        <label>VPAA</label>
                                        <asp:Label runat="server" ID="iconVPAA" Text="<i class='fa fa-question-circle'></i>" />
                                        <telerik:RadToolTip ManualClose="true" ID="rttVPAA" TargetControlID="iconVPAA" runat="server" Text="The Vice President of Academic Affairs may or may not serve as the MAP Ambassador. Nevertheless, the VPAA plays a vital role in providing support and advocacy for CPL collegewide. If articulations are included in the Curriculum Committee consent agenda approval process, the VPAA may facilitate this. This role facilitates the appointment process for the various MAP roles and often makes determinations concerning funding from a variety of sources (SEA, SWF, HEERF, Grants, Foundation Grants) to support articulation activities." Width="550px" Position="MiddleRight"></telerik:RadToolTip>
                                    </div>
                                    <telerik:RadLabel ID="rlVPAA" runat="server" Text='<%# FormatContactInfo(Eval("VPAA"), Eval("VPAA_EMAIL")) %>'></telerik:RadLabel>
                                    <div class="role-tooltip">
                                        <label>School Certifying Official</label>
                                        <asp:Label runat="server" ID="iconSchoolCert" Text="<i class='fa fa-question-circle'></i>" />
                                        <telerik:RadToolTip ManualClose="true" ID="rttSchoolCert" TargetControlID="iconSchoolCert" runat="server" Text="The School Certifying Official (SCO) will be responsible for all VA related matters that include certifying veterans utilizing educational benefits. SCO will provide general information on educational benefits and Credit for Prior Learning (CPL). The overall goal is to recruit and retain veterans by introducing MAP and utilizing outreach methods. " Width="550px" Position="MiddleRight"></telerik:RadToolTip>
                                    </div>
                                    <telerik:RadLabel ID="rlSchoolCertifyingOfficial" runat="server" Text='<%# FormatContactInfo(Eval("SCHOOL_CERTIFYING_OFFICIAL"), Eval("VETERAN_SCHOOL_CERTIFYING_OFFICIAL_EMAIL")) %>'></telerik:RadLabel>
                                    <div class="role-tooltip">
                                        <label>Veteran Rep/Counselor</label>
                                        <asp:Label runat="server" ID="iconVetRep" Text="<i class='fa fa-question-circle'></i>" />
                                        <telerik:RadToolTip ManualClose="true" ID="rttVetRep" TargetControlID="iconVetRep" runat="server" Text="The JST Recipient will be notified when a potential student performs a search from the public <a href='https://veteransmapsearch.azurewebsites.net/default.aspx' target='_blank' style='text-decoration:underline;'>MAP Search Tool</a>. This user will require access to JST records within the Student/CPL Intake and should therefore be assigned the Ambassador or Initiator role. This person should work closely with the veteran population on your campus (i.e. Veterans Counselor or School Certifying Official)." Width="550px" Position="MiddleRight"></telerik:RadToolTip>
                                    </div>
                                    <telerik:RadLabel ID="rlVeteranRepCounselor" runat="server" Text='<%# FormatContactInfo(Eval("VRC_OFFICIAL_FROM_MAP_COHOERT_APPLICATION"), Eval("VRC_OFFICIAL_FROM_MAP_COHOERT_APPLICATION_EMAIL")) %>'></telerik:RadLabel>
                                </div>
                                <!-- INSTITUTION CONTACTS SECTION -->
                                <div class="col">
                                    <h2 id="headerInstitutionContacts" style="font-size: 18px !important; padding: 10px 0; text-decoration-line: underline; text-decoration-thickness: 3px;" runat="server">Institution Contacts <span style="font-size: 13px !important;"><i class='fa fa-question-circle'></i></span></h2>
                                    <telerik:RadToolTip ManualClose="true" ID="rttHeaderInstitutionContacts" TargetControlID="headerInstitutionContacts" runat="server" Text="Individuals who may not necessarily have an active role in using the MAP Application but are part of the MAP Team at their college to promote CPL for their institution. Some roles within the institution contacts may need view access only to keep track of the CPL credits being awarded at their institutions." Width="500px" Position="MiddleLeft"></telerik:RadToolTip>
                                    <div class="role-tooltip">
                                        <label>Primary Contact</label>
                                        <asp:Label runat="server" ID="iconPrimaryContact" Text="<i class='fa fa-question-circle'></i>" />
                                        <telerik:RadToolTip ManualClose="true" ID="rttPrimaryContact" TargetControlID="iconPrimaryContact" runat="server" Text="This role serves as the primary point of contact with the MAP Leadership Team. Most often, the MAP Ambassador serves in this role. The primary contact forwards communications and information to college team members as needed and serves as a single point of contact between the colleges and the MAP." Width="550px" Position="MiddleLeft"></telerik:RadToolTip>
                                    </div>
                                    <telerik:RadLabel ID="rlPrimaryContact" runat="server" Text='<%# FormatContactInfo(Eval("PRIMARY_CONTACT"), Eval("PRIMARY_CONTACT_EMAIL")) %>'></telerik:RadLabel>
                                    <div class="role-tooltip">
                                        <label>CPL Counselor Contact</label>
                                        <asp:Label runat="server" ID="iconCPLCouncelorContact" Text="<i class='fa fa-question-circle'></i>" />
                                        <telerik:RadToolTip ManualClose="true" ID="rttCPLCouncelorContact" TargetControlID="iconCPLCouncelorContact" runat="server" Text="This role serves as the CPL Counselor contact with the MAP Leadership Team." Width="550px" Position="MiddleLeft"></telerik:RadToolTip>
                                    </div>
                                    <telerik:RadLabel ID="rlCplCounselorContact" runat="server" Text='<%# FormatContactInfo(Eval("CPL_COUNCELOR_CONTACT"), Eval("CPL_COUNCELOR_CONTACT_EMAIL")) %>'></telerik:RadLabel>
                                    <div class="role-tooltip">
                                        <label>CPL Coordinator</label>
                                        <asp:Label runat="server" ID="iconCPLCoordinator" Text="<i class='fa fa-question-circle'></i>" />
                                        <telerik:RadToolTip ManualClose="true" ID="RadToolTip4" TargetControlID="iconCPLCoordinator" runat="server" Text="A staff member who manages the Credit for Prior Learning (CPL) process, helping students earn college credit for skills and knowledge gained outside traditional classrooms through work experience, military training, or industry certifications." Width="550px" Position="MiddleLeft"></telerik:RadToolTip>
                                    </div>
                                    <telerik:RadLabel ID="rlCplCoordinator" runat="server" Text='<%# FormatContactInfo(Eval("CPL_COORDINATOR"), Eval("CPL_COORDINATOR_EMAIL")) %>'></telerik:RadLabel>
                                    <div class="role-tooltip">
                                        <label>Academic Senate President</label>
                                        <asp:Label runat="server" ID="iconAcademicSenate" Text="<i class='fa fa-question-circle'></i>" />
                                        <telerik:RadToolTip ManualClose="true" ID="rttAcademicSenate" TargetControlID="iconAcademicSenate" runat="server" Text="The Academic Senate President plays a critical role in ensuring that policies and procedures associated with CPL are maintained at the college and district. MAP is unique in that it fundamentally relies on faculty for support and approval of CPL at the college. This is in alignment with participatory governance and 10+1. The Senate President sets the campus tone concerning the equitable acceptance of CPL at the college. Because not all faculty are familiar with the benefits of CPL for adult learners, nor the positive equity impact of CPL, we rely on the Senate leadership to educate and advocate for CPL among faculty colleagues." Width="550px" Position="MiddleLeft"></telerik:RadToolTip>
                                    </div>
                                    <telerik:RadLabel ID="rlAcademicSenatePresident" runat="server" Text='<%# FormatContactInfo(Eval("ACADEMIC_SENATE_PRESIDENT"), Eval("ACADEMIC_SENATE_PRESIDENT_EMAIL")) %>'></telerik:RadLabel>
                                    <div class="role-tooltip">
                                        <label>College President</label>
                                        <asp:Label runat="server" ID="iconCollegePresident" Text="<i class='fa fa-question-circle'></i>" />
                                        <telerik:RadToolTip ManualClose="true" ID="rttCollegePresident" TargetControlID="iconCollegePresident" runat="server" Text="The President/CEO supports the MAP Initiative vision to maximize CPL for veteran and other students by facilitating policy and procedure changes needed to advance CPL both locally and statewide." Width="550px" Position="MiddleLeft"></telerik:RadToolTip>
                                    </div>
                                    <telerik:RadLabel ID="rlCollegePresident" runat="server" Text='<%# FormatContactInfo(Eval("CEO"), Eval("CEO_EMAIL")) %>'></telerik:RadLabel>
                                    <div class="role-tooltip">
                                        <label>Curriculum Specialist</label>
                                        <asp:Label runat="server" ID="iconCurriculumSpecialist" Text="<i class='fa fa-question-circle'></i>" />
                                        <telerik:RadToolTip ManualClose="true" ID="rttCurriculumSpecialist" TargetControlID="iconCurriculumSpecialist" runat="server" Text="The IT Contact is important during the initial configuration of MAP at the college. Because MAP can be used without additional course and program data (in vanilla form), the IT Contact may not be needed. For colleges that wish to include more complete course and program data (Course descriptions, SLOs, Courses in Programs, Cross Listed Course data, etc.), the It Contact will provide institution’s API integration or upload flat (csv) files directly into MAP.  Beyond providing periodic updates, IT Contact will have little to no responsibilities.  " Width="550px" Position="MiddleLeft"></telerik:RadToolTip>
                                    </div>
                                    <telerik:RadLabel ID="rlCurriculumSpecialist" runat="server" Text='<%# FormatContactInfo(Eval("IT_CONTACT"), Eval("IT_CONTACT_EMAIL")) %>'></telerik:RadLabel>
                                    <div class="role-tooltip">
                                        <label>VPSS</label>
                                        <asp:Label runat="server" ID="iconVPSS" Text="<i class='fa fa-question-circle'></i>" />
                                        <telerik:RadToolTip ManualClose="true" ID="rttVPSS" TargetControlID="iconVPSS" runat="server" Text="The Vice President of Student Services (VPSS) plays a vital role in providing support and advocacy for CPL collegewide. The VPSS often oversees important CPL areas such as the Veterans Resource Center, Counseling, A&amp;R, and outreach. This role facilitates the appointment process for the various MAP roles (initiator, counselor, articulation officer) and often makes determinations concerning funding from a variety of sources to support CPL activities." Width="550px" Position="MiddleLeft"></telerik:RadToolTip>
                                    </div>
                                    <telerik:RadLabel ID="rlVPSS" runat="server" Text='<%# FormatContactInfo(Eval("VPSS"), Eval("VPSS_EMAIL")) %>'></telerik:RadLabel>
                                </div>
                            </div>
                        </ItemTemplate>
                        <FooterTemplate>
                        </FooterTemplate>
                    </asp:Repeater>
                </telerik:RadPageView>
            </telerik:RadMultiPage>
        </div>
    </telerik:RadAjaxPanel>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>

</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
    <script>
        var passwordChangedIndicator = false;
    
        function checkBoxClick(sender, args) {
            var grid = $find("<%= rgUserRoles.ClientID %>");
            var masterTableView = grid.get_masterTableView();
            var batchEditingManager = grid.get_batchEditingManager();
            var parentCell = $telerik.$(sender).closest("td")[0];

            var initialValue = sender.checked;
            sender.checked = !sender.checked;

            batchEditingManager.changeCellValue(parentCell, initialValue);
        }
        $(document).ready(function () {
            $(".alert").fadeOut(3000);
        });

        function rtPassword_onkeyup() {
            var isSuperUser = '<%= Session["SuperUser"] %>';
            var passwordValue = document.getElementById('<%=rtPassword.ClientID %>').value;
            if (passwordValue.trim() == "") {
                passwordChangedIndicator = true;
            }
            if (passwordChangedIndicator == false && isSuperUser == "False") {
                document.getElementById('<%=rtPassword.ClientID %>').value = "".padStart(passwordValue.length, '*');
             }
        }

        function Reset_passwordChangedIndicator() {
            passwordChangedIndicator = false;
        }
        function NewUser_passwordChangedIndicator() {
            passwordChangedIndicator = true;
        }
    </script>
</asp:Content>
