<%@ Page Title="" Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="Exhibits.aspx.cs" Inherits="ems_app.modules.cpl.Exhibits" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="h2">Credit for Prior Learning (CPL) Exhibits</p>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hfCollegeID" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfAceID" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfExhibitID" runat="server" ClientIDMode="Static" Value="9999999" />
    <asp:HiddenField ID="hfUserID" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfModeofLearningCode" runat="server" ClientIDMode="Static" />
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
    <telerik:RadWindowManager ID="RadWindowManager1" runat="server" OnClientClose="closeRadWindow" EnableViewState="false"></telerik:RadWindowManager>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1">
        <%--<p class="alert alert-warning mt-3" style="text-align: center; font-weight: bold">*** Beta Release ***</p>--%>
        <div class="row">
            <div class="container d-flex justify-content-end">
                <asp:LinkButton runat="server" class="btn btn-primary" ToolTip="Print" ID="btnPrintExhibit" Width="100px" Text='<i class="fa fa-print" aria-hidden="true"></i> Print' />
            </div>
            <div class="container">
                <div class="col-1">
                    <telerik:RadLabel ID="RadLabel1" runat="server" Text="Type of CPL : "></telerik:RadLabel>
                </div>
                <div class="col-11">
                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rcbCPLType" ErrorMessage="*" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                    <asp:SqlDataSource ID="sqlCPLType" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [CPLExhibitType] WHERE Active = 1 ORDER BY SortOrder"></asp:SqlDataSource>
                    <telerik:RadComboBox ID="rcbCPLType" DataSourceID="sqlCPLType" CssClass="mb-3" DataTextField="description" DataValueField="id" runat="server" BackColor="LightYellow" Width="100%" DefaultMessage="" DropDownAutoWidth="Enabled" AppendDataBoundItems="true" EmptyMessage="Select a CPL Type" OnSelectedIndexChanged="rcbCPLType_SelectedIndexChanged" AutoPostBack="true">
                        <Items>
                            <telerik:RadComboBoxItem Text="" Value="" />
                        </Items>
                    </telerik:RadComboBox>
                </div>
                <div class="col-1">
                    <telerik:RadLabel ID="RadLabel2" runat="server" Text="Model of Learning : "></telerik:RadLabel>
                </div>
                <div class="col-11">
                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rcbCPLType" ErrorMessage="*" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                    <asp:SqlDataSource ID="sqlModelLearning" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [CPLModeofLearning] WHERE Active = 1 ORDER BY SortOrder"></asp:SqlDataSource>
                    <telerik:RadComboBox ID="rcbModelLearning" DataSourceID="sqlModelLearning" CssClass="mb-3" DataTextField="CPLModeofLearningDescription" DataValueField="id" runat="server" BackColor="LightYellow" Width="100%" DefaultMessage="" DropDownAutoWidth="Enabled"  AppendDataBoundItems="true" EmptyMessage="Select a Model of Learning" OnSelectedIndexChanged="rcbModelLearning_SelectedIndexChanged" AutoPostBack="true">
                        <Items>
                            <telerik:RadComboBoxItem Text="" Value="" />
                        </Items>
                    </telerik:RadComboBox>
                </div>
                <div class="col-1">
                    <telerik:RadLabel ID="RadLabel3" runat="server" Text="CPL Name : "></telerik:RadLabel>
                </div>
                <div class="col-11">
                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rtCPLName" ErrorMessage="*" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                    <telerik:RadTextBox ID="rtCPLName" LabelWidth="100px" CssClass="mb-3" runat="server"  Width="100%" ClientIDMode="Static" BackColor="LightYellow"></telerik:RadTextBox>
                </div>
                <div class="col-1">
                    <telerik:RadLabel ID="RadLabel4" runat="server" Text="Local Title : "></telerik:RadLabel>
                </div>
                <div class="col-11">
                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rtLocalTitle" ErrorMessage="*" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                    <telerik:RadTextBox ID="rtLocalTitle" LabelWidth="100px" runat="server" Width="100%" ClientIDMode="Static" BackColor="LightYellow"></telerik:RadTextBox>
                </div>
                <div class="col-1">
                    <telerik:RadLabel ID="RadLabel5" runat="server" Text="Uniform Title : "></telerik:RadLabel>
                </div>
                <div class="col-11">
                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rtUniformTitle" ErrorMessage="*" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                    <telerik:RadTextBox ID="rtUniformTitle" LabelWidth="100px" CssClass="mb-3"  runat="server" Width="100%" ClientIDMode="Static" BackColor="LightYellow" OnTextChanged="rtUniformTitle_TextChanged" AutoPostBack="true"></telerik:RadTextBox>
                </div>
                <div class="col-1">
                    <telerik:RadLabel ID="RadLabel6" runat="server" Text="Notes : "></telerik:RadLabel>
                </div>
                <div class="col-11">
                    <telerik:RadTextBox ID="rtbNotes" LabelWidth="100px" CssClass="mb-3"  runat="server" Width="100%" ClientIDMode="Static" BackColor="LightYellow" TextMode="MultiLine" Rows="2"></telerik:RadTextBox>
                </div>
                <%--<div class="col-12" style="padding-left: 80px !important;" id="divMAPCID" runat="server">
                    <span style="width: 60px; margin: 0 5px;" class="badge badge-secondary">CPL Type</span> - <span style="width: 100px; margin: 0 5px;" class="badge badge-secondary">Mode of Learning</span> - <span style="width: 60px; margin: 0 5px;" class="badge badge-secondary">Title Code</span> - <span style="width: 50px; margin: 0 5px;" class="badge badge-secondary">Version</span> - <span style="width: 50px; margin: 0 5px;" class="badge badge-secondary">Revision</span>
                </div>--%>
                    <div class="col-4" style="display: flex;">
                        <telerik:RadDatePicker ID="rtbTeamRevd" DateInput-LabelWidth="50px" DateInput-Label="Team Revd" DateInput-BackColor="LightYellow" runat="server" Width="220px" ClientIDMode="Static"></telerik:RadDatePicker>
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rtbTeamRevd" ErrorMessage="*" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                        <telerik:RadDatePicker ID="rtStartDate" DateInput-BackColor="LightYellow" DateInput-Label="Start Date" runat="server" Width="220px" ClientIDMode="Static"></telerik:RadDatePicker>
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rtStartDate" ErrorMessage="*" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                        <telerik:RadDatePicker ID="rtEndDate" DateInput-BackColor="LightYellow" DateInput-Label="End Date" runat="server" Width="135px" ClientIDMode="Static"></telerik:RadDatePicker>
                    </div>
                    <div class="col-2">
                        <telerik:RadTextBox ID="rtEstimatedHours" runat="server" Label="Estimated Hours" Width="160px" ClientIDMode="Static" BackColor="LightYellow"></telerik:RadTextBox>
                    </div>
                    <div class="col-6">
                        <telerik:RadLabel ID="rlAceID" runat="server" Text="<i class='fa fa-question-circle'></i>"></telerik:RadLabel>
                        <telerik:RadTextBox ID="rtAceID" Label="MAP ID : " LabelWidth="70px" runat="server" Width="190px" ClientIDMode="Static"></telerik:RadTextBox>
                        <telerik:RadToolTip ID="RadToolTip1" TargetControlID="rlAceID" runat="server" Text="CPL Type - Mode of Learning Code - Uniform Title Code - Version - Revision" Width="310px"></telerik:RadToolTip>
                        <telerik:RadTextBox ID="rtCPLType" runat="server" Label="MAP ID" Width="120px" ClientIDMode="Static" BackColor="LightYellow"></telerik:RadTextBox>
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rtCPLType" ErrorMessage="*" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                        <telerik:RadTextBox ID="rtTitleCode" runat="server" Label="Title Code" Width="130px" ClientIDMode="Static" BackColor="LightYellow"></telerik:RadTextBox>
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rtLocalTitle" ErrorMessage="*" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                        <telerik:RadTextBox ID="rtVersion" runat="server" Label="Version" Width="110px" ClientIDMode="Static" BackColor="LightYellow"></telerik:RadTextBox>
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rtVersion" ErrorMessage="*" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                        <telerik:RadTextBox ID="rtRevision" Label="Revision" runat="server" Width="120px" ClientIDMode="Static" BackColor="LightYellow"></telerik:RadTextBox>
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rtRevision" ErrorMessage="*" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                    </div>
                    <div class="container container d-flex justify-content-end">
                        <div class="mb-3 mt-3">
                            <telerik:RadButton ID="rbUpdate" runat="server" Text="Save" ToolTip="Click here to save/update Exhibit" Width="70px" Primary="true" CausesValidation="true" ValidationGroup="ExhibitValidation" OnClick="rbUpdate_Click" AutoPostBack="true"></telerik:RadButton>
                        </div>
                    </div>
                    <telerik:RadNotification RenderMode="Lightweight" ID="rnMessage" runat="server" Text="" Position="Center" AutoCloseDelay="0" Width="350" Height="110" Title="Notification" EnableRoundedCorners="false">
                    </telerik:RadNotification>
            </div>
            <div class="container">

                <div id="pnlExhibit" runat="server">
                    <div class="row">
                        <h3 class="mt-3 mb-3">Credit Recommendations / Courses</h3>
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
                        <div class="mb-3 mt-3">
                            <telerik:RadButton ID="rbAddCourses" runat="server" Text="Add" ToolTip="Click here to create the credit recommendations" Width="70px" Primary="true" OnClick="rbAddCourses_Click" CausesValidation="true" ValidationGroup="AddCourses" AutoPostBack="true"></telerik:RadButton>
                            <telerik:RadButton ID="rbClear" runat="server" Text="Clear" ToolTip="Click here to clear the selected course(s)" Width="70px" Primary="false" OnClick="rbClear_Click" AutoPostBack="true"></telerik:RadButton>
                        </div>

                    </div>
                    <div class="row mb-3">
                        <asp:SqlDataSource ID="sqlCreditRecommendations" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [CPLCreditRecommendations] WHERE ExhibitID = @ExhibitID AND CollegeID = @CollegeID" DeleteCommand="DELETE FROM [CPLCreditRecommendations] WHERE ID = @ID" DeleteCommandType="Text" UpdateCommand="update [CPLCreditRecommendations] SET CreditRecommendation = @CreditRecommendation WHERE ID = @ID" UpdateCommandType="Text">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeID" Type="Int32" />
                                <asp:ControlParameter ControlID="hfExhibitID" PropertyName="Value" Name="ExhibitID" Type="Int32" />
                            </SelectParameters>
                            <UpdateParameters>
                                <asp:Parameter Name="CreditRecommendation" Type="String" />
                                <asp:Parameter Name="ID" Type="Int32" />
                            </UpdateParameters>
                            <DeleteParameters>
                                <asp:Parameter Name="ID" Type="Int32" />
                            </DeleteParameters>
                        </asp:SqlDataSource>
                        <div class="mt-3 mb-3">
                            <telerik:RadGrid ID="rgCreditRecommendations" runat="server" CellSpacing="-1" DataSourceID="sqlCreditRecommendations" AllowFilteringByColumn="False" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" GroupPanelPosition="Top" Width="100%" AllowAutomaticInserts="true" AllowAutomaticUpdates="true" AllowAutomaticDeletes="true" OnItemDeleted="rgCreditRecommendations_ItemDeleted" OnItemUpdated="rgCreditRecommendations_ItemUpdated">
                                <ExportSettings ExportOnlyData="true" FileName="RubricItems" IgnorePaging="true" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Biff" OpenInNewWindow="true">
                                </ExportSettings>
                                <GroupingSettings CaseSensitive="false" />
                                <ClientSettings AllowColumnsReorder="true" ReorderColumnsOnClient="true" EnableRowHoverStyle="true">
                                    <Selecting AllowRowSelect="True" EnableDragToSelectRows="false"></Selecting>
                                </ClientSettings>
                                <MasterTableView DataSourceID="sqlCreditRecommendations" DataKeyNames="ID" CommandItemDisplay="Top" PageSize="12" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true" CommandItemSettings-SaveChangesText="Save" EditFormSettings-EditColumn-EditText="Save" EditMode="Batch" EditFormSettings-PopUpSettings-Modal="true">
                                    <CommandItemSettings ShowExportToExcelButton="true" ShowAddNewRecordButton="false" ShowRefreshButton="false" />
                                    <NoRecordsTemplate>
                                        <p>No records to display</p>
                                    </NoRecordsTemplate>
                                    <BatchEditingSettings EditType="Row" />
                                    <Columns>
                                        <telerik:GridBoundColumn DataField="ID" UniqueName="ID" Display="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn SortExpression="CreditRecommendation" HeaderText="Credit Recommendation" DataField="CreditRecommendation" UniqueName="CreditRecommendation" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false">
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
                        <asp:SqlDataSource ID="sqlCPLCourses" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT CPC.ID, CPC.outlineid, CASE WHEN s.[subject] IN('CSU GE','IGETC') THEN  CIF.course_title else Concat(CIF.course_title, ' (', S.[subject], ' ', CIF.course_number, ') - Units : ', case when cif.Vunit_id is null then U.unit else concat(U.unit, ' - ', v.unit ) end) end AS 'CourseDescription' FROM   [CPLCourses] CPC LEFT OUTER JOIN course_issuedform CIF ON CPC.outlineid = CIF.outline_id LEFT OUTER JOIN tblLookupUnits U ON CIF.unit_id = U.unit_id LEFT OUTER JOIN tblLookupUnits V ON CIF.Vunit_id = V.unit_id LEFT OUTER JOIN tblsubjects S ON CIF.subject_id = S.subject_id  WHERE  CPC.ExhibitID = @ExhibitID AND CPC.CollegeID = @CollegeID  ORDER  BY S.[subject], CIF.course_number" DeleteCommand="DELETE FROM [CPLCourses] WHERE ID = @ID" DeleteCommandType="Text">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeID" Type="Int32" />
                                <asp:ControlParameter ControlID="hfExhibitID" PropertyName="Value" Name="ExhibitID" Type="Int32" />
                            </SelectParameters>
                            <DeleteParameters>
                                <asp:Parameter Name="ID" Type="Int32" />
                            </DeleteParameters>
                        </asp:SqlDataSource>
                        <telerik:RadGrid ID="rgCPLCourses" runat="server" CellSpacing="-1" DataSourceID="sqlCPLCourses" AllowFilteringByColumn="False" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" GroupPanelPosition="Top" Width="100%" AllowAutomaticInserts="true" AllowAutomaticUpdates="true" AllowAutomaticDeletes="true" OnItemDeleted="rgCPLCourses_ItemDeleted">
                            <ExportSettings ExportOnlyData="true" FileName="RubricItems" IgnorePaging="true" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Biff" OpenInNewWindow="true">
                            </ExportSettings>
                            <GroupingSettings CaseSensitive="false" />
                            <ClientSettings AllowColumnsReorder="true" ReorderColumnsOnClient="true" EnableRowHoverStyle="true">
                                <Selecting AllowRowSelect="True" EnableDragToSelectRows="false"></Selecting>
                            </ClientSettings>
                            <MasterTableView DataSourceID="sqlCPLCourses" DataKeyNames="ID" CommandItemDisplay="None" PageSize="12" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true" CommandItemSettings-SaveChangesText="Save" EditFormSettings-EditColumn-EditText="Save" EditMode="PopUp" EditFormSettings-PopUpSettings-Modal="true">
                                <CommandItemSettings ShowExportToExcelButton="true" ShowAddNewRecordButton="true" ShowRefreshButton="false" />
                                <Columns>
                                    <telerik:GridBoundColumn DataField="ID" UniqueName="ID" Display="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn SortExpression="CourseDescription" HeaderText="Course" DataField="CourseDescription" UniqueName="CourseDescription" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" EmptyDataText="">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridButtonColumn ButtonType="FontIconButton" CommandName="Delete" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ConfirmDialogType="RadWindow" ConfirmText="Delete this Course ?" ConfirmTitle="Delete" HeaderStyle-Width="50px" HeaderText="Delete" Text="Delete" UniqueName="DeleteColumn">
                                        <HeaderStyle Width="50px" />
                                    </telerik:GridButtonColumn>
                                </Columns>
                                <EditFormSettings EditColumn-ButtonType="FontIconButton" CaptionFormatString="Course : {0}" CaptionDataField="CourseDescription" FormCaptionStyle-Font-Bold="true" PopUpSettings-ShowCaptionInEditForm="true" ColumnNumber="2" EditColumn-CancelText="Cancel" EditColumn-UpdateText="Update">
                                    <PopUpSettings Height="300px" Modal="True" Width="800px" ScrollBars="None" KeepInScreenBounds="true" OverflowPosition="Center" />
                                </EditFormSettings>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </div>
                    <div class="row">
                        <asp:SqlDataSource ID="sqlEvidence" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [CPLExhibitEvidence] WHERE Active = 1 ORDER BY SortOrder"></asp:SqlDataSource>
                        <asp:SqlDataSource ID="sqlCPLEvidenceCompetency" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [CPLEvidenceCompetency] WHERE ExhibitID = @ExhibitID AND CollegeID = @CollegeID" InsertCommand="INSERT INTO [dbo].[CPLEvidenceCompetency] ([ExhibitID] ,[CollegeID] ,[ExhibitEvidenceID], [Notes], [CreatedBy] ,[CreatedOn]) VALUES (@ExhibitID ,@CollegeID ,@ExhibitEvidenceID , @Notes, @CreatedBy ,GETDATE())" InsertCommandType="Text" UpdateCommand="UPDATE [dbo].[CPLEvidenceCompetency]  SET [ExhibitEvidenceID] = @ExhibitEvidenceID, [Notes] = @Notes, [UpdatedBy] = @UpdatedBy, [UpdatedOn] = GETDATE() WHERE ID = @ID" UpdateCommandType="Text" DeleteCommand="DELETE FROM [CPLEvidenceCompetency] WHERE ID = @ID" DeleteCommandType="Text">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeID" Type="Int32" />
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
                        <h3 class="mt-3 mb-3">Evidence of Competency</h3>
                        <telerik:RadGrid ID="rgEvidenceCompetency" runat="server" CellSpacing="-1" DataSourceID="sqlCPLEvidenceCompetency" AllowFilteringByColumn="False" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" GroupPanelPosition="Top" Width="100%" AllowAutomaticInserts="true" AllowAutomaticUpdates="true" AllowAutomaticDeletes="true">
                            <ExportSettings ExportOnlyData="true" FileName="RubricItems" IgnorePaging="true" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Biff" OpenInNewWindow="true">
                            </ExportSettings>
                            <GroupingSettings CaseSensitive="false" />
                            <ClientSettings AllowColumnsReorder="true" ReorderColumnsOnClient="true" EnableRowHoverStyle="true">
                                <Selecting AllowRowSelect="True" EnableDragToSelectRows="false"></Selecting>
                            </ClientSettings>
                            <MasterTableView DataSourceID="sqlCPLEvidenceCompetency" DataKeyNames="ID" CommandItemDisplay="Top" PageSize="12" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true" CommandItemSettings-SaveChangesText="Save" EditFormSettings-EditColumn-EditText="Save" EditMode="Batch" EditFormSettings-PopUpSettings-Modal="true" CommandItemSettings-AddNewRecordText="Add Evidence of Competency" AllowAutomaticInserts="true" AllowAutomaticDeletes="true">
                                <CommandItemSettings ShowExportToExcelButton="true" ShowAddNewRecordButton="true" ShowRefreshButton="false" />
                                <NoRecordsTemplate>
                                    <p>No records to display</p>
                                </NoRecordsTemplate>
                                <BatchEditingSettings EditType="Row" />
                                <Columns>
                                    <telerik:GridBoundColumn DataField="ID" UniqueName="ID" Display="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridDropDownColumn DataField="ExhibitEvidenceID" FilterControlAltText="Filter ExhibitEvidenceID column" HeaderText="Evidence of Competency" SortExpression="ExhibitEvidenceID" UniqueName="ExhibitEvidenceID" DataSourceID="sqlEvidence" ListTextField="Description" ListValueField="id" HeaderStyle-Width="250px" AllowFiltering="false" EnableHeaderContextMenu="false" EnableEmptyListItem="true">
                                        <ColumnValidationSettings EnableRequiredFieldValidation="true">
                                            <RequiredFieldValidator ForeColor="Red" Text="*This field is required" Display="Dynamic" />
                                        </ColumnValidationSettings>
                                    </telerik:GridDropDownColumn>
                                    <telerik:GridBoundColumn DataField="Notes"  HeaderText="Notes" UniqueName="Notes"> 
                                    </telerik:GridBoundColumn> 
                                    <telerik:GridButtonColumn ButtonType="FontIconButton" CommandName="Delete" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ConfirmDialogType="RadWindow" ConfirmText="Delete this credit recommendation ?" ConfirmTitle="Delete" HeaderStyle-Width="50px" HeaderText="Delete" Text="Delete" UniqueName="DeleteColumn">
                                        <HeaderStyle Width="50px" />
                                    </telerik:GridButtonColumn>
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </div>

                    <div class="row mb-3">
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
                    <div class="row mt-3 mb-3" id="pnlDocuments" runat="server">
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
                        <telerik:RadAsyncUpload RenderMode="Lightweight" runat="server" ID="AsyncUpload1" Localization-Select="Upload Document" Font-Bold="true" MultipleFileSelection="Automatic" AllowedFileExtensions=".pdf" Width="500px" ToolTip="Click to choose file(s). Once chosen, select Complete Upload." />
                        <telerik:RadButton ID="btnComple" runat="server" OnClick="btnComplete_Click" Text="Complete Upload" Skin="Material" Width="180px" Font-Bold="true" Font-Size="12px" Height="35px"></telerik:RadButton>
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
                    <div class="row" style="display: none;">
                        <h3 class="mt-3 mb-3">Local College Course(s) Articulated To This Exhibit</h3>
                        <asp:SqlDataSource ID="sqlCoursesArticulated" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT 1 'ID', 'ELE-400' Course, 'Electronics' CourseTitle, '3.5' Units, 'Implemented' Stage, '3.5 Units in Introduction to the Electrical Trades and Construction Safety' CreditRecommendation, '3.5' Units2"></asp:SqlDataSource>
                        <telerik:RadGrid ID="rgCoursesArticulated" runat="server" CellSpacing="-1" DataSourceID="sqlCoursesArticulated" AllowFilteringByColumn="False" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" GroupPanelPosition="Top" Width="100%" AllowAutomaticInserts="true" AllowAutomaticUpdates="true">
                            <ExportSettings ExportOnlyData="true" FileName="RubricItems" IgnorePaging="true" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Biff" OpenInNewWindow="true">
                            </ExportSettings>
                            <GroupingSettings CaseSensitive="false" />
                            <ClientSettings AllowColumnsReorder="true" ReorderColumnsOnClient="true" EnableRowHoverStyle="true">
                                <Selecting AllowRowSelect="True" EnableDragToSelectRows="false"></Selecting>
                            </ClientSettings>
                            <MasterTableView DataSourceID="sqlCoursesArticulated" DataKeyNames="ID" CommandItemDisplay="None" PageSize="12" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true" CommandItemSettings-SaveChangesText="Save" EditFormSettings-EditColumn-EditText="Save" EditMode="PopUp" EditFormSettings-PopUpSettings-Modal="true">
                                <CommandItemSettings ShowExportToExcelButton="true" ShowAddNewRecordButton="true" ShowRefreshButton="false" />
                                <ColumnGroups>
                                    <telerik:GridColumnGroup HeaderText="College Course" Name="CollegeCourse" HeaderStyle-HorizontalAlign="Center">
                                    </telerik:GridColumnGroup>
                                    <telerik:GridColumnGroup HeaderText="Articulation" Name="Articulation" HeaderStyle-HorizontalAlign="Center">
                                    </telerik:GridColumnGroup>
                                    <telerik:GridColumnGroup HeaderText="Credit Recommendation" Name="CreditRecommendation" HeaderStyle-HorizontalAlign="Center">
                                    </telerik:GridColumnGroup>
                                </ColumnGroups>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="ID" UniqueName="ID" Display="false" ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn SortExpression="Course" HeaderText="Course" DataField="Course" UniqueName="Course" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="CollegeCourse">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn SortExpression="CourseTitle" HeaderText="Course Title" DataField="CourseTitle" UniqueName="CourseTitle" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="CollegeCourse">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn SortExpression="Units" HeaderText="Units" DataField="Units" UniqueName="Units" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="CollegeCourse">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn SortExpression="Stage" HeaderText="Stage" DataField="Stage" UniqueName="Stage" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="Articulation">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn SortExpression="CreditRecommendation" HeaderText="Credit Recommendation" DataField="CreditRecommendation" UniqueName="CreditRecommendation" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="CreditRecommendation">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn SortExpression="Units2" HeaderText="Units" DataField="Units2" UniqueName="Units2" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="CreditRecommendation">
                                    </telerik:GridBoundColumn>
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                        <p class="alert alert-warning mt-3">Note : The Articulations listed here are for demo purposes only.</p>
                    </div>
                </div>
            </div>
        </div>
    </telerik:RadAjaxPanel>

</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
