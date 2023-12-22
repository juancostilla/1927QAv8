<%@ Page Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="StudentList.aspx.cs" Inherits="ems_app.modules.military.StudentList" %>
<%@ Register Src="~/UserControls/UploadStudents.ascx" TagPrefix="uc1" TagName="UploadStudents" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
    <style type="text/css">
        div.RadGrid .rgCommandCell a {
            float: right; /* Position the buttons on the right side */
        }
        .rgAdd {
            float: left !important;
        }

        .rotated {
            width:80px;
            margin-left: -25px;
            margin-bottom:-15px;
            padding-left: 20px;
            display: inline-block;
            vertical-align: middle;
            transform: rotate(280.0deg);
        }

        html div.RadAsyncUpload .ruButton.ruBrowse {
            color: white;
            background-color:#203864;
            font-size: 12px;
            width: 70px;
        }
        .delete-button {
            color:red !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="h2" runat="server">Student Intake</p>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:SqlDataSource ID="sqlVeteran" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
        SelectCommand="GetStudentList" SelectCommandType="StoredProcedure"  InsertCommand="INSERT INTO [dbo].[Veteran] (CampaignID,[FirstName],[LastName],[BirthDate],[Rank],[CollegeID],[ServiceID],[IsValidPDFFormat]) VALUES(@CampaignID,@FirstName,@LastName,@BirthDate,@Rank,@CollegeID,@ServiceID,@IsValidPDFFormat)"  DeleteCommand="DELETE FROM [Veteran] WHERE [ID] = @ID" CancelSelectOnNullParameter="false">
        <DeleteParameters>
            <asp:Parameter Name="ID" Type="Int32" />
        </DeleteParameters>
         <SelectParameters>
                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                <asp:SessionParameter Name="_PotentialStudent" SessionField="PotentialStudent" Type="Byte" DefaultValue ="" ConvertEmptyStringToNull="true" />
                <asp:SessionParameter Name="_CPLSearchUpload" SessionField="CPLSearchUpload" Type="Byte" DefaultValue="0"/>
                <asp:SessionParameter Name="_CreditRecommendation" SessionField="SelectedCreditRecommendation" Type="String" DefaultValue="" ConvertEmptyStringToNull="true"/>
                <asp:ControlParameter Name="_CPLType" ControlID="hfCPLType" Type="String" PropertyName="Value" DefaultValue="" ConvertEmptyStringToNull="true"/>
            </SelectParameters>
        <InsertParameters>
                <asp:Parameter Name="CampaignID" Type="Int32" />
                <asp:Parameter Name="StudentID" Type="String" />
                <asp:Parameter Name="FirstName" Type="String" />
                <asp:Parameter Name="LastName" Type="String" />
                <asp:Parameter Name="BirthDate" Type="DateTime" />
                <asp:Parameter Name="Rank" Type="String" />
                <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                <asp:Parameter Name="ServiceID" Type="Int32" ConvertEmptyStringToNull="true"/>
                <asp:Parameter Name="IsValidPDFFormat" Type="Boolean"  />
            </InsertParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="sqlServices" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select * from LookupService order by Description"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlOrigin" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select * from VeteranOrigin order by Description"></asp:SqlDataSource>
    <telerik:RadWindowManager ID="RadWindowManager11" runat="server" OnClientClose="closeRadWindow" EnableViewState="false"></telerik:RadWindowManager>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1">
        <telerik:RadNotification ID="rnStudentIntake" runat="server" Position="Center" Width="650px" Height="450px" ShowCloseButton="true" ContentScrolling="Y" Pinned="false" AutoCloseDelay="0"></telerik:RadNotification>
        <asp:HiddenField ID="hfVeteranID" runat="server" />
        <asp:HiddenField ID="hfCPLType" runat="server" Value="%" />
        <asp:HiddenField ID="hfCampaignID" runat="server" Value="30" />
        <div class="row text-center">
            <h2 class="d-block w-100"><strong>Credit For Prior Learning Student Log</strong></h2>
        </div>
        <div class="row">
            <div class="col-6" style="border: thin; border-color: lightgray; padding: 10px;">
                    <div class="row">
                        <div class="col-8">
                            <p style="font-weight:bold; margin-top:5px; font-size:small"> When Uploading CPL Documents: </p>
                                <ul style="list-style:none;padding-left:0;">
                                    <li>File size must not exceed 4MB.</li>
                                </ul>
                            <p style="font-weight:bold; margin-top:5px;"> Military CPL: </p>
                            <ul style="list-style:none;padding-left:0;">
                                <li>The Joint Services Transcript (JST) must have a summary page.</li>
                                <li>It is recommended to upload no more than five (5) JST(s) at the time.</li>
                                <li>It is recommended the file be an original PDF downloaded from <a style='color:blue' href='https://jst.doded.mil/' target='_blank'>here</a> </li>
                                <li><span style='font-weight:bold; font-style:italic;'>IMPORTANT: Imaged JSTs may display the student’s Social Security Number and Date of Birth.</span></li>
                                <li><span style='font-weight:bold; font-style:italic;'>NOTE: MAP redacts these data for original JST.pdf files, but can not do so for imaged files. Please note this for student privacy purposes.</span></li>
                            </ul>
                            <ul style="display:none;">
                                <li>Click on the "Select" button to upload Joint Services Transcript (JST) document(s). Then, click "Complete Upload".</li>
                                <li style="color:red">Notice: If the JST(s) you are attempting to load is missing a Summary section, the student(s) must be manually loaded. </li>
                                <li>To add a student manually, click "New Student". </li>
                                <li>To edit a student's information, click on the "Edit Student" icon within the table below.</li>
                            </ul>
                        </div>
<%--                         <div class="col-4">
                             <div class="d-flex justify-content-center align-items-center m-3" >
                                <telerik:RadButton ID="rbClear" runat="server" OnClick="rbClear_Click" Text="Clear Filter" Skin="Material" Width="160px" ToolTip="Click on this button to reset the student list. Clears selected credit recommendation."></telerik:RadButton>
                             </div>
                        </div>--%>
                    </div>
                    <div class="row">
                        <div class="col-9">
                            <telerik:RadAsyncUpload RenderMode="Lightweight" runat="server" ID="AsyncUpload1" Localization-Select="Upload CPL Docs"  Font-Bold="true"
                                OnClientFilesSelected="showUploadConfirm"
                                MultipleFileSelection="Automatic" Width="530px" ToolTip="Click to choose file(s). Once chosen, select Complete Upload." />
                            <p style="font-weight: bold; font-size:14px; margin-bottom:0px">Don't have CPL documentation?</p>
                            <a id="linkNewStudent" href="../military/Student.aspx?VeteranID=0" target="_blank" style="color:black; font-size: 14px; font-weight: bold; text-decoration: underline;">Manually Add Student</a>
                        </div>
                        <div class="col-3">
                                <telerik:RadLabel ID="rlPotential" runat="server" Text="Show Potential Students" Visible="false">
                                </telerik:RadLabel>
                                <telerik:RadSwitch ID="rsPotential" runat="server" AutoPostBack="true" Checked="false" OnCheckedChanged="rsShowPotential_CheckedChanged" Width="65px" Visible="false">
                                    <ToggleStates>
                                        <ToggleStateOn Text="Yes" Value="true" />
                                        <ToggleStateOff Text="No" Value="false" />
                                    </ToggleStates>
                                </telerik:RadSwitch>
                        </div>
                    </div>
                    <div id="divCompleteUpload" class="row col-md-12 complete" style="display: none;" runat="server">
                        <asp:Label ID="lblUploadDisclosure" CssClass="form-control red bold" runat="server"></asp:Label>
                        <telerik:RadButton ID="btnComple" runat="server" OnClick="btnCompleteUpload_Click" Text="Complete Upload" Skin="Material" Width="180px" Font-Bold="true" BackColor="#203864" ForeColor="White" Font-Size="15px"></telerik:RadButton>
                    </div>
            </div>
            <div class="col-6">
                <asp:SqlDataSource ID="sqlCreditRecommendations" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="spVeteransCreditRecommendationsSummary" SelectCommandType="StoredProcedure">
                    <SelectParameters>
                        <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" DbType="Int32" />
                    </SelectParameters>
                </asp:SqlDataSource>
                <ul style="list-style: none; padding-left: 0;">
                    <li>This table identifies the most common credit recommendations found in the uploaded credit for prior learning documentation.</li>
                </ul>
                <telerik:RadGrid ID="rgCreditRecommendations" runat="server" CellSpacing="-1" DataSourceID="sqlCreditRecommendations" AllowFilteringByColumn="False"  AllowSorting="True" AutoGenerateColumns="False" GroupPanelPosition="Top" Width="100%" OnItemCommand="rgCreditRecommendations_ItemCommand" ToolTip="Ordered by Count in descending order. Click on the row to filter the student list for the selected credit recommendation." Height="300px">
                    <ExportSettings ExportOnlyData="true" FileName="CreditRecommendations" IgnorePaging="true" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Biff" OpenInNewWindow="true">
                    </ExportSettings>
                    <GroupingSettings CaseSensitive="false" />
                    <ClientSettings AllowColumnsReorder="false" ReorderColumnsOnClient="false" EnableRowHoverStyle="true" EnablePostBackOnRowClick="true">
                        <Selecting AllowRowSelect="True" EnableDragToSelectRows="false"></Selecting>
                        <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" ScrollHeight="150px" />
                    </ClientSettings>
                    <MasterTableView DataSourceID="sqlCreditRecommendations" CommandItemDisplay="None" PageSize="12" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true" >
                        <CommandItemSettings ShowExportToExcelButton="true" ShowAddNewRecordButton="false" ShowRefreshButton="false" />
                        <Columns>
                            <telerik:GridBoundColumn SortExpression="CreditRecommendation" HeaderText="Most Common Credit Recommendations" DataField="CreditRecommendation" UniqueName="CreditRecommendation" AllowFiltering="false" EnableHeaderContextMenu="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridTemplateColumn SortExpression="RecordCount" DataField="RecordCount" UniqueName="RecordCount" AllowFiltering="false" HeaderStyle-Width="100px">
                                <HeaderTemplate>
                                    <div id="divAnalysis" runat="server" style="display: inline">
                                        Count
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:LinkButton ID="rbClear" OnClick="rbClear_Click" runat="server" ToolTip="Clear Selected Credit Recommendation Filter"><i class="fa fa-refresh" aria-hidden="true" style="font-size: 2em;"></i></asp:LinkButton>
                                    
                                    </div>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <%# Eval("RecordCount") %>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <%--<telerik:GridBoundColumn SortExpression="RecordCount" HeaderStyle-Width="90px" HeaderText="Count" DataField="RecordCount" UniqueName="RecordCount" AllowFiltering="false">
                            </telerik:GridBoundColumn>--%>
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>

            </div>
        </div>
        <!-- BATCH UPLOAD -->
        <div class="row" style="margin-top:20px; padding-left:15px !important;">
            <telerik:RadButton RenderMode="Lightweight" runat="server" Width="200px" ID="rbUpload" Text="Batch Student Upload" OnClick="rbUpload_Click" ToolTip="Click here to upload a .csv file listing the students to be loaded into MAP. Further instructions will follow after clicking this button."></telerik:RadButton>
        </div>
        <div class="row">
            <div ID="pnlUpload" runat="server">
                <uc1:UploadStudents runat="server" id="ucUploadStudents" OnFileUploaded="UploadStudents_FileUploaded" />
            </div>
        </div>
        <div class="row" style="display:flex;justify-content:end;">
            <telerik:RadButton RenderMode="Lightweight" runat="server" ID="rbCloseUpload" Text="Close" Width="60px" OnClick="rbCloseUpload_Click"></telerik:RadButton>
        </div>
        <br />
        <!-- BATCH UPLOAD -->
        <div class="row" style="margin-top:20px; padding-left:15px !important;">
            <telerik:RadButton RenderMode="Lightweight" Visible="false" runat="server" Width="200px" ID="rbScanJST" Text="Scan JSTs" OnClick="rbScanJST_Click" ToolTip="Scan all Veteran JSTs"></telerik:RadButton>
        </div>
        <asp:SqlDataSource ID="sqlVeteran2" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
        UpdateCommand="UPDATE Veteran SET   UpdatedBy = @UpdatedBy, UpdatedOn = getdate(), CampaignID = @CampaignID, CollegeID = @CollegeID, IsValidPDFFormat = @IsValidPDFFormat WHERE [ID] = @id">
        
        <UpdateParameters>
            <asp:Parameter Name="id" Type="Int32" />
            <asp:Parameter Name="CampaignID" Type="Int32" />
            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
            <asp:SessionParameter Name="UpdatedBy" SessionField="UserID" Type="Int32" />
            <asp:Parameter Name="IsValidPDFFormat" Type="Boolean" />
        </UpdateParameters>
        
    </asp:SqlDataSource>
        <asp:SqlDataSource ID="sqlCPLType" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT ID, CONCAT(CPLTypeDescription, ' (', CPLTypeCode, ')') AS CPLTypeDescription, CPLTypeCode FROM   dbo.CPLType where Active = 1 order by SortOrder"></asp:SqlDataSource>     
        <telerik:RadGrid ID="rgStudents" runat="server" AutoGenerateColumns="False" DataSourceID="sqlVeteran" Skin="Material" EnableHeaderContextMenu="true" AllowSorting="true"
            AllowPaging="true" PageSize="20" AllowFilteringByColumn="true" OnItemCommand="rgStudents_ItemCommand" Width="100%" AllowAutomaticDeletes="true"
            OnItemDataBound="rgStudents_ItemDataBound" ShowFooter="true" >
            <ClientSettings AllowKeyboardNavigation="true" Resizing-AllowColumnResize="true">
                <Scrolling />
                <ClientEvents OnFilterMenuShowing="FilterMenuShowing" />
            </ClientSettings>
            <GroupingSettings CaseSensitive="false" />
            <MasterTableView DataSourceID="sqlVeteran" DataKeyNames="id" EditMode="EditForms" CommandItemDisplay="Top" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Height="76px" AlternateRowColor=true AlternatingItemStyle-BackColor="#CFD8DC" CommandItemSettings-ShowAddNewRecordButton="false" CommandItemSettings-ShowRefreshButton="false">
                <CommandItemTemplate>
                    <asp:LinkButton ID="lknRefresh" runat="server" CommandName="Refresh" class="t-button t-button-icontext rgActionButton rgRefresh t-ripple-effect">
                        <span class="t-font-icon rgIcon rgRefreshIcon"></span>
                        <span class="t-text rgButtonText">Refresh</span>
                        <span class="t-ripple-container">
                            <span class="t-ripple" style="background-color: rgb(69, 90, 100); width: 222px; height: 222px; transform: translate(-50%, -50%) translate(54px, 32px);"></span>
                        </span>
                    </asp:LinkButton>
                    <%--
                    <asp:LinkButton ID="lknNew" runat="server" CommandName="NewStudent" class="t-button t-button-icontext rgActionButton rgAdd t-ripple-effect" ToolTip="Click here to manually add a student">
                        <span class="t-font-icon rgIcon rgAddIcon"></span>
                        <span class="t-text rgButtonText"><b>New Student</b></span>
                        <span class="t-ripple-container">
                            <span class="t-ripple" style="background-color: rgb(69, 90, 100); width: 276px; height: 276px; transform: translate(-50%, -50%) translate(40px, 29px);"></span>
                        </span>
                    </asp:LinkButton>
                    --%>
                </CommandItemTemplate>
                <Columns>
                    <telerik:GridTemplateColumn HeaderText="Public Upload" AllowFiltering="false" HeaderStyle-Width="50px" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="10px" ReadOnly="true" HeaderStyle-Font-Bold="true" HeaderTooltip="Students contacting your college using the public MAP Search feature will be identified with this icon.">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="btnPublicUpload" ID="btnPublicUpload" Text='<i class="fa fa-map-marker" aria-hidden="true" style="font-size: 1.5em;"></i>' Visible="false" Enabled="false"/>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="CPL Plan" AllowFiltering="false" HeaderStyle-Width="55px" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="10px" ReadOnly="true" HeaderStyle-Font-Bold="true" HeaderTooltip="View and export student's MAP CPL Summary Report.">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="ViewMilitarCredits" ID="btnViewMilitarCredits" Text='<i class="fa fa-file-text-o" aria-hidden="true" style="font-size: 1.5em;"></i>' />
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Edit" AllowFiltering="false" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="50px" ItemStyle-Width="10px" ReadOnly="true" HeaderStyle-Font-Bold="true" HeaderTooltip="Edit student.">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="btnEditStudent" ID="btnEditStudent" Text='<i class="fa-regular fa-pen-to-square" aria-hidden="true" style="font-size: 1.5em;"></i>' />
                            <%--<asp:LinkButton runat="server" ToolTip="Edit student" CommandName="btnEditStudent"  ID="btnEditStudent" Text='<i class="fa fa-pencil-square-o" aria-hidden="true"></i>' />--%>
                        </ItemTemplate> 
                    </telerik:GridTemplateColumn>

                    <telerik:GridBoundColumn DataField="id" UniqueName="id" Display="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="StudentID" UniqueName="StudentID" FilterControlWidth="75px" HeaderText="Student ID" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" Visible="true" HeaderStyle-Width="85px">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="LastName" UniqueName="LastName" HeaderStyle-Width="120px" HeaderText="Last Name" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="FirstName" UniqueName="FirstName" FilterControlWidth="70px" HeaderStyle-Width="120px" HeaderText="First Name" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="MiddleName" UniqueName="MiddleName" HeaderStyle-Width="80px" HeaderText="Middle Name" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="35px" Visible="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn HeaderStyle-Width="100px" DataField="CPLTypeStudent" HeaderText="Credit Type" UniqueName="CreditTypeColumn" FilterControlAltText="Filter CPLTypeStudent column" Visible="true" HeaderStyle-Font-Bold="true">
                       <ItemTemplate>
                         <%# Eval("CPLTypeStudent") %>
                       </ItemTemplate>
                       <FilterTemplate>
                           <telerik:RadComboBox RenderMode="Lightweight" ID="RadComboBoxCPLType" DataSourceID="sqlCPLType" DataTextField="CPLTypeDescription"
                            DataValueField="CPLTypeCode" Width="100px" AppendDataBoundItems="true" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddlCreditType_SelectedIndexChanged" ToolTip="CBE: Credit By Exam		
IC:  Industry Certification	
M:   Military				
PR:  Portfolio Review		
SA:  Standarized Assessment	" >
                            <Items>
                                <telerik:RadComboBoxItem Text="All" Value="%" />
                            </Items>
                        </telerik:RadComboBox>
                       </FilterTemplate>
                   </telerik:GridTemplateColumn>
                    <telerik:GridCheckBoxColumn UniqueName="PotentialStudent" HeaderStyle-Font-Bold="true" HeaderText="Potential Student" HeaderStyle-Width="80px" DataField="PotentialStudent" AllowSorting="true" AllowFiltering="true" CurrentFilterFunction="EqualTo" AutoPostBackOnFilter="true" HeaderTooltip="Potential Students are those that searched for credit within the public MAP Search Tool. Once a student ID is applied, 'Potential' status will be removed." Visible="false">
                    </telerik:GridCheckBoxColumn>
                    <telerik:GridNumericColumn DataField="EligibleCredits" UniqueName="EligibleCredits" HeaderText="Credit Found" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="EqualTo" HeaderStyle-HorizontalAlign="Center" DataFormatString="{0:###,##0.0}" Aggregate="Sum" DecimalDigits="1" FooterAggregateFormatString="{0:###,##0.0}" HeaderStyle-Width="120px" FilterControlWidth="40px" FooterStyle-HorizontalAlign="Center" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderTooltip="Projected Credits Attainable Based on Current Approvals.">
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn DataField="ArticulatedCredits" UniqueName="ArticulatedCredits" HeaderText="Potential Credit" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="EqualTo" Aggregate="Sum" DataFormatString="{0:###,##0.0}" DecimalDigits="1" FooterAggregateFormatString="{0:### ##0.0}" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="120px" FilterControlWidth="40px" FooterStyle-HorizontalAlign="Center" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderTooltip="Credits that have associated active or implemented articulations.">
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn DataField="AppliedCredits" UniqueName="AppliedCredits" HeaderText="Credit Granted" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="EqualTo" HeaderStyle-HorizontalAlign="Center" Aggregate="Sum" DataFormatString="{0:###,##0.0}" DecimalDigits="1" FooterAggregateFormatString="{0:### ##0.0}" HeaderStyle-Width="120px" FooterStyle-HorizontalAlign="Center" FilterControlWidth="40px" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderTooltip="Credits that have been identified as ready for transcription.">
                    </telerik:GridNumericColumn>
                    <%--<telerik:GridBoundColumn DataField="AppliedCreditsColor" UniqueName="AppliedCreditsColor" HeaderText="Applied Credits Color" HeaderStyle-Font-Bold="true" Display="false">
                    </telerik:GridBoundColumn>--%>
                    <telerik:GridBoundColumn DataField="Email" UniqueName="Email" HeaderStyle-Width="160px" HeaderText="Email" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="MobilePhone" UniqueName="MobilePhone" HeaderText="Phone" HeaderStyle-Width="110px" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                    </telerik:GridBoundColumn>
                   
                    <telerik:GridDropDownColumn DataField="ServiceID" HeaderText="Branch" UniqueName="ServiceID" HeaderStyle-Width="110px" DataSourceID="sqlServices" ListTextField="Description" ListValueField="id" HeaderStyle-Font-Bold="true">
                        <FilterTemplate>
                            <telerik:RadComboBox RenderMode="Lightweight" ID="RadComboBoxServiceID" DataSourceID="sqlServices" DataTextField="Description"
                                DataValueField="id" Width="200px" AppendDataBoundItems="true" SelectedValue='<%# ((GridItem)Container).OwnerTableView.GetColumn("ServiceID").CurrentFilterValue %>'
                                runat="server" OnClientSelectedIndexChanged="ServiceIDIndexChanged">
                                <Items>
                                    <telerik:RadComboBoxItem Text="All" />
                                </Items>
                            </telerik:RadComboBox>
                            <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">
                                <script type="text/javascript">
                                    function ServiceIDIndexChanged(sender, args) {
                                        var tableView = $find("<%# ((GridItem)Container).OwnerTableView.ClientID %>");
                                        tableView.filter("ServiceID", args.get_item().get_value(), "EqualTo");
                                    }
                                </script>
                            </telerik:RadScriptBlock>
                        </FilterTemplate>
                    </telerik:GridDropDownColumn> 
                    <telerik:GridTemplateColumn UniqueName="DocUpload" DataField="DocUpload" HeaderStyle-Width="40px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" AllowFiltering="false">
                        <HeaderTemplate>
                            <div class="rotated">
                                Uploaded
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div id="divDocUpload" runat="server">
                                <i aria-hidden="true" style="font-size: 2em;"></i>
                                <%--<i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2em;"></i>--%>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="EdPlan" DataField="EdPlan" HeaderStyle-Width="40px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" AllowFiltering="false">
                        <HeaderTemplate>
                            <div class="rotated">
                                Ed Plan
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div id="divEdPlan" runat="server">
                                <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2em;"></i>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="GlobalCR" DataField="GlobalCR" HeaderStyle-Width="40px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" AllowFiltering="false">
                        <HeaderTemplate>
                            <div class="rotated">
                                Global CR
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div id="divGlobalCR" runat="server">
                                <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2em;"></i>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="Analysis" DataField="Analysis" HeaderStyle-Width="40px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" AllowFiltering="false">
                        <HeaderTemplate>
                            <div class="rotated">
                                Analysis
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div id="divAnalysis" runat="server">
                                <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2em;"></i>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="Applied" DataField="Applied" HeaderStyle-Width="40px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" AllowFiltering="false">
                        <HeaderTemplate>
                            <div class="rotated">
                                CRs Revd
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div id="divApplied" runat="server">
                                <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2em;"></i>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="Counselor" DataField="Counselor" HeaderStyle-Width="40px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" AllowFiltering="false">
                        <HeaderTemplate>
                            <div class="rotated">
                                Counselor
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div id="divCounselor" runat="server">
                                <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2em;"></i>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="Student" DataField="Student" HeaderStyle-Width="40px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" AllowFiltering="false">
                        <HeaderTemplate>
                            <div class="rotated">
                                Student
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div id="divStudent" runat="server">
                                <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2em;"></i>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="Transcribed" DataField="Transcribed" HeaderStyle-Width="40px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center" AllowFiltering="false">
                        <HeaderTemplate>
                            <div class="rotated">
                                Transcribed
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div id="divTranscribed" runat="server">
                                <i class="fa fa-check-circle" aria-hidden="true" style="font-size: 2em;"></i>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="CreatedOn" UniqueName="CreatedOn" HeaderText="Date Added" DataType="System.DateTime" DataFormatString="{0:MM/dd/yyyy}" HeaderStyle-Font-Bold="true" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="70px" HeaderStyle-Width="120px">
                    </telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn UniqueName="TemplateColumn" HeaderStyle-Width="30px" ReadOnly="true" AllowFiltering="false">
                        <ItemTemplate>
                            <asp:LinkButton ID="lbDelete" ToolTip="Delete Student and all related information" CommandName="Delete" OnClientClick="javascript:if(!confirm('Are you sure you want to remove this student ? all uploaded documents will be deleted as well.')){return false;}" runat="server" CssClass="delete-button"><i class='fa fa-trash' style="color:red !important;"></i></asp:LinkButton>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                </Columns>
            </MasterTableView>
            <FooterStyle ForeColor="Maroon" HorizontalAlign="Right" />
        </telerik:RadGrid>
    </telerik:RadAjaxPanel>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
    <script type="text/javascript">
        //var blurred = false;
        //window.onblur = function () { blurred = true; };
        //window.onfocus = function () { blurred && (location.reload()); };
        function closeRadWindow() {
            $find("<%= RadAjaxPanel1.ClientID %>").ajaxRequest();
        }
        function showUploadConfirm() {

            $(".complete").show();
        }
    </script>
</asp:Content>
