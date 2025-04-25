<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UploadStudents.ascx.cs" Inherits="ems_app.UserControls.UploadStudents" %>
<style>
    .alert {
    margin-top: 5px !important;
    }
    .buttons .btn {
        line-height: 1.42857143em !important;
        font-weight: 500 !important;
        border-color: #CFD8DC;
        color: #FFF;
        background-color: #203864 !important;
        transition: all .2s ease-in-out;
        box-shadow: 0 1px 3px rgba(0,0,0,0.12), 0 1px 2px rgba(0,0,0,0.2);
    }
    html .RadUpload_Material .ruSelectWrap .ruBrowse {
        margin:0px !important;
        padding: 8px 66px !important;
        display: flex;            /* User Story 707: Center the text on the "button". */
        justify-content: center;  /* User Story 707: Center the text on the "button". */
    }
    .readonly-cell {
        pointer-events: none;
        background-color: #f0f0f0;
    }
</style>
<div style="display: flex !important; justify-content: center !important;">
    <asp:Panel runat="server" ID="pnlSuccess" CssClass="alert alert-success" style="text-align: center; font-weight: bold; font-size: 18px; width: 50%;">
            <pre style="white-space:pre-wrap; margin-top: 1em;"><asp:Label ID="lblSuccessMessage" style="text-align: center;  font-family: 'Roboto', 'Noto', sans-serif !important;" runat="server"></asp:Label></pre>
    </asp:Panel>
    <asp:Panel runat="server" ID="pnlError" CssClass="alert alert-danger" style="text-align: center; font-weight: bold; font-size: 18px;  width: 50%;"><pre style="white-space:pre-wrap"><asp:Label ID="lblErrorMessage" runat="server"></asp:Label></pre></asp:Panel>
    <asp:Panel runat="server" ID="pnlWarning" CssClass="alert alert-warning"><pre style="white-space:pre-wrap"><asp:Label ID="lblWarningMessage" runat="server"></asp:Label></pre></asp:Panel>
    <asp:Panel runat="server" ID="pnlEdit" Visible="false" CssClass="mt-2 ms-2" style="text-align: center; font-weight: bold; font-size: 18px;  width: 50%;">
        <p><b>Please make changes directly in the grid to the left and click Save Changes when done and before switching pages.</b></p>
    </asp:Panel>
</div>


<%--<asp:SqlDataSource ID="sqlCollegeProgramOfStudy" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT DISTINCT CAST([description] AS VARCHAR(100)) AS ProgramOfStudy FROM Program_IssuedForm WHERE college_id = @CollegeID AND [status] IN (0, 1) AND ([description] IS NOT NULL OR CAST([description] AS varchar(100)) <> '') ORDER BY ProgramOfStudy">--%>
<asp:SqlDataSource ID="sqlCollegeProgramOfStudy" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select CAST([description] AS VARCHAR(100)) AS ProgramOfStudy, program + ' - ' + cast(coalesce(tblLookupDegreeType.short_degree,'') as varchar(50))  + ' - ' + cast(coalesce(description,'') as varchar(50)) AS Program from Program_IssuedForm LEFT join tblLookupDegreeType ON Program_IssuedForm.degree_id = tblLookupDegreeType.degree_id where Program_IssuedForm.college_id=@CollegeId and Program_IssuedForm.status = 0 and program_id IS NOT NULL and CAST([description] AS VARCHAR(100)) <> '' order by program" >
    <SelectParameters>
        <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" DbType="Int32" />
    </SelectParameters>
</asp:SqlDataSource>

