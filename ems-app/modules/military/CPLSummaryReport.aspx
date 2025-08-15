<%@ Page Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="CPLSummaryReport.aspx.cs" Inherits="ems_app.modules.military.CPLSummaryReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/toastify-js/src/toastify.min.css" />
    <style>
        h2 {
            background-color: #203864 !important;
            color: #fff !important;
            padding: 5px;
            width: 400px;
            margin: 0 auto;
        }

        .btn-primary {
            background-color: #203864 !important;
        }

        .student-information .form-control {
            font-size: 12px !important;
            font-weight: bold !important;
        }

        .section-header, .RadTabStrip_Material .rtsSelected .rtsLink {
            margin: auto 0 !important;
        }

        .header-section table tr th {
            border-color: #f1f1f1 !important;
            border-width: 1px !important;
        }

        .thead-light th {
            background-color: #f1f1f1 !important;
            color: #455A64 !important;
        }

        .thead-light th, .thead-dark td {
            width: 16.6% !important;
        }

        .btn-white-text .rbText {
            color: white !important;
            background-color: #203864 !important;
        }

.send-email-custom .btn-icon,
.send-email-custom .btn-text {
    color: white !important;
}

.send-email-custom .btn-icon {
    margin-right: 4px;
}

.btn.btn-primary.send-email-custom .btn-icon,
.btn.btn-primary.send-email-custom .btn-text {
    color: white !important;
}

.email-tag {
    display: inline-flex;
    align-items: center;
    border-radius: 20px;
    padding: 4px 10px;
    margin: 4px;
    font-size: 14px;
    font-family: Arial, sans-serif;
    max-width: 100%;
}

.email-tag .icon {
    margin-right: 6px;
    font-size: 16px;
}

.email-tag .label {
    margin-right: 6px;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
}

.email-tag .note {
    font-size: 11px;
    margin-right: 6px;
    font-weight: bold;
}

.email-tag .remove {
    font-size: 16px;
    cursor: pointer;
    margin-left: auto;
}


.email-tag.valid {
    background-color: #e6fff0;
    border: 1px solid #a7f3d0;
    color: #047857;
}

.email-tag.valid .note {
    background-color: #d1fae5;
    color: #047857;
    border-radius: 5px;
    padding: 0px 6px;
}

.email-tag.valid .remove {
    color: #047857;
}

.email-tag.invalid {
    background-color: #ffe6e6;
    border: 1px solid #f5c2c7;
    color: #b00020;
}

.email-tag.invalid .note {
    color: #b00020;
}

.email-tag.invalid .remove {
    color: #b00020;
}

