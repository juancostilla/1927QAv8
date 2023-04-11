<%@ Page Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="MilitaryCredits.aspx.cs" Inherits="ems_app.modules.military.MilitaryCredits" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
    <style>
        h2 {
            background-color:#203864 !important;
            color:#fff !important;
            padding:5px;
            width:400px;
            margin:0 auto;
        }
        .btn-primary {
            background-color: #203864 !important;
        }
        .student-information .form-control {
            font-size: 12px !important;
            font-weight: bold !important;
        }
        @media print {
            body * {
                visibility: hidden;
            }

            #btnPrint {
                visibility: hidden !important;
            }

            #section-to-print, #section-to-print * {
                visibility: visible;
            }

            #section-to-print {
                margin-top: 50px;
                position: absolute;
                left: 0;
                top: 0;
            }
            tr.rgCommandRow {
                visibility: hidden !important;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="appTitle" id="SystemTitle" runat="server"></p>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hfCollege" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfVeteranID" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfCourse" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfOccupational" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfOccupationalElectives" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfTotal" runat="server" ClientIDMode="Static" />
    <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager1" runat="server" DestroyOnClose="true" EnableViewState="false" EnableShadow="true" InitialBehaviors="Close">
        <Windows>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalEmail" runat="server" Title="Send Email" Width="550px" Height="300px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
                <ContentTemplate>
                    <telerik:RadTextBox RenderMode="Lightweight" runat="server" ID="txtSendEmail" Width="515px" Height="180px" TextMode="MultiLine" Resize="None" EmptyMessage="Email account recipient(s). Multiple emails must be separated by semicolons(;)"  BackColor="#ffffe0" EmptyMessageStyle-Font-Italic="true"></telerik:RadTextBox>
                    <div style="float: right; padding-top: 15px">
                        <telerik:RadButton ID="btnSendMail" runat="server" OnClick="btnSendMail_Click" Text="Send email"></telerik:RadButton>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>
    <telerik:RadNotification ID="rnMessages" runat="server" Position="Center" Width="300px" Height="150px"></telerik:RadNotification>
    <div id="section-to-print">
        <h2 class="section-header p-2 text-center">Student Information</h2>
<%--        <div class="row">
            <div class="col-12">
                <div class="row">
                    <div class="col-3">
                        <div class="row">
                            <div class="col-4 d-flex justify-content-end align-items-center">
                                <telerik:RadLabel ID="rlname" runat="server" Font-Bold="true" Text="First Name:"></telerik:RadLabel>
                            </div>
                            <div class="col-8">
                                <asp:TextBox runat="server" ID="txtFirstName" CssClass="form-control" Enabled="false" placeholder="Enter First Name" Width="100%" MaxLength="50" BackColor="#ffffe0" TabIndex="1"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="col-3">
                        <div class="row">
                            <div class="col-4 d-flex justify-content-end align-items-center">
                                <telerik:RadLabel ID="rlLastName" runat="server" Font-Bold="true" Text="Email:"></telerik:RadLabel>
                            </div>
                            <div class="col-8">
                                <asp:TextBox runat="server" ID="txtEmail" CssClass="form-control" Enabled="false" Width="100%" MaxLength="50" BackColor="#ffffff" TabIndex="3" BorderStyle="none"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="col-3">
                        <div class="row">
                            <div class="col-4 d-flex justify-content-end align-items-center">
                                <telerik:RadLabel ID="rlID" runat="server" Font-Bold="true" Enabled="false" Text="Educational benefits"></telerik:RadLabel>
                            </div>
                            <div class="col-8">
                                <asp:TextBox runat="server" ID="txtEducBenef" CssClass="form-control" placeholder="Enter ID" Width="100%" MaxLength="50" BackColor="#ffffff" BorderStyle="none" TabIndex="4"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="col-3">
                        <div class="row">
                            <div class="col-4 d-flex justify-content-end align-items-center">
                                <telerik:RadLabel ID="RadLabel1" runat="server" Font-Bold="true" Enabled="false" Text="CPL Type"></telerik:RadLabel>
                            </div>
                            <div class="col-8">
                                <asp:TextBox runat="server" ID="TextBox1" CssClass="form-control" placeholder="Enter ID" Width="100%" MaxLength="50" BackColor="#ffffff" BorderStyle="none" TabIndex="4"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </div>--%>

        <div class="container student-information">

            <div class="row">
                <div class="col-12">
                    <div class="row">
                        <div class="col-3">
                            <div class="row">
                                <div class="col-4 d-flex justify-content-end align-items-center">
                                    <telerik:RadLabel ID="RadLabel2" runat="server" Font-Bold="true" Text="Name:"></telerik:RadLabel>
                                </div>
                                <div class="col-8">
                                  <asp:TextBox runat="server" ID="txtName" CssClass="form-control" Enabled="false" placeholder="Enter Name" Width="100%" MaxLength="50" BackColor="#ffffff" BorderStyle="None" TabIndex="1"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-3">
                            <div class="row">
                                <div class="col-4 d-flex justify-content-end align-items-center">
                                    <telerik:RadLabel ID="RadLabel3" runat="server" Font-Bold="true" Text="Email:"></telerik:RadLabel>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox runat="server" ID="txtEmail" CssClass="form-control" Enabled="false" Width="100%" MaxLength="50" BackColor="#ffffff" BorderStyle="none" TabIndex="3"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-3">
                            <div class="row">
                                <div class="col-4 d-flex justify-content-end align-items-center">
                                    <telerik:RadLabel ID="RadLabel4" runat="server" Font-Bold="true" Text="Educational Benefits"></telerik:RadLabel>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox runat="server" ID="txtEducBenef" CssClass="form-control" Width="100%" MaxLength="50" BackColor="#ffffff" BorderStyle="none" TabIndex="4" Enabled="false"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-3">
                            <div class="row">
                                <div class="col-4 d-flex justify-content-end align-items-center">
                                    <telerik:RadLabel ID="RadLabel5" runat="server" Font-Bold="true" Text="CPL Type:"></telerik:RadLabel>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox runat="server" ID="txtCPLType" CssClass="form-control" Width="100%" MaxLength="50" BackColor="#ffffff" BorderStyle="none" TabIndex="4" Enabled="false"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-12">
                    <div class="row">
                        <div class="col-3">
                            <div class="row">
                                <div class="col-4 d-flex justify-content-end align-items-center">
                                    <telerik:RadLabel ID="RadLabel1" runat="server" Font-Bold="true" Text="ID #:"></telerik:RadLabel>
                                </div>
                                <div class="col-8">
                                  <asp:TextBox runat="server" ID="txtID" CssClass="form-control" Enabled="false" Width="100%" MaxLength="50" BackColor="#ffffff" BorderStyle="None" TabIndex="1"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-3">
                            <div class="row">
                                <div class="col-4 d-flex justify-content-end align-items-center">
                                    <telerik:RadLabel ID="RadLabel6" runat="server" Font-Bold="true" Text="Branch:"></telerik:RadLabel>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox runat="server" ID="txtBranch" CssClass="form-control" Enabled="false" Width="100%" MaxLength="50" BackColor="#ffffff" BorderStyle="none" TabIndex="3"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-3">
                            <div class="row">
                                <div class="col-4 d-flex justify-content-end align-items-center">
                                    <telerik:RadLabel ID="RadLabel7" runat="server" Font-Bold="true" Text="Program of Study:"></telerik:RadLabel>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox runat="server" ID="txtProgramStudy" CssClass="form-control" Width="100%" MaxLength="50" BackColor="#ffffff" BorderStyle="none" TabIndex="4" Enabled="false"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-3">
                            <div class="row">
                                <div class="col-4 d-flex justify-content-end align-items-center">
                                    <telerik:RadLabel ID="RadLabel8" runat="server" Font-Bold="true" Text="Transfer Destination:"></telerik:RadLabel>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox runat="server" ID="txtTransfDest" CssClass="form-control" Width="100%" MaxLength="50" BackColor="#ffffff" BorderStyle="none" TabIndex="4" Enabled="false"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-12">
                    <div class="row">
                        <div class="col-3">
                            <div class="row">
                                <div class="col-4 d-flex justify-content-end align-items-center">
                                    <telerik:RadLabel ID="RadLabel9" runat="server" Font-Bold="true" Text="Phone:"></telerik:RadLabel>
                                </div>
                                <div class="col-8">
                                  <asp:TextBox runat="server" ID="txtPhone" CssClass="form-control" Enabled="false" Width="100%" MaxLength="50" BackColor="#ffffff" BorderStyle="None" TabIndex="1"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-3">
                            <div class="row">
                                <div class="col-4 d-flex justify-content-end align-items-center">
                                    <telerik:RadLabel ID="RadLabel10" runat="server" Font-Bold="true" Text="Origin:"></telerik:RadLabel>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox runat="server" ID="txtOrigin" CssClass="form-control" Enabled="false" Width="100%" MaxLength="50" BackColor="#ffffff" BorderStyle="none" TabIndex="3"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-3">
                            <div class="row">
                                <div class="col-4 d-flex justify-content-end align-items-center">
                                    <telerik:RadLabel ID="RadLabel11" runat="server" Font-Bold="true" Text="Program goals:"></telerik:RadLabel>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox runat="server" ID="txtProgramGoal" CssClass="form-control" Width="100%" MaxLength="50" BackColor="#ffffff" BorderStyle="none" TabIndex="4" Enabled="false"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-3">
                            <div class="row">
                                <div class="col-4 d-flex justify-content-end align-items-center">
                                    <telerik:RadLabel ID="RadLabel12" runat="server" Font-Bold="true" Text="CPL Status:"></telerik:RadLabel>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox runat="server" ID="txtCPLStatus" CssClass="form-control" Width="100%" MaxLength="50" BackColor="#ffffff" BorderStyle="none" TabIndex="4" Enabled="false"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </div> 


        

  
        


         <div class="row">
            <div class="col-8"></div>
            <div class="col-4 text-center">
                <div class="col"><div class="btn btn-primary" onclick="ShowModalEmail()"><i class="fa fa-envelope-o" aria-hidden="true"></i> Email</div></div>
                <div class="col"><asp:LinkButton runat="server" class="btn btn-primary" ToolTip="Print" ID="btnPrintMilitaryCredits" Text='<i class="fa fa-print" aria-hidden="true"></i> Print' /></div>
            </div>
         </div>

        <div class="container">
            <asp:SqlDataSource ID="sqlPotentialCredits" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT  id, id AceExhibitID, ArticulationType, AceID, TeamRevd, Title, outline_id, AceExhibit, Course, Units, Criteria, ShortDescription as 'Source' FROM (SELECT DISTINCT aes.ShortDescription, a.id, ae.id AceExhibitID,ae.AceType ArticulationType, ae.AceID, ae.TeamRevd, ae.Title, a.outline_id,  Concat(ae.AceID , ' ' , ae.Title) AceExhibit, CASE WHEN [subject] IN('CSU GE','IGETC') THEN  course_title ELSE Concat([subject] , '-' , course_number , ' ' , course_title) END Course, cast(u.unit as float) as 'Units', STUFF((SELECT distinct ',' +  Criteria FROM ACEExhibitCriteria ac  where ac.AceID = ae.AceID AND ac.TeamRevd = ae.TeamRevd  FOR XML PATH('') ), 1, 1, '') Criteria   FROM ( SELECT VeteranId, AceID, TeamRevd, StartDate, EndDate, 'Course' as 'Type' FROM VeteranACECourse WHERE veteranid = @VeteranID UNION SELECT VeteranId, AceID, TeamRevd, StartDate, EndDate, 'Occupation' as 'Type' FROM VeteranOccupation  WHERE veteranid = @VeteranID ) v INNER JOIN ACEExhibit as ae on ae.AceID = v.AceID and ae.TeamRevd = v.TeamRevd  LEFT OUTER JOIN (SELECT art.* FROM Articulation art INNER JOIN Stages as st on art.ArticulationStage = st.id WHERE art.CollegeID = @CollegeID and art.Articulate = 1) a on a.aceid = ae.AceID and a.TeamRevd = ae.TeamRevd LEFT OUTER JOIN Course_IssuedForm as c on c.outline_id = a.outline_id and c.status = 0 and c.college_id = @CollegeID LEFT OUTER JOIN tblSubjects as s on s.subject_id = c.subject_id LEFT OUTER JOIN tblLookupUnits u on c.unit_id = u.unit_id join ACEExhibitSource aes on ae.SourceID = aes.Id WHERE v.veteranid = @VeteranID and a.outline_id is null  ) A" SelectCommandType="Text">
                <SelectParameters>
                    <asp:SessionParameter SessionField="CollegeID" Name="CollegeId" Type="Int32" />
                    <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="VeteranId" Type="Int32" />
                </SelectParameters>
            </asp:SqlDataSource>
            <br />
            <br />
            <div style="display:none;">
            <h2 class="mb-2 d-flex justify-content-center">Potential MAP Credits</h2>
            <br />
            </div>
            <div class="d-flex justify-content-center" style="display:none;">
                <telerik:RadGrid ID="rgPotentialCredits" runat="server" CellSpacing="-1" DataSourceID="sqlPotentialCredits" Width="100%" AllowAutomaticUpdates="true" PageSize="50" AllowSorting="true" MasterTableView-AllowMultiColumnSorting="true" ShowFooter="true" EnableLinqExpressions="false" AllowFilteringByColumn="false" AllowMultiRowSelection="true" Visible="false">
                    <GroupingSettings CaseSensitive="false" />
                    <ExportSettings IgnorePaging="false" ExportOnlyData="false" FileName="Potential MAP Credits" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Xlsx">
                    </ExportSettings>
                    <ClientSettings AllowKeyboardNavigation="true">
                        <Scrolling AllowScroll="false" UseStaticHeaders="false" />
                        <Selecting AllowRowSelect="true" />
                    </ClientSettings>
                    <MasterTableView AutoGenerateColumns="False" DataSourceID="sqlPotentialCredits" CommandItemDisplay="Top" PageSize="20" CommandItemSettings-ShowAddNewRecordButton="false" NoMasterRecordsText="No records to display" EnableNoRecordsTemplate="true" ShowHeadersWhenNoRecords="true" AllowFilteringByColumn="false" CommandItemSettings-ShowExportToExcelButton="true" AllowPaging="true" CommandItemSettings-ExportToExcelText="Export to Excel" EditFormSettings-EditColumn-Resizable="true" CommandItemStyle-CssClass="rgCommandRow"  AlternateRowColor=true AlternatingItemStyle-BackColor="#CFD8DC">
                        <NoRecordsTemplate>
                            <p>No records to display</p>
                        </NoRecordsTemplate>
                        <Columns>
                            <telerik:GridBoundColumn DataField="id" UniqueName="id" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="AceExhibitID" UniqueName="AceExhibitID" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="outline_id" EmptyDataText="" UniqueName="outline_id" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="AceID" UniqueName="AceID" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="TeamRevd" UniqueName="TeamRevd" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Title" UniqueName="Title" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ArticulationType" UniqueName="ArticulationType" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="AceExhibit" HeaderText="Exhibit" DataField="AceExhibit" UniqueName="AceExhibit" AllowFiltering="False" HeaderStyle-Width="250px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="Source" HeaderText="Source" DataField="Source" UniqueName="Source" AllowFiltering="False" HeaderStyle-Width="50px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="Criteria" HeaderText="Credit Recommendations" DataField="Criteria" UniqueName="Criteria" AllowFiltering="False" HeaderStyle-Width="380px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px">
                            </telerik:GridBoundColumn>
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </div>
            <asp:SqlDataSource ID="sqlApprovedCredits" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetEligibleCredits" SelectCommandType="StoredProcedure">
                <SelectParameters>
                    <asp:SessionParameter SessionField="CollegeID" Name="CollegeId" Type="Int32" />
                    <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="VeteranId" Type="Int32" />
                </SelectParameters>
            </asp:SqlDataSource>
            <br />
             <h2 class="mb-2 d-flex justify-content-center">Applied MAP Credits</h2>
            <br />
            <div class="d-flex justify-content-center">
                <telerik:RadGrid ID="rgSelected" runat="server" CellSpacing="-1" DataSourceID="sqlSelected" Width="100%" AllowAutomaticUpdates="true" PageSize="50" AllowSorting="true" MasterTableView-AllowMultiColumnSorting="true" ShowFooter="true" EnableLinqExpressions="false" AllowFilteringByColumn="false" AllowMultiRowSelection="true" OnItemDataBound="rgSelected_ItemDataBound">
                    <GroupingSettings CaseSensitive="false" />
                    <ExportSettings IgnorePaging="true" ExportOnlyData="false" FileName="Applied MAP Credits" Excel-FileExtension="xls" Excel-Format="Xlsx">
                    </ExportSettings>
                    <ClientSettings>
                        <Selecting AllowRowSelect="true" />
                    </ClientSettings>
                    <MasterTableView AutoGenerateColumns="False" DataSourceID="sqlSelected" CommandItemDisplay="Top" PageSize="20" CommandItemSettings-ShowAddNewRecordButton="false" NoMasterRecordsText="No records to display" EnableNoRecordsTemplate="true" ShowHeadersWhenNoRecords="true" AllowFilteringByColumn="false" CommandItemSettings-ShowExportToExcelButton="true" AllowPaging="true" CommandItemSettings-ExportToExcelText="Export to Excel" EditFormSettings-EditColumn-Resizable="true"  AlternateRowColor=true AlternatingItemStyle-BackColor="#CFD8DC">
                        <NoRecordsTemplate>
                            <p>No records to display</p>
                        </NoRecordsTemplate>
                        <Columns>
                            <telerik:GridBoundColumn DataField="ArticulationID" UniqueName="ArticulationID" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="id" UniqueName="id" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="AceExhibit" HeaderText="Exhibit" DataField="AceExhibit" UniqueName="AceExhibit" AllowFiltering="False" HeaderStyle-Width="250px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="Source" HeaderText="Source" DataField="Source" UniqueName="Source" AllowFiltering="False" HeaderStyle-Width="50px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="Criteria" HeaderText="Credit Recommendations" DataField="Criteria" UniqueName="Criteria" AllowFiltering="False" HeaderStyle-Width="380px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="Course" HeaderText="College Course" DataField="Course" UniqueName="Course" AllowFiltering="False" HeaderStyle-Width="200px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridNumericColumn SortExpression="Units" HeaderText="Units" DataField="Units" UniqueName="Units" AllowFiltering="False" HeaderStyle-Width="80px" HeaderStyle-Font-Bold="true" FilterControlWidth="40px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" Aggregate="Sum" DecimalDigits="1" FooterAggregateFormatString="Total :{0:### ##0.0}" DataType="System.Double" DataFormatString="{0:### ##0.0}">
                            </telerik:GridNumericColumn>
                            <telerik:GridBoundColumn DataField="DefaultAreaEGlobalCreditID" UniqueName="DefaultAreaEGlobalCreditID" Display="false">
                            </telerik:GridBoundColumn>
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
                <br />
            </div>
            <br />
            <br />
            <br />
            <h2 class="mb-2 d-flex justify-content-center">Eligible MAP Credits</h2>
            <br />
            <div class="d-flex justify-content-center">
                <telerik:RadGrid ID="rgApprovedCredits" runat="server" CellSpacing="-1" DataSourceID="sqlApprovedCredits" Width="100%" AllowAutomaticUpdates="true" PageSize="50" AllowSorting="true" MasterTableView-AllowMultiColumnSorting="true" ShowFooter="true" EnableLinqExpressions="false" AllowFilteringByColumn="false" AllowMultiRowSelection="true" OnItemDataBound="rgApprovedCredits_ItemDataBound">
                    <GroupingSettings CaseSensitive="false" />
                    <ExportSettings IgnorePaging="false" ExportOnlyData="false" FileName="Approved MAP Credits" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Xlsx">
                    </ExportSettings>
                    <ClientSettings AllowKeyboardNavigation="true">
                        <Scrolling AllowScroll="false" UseStaticHeaders="false" />
                        <Selecting AllowRowSelect="true" />
                    </ClientSettings>
                    <MasterTableView AutoGenerateColumns="False" DataSourceID="sqlApprovedCredits" CommandItemDisplay="Top" PageSize="50" CommandItemSettings-ShowAddNewRecordButton="false" NoMasterRecordsText="No records to display" EnableNoRecordsTemplate="true" ShowHeadersWhenNoRecords="true" AllowFilteringByColumn="false" CommandItemSettings-ShowExportToExcelButton="true" AllowPaging="true" CommandItemSettings-ExportToExcelText="Export to Excel" EditFormSettings-EditColumn-Resizable="true"  AlternateRowColor=true AlternatingItemStyle-BackColor="#CFD8DC">
                        <NoRecordsTemplate>
                            <p>No records to display</p>
                        </NoRecordsTemplate>
                        <Columns>
                            <telerik:GridBoundColumn DataField="id" UniqueName="id" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="AceExhibitID" UniqueName="AceExhibitID" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="outline_id" EmptyDataText="" UniqueName="outline_id" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="AceID" UniqueName="AceID" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="TeamRevd" UniqueName="TeamRevd" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Title" UniqueName="Title" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ArticulationType" UniqueName="ArticulationType" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="AceExhibit" HeaderText="Exhibit" DataField="AceExhibit" UniqueName="AceExhibit" AllowFiltering="False" HeaderStyle-Width="250px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="Source" HeaderText="Source" DataField="Source" UniqueName="Source" AllowFiltering="False" HeaderStyle-Width="50px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridNumericColumn SortExpression="Units" HeaderText="Units" DataField="Units" UniqueName="Units" AllowFiltering="False" HeaderStyle-Width="80px" HeaderStyle-Font-Bold="true" FilterControlWidth="40px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" DecimalDigits="1" DataType="System.Double" DataFormatString="{0:### ##0.0}" EmptyDataText="" ReadOnly="true">
                            </telerik:GridNumericColumn>
                            <telerik:GridBoundColumn SortExpression="Criteria" HeaderText="Credit Recommendations" DataField="Criteria" UniqueName="Criteria" AllowFiltering="False" HeaderStyle-Width="380px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px">
                            </telerik:GridBoundColumn>
                            <telerik:GridTemplateColumn UniqueName="TemplateColumn" HeaderStyle-Width="80px" AllowFiltering="false" EnableHeaderContextMenu="false" Exportable="false">
                                <ItemTemplate>
                                    <i class='fa fa-arrow-right fa-lg'></i>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridBoundColumn SortExpression="Course" HeaderText="College Course" DataField="Course" UniqueName="Course" AllowFiltering="False" HeaderStyle-Width="200px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridNumericColumn SortExpression="Units" HeaderText="Units" DataField="Units" UniqueName="Units" AllowFiltering="False" HeaderStyle-Width="80px" HeaderStyle-Font-Bold="true" FilterControlWidth="40px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" Aggregate="Sum" DecimalDigits="1" FooterAggregateFormatString="Total :{0:### ##0.0}" DataType="System.Double" DataFormatString="{0:### ##0.0}" EmptyDataText="" ReadOnly="true">
                            </telerik:GridNumericColumn>
                            <telerik:GridBoundColumn DataField="Elective" UniqueName="Elective" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="CourseType" UniqueName="CourseType" Display="false">
                            </telerik:GridBoundColumn>
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </div>
            <asp:SqlDataSource ID="sqlSelected" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT DISTINCT EC.id, ec.ArticulationID, ae.AceID, ae.TeamRevd, ae.AceType as EntityType, ae.StartDate, ae.EndDate, ec.outline_id, ae.Title,  CASE WHEN EC.DefaultAreaEGlobalCreditID IS NULL THEN Concat(ae.AceID , ' ' , ae.Title) ELSE 'Military Training' END AS AceExhibit, CASE WHEN [subject] IN('CSU GE','IGETC') THEN  course_title ELSE Concat([subject] , '-' , course_number , ' ' , course_title) END Course, CASE WHEN EC.DefaultAreaEGlobalCreditID IS NULL or EC.DefaultAreaEGlobalCreditID = 0  THEN CASE WHEN C.CourseType = 1 THEN cast(u.unit as float) ELSE (SELECT TOP 1 CASE WHEN ISNUMERIC( SUBSTRING(Criteria, 1, 1) ) = 1 THEN SUBSTRING(Criteria,PATINDEX('%[0-9]%', Criteria), (CASE WHEN PATINDEX('%[^0-9]%', STUFF(Criteria, 1, (PATINDEX('%[0-9]%', Criteria) - 1), '')) = 0 THEN LEN(Criteria) ELSE (PATINDEX('%[^0-9]%', STUFF(Criteria, 1, (PATINDEX('%[0-9]%', Criteria) - 1), ''))) - 1 END ) ) ELSE 0 END FROM ArticulationCriteria WHERE ArticulationID = A.ArticulationID AND ArticulationType = A.ArticulationType ) END ELSE cast(DAGU.unit as float) END  Units, case when ec.ArticulationID <> 0 then STUFF((SELECT distinct ',' + Criteria FROM ArticulationCriteria ac join Articulation art ON ac.ArticulationID = art.ArticulationID and ac.ArticulationType =art.ArticulationType where art.AceID = a.AceID AND art.TeamRevd = a.TeamRevd AND art.outline_id = a.outline_id  FOR XML PATH('') ), 1, 1, '') else ec.criteria end  Criteria , CASE WHEN (EC.DefaultAreaEGlobalCreditID IS NULL) THEN aes.ShortDescription ELSE 'DD-214/JST' END as 'Source' , case when ec.outline_id <> 0 then STUFF((SELECT distinct ',' + Criteria FROM ArticulationCriteria ac join Articulation art ON ac.ArticulationID = art.ArticulationID and ac.ArticulationType =art.ArticulationType where art.AceID = a.AceID AND art.TeamRevd = a.TeamRevd AND art.outline_id = a.outline_id  FOR XML PATH('') ), 1, 1, '') else ec.Criteria end SelectedCriteria, EC.DefaultAreaEGlobalCreditID FROM ElegibleCredits EC LEFT OUTER JOIN Articulation as a on EC.ArticulationID = a.id  LEFT OUTER JOIN Course_IssuedForm as c on c.outline_id = EC.outline_id  LEFT OUTER JOIN tblSubjects as s on s.subject_id = c.subject_id   LEFT OUTER JOIN tblLookupUnits u on c.unit_id = u.unit_id LEFT OUTER JOIN ACEExhibit ae on EC.AceExhibitID = AE.ID left outer join ACEExhibitSource aes on ae.SourceID = aes.Id LEFT OUTER JOIN DefaultAreaEGlobalCredit DAG ON EC.DefaultAreaEGlobalCreditID = DAG.ID LEFT OUTER JOIN tblLookupUnits DAGU ON DAG.Min_Unit_id = DAGU.unit_id WHERE EC.veteranid = @VeteranID order by EC.DefaultAreaEGlobalCreditID"
                SelectCommandType="Text">
                <SelectParameters>
                    <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="VeteranId" Type="Int32" />
                </SelectParameters>
            </asp:SqlDataSource>
            <br />
            
            <br />
            <br />
            <br />
           
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
    <script type="text/javascript">
        function ShowModalEmail() {
            var wnd = $find("<%= modalEmail.ClientID %>");
            wnd.show();
        }
    </script>  
</asp:Content>
