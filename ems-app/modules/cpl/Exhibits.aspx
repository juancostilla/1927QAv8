<%@ Page Title="" Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="Exhibits.aspx.cs" Inherits="ems_app.modules.cpl.Exhibits" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
    <style>
        .buttons {
            top: 80px !important;
        }
        .RadComboBox .rcbInput, .panel-body, .RadComboBox .rcbReadOnly .rcbInput, .RadComboBox .rcbDisabled .rcbInput, .grid-fonts {
            font-size: 13px !important;
        }
        .RadGrid .rgRow > td, .RadGrid .rgAltRow > td, .RadGrid .rgEditRow > td, .RadGrid .rgFooter > td, .RadGrid .rgFilterRow > td, .RadGrid .rgHeader, .RadGrid .rgResizeCol, .RadGrid .rgGroupHeader td {
            font-size: 13px !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="h2">Credit for Prior Learning (CPL) Exhibits</p>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hfCollegeID" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfAceID" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfExhibitID" runat="server" ClientIDMode="Static" Value="9999999" />
    <asp:HiddenField ID="hfUserID" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfNewAceID" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfVersionNumber" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfRevision" runat="server" ClientIDMode="Static" />
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
    <telerik:RadWindowManager ID="RadWindowManager1" runat="server" OnClientClose="closeRadWindow" EnableViewState="false"></telerik:RadWindowManager>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1">
        <%--<p class="alert alert-warning mt-3" style="text-align: center; font-weight: bold">*** Beta Release ***</p>--%>
        <div class="row">
            <div class="container d-flex justify-content-end">
                <div class="fixed bg-white buttons p-3">
                    <telerik:RadButton ID="rbUpdate" runat="server" Text="Save" ToolTip="Click here to save/update Exhibit" Width="80px" Primary="true" CausesValidation="true" ValidationGroup="ExhibitValidation" OnClick="rbUpdate_Click" AutoPostBack="true">
                    </telerik:RadButton>
                    &nbsp;
                    <asp:LinkButton runat="server" class="btn btn-secondary" ToolTip="Print" ID="btnPrintExhibit" Width="80px" Text='<i class="fa fa-print" aria-hidden="true"></i> Print' />&nbsp;
                </div>
            </div>
            <div class="container">
                <div class="row">
                    <div class="col-1">
                        <telerik:RadLabel ID="rlArticulatedAt" runat="server" Text="Articulated at : " Font-Size="Small" Font-Bold="false"></telerik:RadLabel>
                    </div>
                    <div class="col-5">
                        <telerik:RadTextBox Enabled="false" ID="rtArticulatedAt" BackColor="LightYellow" CssClass="mb-3" runat="server" Width="100%" ClientIDMode="Static" DisabledStyle-ForeColor="Black"></telerik:RadTextBox>
                    </div>
                    <div class="col-1">
                        <telerik:RadLabel ID="rlOriginInstitution" runat="server" Text="Origin Institution : " Font-Size="Small" Font-Bold="false"></telerik:RadLabel>
                    </div>
                    <div class="col-4">
                        <telerik:RadTextBox ID="rtOrigin" Enabled="false" BackColor="LightYellow" CssClass="mb-3" runat="server" Width="100%" ClientIDMode="Static" DisabledStyle-ForeColor="Black"></telerik:RadTextBox>
                    </div>
                    <div class="col-4">
                    </div>
                </div>
                <div class="row">
                    <div class="col-1">
                        <telerik:RadLabel ID="RadLabel7" runat="server" Text="Source : " Font-Size="Small" Font-Bold="false"></telerik:RadLabel>
                    </div>
                    <div class="col-3">
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rcbSourceCode" ErrorMessage="*" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                        <asp:SqlDataSource ID="sqlSource" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM ACEExhibitSource where CPLSource = 1 ORDER BY id"></asp:SqlDataSource>
                        <telerik:RadComboBox ID="rcbSourceCode" DataSourceID="sqlSource" CssClass="mb-3" DataTextField="SourceName" DataValueField="id" runat="server" BackColor="LightYellow" Width="100%" DefaultMessage="" DropDownAutoWidth="Enabled" AppendDataBoundItems="true" EmptyMessage="Select a Exhibit Source">
                            <Items>
                                <telerik:RadComboBoxItem Text="" Value="" />
                            </Items>
                        </telerik:RadComboBox>
                    </div>
                    <div class="col-1">
                        <div style="display:flex; justify-content:end;">
                            <telerik:RadLabel ID="RadLabel1" runat="server" Text="Type : " Font-Size="Small"  Font-Bold="false"></telerik:RadLabel>
                        </div>
                    </div>
                    <div class="col-3">
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rcbCPLType" ErrorMessage="*" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                        <asp:SqlDataSource ID="sqlCPLType" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT ID, CONCAT(CPLTypeDescription, ' (', CPLTypeCode, ')')  AS CPLTypeDescription, CreatedBy, CreatedOn, Active, SortOrder, CPLTypeCode FROM [CPLType] WHERE Active = 1 ORDER BY SortOrder"></asp:SqlDataSource>
                        <telerik:RadComboBox ID="rcbCPLType" DataSourceID="sqlCPLType" CssClass="mb-3" DataTextField="CPLTypeDescription" DataValueField="id" runat="server" BackColor="LightYellow" Width="100%" DefaultMessage="" DropDownAutoWidth="Enabled" AppendDataBoundItems="true" EmptyMessage="Select a CPL Type">
                            <Items>
                                <telerik:RadComboBoxItem Text="" Value="" />
                            </Items>
                        </telerik:RadComboBox>
                    </div>
                    <div class="col-1" style="display:flex; justify-content:end;">
                        <telerik:RadLabel ID="RadLabel2" runat="server" Text="Learning Mode : " Font-Size="Small"  Font-Bold="false"></telerik:RadLabel>
                    </div>
                    <div class="col-3">
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rcbCPLType" ErrorMessage="*" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                        <asp:SqlDataSource ID="sqlModelLearning" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [CPLModeofLearning] WHERE Active = 1 ORDER BY SortOrder"></asp:SqlDataSource>
                        <telerik:RadComboBox ID="rcbModelLearning" DataSourceID="sqlModelLearning" CssClass="mb-3" DataTextField="CPLModeofLearningDescription" DataValueField="id" runat="server" BackColor="LightYellow" Width="100%" DefaultMessage="" DropDownAutoWidth="Enabled" AppendDataBoundItems="true" EmptyMessage="Select a Model of Learning">
                            <Items>
                                <telerik:RadComboBoxItem Text="" Value="" />
                            </Items>
                        </telerik:RadComboBox>
                    </div>
                </div>
                <div class="col-1">
                    <telerik:RadLabel ID="RadLabel5" runat="server" Text="Exhibit Title : " Font-Size="Small"  Font-Bold="false"></telerik:RadLabel>
                </div>
                <div class="col-11">
                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rtUniformTitle" ErrorMessage="*" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                    <telerik:RadTextBox ID="rtUniformTitle" LabelWidth="100px" CssClass="mb-3" runat="server" Width="100%" ClientIDMode="Static" BackColor="LightYellow"   DisabledStyle-ForeColor="Black"></telerik:RadTextBox>
                </div>
                <div class="col-1">
                    <telerik:RadLabel ID="RadLabel6" runat="server" Text="Notes : " Font-Size="Small" Font-Bold="false"></telerik:RadLabel>
                </div>
                <div class="col-11">
                    <telerik:RadTextBox ID="rtbNotes" LabelWidth="100px" CssClass="mb-3" runat="server" Width="100%" ClientIDMode="Static" BackColor="LightYellow" TextMode="MultiLine" Rows="2"></telerik:RadTextBox>
                </div>
            </div>
            <telerik:RadNotification RenderMode="Lightweight" ID="rnMessage" runat="server" Text="" Position="Center" AutoCloseDelay="0" Width="350" Height="110" Title="Notification" EnableRoundedCorners="false">
            </telerik:RadNotification>
            <asp:Panel ID="pnlEvidence" runat="server">
                <asp:SqlDataSource ID="sqlEvidence" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [CPLExhibitEvidence] WHERE Active = 1 ORDER BY SortOrder"></asp:SqlDataSource>
                <asp:SqlDataSource ID="sqlCPLEvidenceCompetency" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [CPLEvidenceCompetency] WHERE ExhibitID = @ExhibitID" InsertCommand="INSERT INTO [dbo].[CPLEvidenceCompetency] ([ExhibitID] ,[CollegeID] ,[ExhibitEvidenceID], [Notes], [CreatedBy] ,[CreatedOn]) VALUES (@ExhibitID ,@CollegeID ,@ExhibitEvidenceID , @Notes, @CreatedBy ,GETDATE())" InsertCommandType="Text" UpdateCommand="UPDATE [dbo].[CPLEvidenceCompetency]  SET [ExhibitEvidenceID] = @ExhibitEvidenceID, [Notes] = @Notes, [UpdatedBy] = @UpdatedBy, [UpdatedOn] = GETDATE() WHERE ID = @ID" UpdateCommandType="Text" DeleteCommand="DELETE FROM [CPLEvidenceCompetency] WHERE ID = @ID" DeleteCommandType="Text">
                    <SelectParameters>
                        <asp:ControlParameter ControlID="hfExhibitID" PropertyName="Value" Name="ExhibitID" Type="Int32" />
                    </SelectParameters>
                    <UpdateParameters>
                        <asp:Parameter Name="ID" Type="Int32" />
                        <asp:Parameter Name="ExhibitEvidenceID" Type="Int32" />
                        <asp:Parameter Name="Notes" Type="String" />
                        <asp:ControlParameter ControlID="hfUserID" PropertyName="Value" Name="UpdatedBy" Type="Int32" />
                    </UpdateParameters>
                    <InsertParameters>
                        <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeID" Type="Int32" />
                        <asp:ControlParameter ControlID="hfExhibitID" PropertyName="Value" Name="ExhibitID" Type="Int32" />
                        <asp:Parameter Name="ExhibitEvidenceID" Type="Int32" />
                        <asp:Parameter Name="Notes" Type="String" />
                        <asp:ControlParameter ControlID="hfUserID" PropertyName="Value" Name="CreatedBy" Type="Int32" />
                    </InsertParameters>
                    <DeleteParameters>
                        <asp:Parameter Name="ID" Type="Int32" />
                    </DeleteParameters>
                </asp:SqlDataSource>
                <%--<h3 class="mb-3">Evidence of Competency</h3>--%>
                <telerik:RadGrid ID="rgEvidenceCompetency" runat="server" CellSpacing="-1" DataSourceID="sqlCPLEvidenceCompetency" AllowFilteringByColumn="False" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" GroupPanelPosition="Top" Width="100%" AllowAutomaticInserts="true" AllowAutomaticUpdates="true" AllowAutomaticDeletes="true">
                    <ExportSettings ExportOnlyData="true" FileName="RubricItems" IgnorePaging="true" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Biff" OpenInNewWindow="true">
                    </ExportSettings>
                    <GroupingSettings CaseSensitive="false" />
                    <ClientSettings AllowColumnsReorder="true" ReorderColumnsOnClient="true" EnableRowHoverStyle="true">
                        <Selecting AllowRowSelect="True" EnableDragToSelectRows="false"></Selecting>
                    </ClientSettings>
                    <MasterTableView DataSourceID="sqlCPLEvidenceCompetency" DataKeyNames="ID" CommandItemDisplay="Top" PageSize="12" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true" CommandItemSettings-SaveChangesText="Save" EditFormSettings-EditColumn-EditText="Save" EditMode="Batch" EditFormSettings-PopUpSettings-Modal="true" CommandItemSettings-AddNewRecordText="Add Evidence of Competency" AllowAutomaticInserts="true" AllowAutomaticDeletes="true">
                        <CommandItemSettings ShowExportToExcelButton="false" ShowAddNewRecordButton="true" ShowRefreshButton="false" />
                        <NoRecordsTemplate>
                            <p>No records to display</p>
                        </NoRecordsTemplate>
                        <BatchEditingSettings EditType="Row" />
                        <Columns>
                            <telerik:GridBoundColumn DataField="ID" UniqueName="ID" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridDropDownColumn DataField="ExhibitEvidenceID" FilterControlAltText="Filter ExhibitEvidenceID column" HeaderText="Evidence of Competency" SortExpression="ExhibitEvidenceID" UniqueName="ExhibitEvidenceID" DataSourceID="sqlEvidence" ListTextField="Description" ListValueField="id" HeaderStyle-Width="250px" AllowFiltering="false" EnableHeaderContextMenu="false" EnableEmptyListItem="true">
                                <ColumnValidationSettings EnableRequiredFieldValidation="false">
                                    <RequiredFieldValidator ForeColor="Red" Text="*This field is required" Display="Dynamic" />
                                </ColumnValidationSettings>
                            </telerik:GridDropDownColumn>
                            <telerik:GridBoundColumn DataField="Notes" HeaderText="Notes" UniqueName="Notes">
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn ButtonType="FontIconButton" CommandName="Delete" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ConfirmDialogType="RadWindow" ConfirmText="Delete this credit recommendation ?" ConfirmTitle="Delete" HeaderStyle-Width="50px" HeaderText="Delete" Text="Delete" UniqueName="DeleteColumn">
                                <HeaderStyle Width="50px" />
                            </telerik:GridButtonColumn>
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </asp:Panel>
            <div class="container mt-3">
                <div class="col-6" style="display: flex;">
                    <telerik:RadLabel ID="RadLabel10" runat="server"  Font-Size="Small" Font-Bold="false" Text="Review Date : "></telerik:RadLabel>
                    <telerik:RadDatePicker ID="rtbTeamRevd" DateInput-BackColor="LightYellow" runat="server" Width="145px"  Font-Size="Small" Font-Bold="false" ClientIDMode="Static"></telerik:RadDatePicker>
                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rtbTeamRevd" ErrorMessage="*" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                    &nbsp;&nbsp;&nbsp;&nbsp;<telerik:RadLabel ID="RadLabel11" runat="server"  Font-Size="Small" Font-Bold="false" Text=" Start Date : "></telerik:RadLabel>
                    <telerik:RadDatePicker ID="rtStartDate" DateInput-BackColor="LightYellow" runat="server" Width="145px" ClientIDMode="Static"  Font-Size="Small" Font-Bold="false" ></telerik:RadDatePicker>
                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rtStartDate" ErrorMessage="*" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                    &nbsp;&nbsp;&nbsp;&nbsp;<telerik:RadLabel ID="RadLabel12" runat="server"  Font-Size="Small" Font-Bold="false" Text="End Date : "></telerik:RadLabel>
                    <telerik:RadDatePicker ID="rtEndDate" DateInput-BackColor="LightYellow"  runat="server" Width="145px" ClientIDMode="Static"  Font-Size="Small" Font-Bold="false" ></telerik:RadDatePicker>
                </div>
                <div class="col-2">
                    <telerik:RadLabel ID="RadLabel3" runat="server"  Font-Size="Small" Font-Bold="false" Text="Estimated Hours : "></telerik:RadLabel>
                    <telerik:RadTextBox ID="rtEstimatedHours" runat="server"  Width="60px" ClientIDMode="Static" BackColor="LightYellow" ></telerik:RadTextBox>
                </div>
                <div class="col-4">
                    <telerik:RadLabel ID="rlAceID" runat="server"  Font-Size="Medium" Font-Bold="false" Text="<i class='fa fa-question-circle'></i>"></telerik:RadLabel>
                    <telerik:RadLabel ID="RadLabel9" runat="server"  Font-Size="Small" Font-Bold="false" Text="Exhibit ID : "></telerik:RadLabel>
                    <telerik:RadTextBox ID="rtAceID" BackColor="LightYellow" Enabled="false" runat="server" Width="140px" ClientIDMode="Static" DisabledStyle-ForeColor="Black"> </telerik:RadTextBox>
                    <telerik:RadToolTip ID="RadToolTip1" TargetControlID="rlAceID" runat="server" Text="Source - Type - Learning Mode Code - Uniform Title Code - Version - Revision" Width="310px"></telerik:RadToolTip>
                    <telerik:RadLabel ID="RadLabel4" runat="server"  Font-Size="Small" Font-Bold="false" Text="Version : "></telerik:RadLabel>
                    <telerik:RadTextBox ID="rtVersion" Enabled="false" runat="server" Width="50px" ClientIDMode="Static" BackColor="LightYellow" DisabledStyle-ForeColor="Black"  ></telerik:RadTextBox>
                    <telerik:RadLabel ID="RadLabel8" runat="server"  Font-Size="Small" Font-Bold="false" Text="Revision : "></telerik:RadLabel>
                    <telerik:RadTextBox ID="rtRevision" Enabled="false" runat="server" Width="50px" ClientIDMode="Static" BackColor="LightYellow" DisabledStyle-ForeColor="Black" ></telerik:RadTextBox>
                </div>
            </div>
            <div class="container">

                <div id="pnlExhibit" runat="server">
                    <div class="row">
                        <h3 class="mt-3 mb-3">Credit Recommendations / Courses</h3>
                        <div class="row">
                            <div class="col-6">
                                <telerik:RadComboBox ID="rcbCourses" DataSourceID="sqlCourses" DataTextField="CourseDescription" DataValueField="outline_id" MaxHeight="200px" Width="100%" AppendDataBoundItems="true" EmptyMessage="Please enter keyword to select course(s) (Multiple courses can be selected)." ToolTip="Search for a college course you wish to select. " runat="server" MarkFirstMatch="true" Filter="Contains" DropDownAutoWidth="Enabled" CheckBoxes="true" CheckedItemsTexts="FitInInput" BackColor="#ffffe0" CssClass="RadComboBoxCourses">
                                    <Items>
                                        <telerik:RadComboBoxItem Text="" Value="" />
                                    </Items>
                                </telerik:RadComboBox>
                                <asp:RequiredFieldValidator ID="rfCourse" runat="server" ControlToValidate="rcbCourses" Display="Dynamic" ValidationGroup="AddCourses" ForeColor="Red"></asp:RequiredFieldValidator>
                                <asp:SqlDataSource runat="server" ID="sqlCourses" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" ProviderName="System.Data.SqlClient" SelectCommand="sp_SearchCourses" SelectCommandType="StoredProcedure">
                                    <SelectParameters>
                                        <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" DbType="Int32" />
                                        <asp:Parameter Name="CourseType" DbType="Int32" DefaultValue="1" />
                                        <asp:Parameter Name="All" DbType="Int32" DefaultValue="1" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                            </div>
                            <div class="col-1" style="text-align:right;">
                                <telerik:RadLabel ID="RadLabel13" runat="server" Text="Notes : " Font-Size="Small" Font-Bold="false"></telerik:RadLabel>
                            </div>
                            <div class="col-5">
                                <telerik:RadTextBox ID="rtbCRNotes" runat="server" Width="100%" ClientIDMode="Static" BackColor="LightYellow" TextMode="MultiLine" Rows="2" ></telerik:RadTextBox>
                            </div>
                        </div>

                        <div class="mb-3 mt-3">
                            <telerik:RadButton ID="rbAddCourses" runat="server" Text="Add" ToolTip="Click here to create the credit recommendations" Width="70px" Primary="true" OnClick="rbAddCourses_Click" CausesValidation="true" ValidationGroup="AddCourses" AutoPostBack="true"></telerik:RadButton>
                            <telerik:RadButton ID="rbClear" runat="server" Text="Clear" ToolTip="Click here to clear the selected course(s)" Width="70px" Primary="false" OnClick="rbClear_Click" AutoPostBack="true"></telerik:RadButton>
                        </div>

                    </div>
                    <div class="row mb-3">
                        <asp:SqlDataSource ID="sqlCreditRecommendations" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [ACEExhibitCriteria] WHERE ExhibitID = @ExhibitID" DeleteCommand="DELETE FROM [CPLCreditRecommendations] WHERE ID = @ID" DeleteCommandType="Text" UpdateCommand="UPDATE [ACEExhibitCriteria] SET Criteria = @Criteria, Notes = @Notes WHERE CriteriaID = @CriteriaID" UpdateCommandType="Text">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="hfExhibitID" PropertyName="Value" Name="ExhibitID" Type="Int32" />
                            </SelectParameters>
                            <UpdateParameters>
                                <asp:Parameter Name="Criteria" Type="String" />
                                <asp:Parameter Name="Notes" Type="String" />
                                <asp:Parameter Name="CriteriaID" Type="Int32" />
                            </UpdateParameters>
                            <DeleteParameters>
                                <asp:Parameter Name="ID" Type="Int32" />
                            </DeleteParameters>
                        </asp:SqlDataSource>
                        <div class="mt-3 mb-3">
                            <telerik:RadGrid ID="rgCreditRecommendations" runat="server" CellSpacing="-1" DataSourceID="sqlCreditRecommendations" AllowFilteringByColumn="False" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" GroupPanelPosition="Top" Width="100%" AllowAutomaticInserts="true" AllowAutomaticUpdates="true" OnItemDeleted="rgCreditRecommendations_ItemDeleted" OnItemUpdated="rgCreditRecommendations_ItemUpdated" OnItemCommand="rgCreditRecommendations_ItemCommand"  AllowAutomaticDeletes="true" >
                                <ExportSettings ExportOnlyData="true" FileName="RubricItems" IgnorePaging="true" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Biff" OpenInNewWindow="true">
                                </ExportSettings>
                                <GroupingSettings CaseSensitive="false" />
                                <ClientSettings AllowColumnsReorder="true" ReorderColumnsOnClient="true" EnableRowHoverStyle="true">
                                    <Selecting AllowRowSelect="True" EnableDragToSelectRows="false"></Selecting>
                                </ClientSettings>
                                <MasterTableView DataSourceID="sqlCreditRecommendations" DataKeyNames="CriteriaID" CommandItemDisplay="Top" PageSize="12" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true" CommandItemSettings-SaveChangesText="Save" EditFormSettings-EditColumn-EditText="Save" EditMode="Batch" EditFormSettings-PopUpSettings-Modal="true">
                                    <CommandItemSettings ShowExportToExcelButton="true" ShowAddNewRecordButton="false" ShowRefreshButton="false" />
                                    <NoRecordsTemplate>
                                        <p>No records to display</p>
                                    </NoRecordsTemplate>
                                    <BatchEditingSettings EditType="Row"/>
                                    <Columns>
                                        <telerik:GridBoundColumn DataField="CriteriaID" UniqueName="CriteriaID" Display="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridTemplateColumn UniqueName="TemplateColumn" HeaderText="">
                                            <ItemTemplate>
                                                <asp:LinkButton runat="server" ToolTip="Credit Recommendation" CommandName="StudentIntake" ID="btnStudentIntake" Text='View' CssClass="d-block" />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        <telerik:GridBoundColumn SortExpression="Criteria" HeaderText="Credit Recommendation" DataField="Criteria" UniqueName="Criteria" AllowFiltering="false" AutoPostBackOnFilter="true" HeaderStyle-Width="300px" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn SortExpression="Notes" HeaderText="Notes" DataField="Notes" UniqueName="Notes" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ItemStyle-Font-Size="Large" ItemStyle-CssClass="grid-fonts">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridButtonColumn ButtonType="FontIconButton" CommandName="Delete" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ConfirmDialogType="RadWindow" ConfirmText="Delete this credit recommendation ?" ConfirmTitle="Delete" HeaderStyle-Width="50px" HeaderText="Delete" Text="Delete" UniqueName="DeleteColumn">
                                            <HeaderStyle Width="50px" />
                                        </telerik:GridButtonColumn>
                                    </Columns>
                                    <EditFormSettings EditColumn-ButtonType="FontIconButton" CaptionFormatString="Credit Recommendation: {0}" CaptionDataField="CreditRecommendation" FormCaptionStyle-Font-Bold="true" PopUpSettings-ShowCaptionInEditForm="true" ColumnNumber="2" EditColumn-CancelText="Cancel" EditColumn-UpdateText="Update">
                                        <PopUpSettings Height="300px" Modal="True" Width="800px" ScrollBars="None" KeepInScreenBounds="true" OverflowPosition="Center" />
                                    </EditFormSettings>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </div>

                    </div>
                    <div class="row mb-3 mt-3">
                    </div>
                    <div class="row">
                        <h3 class="mt-3 mb-3">Local College Course(s) Articulated To This Exhibit</h3>
                        <asp:SqlDataSource ID="sqlCoursesArticulated" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT a.id, a.outline_id, a.CriteriaID, aec.Criteria, U.unit, S.subject,C.course_number,C.course_title, c.CIDNumber, (SELECT TOP 1 [C-ID_Descriptor] from MASTER_CID WHERE [C-ID]= C.CIDNumber AND Institution LIKE '%'+col.College+'%' ORDER BY Approval_date DESC ) CIDDescriptor FROM Articulation A JOIN ACEExhibit AE ON A.ExhibitID = AE.ID JOIN Course_IssuedForm C ON A.outline_id = C.outline_id JOIN tblSubjects S ON C.subject_id = S.subject_id JOIN LookupColleges COL ON A.CollegeID = COL.CollegeID JOIN ACEExhibitCriteria AEC ON A.CriteriaID = AEC.CriteriaID  JOIN tblLookupUnits U ON C.unit_id = U.unit_id  WHERE A.ExhibitID = @ExhibitID and A.CollegeID = @CollegeID">
                            <SelectParameters>
                                <asp:ControlParameter Name="ExhibitID" ControlID="hfExhibitID" PropertyName="Value" Type="Int32" />
                                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" DbType="Int32" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                        <telerik:RadGrid ID="rgCoursesArticulated" runat="server" CellSpacing="-1" DataSourceID="sqlCoursesArticulated" AllowFilteringByColumn="False" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" GroupPanelPosition="Top" Width="100%" AllowAutomaticInserts="true" AllowAutomaticUpdates="true">
                            <ExportSettings ExportOnlyData="true" FileName="Articulations" IgnorePaging="true" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Biff" OpenInNewWindow="true">
                            </ExportSettings>
                            <GroupingSettings CaseSensitive="false" />
                            <ClientSettings AllowColumnsReorder="true" ReorderColumnsOnClient="true" EnableRowHoverStyle="true">
                                <Selecting AllowRowSelect="True" EnableDragToSelectRows="false"></Selecting>
                            </ClientSettings>
                            <MasterTableView DataSourceID="sqlCoursesArticulated" DataKeyNames="ID" CommandItemDisplay="None" PageSize="12" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true" HierarchyLoadMode="Client" >
                                <CommandItemSettings ShowExportToExcelButton="true" ShowRefreshButton="false" />
                                <ColumnGroups>
                                    <telerik:GridColumnGroup HeaderText="Credit Recommendation" Name="CreditRecommendation" HeaderStyle-HorizontalAlign="Center">
                                    </telerik:GridColumnGroup>
                                    <telerik:GridColumnGroup HeaderText="College Course" Name="CollegeCourse" HeaderStyle-HorizontalAlign="Center">
                                    </telerik:GridColumnGroup>
                                    <telerik:GridColumnGroup HeaderText="C-ID" Name="CID" HeaderStyle-HorizontalAlign="Center">
                                    </telerik:GridColumnGroup>
                                </ColumnGroups>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="ID" UniqueName="ID" Display="false" ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="outline_id" UniqueName="outline_id" Display="false" ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="CriteriaID" UniqueName="CriteriaID" Display="false" ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn SortExpression="Criteria" HeaderText="Credit Recommendation" DataField="Criteria" UniqueName="Criteria" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="CreditRecommendation">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn SortExpression="subject" HeaderText="Subject" DataField="subject" UniqueName="subject" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="CollegeCourse">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn SortExpression="course_number" HeaderText="Course Number" DataField="course_number" UniqueName="course_number" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="CollegeCourse">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn SortExpression="course_title" HeaderText="Course Title" DataField="course_title" UniqueName="course_title" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="CollegeCourse">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn SortExpression="unit" HeaderText="Units" DataField="unit" UniqueName="unit" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="CollegeCourse">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn SortExpression="CIDNumber" HeaderText="CID Number" DataField="CIDNumber" UniqueName="CIDNumber" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="CID">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn SortExpression="CIDDescriptor" HeaderText="Title" DataField="CIDDescriptor" UniqueName="CIDDescriptor" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="CID">
                                    </telerik:GridBoundColumn>
                                </Columns>
                                <NestedViewTemplate>
                                    <asp:Label ID="lblOutlineID" Font-Bold="true" Font-Italic="true" Text='<%# Eval("outline_id") %>' runat="server" Visible="false" />
                                    <asp:Label ID="lblCriteriaID" Font-Bold="true" Font-Italic="true" Text='<%# Eval("CriteriaID") %>' runat="server" Visible="false" />
                                    <div class="row">
                                        <div class="col-8">
                                            <asp:SqlDataSource ID="sqlCoursesDetails" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="PCCCourseDataSelect" SelectCommandType="StoredProcedure">
                                                <SelectParameters>
                                                    <asp:ControlParameter ControlID="lblOutlineID" PropertyName="Text" Type="Int32" Name="outline_id" />
                                                </SelectParameters>
                                            </asp:SqlDataSource>
                                            <h3>Course Information</h3>
                                            <asp:Repeater ID="rptCourseDetails" runat="server" DataSourceID="sqlCoursesDetails">
                                                <HeaderTemplate>
                                                    <table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="Label9" Text='Course : ' Font-Bold="true" /></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="Label10" Text='<%# String.Concat(Eval("_Subject"), " ", Eval("_CourseNumber")) %>' /></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="Label3" Text='Title : ' Font-Bold="true" /></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="Label4" Text='<%# Eval("_CourseTitle") %>' /></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="Label15" Text='Units : ' Font-Bold="true" /></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="Label16" Text='<%# Eval("_Units") %>' /></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="Label7" Text='Division : ' Font-Bold="true" /></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="Label8" Text='<%# Eval("_Division") %>' /></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="Label11" Text='Catalog Description : ' Font-Bold="true" /></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="Label12" Text='<%# Eval("_CatalogDescription") %>' /></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="Label13" Text='Course Notes : ' Font-Bold="true" /></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="Label14" Text='<%# Eval("_CourseNotes") %>' /></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="Label5" Text='Student Objectives : ' Font-Bold="true" /></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <div><%# Eval("_StudentObjectives") %></div>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="Label2" Text='C-ID Number : ' Font-Bold="true" /></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <div><%# Eval("_CIDNumber") %></div>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="Label6" Text='C-ID Title : ' Font-Bold="true" /></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <div><%# Eval("_CIDTitle") %></div>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    </table>
                                                </FooterTemplate>
                                            </asp:Repeater>
                                        </div>
                                        <div class="col-4">
                                            <asp:SqlDataSource ID="sqlCreditRecommendationsNotes" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT Notes FROM ACEExhibitCriteria WHERE CriteriaID = @CriteriaID">
                                                <SelectParameters>
                                                    <asp:ControlParameter ControlID="lblCriteriaID" PropertyName="Text" Type="Int32" Name="CriteriaID" />
                                                </SelectParameters>
                                            </asp:SqlDataSource>
                                            <h3>Credit Recommendation Notes</h3>
                                            <asp:Repeater ID="rptNotes" runat="server" DataSourceID="sqlCreditRecommendationsNotes">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblNotes" Text='<%# Eval("Notes") %>' /></td>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </div>
                                    </div>
                                </NestedViewTemplate>
                            </MasterTableView>
                        </telerik:RadGrid>
                        <p style="display:none;" class="alert alert-warning mt-3">Note : The Articulations listed here are for demo purposes only.</p>
                    </div>
                    <div class="row mb-3 mt-3">
                    </div>                    
                    <div class="row">
                        <div class="col-6">
                            <asp:SqlDataSource ID="sqlRubricItems" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM CPLRubric WHERE ExhibitID = @ExhibitID AND CollegeID = @CollegeID" InsertCommand="INSERT INTO [dbo].[CPLRubric] ([ExhibitID] ,[CollegeID] ,[Rubric] ,[ScoreRange] ,[MinScore] ,[CreatedBy] ,[CreatedOn]) VALUES (@ExhibitID ,@CollegeID ,@Rubric ,@ScoreRange ,@MinScore ,@CreatedBy ,GETDATE())" InsertCommandType="Text" UpdateCommand="UPDATE [dbo].[CPLRubric]  SET [Rubric] = @Rubric, [ScoreRange] = @ScoreRange ,[MinScore] = @MinScore, [UpdatedBy] = @UpdatedBy, [UpdatedOn] = GETDATE() WHERE ID = @ID" UpdateCommandType="Text" DeleteCommand="DELETE FROM [CPLRubric] WHERE ID = @ID" DeleteCommandType="Text">
                                <SelectParameters>
                                    <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeID" Type="Int32" />
                                    <asp:ControlParameter ControlID="hfExhibitID" PropertyName="Value" Name="ExhibitID" Type="Int32" />
                                </SelectParameters>
                                <UpdateParameters>
                                    <asp:Parameter Name="ID" Type="Int32" />
                                    <asp:Parameter Name="Rubric" Type="String" />
                                    <asp:Parameter Name="ScoreRange" Type="Double" />
                                    <asp:Parameter Name="MinScore" Type="Double" />
                                    <asp:ControlParameter ControlID="hfUserID" PropertyName="Value" Name="UpdatedBy" Type="Int32" />
                                </UpdateParameters>
                                <InsertParameters>
                                    <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeID" Type="Int32" />
                                    <asp:ControlParameter ControlID="hfExhibitID" PropertyName="Value" Name="ExhibitID" Type="Int32" />
                                    <asp:Parameter Name="Rubric" Type="String" />
                                    <asp:Parameter Name="ScoreRange" Type="Double" />
                                    <asp:Parameter Name="MinScore" Type="Double" />
                                    <asp:ControlParameter ControlID="hfUserID" PropertyName="Value" Name="CreatedBy" Type="Int32" />
                                </InsertParameters>
                                <DeleteParameters>
                                    <asp:Parameter Name="ID" Type="Int32" />
                                </DeleteParameters>
                            </asp:SqlDataSource>
                            <h3 class="mt-3 mb-3">Rubric Items</h3>
                            <telerik:RadGrid ID="rgRubricItems" runat="server" CellSpacing="-1" DataSourceID="sqlRubricItems" AllowFilteringByColumn="False" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" GroupPanelPosition="Top" Width="100%" AllowAutomaticInserts="true" AllowAutomaticUpdates="true" AllowAutomaticDeletes="true">
                                <ExportSettings ExportOnlyData="true" FileName="RubricItems" IgnorePaging="true" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Biff" OpenInNewWindow="true">
                                </ExportSettings>
                                <GroupingSettings CaseSensitive="false" />
                                <ClientSettings AllowColumnsReorder="true" ReorderColumnsOnClient="true" EnableRowHoverStyle="true">
                                    <Selecting AllowRowSelect="True" EnableDragToSelectRows="false"></Selecting>
                                </ClientSettings>
                                <MasterTableView DataSourceID="sqlRubricItems" DataKeyNames="ID" CommandItemDisplay="Top" PageSize="12" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true" CommandItemSettings-SaveChangesText="Save" EditMode="Batch" CommandItemSettings-AddNewRecordText="Add Rubric Item">
                                    <CommandItemSettings ShowExportToExcelButton="true" ShowAddNewRecordButton="true" ShowRefreshButton="false" />
                                    <NoRecordsTemplate>
                                        <p>No records to display</p>
                                    </NoRecordsTemplate>
                                    <BatchEditingSettings EditType="Row" />
                                    <Columns>
                                        <telerik:GridBoundColumn DataField="ID" UniqueName="ID" Display="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn SortExpression="Rubric" HeaderText="Rubric Item" DataField="Rubric" UniqueName="Rubric" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" HeaderStyle-Width="300px">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn SortExpression="ScoreRange" HeaderText="Score Range" DataField="ScoreRange" UniqueName="ScoreRange" AllowFiltering="false" HeaderStyle-Width="100px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridNumericColumn SortExpression="MinScore" HeaderText="Min Score" DataField="MinScore" UniqueName="MinScore" AllowFiltering="false" HeaderStyle-Width="100px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridButtonColumn ButtonType="FontIconButton" CommandName="Delete" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ConfirmDialogType="RadWindow" ConfirmText="Delete this credit recommendation ?" ConfirmTitle="Delete" HeaderStyle-Width="50px" HeaderText="Delete" Text="Delete" UniqueName="DeleteColumn">
                                            <HeaderStyle Width="50px" />
                                        </telerik:GridButtonColumn>
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </div>
                        <div class="col-6">
                            <asp:SqlDataSource ID="sqlDocuments" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" DeleteCommand="DELETE FROM [CPLExhibitDocuments] WHERE id = @id" DeleteCommandType="Text" SelectCommand="SELECT ad.id, ad.filename, ad.filedescription, ad.binarydata, concat(u.firstname , ', ' , u.lastname ) as 'FullName', ad.CreatedBy FROM [CPLExhibitDocuments] ad left outer join tblusers u on ad.CreatedBy = u.userid  where (ad.CPLExhibitID = @CPLExhibitID)">
                                <SelectParameters>
                                    <asp:ControlParameter Name="CPLExhibitID" ControlID="hfExhibitID" PropertyName="Value" Type="Int32" />
                                </SelectParameters>
                            </asp:SqlDataSource>
                            <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
                                SelectCommand="SELECT [id], [BinaryData] FROM [CPLExhibitDocuments] WHERE [CPLExhibitID] = @id">
                                <SelectParameters>
                                    <asp:Parameter Name="id" Type="Int32"></asp:Parameter>
                                </SelectParameters>
                            </asp:SqlDataSource>
                            <h3 class="mt-3 mb-3">Documents</h3>
                            <div class="row mb-5" id="divUpload" runat="server">
                                <div class="col-6">
                                    <telerik:RadAsyncUpload RenderMode="Lightweight" runat="server" ID="AsyncUpload1" Localization-Select="Upload Document" Font-Bold="true" MultipleFileSelection="Automatic" AllowedFileExtensions=".pdf" Width="100%" ToolTip="Click to choose file(s). Once chosen, select Complete Upload." />
                                </div>
                                <div class="col-6">
                                    <telerik:RadButton ID="btnComple" runat="server" OnClick="btnComplete_Click" Text="Complete Upload" Skin="Material" Width="180px" Font-Bold="true" Font-Size="12px" Height="35px"></telerik:RadButton>
                                </div>
                            </div>


                            <telerik:RadGrid ID="rgCPLExhibitDocs" DataSourceID="sqlDocuments" AllowPaging="True" Width="100%" runat="server" AutoGenerateColumns="False" AllowSorting="True" PageSize="10" OnItemCommand="rgCPLExhibitDocs_ItemCommand" EditItemStyle-BackColor="#ffff66" Skin="Metro">
                                <ClientSettings AllowDragToGroup="false">
                                    <Selecting AllowRowSelect="True" EnableDragToSelectRows="false" />
                                </ClientSettings>
                                <MasterTableView DataKeyNames="id" AutoGenerateColumns="false" CommandItemDisplay="None">
                                    <Columns>
                                        <telerik:GridBoundColumn DataField="id" FilterControlAltText="Filter id column" HeaderText="id" SortExpression="id" UniqueName="id" Display="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="CreatedBy" FilterControlAltText="Filter CreatedBy column" HeaderText="CreatedBy" SortExpression="CreatedBy" UniqueName="CreatedBy" Display="false" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderStyle-Width="10px" ItemStyle-Width="10px" Exportable="false" EnableHeaderContextMenu="false">
                                            <ItemTemplate>
                                                <asp:LinkButton runat="server" ToolTip="Downloaad/View file" CommandName="Download" ID="btnDownload" Text='<i class="fa fa-download" aria-hidden="true"></i>' />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridBoundColumn DataField="FileDescription" FilterControlAltText="Filter FileDescription column" HeaderText="File Description" SortExpression="FileDescription" UniqueName="FileDescription">
                                            <ColumnValidationSettings EnableRequiredFieldValidation="true">
                                                <RequiredFieldValidator SetFocusOnError="true" ForeColor="Red" Text="Please enter a file description." ToolTip="Please enter a file description."><span>Please enter a file description.</span>  </RequiredFieldValidator>
                                            </ColumnValidationSettings>
                                        </telerik:GridBoundColumn>
                                        <telerik:GridAttachmentColumn SortExpression="FileName" UploadControlType="RadAsyncUpload" DataSourceID="SqlDataSource1" MaxFileSize="10485760" EditFormHeaderTextFormat="Upload File:" HeaderText="" AttachmentDataField="BinaryData" AttachmentKeyFields="id" ForceExtractValue="Always" FileNameTextField="FileName" DataTextField="FileName" UniqueName="AttachmentColumnIcon" ButtonType="ImageButton" ImageUrl="~/Common/images/icons/baseline_attachment_black_18dp.png" ReadOnly="true" Display="false">
                                        </telerik:GridAttachmentColumn>
                                        <telerik:GridAttachmentColumn SortExpression="FileName" UploadControlType="RadAsyncUpload" DataSourceID="SqlDataSource1" MaxFileSize="10048576" EditFormHeaderTextFormat="Upload File:" HeaderText="Attachment" AttachmentDataField="BinaryData" AttachmentKeyFields="id" ForceExtractValue="Always" FileNameTextField="FileName" DataTextField="FileName" UniqueName="AttachmentColumn" Display="false">
                                        </telerik:GridAttachmentColumn>
                                        <telerik:GridBoundColumn SortExpression="FullName" HeaderText="Uploaded by" DataField="FullName" UniqueName="FullName" AllowFiltering="false" ReadOnly="true" HeaderStyle-Width="80px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridButtonColumn ButtonType="ImageButton" CommandName="Delete" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ConfirmDialogType="RadWindow" ConfirmText="Delete this document ?" ConfirmTitle="Delete" HeaderStyle-Width="50px" HeaderText="Delete" Text="Delete" UniqueName="DeleteColumn">
                                            <HeaderStyle Width="50px" />
                                        </telerik:GridButtonColumn>
                                    </Columns>
                                    <EditFormSettings ColumnNumber="2" FormMainTableStyle-CellPadding="5" FormTableStyle-CellPadding="5" EditColumn-ButtonType="ImageButton"></EditFormSettings>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </telerik:RadAjaxPanel>

</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