.btn-rounded {
    border-radius: 4px !important; 
}

    .toast-top-cancel {
        background: #f8d7da;           
        color: #721c24;                 
        padding: 18px 24px !important;
        font-size: 16px;
        font-weight: 500;
        border-radius: 8px;  
        box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
        border-left: 5px solid #dc3545;
        display: flex;
        align-items: center;
        gap: 10px;
        font-family: sans-serif;

        max-width: 300px;
        width: fit-content;
        position: fixed;
        top: 20px;
        right: 20px;
        z-index: 9999;
    }
    .toast-top-success {
       background: #d4edda;         
       color: #155724;                
       padding: 18px 24px !important;
       font-size: 16px;
       font-weight: 500;
       border-radius: 0px !important;   
       box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
       border-left: 5px solid #28a745;   
       display: flex;
       align-items: center;
       gap: 10px;
       font-family: sans-serif;

       max-width: 300px;
       width: fit-content;
       position: fixed;
       top: 20px;
       right: 20px;
       z-index: 9999;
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
    <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server" />
    <asp:HiddenField ID="hfCollege" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfVeteranID" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfCourse" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfOccupational" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfOccupationalElectives" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfTotal" runat="server" ClientIDMode="Static" />
    <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager1" runat="server" DestroyOnClose="true" EnableViewState="false" EnableShadow="true" InitialBehaviors="Close">
        <Windows>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalEmail" runat="server" Title="CPL Plan Email Notification" Width="650px" Height="690px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
                <ContentTemplate>
                    <div style="padding: 0px 10px;">
                        <div class="form-group mt-3">
                            <label for="txtRecipients" style="font-weight: bold; font-size: 14px; color: #607d8b !important;"><i class="fa fa-user-o" aria-hidden="true"></i>  Recipient(s)</label>
                           <div class="input-group">
                                <input type="text" id="txtRecipients" class="form-control" style="margin-right: 10px;" placeholder="Enter email address(es): four entries max" onkeyup="handleEmailInput(this, event)" />
                                <button id="btnAddEmail" class="btn btn-primary btn-rounded" type="button" onclick="addEmailFromInput()" disabled>Add</button>
                            </div>
                            <div id="emailTagsContainer" class="mt-2 d-flex flex-wrap gap-1"></div>
                        </div>

                        <div class="form-group mt-3">
                            <label for="txtMessage2" style="font-weight: bold; font-size: 14px; color: #607d8b !important;"><i class="fa fa-envelope-o" aria-hidden="true"></i>  Message</label>
                        </div>

                        <div class="form-group d-flex align-items-center mb-3 mt-3">
                            <label for="txtSubject" class="fw-bold me-2 mb-0" style="text-align:right; font-weight: bold; font-size: 14px; color: #607d8b !important;">Subject:</label>
                            <input type="text" id="txtSubject" runat="server" class="form-control" value="Credit for Prior Learning Student Report" />
                        </div>

                         
                        <div class="form-group mt-3">
                            <label for="txtMessage" style="font-weight: bold; font-size: 14px; color: #607d8b !important;"><i class="fa-regular fa-file-lines"></i> Message text</label>
                            <telerik:RadTextBox ID="txtMessage" runat="server" TextMode="MultiLine" Rows="9" Width="100%" Style="border: 1px solid #ccc; border-radius: 4px;" />                           
                        </div>

                        <div class="form-group mt-3">
                            <label for="txtMessage2" style="font-weight: bold; font-size: 14px; color: #607d8b !important;"><i class="fa-regular fa-lock"></i> <span style="text-decoration: underline; text-decoration-thickness: 2px;">Footer of email:</span> </label>
                            <small class="text-muted mt-2 d-block" style="font-size: 12px;">
                                <span style="font-weight: bolder;">Disclaimer:</span> This email contains Personally Identifiable Information (PII) and educational records. Recipients are responsible for ensuring compliance with the Family Educational Rights and Privacy Act (FERPA).
                            </small>
                        </div>

                        <div class="form-group mt-3">
                            <div class="form-check d-flex align-items-start">
                                <input type="checkbox" class="form-check-input me-2" style="width: 30px; height: 18px;" id="chkConfirm" />
                                <label class="form-check-label" for="chkConfirm" style="font-size: 13px; line-height: 1.4; text-align: center; color: #FF0000;">
                                    By clicking 'Send Email', you acknowledge that you are authorized to share this personally identifiable information (PII) and educational record and that your actions comply with FERPA and all applicable institutional policies.
                                </label>
                            </div>
                        </div>

                        <div class="form-group text-end mt-3 mb-4">
                            <button type="button" class="btn btn-secondary" onclick="closeCancelModal()">Cancel</button>
                            <telerik:RadButton ID="btnSendMail" runat="server" 
                                OnClick="btnSendMail_Click" 
                                OnClientClicking="collectEmailsBeforeSubmit" 
                                CssClass="btn btn-primary btn-white-text send-email-custom">
                                <ContentTemplate>
                                    <i class="fa-regular fa-paper-plane btn-icon"></i>
                                    <span class="btn-text">Send Email</span>
                                </ContentTemplate>
                            </telerik:RadButton>
                        </div>
                    <telerik:RadTextBox RenderMode="Lightweight" runat="server" ID="txtSendEmail" Width="515px" Height="10px" TextMode="MultiLine" Resize="None" EmptyMessage="Email addresses must be a valid .edu account. Multiple emails must be separated by semicolons(;)" BackColor="#ffffe0" EmptyMessageStyle-Font-Italic="true" Style="display: none;"></telerik:RadTextBox>
                  </div>


                </ContentTemplate>
            </telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>
    <telerik:RadNotification ID="rnMessages" runat="server" Position="Center" Width="350px" Height="150px"></telerik:RadNotification>
    <div class="container text-center" style="margin-bottom: 40px;">
        <h1 style="padding-bottom: 10px;">CPL Summary</h1>

    </div>
    <div id="section-to-print">
        <div class="container">
            <div class="row">
                <div class="col-9">
                    <h2 class="section-header p-3 text-center">Student Information</h2>
                </div>
                <div class="col-3 d-flex justify-content-end align-items-center gap-2">
                    <div class="btn btn-primary" onclick="ShowModalEmail()"><i class="fa fa-envelope-o" aria-hidden="true"></i> Email</div>
                    <asp:LinkButton runat="server" class="btn btn-primary" ToolTip="Print" ID="btnPrintMilitaryCredits" Text='<i class="fa fa-print" aria-hidden="true"></i> Print' />
                    <asp:LinkButton runat="server" class="btn btn-primary" ToolTip="Close" ID="btnClose" OnClientClick="closeCurrentTab();" Text='Close' />
                </div>
            </div>
            <div class="container student-information">
                <div class="container header-section" style="margin-top: 20px;">
                    <table class="table">
                        <thead class="thead-light">
                            <tr>
                                <th scope="col">First Name</th>
                                <th scope="col">Last Name</th>
                                <th scope="col">Email</th>
                                <th scope="col">ID#</th>
                                <th scope="col">Phone</th>
                                <th scope="col">College</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td>
                                    <telerik:RadLabel ID="rlname" runat="server" Text=""></telerik:RadLabel>
                                </td>
                                <td>
                                    <telerik:RadLabel ID="rlLastName" runat="server" Text=""></telerik:RadLabel>
                                </td>
                                <td>
                                    <telerik:RadLabel ID="rlEmail" runat="server" Text=""></telerik:RadLabel>
                                </td>
                                <td>
                                    <telerik:RadLabel ID="rlID" runat="server" Text=""></telerik:RadLabel>
                                </td>
                                <td>
                                    <telerik:RadLabel ID="rlPhone" runat="server" Text=""></telerik:RadLabel>
                                </td>
                                <td>
                                    <telerik:RadLabel ID="hCollegeName" runat="server" Text=""></telerik:RadLabel>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                    <table class="table">
                        <thead class="thead-light">
                            <tr>
                                <th scope="col">CPL Type</th>
                                <th scope="col">Learning Mode</th>
                                <th scope="col">Branch</th>
                                <th scope="col">Program of Study</th>
                                <th scope="col">Program Goals</th>
                                <th scope="col"></th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td>
                                    <telerik:RadLabel ID="rlCPLType" runat="server" Text=""></telerik:RadLabel>
                                </td>
                                <td>
                                    <telerik:RadLabel ID="rlLearningMode" runat="server" Text=""></telerik:RadLabel>
                                </td>
                                <td>
                                    <telerik:RadLabel ID="rlBranch" runat="server" Text=""></telerik:RadLabel>
                                </td>
                                <td>
                                    <telerik:RadLabel ID="rlProgramStudy" runat="server" Text=""></telerik:RadLabel>
                                </td>
                                <td>
                                    <telerik:RadLabel ID="rlProgramGoals" runat="server" Text=""></telerik:RadLabel>
                                </td>
                                <td>
                                    <telerik:RadLabel ID="rlCPLStatus" Visible="false" runat="server" Text=""></telerik:RadLabel>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                    <table class="table">
                        <thead class="thead-light">
                            <tr>
                                <th scope="col">CPL Plan Year</th>
                                <th scope="col">Transfer Destination</th>
                                <th scope="col">Uploaded Documents</th>
                                <th scope="col">Notes Concerning Student Plan</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td>
                                    <telerik:RadLabel ID="rlCatalogYear" runat="server" Text=""></telerik:RadLabel>
                                </td>
                                <td>
                                    <telerik:RadLabel ID="rlTransferDestination" runat="server" Text=""></telerik:RadLabel>
                                </td>
                                <td>
                                    <telerik:RadLabel ID="rlUploadedDocs" runat="server" Text=""></telerik:RadLabel>
                                </td>
                                <td>
                                    <telerik:RadLabel ID="rlNotes" runat="server" Text=""></telerik:RadLabel>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </div>
            <div id="student_status_section" runat="server">
                <h2 class="section-header p-2 text-center">Student CPL Status</h2>
                <p>Note: Credit is not awarded until it has been transcribed.</p>
                <br />
                <div class="row" style="white-space: nowrap; margin: 10px 0 !important;">
                    <div class="col text-center">
                        <p>1. CPL Docs Verified</p>
                        <div id="divCPLDoc" runat="server">
                            <i class="fa fa-check-circle" aria-hidden="true" id="CPLIcon" runat="server" style="font-size: 2.5em;" onclick="document.getElementById('btnCPLDoc').click()"></i>
                        </div>
                        <telerik:RadLabel ID="rlDocUpload" runat="server" Text=""></telerik:RadLabel>
                    </div>
                    <div class="col text-center" title="Student Educational Plan (SEP) created by counselor and major is designated.">
                        <p>2. ED. Plan Created</p>
                        <div id="divEdPlan" runat="server">
                            <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2.5em;" onclick="document.getElementById('btnEdPlan').click()"></i>
                        </div>
                        <telerik:RadLabel ID="rlEdPlan" runat="server" Text=""></telerik:RadLabel>
                    </div>
                    <div class="col text-center" title="All Credit Recommendations (CRs) have been acted upon (Implemented, Not Applicable, etc.)  ">
                        <p>3. Analysis Completed</p>
                        <div id="divAnalysis" runat="server">
                            <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2.5em;" onclick="document.getElementById('btnAnalysis').click()"></i>
                        </div>
                        <telerik:RadLabel ID="rlAnalysis" runat="server" Text=""></telerik:RadLabel>
                    </div>
                    <div class="col text-center" title="Counselor has reviewed ed. plan. Verifies all articulations (course, area, elective, global) are appropriate for SEP.  ">
                        <p>4. Counselor Verified</p>
                        <div id="divCounselor" runat="server">
                            <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2.5em;" onclick="document.getElementById('btnCounselor').click()"></i>
                        </div>
                        <telerik:RadLabel ID="rlCounselor" runat="server" Text=""></telerik:RadLabel>
                    </div>
                    <div class="col text-center" title="Student given opportunity to ACCEPT/DENY/APPEAL CPL Plan.">
                        <p>5. Student Verified</p>
                        <div id="divStudent" runat="server">
                            <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2.5em;" onclick="document.getElementById('btnStudent').click()"></i>
                        </div>
                        <telerik:RadLabel ID="rlStudent" runat="server" Text=""></telerik:RadLabel>
                    </div>
                    <div class="col text-center" title="Awarded CPL in CPL Plan officially applied to official transcript and verified by A&R (successfully transferred on institutions ERP system).">
                        <p>6. Transcribed</p>
                        <div id="divTranscribed" runat="server">
                            <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2.5em;" onclick="document.getElementById('btnTranscribed').click()"></i>
                        </div>
                        <telerik:RadLabel ID="rlTranscribed" runat="server" Text=""></telerik:RadLabel>
                    </div>

                </div>
            </div>
            <br />
            <asp:Panel ID="pnlAppliedMapCredits" runat="server">
            <h2 class="section-header p-2 text-center">Applied MAP Credits</h2>
            <br />
            <div class="d-flex justify-content-center">
                <asp:SqlDataSource ID="sqlSelected" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetCPLSummaryCredits" SelectCommandType="StoredProcedure">
                    <SelectParameters>
                        <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="VeteranId" Type="Int32" />
                        <asp:SessionParameter SessionField="CollegeID" Name="CollegeId" Type="Int32" />
                        <asp:Parameter Name="Applied" DbType="Boolean" DefaultValue="true" />
                    </SelectParameters>
                </asp:SqlDataSource>
                <telerik:RadGrid ID="rgSelected" runat="server" CellSpacing="-1" DataSourceID="sqlSelected" Width="100%" AllowAutomaticUpdates="false" PageSize="50" AllowSorting="true" MasterTableView-AllowMultiColumnSorting="true" ShowFooter="false" EnableLinqExpressions="false" AllowFilteringByColumn="false" AllowMultiRowSelection="false" ClientSettings-EnableAlternatingItems="false">
                    <GroupingSettings CaseSensitive="false" />
                    <ExportSettings IgnorePaging="true" ExportOnlyData="false" FileName="Applied MAP Credits" Excel-FileExtension="xls" Excel-Format="Xlsx">
                    </ExportSettings>
                    <ClientSettings EnableAlternatingItems="false">
                        <Selecting AllowRowSelect="false" />
                    </ClientSettings>
                    <MasterTableView AutoGenerateColumns="False" DataSourceID="sqlSelected" CommandItemDisplay="None" PageSize="20" CommandItemSettings-ShowAddNewRecordButton="false" NoMasterRecordsText="No records to display" EnableNoRecordsTemplate="true" ShowHeadersWhenNoRecords="true" AllowFilteringByColumn="false" CommandItemSettings-ShowExportToExcelButton="true" AllowPaging="true" CommandItemSettings-ExportToExcelText="Export to Excel" EditFormSettings-EditColumn-Resizable="true" AlternateRowColor="false">
                        <NoRecordsTemplate>
                            <p>No records to display</p>
                        </NoRecordsTemplate>
                        <Columns>
                            <telerik:GridNumericColumn SortExpression="Units" HeaderText="Credits" DataField="Units" UniqueName="Units" AllowFiltering="False" HeaderStyle-Width="80px" HeaderStyle-Font-Bold="true" FilterControlWidth="40px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" DecimalDigits="1" DataType="System.Double" DataFormatString="{0:### ##0.0}">
                            </telerik:GridNumericColumn>
                            <telerik:GridBoundColumn SortExpression="course_type" HeaderText="Type" DataField="course_type" UniqueName="course_type" AllowFiltering="False" HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="Course" HeaderText="College Course" DataField="Course" UniqueName="Course" AllowFiltering="False" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="Criteria" HeaderText="Credit Recommendations" DataField="Criteria" UniqueName="Criteria" AllowFiltering="False" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="AceID" HeaderText="Exhibit ID" DataField="AceID" UniqueName="AceID" AllowFiltering="False" HeaderStyle-Width="130px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="VersionNumber" HeaderText="Version" DataField="VersionNumber" ItemStyle-HorizontalAlign="Center" UniqueName="VersionNumber" HeaderStyle-Font-Bold="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="Level" HeaderText="Status" DataField="Level" UniqueName="Level" HeaderStyle-Font-Bold="true">
                            </telerik:GridBoundColumn>
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
                <br />
            </div>
                </asp:Panel>
            <asp:Panel ID="pnlAppliedCreditsLabel" runat="server">
                <div class="container d-flex justify-content-end mt-2">
                    <telerik:RadLabel ID="rlAppliedCredits" CssClass="shadow p-2 mt-3 bg-light rounded" runat="server"></telerik:RadLabel>
                </div>
            </asp:Panel>

            <br />
            <br />
            <br />
            <asp:Literal ID="litHeader" runat="server" />
            <asp:Panel ID="pnlTranscriptionNote" runat="server">
                <p>
                    Note: The credits below are currently not approved for transcription. If you believe that any of these CPL credits need to be applied, please contact the CPL Counselor at your institution:
                    <telerik:RadLabel ID="rlCounselorEmail" runat="server" Text="" Font-Bold="true"></telerik:RadLabel>
                </p>
            </asp:Panel>

            <br />
            <div class="d-flex justify-content-center">
                <asp:SqlDataSource ID="sqlApprovedCredits" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetCPLSummaryCredits" SelectCommandType="StoredProcedure">
                    <SelectParameters>
                        <asp:SessionParameter SessionField="CollegeID" Name="CollegeId" Type="Int32" />
                        <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="VeteranId" Type="Int32" />
                        <asp:Parameter Name="Applied" DbType="Boolean" DefaultValue="false" />
                    </SelectParameters>
                </asp:SqlDataSource>
                <telerik:RadGrid ID="rgApprovedCredits" runat="server" CellSpacing="-1" DataSourceID="sqlApprovedCredits" Width="100%" AllowAutomaticUpdates="false" PageSize="50" AllowSorting="true" MasterTableView-AllowMultiColumnSorting="true" ShowFooter="false" EnableLinqExpressions="false" AllowFilteringByColumn="false" AllowMultiRowSelection="false" ClientSettings-EnableAlternatingItems="false">
                    <GroupingSettings CaseSensitive="false" />
                    <ExportSettings IgnorePaging="false" ExportOnlyData="false" FileName="Approved MAP Credits" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Xlsx">
                    </ExportSettings>
                    <ClientSettings AllowKeyboardNavigation="true">
                        <Scrolling AllowScroll="false" UseStaticHeaders="false" />
                        <Selecting AllowRowSelect="false" />
                    </ClientSettings>
                    <MasterTableView AutoGenerateColumns="False" DataSourceID="sqlApprovedCredits" CommandItemDisplay="None" PageSize="50" CommandItemSettings-ShowAddNewRecordButton="false" NoMasterRecordsText="No records to display" EnableNoRecordsTemplate="true" ShowHeadersWhenNoRecords="true" AllowFilteringByColumn="false" CommandItemSettings-ShowExportToExcelButton="true" AllowPaging="true" CommandItemSettings-ExportToExcelText="Export to Excel" EditFormSettings-EditColumn-Resizable="true" AlternateRowColor="false">
                        <NoRecordsTemplate>
                            <p>No records to display</p>
                        </NoRecordsTemplate>
                        <Columns>
                            <telerik:GridBoundColumn SortExpression="PotentialColleges" HeaderStyle-Width="180px" HeaderText="College" DataField="PotentialColleges" UniqueName="PotentialColleges" HeaderStyle-Font-Bold="true" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="Course_Name" HeaderStyle-Width="220px" HeaderText="Course Name" DataField="Course_Name" UniqueName="Course" HeaderStyle-Font-Bold="true" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="PotentialCredits" HeaderText="Credits" DataField="PotentialCredits" HeaderStyle-Width="120px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" UniqueName="PotentialCredits" HeaderStyle-Font-Bold="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="Criteria" HeaderText="Credit Recommendations" DataField="Criteria" UniqueName="Criteria" AllowFiltering="False" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="AceID" UniqueName="AceID" HeaderStyle-Width="180px" HeaderText="Exhibit" HeaderStyle-Font-Bold="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridNumericColumn SortExpression="Units" HeaderText="Units" DataField="Units" UniqueName="Units" AllowFiltering="False" HeaderStyle-Width="80px" HeaderStyle-Font-Bold="true" FilterControlWidth="40px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" DecimalDigits="1" DataType="System.Double" DataFormatString="{0:### ##0.0}" EmptyDataText="" ReadOnly="true" Display="false">
                            </telerik:GridNumericColumn>
                            <telerik:GridBoundColumn DataField="DNA" UniqueName="DNA" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="VersionNumber" HeaderText="Version" DataField="VersionNumber" HeaderStyle-Width="80px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" UniqueName="VersionNumber" HeaderStyle-Font-Bold="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="Level" HeaderStyle-Width="120px" HeaderText="Status" DataField="Level" UniqueName="Level" HeaderStyle-Font-Bold="true" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="Source" HeaderText="Source" DataField="Source" HeaderStyle-Width="120px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" UniqueName="Source" HeaderStyle-Font-Bold="true">
                            </telerik:GridBoundColumn>
                            
                            
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </div>
            <br />

            <br />
            <br />
            <br />

        </div>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
    <script type="text/jscript" src="https://cdn.jsdelivr.net/npm/toastify-js"></script>
    <script type="text/javascript">

        function closeModal() {
            var modalWindow = $find('<%= modalEmail.ClientID %>');
            if (modalWindow) {
                modalWindow.close();
                setTimeout(() => {
                    showSuccessToast();
                }, 2000);
            }
        }

        function closeCancelModal() {
            var modalWindow = $find('<%= modalEmail.ClientID %>');
            if (modalWindow) {
                modalWindow.close();
                setTimeout(() => {
                    showCancelToast();
                }, 2000);
            }
        }

        function showSuccessToast() {
            const duration = 5000;
            Toastify({
                node: createToast("✅", "Sent successfully"),
                duration: duration,
                gravity: "top",
                position: "right",
                className: "toast-top-success"

            }).showToast();
        }

        function showCancelToast() {
            const duration = 3000;
            Toastify({
                node: createToast("❌", "Canceled confirmation."),
                duration: duration,
                gravity: "top",
                position: "right",
                className: "toast-top-cancel"

            }).showToast();
        }

        function createToast(icon, message) {
            const container = document.createElement("div");

            const iconEl = document.createElement("span");
            iconEl.textContent = icon;
            iconEl.style.fontSize = "20px";

            const textEl = document.createElement("span");
            textEl.textContent = message;

            container.appendChild(iconEl);
            container.appendChild(textEl);
            return container;
        }

        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow) oWindow = window.radWindow;
            else if (window.frameElement && window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
            return oWindow;
        }



        function ShowModalEmail() {
            sessionStorage.setItem('CPLPlanProcessAction', 'False');
            var wnd = $find("<%= modalEmail.ClientID %>");
            wnd.show();
        }
        function closeCurrentTab() {
            const currentWindow = window.open('', '_self');
            currentWindow.close();
        }


        const emails = [];
        const maxEmails = 4;

        function handleEmailInput(input, event) {
            const addBtn = document.getElementById('btnAddEmail');
            const value = input.value.trim();
            addBtn.disabled = value === '';
            if ((event.key === 'Enter' || event.key === ';') && value !== '') {
                addEmailFromInput();
            }
        }

        function addEmailFromInput() {
            const input = document.getElementById('txtRecipients');
            const email = input.value.trim().replace(';', '');
            if (email && emails.length < maxEmails) {
                addEmailTag(email);
                input.value = '';
                document.getElementById('btnAddEmail').disabled = true;
            }
        }

        function addEmailTag(email) {
            const container = document.getElementById('emailTagsContainer');

            
            if (emails.includes(email)) return;

            const tag = document.createElement('div');
            tag.classList.add('email-tag');

            const isValid = validateEduEmail(email);
            tag.classList.add(isValid ? 'valid' : 'invalid');

            tag.innerHTML = isValid
                ? '<span class="icon"><i class="fa fa-check-circle"></i></span><span class="label"> ' + email + '</span><span class="note">valid</span><span class="remove" onclick="removeTag(this)">&times;</span>'
                : '<span class="icon"><i class="fa fa-exclamation-circle"></i></span><span class="label">' + email + '</span><span class="note">Must be .edu email <b>invalid</b></span><span class="remove" onclick="removeTag(this)">&times;</span>';

            container.appendChild(tag);
            emails.push(email);
        }

        function removeTag(span) {
            const tag = span.parentNode;
            const email = tag.querySelector('.label').textContent;
            emails.splice(emails.indexOf(email), 1);
            tag.remove();
        }

        function validateEduEmail(email) {
            const pattern = /^[^@\s]+@[^@\s]*\.edu(\.[^@\s]*)?$/i;
            return pattern.test(email);
        }

        function collectEmailsBeforeSubmit(sender, args) {
            var checkbox = document.getElementById('chkConfirm');
            if (!checkbox || !checkbox.checked) {
                alert('Please check the authorization checkbox before sending the email.');

                if (args) {
                    args.set_cancel(true);
                }
                return false;
            }

            const tags = document.querySelectorAll('#emailTagsContainer .label');
            const emails = Array.from(tags).map(tag => tag.textContent.trim());
            const txtSendEmail = $find("<%= txtSendEmail.ClientID %>");
            if (txtSendEmail) {
                txtSendEmail.set_value(emails.join(';'));
            }
            return true;
        }
    </script>
</asp:Content>