<asp:Panel runat="server" ID="pnlUpload"  CssClass="mt-2 ms-2">
    <asp:Panel runat="server" id="pnlDeleteAndReplaceWarning" Visible="false" CssClass="alert alert-warning">PLEASE NOTE: Existing data will be replaced with the uploaded data.</asp:Panel>
    <div style="text-align: center;">
        <p style="font-size: 14px; font-weight: bold;">Tips for uploading multiple students:</p>
        <p>Upload must match the sample file format and type (.csv)<br />
            To include multiple CPL Types, Learning Modes, Program Goals or Exhibit IDs, use the same field and seperate with a semicolon<br />
            To enter program of study please use the academic program control number found on COCI
        </p>
    <p style="font-size: 18px; font-weight: bold;">Sample File: <asp:HyperLink runat="server" ID="lnkSampleFile"><i class="fa fa-download" style="color:black !important;" title=" Click to download sample file"></i></asp:HyperLink></p>
    </div>
    
    <div id="divUploadContainer" style="display:flex; justify-content: center;">
        <div id="divAsyncUpload" class="float-start">
            <telerik:RadAsyncUpload RenderMode="Lightweight" runat="server" ID="rauUploadFile" MultipleFileSelection="Disabled" AllowedFileExtensions="csv" ToolTip="Select the file to upload" AutoAddFileInputs="false" OnFileUploaded="rauUploadFile_FileUploaded"   OnClientFileUploaded="OnClientFileUploadedBatchUpload">
                <Localization Select="Select File" />
                <FileFilters>
                    <telerik:FileFilter Description="CSV Files(csv)" Extensions="csv" />
                </FileFilters>
            </telerik:RadAsyncUpload>
        </div>
        <div id="divSubmitUpload" class="float-start align-bottom buttons btn" style="padding:2px;">
            <asp:Button runat="server" ID="btnSubmitUpload" Text=" Upload Student Data" OnClick="btnSubmitUpload_Click" ClientIDMode="Static" CssClass="btnHiden" Height="36px" />    
        </div>

    </div>
    <div class="row">
        <asp:Panel runat="server" ID="pnlStudentList" CssClass="col-12">
            <asp:Panel runat="server" ID="pnlStudentListError" CssClass="col-12">
                <div id="divErrorMessage" runat="server" style="font-size: 14px; font-weight: 500; color: red; margin: 5px; padding: 10px; border: solid 1px; border-color: red; border-radius: 5px">
                    <%--<i class="fa-regular fa-circle-exclamation" style="font-weight: 500; font-size: 14px;"></i>  Highlighted fields are either empty or contain invalid information. Please update accordingly and select "<i class="fa-solid fa-floppy-disk"></i>  Save changes".--%>
                </div>
            </asp:Panel>
            <telerik:RadGrid ID="rgStudentUpload" runat="server" Skin="Material" AutoGenerateColumns="false" Width="100%" OnItemDataBound="rgStudentUpload_ItemDataBound"
                 OnBatchEditCommand="rgStudentUpload_BatchEditCommand" OnDataBound="rgStudentUpload_DataBound">
                <ClientSettings AllowKeyboardNavigation="true" ClientEvents-OnKeyPress="CheckKey">
                    <ClientEvents OnBatchEditOpening="onBatchEditOpening" OnBatchEditClosed="onBatchEditClosed" />
                    <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="false" ScrollHeight="500px"/>
                </ClientSettings>
                <MasterTableView ShowFooter="false" AllowPaging="false" CommandItemDisplay="Top" CommandItemSettings-ShowAddNewRecordButton="false" CommandItemSettings-ShowRefreshButton="false" CommandItemSettings-ShowCancelChangesButton="false" GridLines="Both" AllowFilteringByColumn="false" EditMode="Batch" AlternateRowColor="true" AlternatingItemStyle-BackColor="#CFD8DC">
                    <BatchEditingSettings EditType="Cell" />
                    <Columns>
                        <telerik:GridBoundColumn UniqueName="#" DataField="#" HeaderStyle-Width="100px" ItemStyle-Width="100px" HeaderText="#" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            <ItemStyle CssClass="readonly-cell" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="LastName" DataField="LastName" HeaderStyle-Width="200px" ItemStyle-Width="200px" HeaderText="Last Name*" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">

                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="FirstName" DataField="FirstName" HeaderStyle-Width="200px" ItemStyle-Width="200px" HeaderText="First Name*" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">

                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="StudentID" DataField="StudentID" HeaderStyle-Width="200px" ItemStyle-Width="200px" HeaderText="Student ID" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">

                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Email" DataField="Email" HeaderStyle-Width="200px" ItemStyle-Width="200px" HeaderText="Email*" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">

                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Phone" DataField="Phone" HeaderStyle-Width="200px" ItemStyle-Width="200px" HeaderText="Phone" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">

                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="CPLType" DataField="CPLType" HeaderStyle-Width="200px" ItemStyle-Width="200px" HeaderText="CPL Type*" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            HeaderTooltip="
CPL Types:
Select the letter that corresponds to the CPL type(s).
M - Military
Cx - Credit by Exam
IC - Industry Certification
PR - Portfolio Review
SA - Standardized Assessment
                            
Use semicolons for multiple entries(e.g., M;Cx)">
                        
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="LearningMode" DataField="LearningMode" HeaderStyle-Width="200px" ItemStyle-Width="200px" HeaderText="Learning Mode*" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            HeaderTooltip="
Learning Modes:
Select the letter that corresponds to the learning mode(s).
A - Apprenticeship
G - State and federal government training, professional development
H - High school coursework
I - Industry training
J - Justice-involved Learning
M - Military training
N - Noncredit, community education, and contract education coursework
O - Other
P - Proprietary, non-accredited learning
S - Self-study, exam preparation, other
V - Volunteer and civic training (e.g., Conservation Corps, AmeriCorps)
                            
Use semicolons for multiple entries(e.g., H;I)">
                        
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="MilitaryBranch" DataField="MilitaryBranch" HeaderStyle-Width="200px" ItemStyle-Width="100px" HeaderText="Military Branch" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" 
                            HeaderTooltip="
MilitaryBranch:
Army
Navy
Air Force
Coast Guard
Marine Corps
Space Force
Non-Military
                            
Select one option">

                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="ProgramGoals" DataField="ProgramGoals" HeaderStyle-Width="200px" ItemStyle-Width="100px" HeaderText="Program Goals" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            HeaderTooltip="
Program Goals:
Local AA/AS,
ADT,
CSU,
UC,
Certificate,
Private,
Career Advancement,
Other
                            
