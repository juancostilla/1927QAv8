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
        .section-header, .RadTabStrip_Material .rtsSelected .rtsLink {
            margin:auto 0 !important;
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
    <div class="container text-center" style="margin-bottom:40px;">
        <h1 style="padding-bottom:10px;">MAP CPL Summary Report</h1>
        <h3 id="hCollegeName" runat="server">College: </h3>
    </div>
    <div id="section-to-print">


        <div class="container">
        <h2 class="section-header p-2 text-center">Student Information</h2>
        <div class="container student-information"  >
            <div class="container" style="margin-top:10px;">
              <div class="row">
                <div class="col-md-3">
                    <telerik:RadLabel ID="rlname" runat="server" Font-Bold="true" Text="First Name: "></telerik:RadLabel>
                </div>
                <div class="col-md-9">
                    <telerik:RadLabel ID="rlEmail" runat="server" Font-Bold="true" Text="Email: "></telerik:RadLabel>
                </div>
              </div>
              <div class="row">
                <div class="col-md-3">
                    <telerik:RadLabel ID="rlLastName" runat="server" Font-Bold="true" Text="Last Name: "></telerik:RadLabel>
                </div>
                <div class="col-md-9">
                    <telerik:RadLabel ID="rlPhone" runat="server" Font-Bold="true" Text="Phone: "></telerik:RadLabel>
                </div>
              </div>
              <div class="row">
                <div class="col-md-3">
                    <telerik:RadLabel ID="rlBranch" runat="server" Font-Bold="true" Text="Branch: "></telerik:RadLabel>
                </div>
                <div class="col-md-9">
                    <telerik:RadLabel ID="rlProgramStudy" runat="server" Font-Bold="true" Text="Program of Study: "></telerik:RadLabel>
                </div>
              </div>
              <div class="row">
                <div class="col-md-3">
                    <telerik:RadLabel ID="rlCPLType" runat="server" Font-Bold="true" Text="CPL Type: "></telerik:RadLabel>
                </div>
                <div class="col-md-9">
                    <telerik:RadLabel ID="rlCPLStatus" runat="server" Font-Bold="true" Text="CPL Status: "></telerik:RadLabel>
                </div>
              </div>
              <div class="row">
                <div class="col-md-3">
                    <telerik:RadLabel ID="rlID" runat="server" Font-Bold="true" Text="ID #: "></telerik:RadLabel>
                </div>
                <div class="col-md-9"></div>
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
            <br />
            <h2 class="section-header p-2 text-center">Applied MAP Credits</h2>
            <br />
            <div class="d-flex justify-content-center">
                <asp:SqlDataSource ID="sqlSelected" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT DISTINCT CASE WHEN s.isElective = 1 then 'Elective' else case when s.isAreaCredit = 1 then 'Area' else  'Course' end end course_type, EC.id, ec.ArticulationID, ae.AceID, ae.TeamRevd, ae.AceType as EntityType, ae.StartDate, ae.EndDate, ec.outline_id, ae.Title,  CASE WHEN EC.DefaultAreaEGlobalCreditID IS NULL THEN Concat(ae.AceID , ' ' , ae.Title) ELSE 'Military Training' END AS AceExhibit, CASE WHEN [subject] IN('CSU GE','IGETC') THEN  course_title ELSE Concat([subject] , '-' , course_number , ' ' , course_title) END Course, CASE WHEN EC.DefaultAreaEGlobalCreditID IS NULL or EC.DefaultAreaEGlobalCreditID = 0  THEN CASE WHEN C.CourseType = 1 THEN cast(u.unit as float) ELSE (SELECT TOP 1 CASE WHEN ISNUMERIC( SUBSTRING(Criteria, 1, 1) ) = 1 THEN SUBSTRING(Criteria,PATINDEX('%[0-9]%', Criteria), (CASE WHEN PATINDEX('%[^0-9]%', STUFF(Criteria, 1, (PATINDEX('%[0-9]%', Criteria) - 1), '')) = 0 THEN LEN(Criteria) ELSE (PATINDEX('%[^0-9]%', STUFF(Criteria, 1, (PATINDEX('%[0-9]%', Criteria) - 1), ''))) - 1 END ) ) ELSE 0 END FROM ArticulationCriteria WHERE ArticulationID = A.ArticulationID AND ArticulationType = A.ArticulationType ) END ELSE cast(DAGU.unit as float) END  Units, case when ec.ArticulationID <> 0 then STUFF((SELECT distinct ',' + Criteria FROM ArticulationCriteria ac join Articulation art ON ac.ArticulationID = art.ArticulationID and ac.ArticulationType =art.ArticulationType where art.AceID = a.AceID AND art.TeamRevd = a.TeamRevd AND art.outline_id = a.outline_id  FOR XML PATH('') ), 1, 1, '') else ec.criteria end  Criteria , CASE WHEN (EC.DefaultAreaEGlobalCreditID IS NULL) THEN aes.ShortDescription ELSE 'DD-214/JST' END as 'Source' , case when ec.outline_id <> 0 then STUFF((SELECT distinct ',' + Criteria FROM ArticulationCriteria ac join Articulation art ON ac.ArticulationID = art.ArticulationID and ac.ArticulationType =art.ArticulationType where art.AceID = a.AceID AND art.TeamRevd = a.TeamRevd AND art.outline_id = a.outline_id  FOR XML PATH('') ), 1, 1, '') else ec.Criteria end SelectedCriteria, EC.DefaultAreaEGlobalCreditID FROM ElegibleCredits EC LEFT OUTER JOIN Articulation as a on EC.ArticulationID = a.id  LEFT OUTER JOIN Course_IssuedForm as c on c.outline_id = EC.outline_id  LEFT OUTER JOIN tblSubjects as s on s.subject_id = c.subject_id   LEFT OUTER JOIN tblLookupUnits u on c.unit_id = u.unit_id LEFT OUTER JOIN ACEExhibit ae on EC.AceExhibitID = AE.ID left outer join ACEExhibitSource aes on ae.SourceID = aes.Id LEFT OUTER JOIN DefaultAreaEGlobalCredit DAG ON EC.DefaultAreaEGlobalCreditID = DAG.ID LEFT OUTER JOIN tblLookupUnits DAGU ON DAG.Min_Unit_id = DAGU.unit_id WHERE EC.veteranid = @VeteranID order by EC.DefaultAreaEGlobalCreditID"
                    SelectCommandType="Text">
                    <SelectParameters>
                        <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="VeteranId" Type="Int32" />
                    </SelectParameters>
                </asp:SqlDataSource>
                <telerik:RadGrid ID="rgSelected" runat="server" CellSpacing="-1" DataSourceID="sqlSelected" Width="100%" AllowAutomaticUpdates="false" PageSize="50" AllowSorting="true" MasterTableView-AllowMultiColumnSorting="true" ShowFooter="false" EnableLinqExpressions="false" AllowFilteringByColumn="false" AllowMultiRowSelection="false" OnItemDataBound="rgSelected_ItemDataBound" ShowHeader="false" ClientSettings-EnableAlternatingItems="false"  >
                    <GroupingSettings CaseSensitive="false" />
                    <ExportSettings IgnorePaging="true" ExportOnlyData="false" FileName="Applied MAP Credits" Excel-FileExtension="xls" Excel-Format="Xlsx">
                    </ExportSettings>
                    <ClientSettings EnableAlternatingItems="false">
                        <Selecting AllowRowSelect="false" />
                    </ClientSettings>
                    <MasterTableView AutoGenerateColumns="False" DataSourceID="sqlSelected" CommandItemDisplay="None" PageSize="20" CommandItemSettings-ShowAddNewRecordButton="false" NoMasterRecordsText="No records to display" EnableNoRecordsTemplate="true" ShowHeadersWhenNoRecords="true" AllowFilteringByColumn="false" CommandItemSettings-ShowExportToExcelButton="true" AllowPaging="true" CommandItemSettings-ExportToExcelText="Export to Excel" EditFormSettings-EditColumn-Resizable="true"  AlternateRowColor="false" >
                        <NoRecordsTemplate>
                            <p>No records to display</p>
                        </NoRecordsTemplate>
                        <Columns>
                            <telerik:GridBoundColumn DataField="ArticulationID" UniqueName="ArticulationID" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="id" UniqueName="id" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridNumericColumn SortExpression="Units" HeaderText="Units" DataField="Units" UniqueName="Units" AllowFiltering="False" HeaderStyle-Width="80px" HeaderStyle-Font-Bold="true" FilterControlWidth="40px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"  DecimalDigits="1"  DataType="System.Double" DataFormatString="{0:### ##0.0}">
                            </telerik:GridNumericColumn>
                            <telerik:GridBoundColumn SortExpression="Source" HeaderText="Source" DataField="Source" UniqueName="Source" AllowFiltering="False" HeaderStyle-Width="50px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="course_type" HeaderText="" DataField="course_type" UniqueName="course_type" AllowFiltering="False" HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="Course" HeaderText="College Course" DataField="Course" UniqueName="Course" AllowFiltering="False" HeaderStyle-Width="200px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="Criteria" HeaderText="Credit Recommendations" DataField="Criteria" UniqueName="Criteria" AllowFiltering="False" HeaderStyle-Width="380px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="AceExhibit" HeaderText="Exhibit" DataField="AceExhibit" UniqueName="AceExhibit" AllowFiltering="False" HeaderStyle-Width="250px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="AceID" HeaderText="Exhibit" DataField="AceID" UniqueName="AceID" AllowFiltering="False" HeaderStyle-Width="250px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="DefaultAreaEGlobalCreditID" UniqueName="DefaultAreaEGlobalCreditID" Display="false">
                            </telerik:GridBoundColumn>
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
                <br />
            </div>
            <div class="container d-flex justify-content-end mt-2">
                <telerik:RadLabel ID="rlAppliedCredits" CssClass="shadow p-2 mt-3 bg-light rounded" runat="server"></telerik:RadLabel>
            </div>
            <br />
            <br />
            <br />
            <h2 class="section-header p-2 text-center">Eligible MAP Credits</h2>
            <br />
            <div class="d-flex justify-content-center">
                <asp:SqlDataSource ID="sqlApprovedCredits" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetEligibleCredits" SelectCommandType="StoredProcedure">
                    <SelectParameters>
                        <asp:SessionParameter SessionField="CollegeID" Name="CollegeId" Type="Int32" />
                        <asp:ControlParameter ControlID="hfVeteranID" PropertyName="Value" Name="VeteranId" Type="Int32" />
                    </SelectParameters>
                </asp:SqlDataSource>
                <telerik:RadGrid ID="rgApprovedCredits" runat="server" CellSpacing="-1" DataSourceID="sqlApprovedCredits" Width="100%" AllowAutomaticUpdates="false" PageSize="50" AllowSorting="true" MasterTableView-AllowMultiColumnSorting="true" ShowFooter="false" EnableLinqExpressions="false" AllowFilteringByColumn="false" AllowMultiRowSelection="false" OnItemDataBound="rgApprovedCredits_ItemDataBound" ShowHeader="false" ClientSettings-EnableAlternatingItems="false">
                    <GroupingSettings CaseSensitive="false" />
                    <ExportSettings IgnorePaging="false" ExportOnlyData="false" FileName="Approved MAP Credits" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Xlsx">
                    </ExportSettings>
                    <ClientSettings AllowKeyboardNavigation="true">
                        <Scrolling AllowScroll="false" UseStaticHeaders="false" />
                        <Selecting AllowRowSelect="false" />
                    </ClientSettings>
                    <MasterTableView AutoGenerateColumns="False" DataSourceID="sqlApprovedCredits" CommandItemDisplay="None" PageSize="50" CommandItemSettings-ShowAddNewRecordButton="false" NoMasterRecordsText="No records to display" EnableNoRecordsTemplate="true" ShowHeadersWhenNoRecords="true" AllowFilteringByColumn="false" CommandItemSettings-ShowExportToExcelButton="true" AllowPaging="true" CommandItemSettings-ExportToExcelText="Export to Excel" EditFormSettings-EditColumn-Resizable="true"  AlternateRowColor="false" >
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
                            <telerik:GridBoundColumn DataField="AceID" UniqueName="AceID" HeaderStyle-Width="120px">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="TeamRevd" UniqueName="TeamRevd" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Title" UniqueName="Title" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ArticulationType" UniqueName="ArticulationType" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="AceExhibit" HeaderText="Exhibit" DataField="AceExhibit" UniqueName="AceExhibit" AllowFiltering="False" HeaderStyle-Width="250px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn SortExpression="Source" HeaderText="Source" DataField="Source" UniqueName="Source" AllowFiltering="False" HeaderStyle-Width="50px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridNumericColumn SortExpression="Units" HeaderText="Units" DataField="Units" UniqueName="Units" AllowFiltering="False" HeaderStyle-Width="80px" HeaderStyle-Font-Bold="true" FilterControlWidth="40px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" DecimalDigits="1" DataType="System.Double" DataFormatString="{0:### ##0.0}" EmptyDataText="" ReadOnly="true" Display="false">
                            </telerik:GridNumericColumn>
                            <telerik:GridBoundColumn SortExpression="Criteria" HeaderText="Credit Recommendations" DataField="Criteria" UniqueName="Criteria" AllowFiltering="False"  HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px">
                            </telerik:GridBoundColumn>
                            <telerik:GridTemplateColumn UniqueName="TemplateColumn" HeaderStyle-Width="80px" AllowFiltering="false" EnableHeaderContextMenu="false" Exportable="false" Display="false">
                                <ItemTemplate>
                                    <i class='fa fa-arrow-right fa-lg'></i>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridBoundColumn SortExpression="Course" HeaderText="College Course" DataField="Course" UniqueName="Course" AllowFiltering="False" HeaderStyle-Width="200px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="150px" DefaultInsertValue="" ReadOnly="true" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridNumericColumn SortExpression="Units" HeaderText="Units" DataField="Units" UniqueName="Units" AllowFiltering="False" HeaderStyle-Width="80px" HeaderStyle-Font-Bold="true" FilterControlWidth="40px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" Aggregate="Sum" DecimalDigits="1" FooterAggregateFormatString="Total :{0:### ##0.0}" DataType="System.Double" DataFormatString="{0:### ##0.0}" EmptyDataText="" ReadOnly="true" Display="false">
                            </telerik:GridNumericColumn>
                            <telerik:GridTemplateColumn UniqueName="CPLStatus">
                                <ItemTemplate>
                                  <asp:Label ID="lblCPLStatus" runat="server" Text=""></asp:Label>
                                </ItemTemplate>
                              </telerik:GridTemplateColumn>
                            <telerik:GridBoundColumn DataField="DNA" UniqueName="DNA" Display="false" >
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Elective" UniqueName="Elective" Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="CourseType" UniqueName="CourseType" Display="false">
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
    <script type="text/javascript">
        function ShowModalEmail() {
            var wnd = $find("<%= modalEmail.ClientID %>");
            wnd.show();
        }
    </script>  
</asp:Content>