Use semicolons for multiple entries(e.g., Local AA/AS;Certificate)">

                        </telerik:GridBoundColumn>
                        <telerik:GridTemplateColumn HeaderText="Program Control Number" DefaultInsertValue="" HeaderStyle-Width="200px" ItemStyle-Width="100px" UniqueName="ProgramOfStudy" DataField="ProgramOfStudy" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblProgramOfStudy" runat="server" Text='<%#Eval("ProgramOfStudy") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <telerik:RadComboBox runat="server" ID="rcbProgramOfStudy" CheckedItemsTexts="DisplayAllInInput" CheckBoxes="true" DataValueField="ProgramOfStudy" DataTextField="Program" DataSourceID="sqlCollegeProgramOfStudy">
                                </telerik:RadComboBox>
                            </EditItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridBoundColumn UniqueName="TransferDestination" DataField="TransferDestination" HeaderStyle-Width="200px" ItemStyle-Width="100px" HeaderText="Transfer Destiniation" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">

                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Notes" DataField="Notes" HeaderStyle-Width="200px" ItemStyle-Width="100px" HeaderText="Notes" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                        
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="MAPExhibitID" DataField="MAPExhibitID" HeaderStyle-Width="200px" ItemStyle-Width="100px" HeaderText="MAP Exhibit ID" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">

                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="CPLPlanYear" DataField="CPLPlanYear" HeaderStyle-Width="100px" ItemStyle-Width="100px" HeaderText="CPL Plan Year*" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                        
                        </telerik:GridBoundColumn>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </asp:Panel>
    </div>
</asp:Panel>

<script type="text/javascript">
    function enableSubmitButton_<%=this.ClientID%>(sender, args, clientId) {
        document.getElementById(clientId).disabled = false;
    }
    function OnClientFileUploadedBatchUpload(sender, args) {
        $('#btnSubmitUpload').trigger('click');
        //document.getElementById('#btnSubmitUpload').disabled = false;
    }
    function CheckKey(sender, eventArgs) {
        if (event.keyCode == 13) {
            eventArgs.set_cancel(true);
            //CancelEvent();
        }
    }
    function CancelEvent() {
        var e = window.event;

        e.cancelBubble = true;
        e.returnValue = false;
        if (e.stopPropagation) {
            e.stopPropagation();
            e.preventDefault();
        }
    }
    function onBatchEditOpening(sender, args) {
        var columnName = args.get_column().get_uniqueName();
        if (columnName === "ProgramOfStudy") {
            // Get the cell being edited
            var cell = args.get_cell();

            // Retrieve the value of the cell
            var selectedValues = args.get_value ? args.get_value().split(";") : cell.innerText.split(";");

            // Find the RadComboBox in the cell
            var rcbID = $("[id$='rcbProgramOfStudy']").attr("id");
            
            var comboBox = document.querySelector("#" + rcbID);
            if (comboBox) {
                var comboBoxControl = $find(comboBox.id); // Get the RadComboBox control
                if (comboBoxControl) {
                    // Clear previous selections
                    var checkedItems = comboBoxControl.get_checkedItems();
                    for (var i = 0; i < checkedItems.length; i++) {
                        checkedItems[i].set_checked(false);
                    }

                    // Pre-select the checkboxes
                    selectedValues.forEach(function (value) {
                        var item = comboBoxControl.findItemByValue(value.trim());
                        if (item) {
                            item.set_checked(true);
                        }

                        
                    });
                }
            }
        }
    }
    //function onBatchEditClosing(sender, args) {
    //    var columnName = args.get_column().get_uniqueName();
    //    if (columnName === "ProgramOfStudy") {
    //        var cell = args.get_cell(); // This gets the row object
    //        var row = $(cell).closest("tr")[0]; // Get the unique ID of the row

    //        // Find the RadComboBox in the cell
    //        var label = row.querySelector("[id$='lblProgramOfStudy']");

    //        if (label) {
    //            var comboBoxControl = $find(cell.querySelector("[id$='rcbProgramOfStudy']").id);
    //            if (comboBoxControl) {
    //                // Get the checked items from the RadComboBox
    //                var checkedItems = comboBoxControl.get_checkedItems();
    //                var selectedValues = checkedItems.map(item => item.get_value()).join(";");
                    
    //                // Update the Label's text
    //                label.textContent = selectedValues;
    //            }
    //        }
    //    }
    //}
    function onBatchEditClosed(sender, args) {
        var columnName = args.get_column().get_uniqueName();
        if (columnName === "ProgramOfStudy") {
            var cell = args.get_cell(); // This gets the row object
            var row = $(cell).closest("tr")[0]; // Get the unique ID of the row

            // Find the RadComboBox in the cell
            var label = row.querySelector("[id$='lblProgramOfStudy']");

            if (label) {
                var comboBoxControl = $find(cell.querySelector("[id$='rcbProgramOfStudy']").id);
                if (comboBoxControl) {
                    // Get the checked items from the RadComboBox
                    var checkedItems = comboBoxControl.get_checkedItems();
                    var selectedValues = checkedItems.map(item => item.get_value()).join(";");
                    
                    // Update the Label's text
                    label.textContent = selectedValues;
                }
            }
        }
    }
</script>