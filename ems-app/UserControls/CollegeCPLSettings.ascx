<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CollegeCPLSettings.ascx.cs" Inherits="ems_app.UserControls.CollegeCPLSettings" %>
<style>
    .col-6 {
        display: flex;
        flex-direction: column;
        height: 100vh;
    }

    .template-header {
        height: 100px;
        display: flex;
        align-items: center;
        justify-content: space-between;
        padding: 10px;
        background-color: #f1f1f1;
    }

        .template-header h1 {
            font-size: 24px !important;
        }

    .template-header-info {
        display: flex;
        flex-direction: column;
        align-items: center;
        justify-content: end;
        height: 100%;
    }

    .template-content {
        display: flex;
        flex: 1;
        height: auto;
        padding-bottom: 20px;
    }

    .template-sidebar {
        width: 40%;
        display: flex;
        flex-direction: column;
        align-items: start;
        justify-content: space-between;
        padding: 10px;
    }

    .template-contact-info {
        width: 100%;
    }

    .template-main {
        padding: 10px;
    }

    .search-panel {
        width: 100%;
        border: none;
        padding: 10px;
        border-radius: 10px;
        margin-bottom: 10px;
    }

        .search-panel p {
            padding: 0px;
        }

        .search-panel input {
            width: 100%;
            border: none;
            padding: 10px;
        }

    .most-common-cpl-courses {
        margin-top: 15px;
        display: flex;
        flex-wrap: wrap;
        justify-content: space-between;
        gap: 10px;
    }

    .template-footer-buttons {
        display: flex;
        flex-direction: column;
        gap: 5px;
        width: 100%;
    }

    .card {
        width: calc(33.333% - 30px);
        box-shadow: 0 2px 4px rgba(0,0,0,0.1);
    }

    .btn {
        border: none !important;
    }

    .list-group-item {
        background-color: transparent;
        border: none;
    }

    #logoContainer img {
        width: 100%;
        height: auto;
        padding: 5px;
        max-width: 200px !important;
    }

    .app-title {
        font-weight: bold;
        text-transform: uppercase;
    }

    .input-icon {
        position: relative;
        display: inline-block;
        width: 100%;
    }

        .input-icon .fa-search {
            position: absolute;
            top: 0;
            bottom: 0;
            left: 10px;
            margin: auto;
            height: 14px;
            color: #ccc;
            z-index: 10;
        }

        .input-icon input[type="search"] {
            padding-left: 30px;
            width: 100%;
            box-sizing: border-box;
        }

    .highlight-effect {
        box-shadow: 0 0 20px 6px #FFCE53;
    }

    .reToolBarWrapper {
        display: block;
    }
</style>
<div class="row">
    <div class="col-4" style="border-right: 1px solid #c1c1c1;">
        <div>
            <asp:HiddenField ID="hfCollegeID" runat="server" />
            <telerik:RadTabStrip RenderMode="Lightweight" ID="rtCollegeUI" runat="server" MultiPageID="RadMultiPage1">
                <Tabs>
                    <telerik:RadTab runat="server" Text="Settings" Selected="true" />
                    <telerik:RadTab runat="server" Text="Contacts" />
                    <telerik:RadTab runat="server" Text="Links" />
                </Tabs>
            </telerik:RadTabStrip>
            <div class="p-4">
                <telerik:RadMultiPage ID="RadMultiPage1" runat="server" SelectedIndex="0" Width="100%">
                    <telerik:RadPageView ID="Pageview1" runat="server">
                        <div class="row">
                            <div class="col-4">Logo</div>
                            <div class="col-8">
                                <telerik:RadAsyncUpload ID="RadUpload" runat="server" OnFileUploaded="RadUpload_FileUploaded"
                                    AllowedFileExtensions=".jpg,.jpeg,.png,.gif"
                                    TargetFolder="~/Common/images/college-logos" OverwriteExistingFiles="true" />
                            </div>
                            <div class="col-4">Custom URL Name</div>
                            <div class="col-8">
                                <telerik:RadTextBox ID="rtbSlug" runat="server" Width="100%"></telerik:RadTextBox>
                            </div>
                            <div class="col-4 d-flex align-items-center">Hide Logo</div>
                            <div class="col-8">
                                <telerik:RadCheckBox ID="rchkHideLogo" runat="server" Text="" AutoPostBack="false"></telerik:RadCheckBox>
                            </div>
                            <div class="col-4 d-flex align-items-center">Hide College name</div>
                            <div class="col-8">
                                <telerik:RadCheckBox ID="rcbHideCollegeNme" runat="server" Text="" AutoPostBack="false"></telerik:RadCheckBox>
                            </div>
                            <div class="col-12">Website text</div>
                            <div class="col-12">
                                <telerik:RadEditor RenderMode="Lightweight" runat="server" ID="reWebsiteText" SkinID="DefaultSetOfTools" ToolbarMode="Default" NewLineMode="P" EditModes="Design" Height="200px" Width="100%" StripFormattingOptions="MsWord,Span,Css,ConvertWordLists">
                                    <Tools>
                                        <telerik:EditorToolGroup Tag="Formatting">
                                            <telerik:EditorTool Name="FontName" />
                                            <telerik:EditorTool Name="FontSize" />
                                            <telerik:EditorTool Name="Bold" />
                                            <telerik:EditorTool Name="Italic" />
                                            <telerik:EditorTool Name="Underline" />
                                            <telerik:EditorTool Name="InsertUnorderedList" />
                                            <telerik:EditorTool Name="InsertOrderedList" />
                                            <telerik:EditorTool Name="Indent" />
                                            <telerik:EditorTool Name="Outdent" />
                                        </telerik:EditorToolGroup>
                                    </Tools>
                                    <Content>
                                    </Content>
                                </telerik:RadEditor>
                            </div>
                            <div class="col-4 d-flex align-items-center">
                                Body Background Color
                                <div style="padding-left: 5px;" onmouseover="highlightElement('template-content')" onmouseout="removeHighlight('template-content')"><i class="fa fa-info-circle" aria-hidden="true"></i></div>
                            </div>
                            <div class="col-2">
                                <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpBodyBackgroundColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSB" OnClientColorChange="function(sender, eventArgs){ OnClientColorChange(sender, eventArgs, 'template-content'); }">
                                </telerik:RadColorPicker>
                            </div>
                            <div class="col-4 d-flex align-items-center">
                                Body Font Color
                            </div>
                            <div class="col-2">
                                <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpBodyFontColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSB">
                                </telerik:RadColorPicker>
                            </div>
                            <div class="col-4 d-flex align-items-center">
                                Header Background Color
                                <div style="padding-left: 5px;" onmouseover="highlightElement('template-header')" onmouseout="removeHighlight('template-header')"><i class="fa fa-info-circle" aria-hidden="true"></i></div>
                            </div>
                            <div class="col-2">
                                <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpHeaderBackgroundColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSB" OnClientColorChange="function(sender, eventArgs){ OnClientColorChange(sender, eventArgs, 'template-header'); }">
                                </telerik:RadColorPicker>
                            </div>
                            <div class="col-4 d-flex align-items-center">
                                Header Font Color
                            </div>
                            <div class="col-2">
                                <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpHeaderFontColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSB">
                                </telerik:RadColorPicker>
                            </div>
                            <div class="col-4 d-flex align-items-center">
                                Comp Background Color
                                <div style="padding-left: 5px;" onmouseover="highlightElement('component')" onmouseout="removeHighlight('component')"><i class="fa fa-info-circle" aria-hidden="true"></i></div>
                            </div>
                            <div class="col-2">
                                <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpCompBackgroundColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSB" OnClientColorChange="function(sender, eventArgs){ OnClientColorChange(sender, eventArgs, 'template-header'); }">
                                </telerik:RadColorPicker>
                            </div>
                            <div class="col-4 d-flex align-items-center">
                                Comp Font Color
                            </div>
                            <div class="col-2">
                                <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpCompFontColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSB">
                                </telerik:RadColorPicker>
                            </div>
                            <div style="display: none;">
                                <div class="col-4">
                                    Comp Hover Font Color
                                </div>
                                <div class="col-2">
                                    <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpCompHoverFontColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSB">
                                    </telerik:RadColorPicker>
                                </div>
                                <div class="col-4">
                                    Comp Hover Background Color
                                </div>
                                <div class="col-2">
                                    <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpCompHoverBackgroundColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSB">
                                    </telerik:RadColorPicker>
                                </div>
                                <div class="col-4">
                                    Panel Background Color
                                </div>
                                <div class="col-2">
                                    <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpPanelBackgroundColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSB">
                                    </telerik:RadColorPicker>
                                </div>
                                <div class="col-4">
                                    Panel Font Color
                                </div>
                                <div class="col-2">
                                    <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpPanelFontColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSB">
                                    </telerik:RadColorPicker>
                                </div>
                            </div>
                            <div class="col-4 d-flex align-items-center">
                                Table Header Background Color
                                <div style="padding-left: 5px;" onmouseover="highlightElement('table-header')" onmouseout="removeHighlight('table-header')"><i class="fa fa-info-circle" aria-hidden="true"></i></div>
                            </div>
                            <div class="col-2">
                                <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpTableHeaderBackgroundColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSB">
                                </telerik:RadColorPicker>
                            </div>
                            <div class="col-4 d-flex align-items-center">
                                Table Header Font Color
                            </div>
                            <div class="col-2">
                                <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpTableHeaderFontColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSB">
                                </telerik:RadColorPicker>
                            </div>
                            <div class="col-4 d-flex align-items-center">
                                Table Row Background Color
                <div style="padding-left: 5px;" onmouseover="highlightElement('table-row')" onmouseout="removeHighlight('table-row')"><i class="fa fa-info-circle" aria-hidden="true"></i></div>
                            </div>
                            <div class="col-2">
                                <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpTableRowBackgroundColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSB" OnClientColorChange="function(sender, eventArgs){ OnClientColorChange(sender, eventArgs, 'table th'); }">
                                </telerik:RadColorPicker>
                            </div>
                            <div class="col-4 d-flex align-items-center">
                                Table Row Font Color
                            </div>
                            <div class="col-2">
                                <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpTableRowFontColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSB" OnClientColorChange="function(sender, eventArgs){ OnClientColorChange(sender, eventArgs, 'table td'); }">
                                </telerik:RadColorPicker>
                            </div>
                            <div class="col-4 d-flex align-items-center">
                                Link Color
                <div style="padding-left: 5px;" onmouseover="highlightElement('link')" onmouseout="removeHighlight('link')"><i class="fa fa-info-circle" aria-hidden="true"></i></div>
                            </div>
                            <div class="col-2">
                                <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpLinkColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSB">
                                </telerik:RadColorPicker>
                            </div>
                            <div class="col-4 d-flex align-items-center">
                                Link Hover Color
                            </div>
                            <div class="col-2">
                                <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpLinkHoverColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSB">
                                </telerik:RadColorPicker>
                            </div>
                        </div>
                    </telerik:RadPageView>
                    <telerik:RadPageView ID="Pageview2" runat="server">
                        <div class="row">
                            <div class="col-4">Email</div>
                            <div class="col-8">
                                <telerik:RadTextBox ID="rtbEmail" runat="server" Width="100%"></telerik:RadTextBox>
                            </div>
                            <div class="col-4">Phone Number</div>
                            <div class="col-8">
                                <telerik:RadTextBox ID="rtbPhoneNumber" runat="server" Width="100%"></telerik:RadTextBox>
                            </div>
                            <div class="col-4">Website</div>
                            <div class="col-8">
                                <telerik:RadTextBox ID="rtbWebsite" runat="server" Width="100%"></telerik:RadTextBox>
                            </div>
                        </div>
                        <div style="padding:30px 0px;">
                        <h2>CPL Contacts</h2>
                        </div>
                        <asp:Repeater ID="rptContacts" runat="server" DataSourceID="sqlContacts">
                            <ItemTemplate>
                                <b><asp:Label runat="server" ID="lblContactType" Text='<%# Eval("ContactType") %>' /></b><br />
                                <asp:Label runat="server" ID="lblContactName" Text='<%# Eval("Name") %>' /><br />
                                <br />
                            </ItemTemplate>
                        </asp:Repeater>
                        <asp:SqlDataSource ID="sqlContacts" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [ViewCPLContacts] WHERE CollegeID = @CollegeID">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeID" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                    </telerik:RadPageView>
                    <telerik:RadPageView ID="Pageview3" runat="server">
                        <div class="row">
                            <asp:SqlDataSource ID="sqlLinks" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM CollegeUILinks WHERE CollegeID = @CollegeID" UpdateCommand="UPDATE CollegeUILinks SET LinkText = @LinkText , LinkUrl = @LinkUrl where Id = @ID" UpdateCommandType="Text" InsertCommand="INSERT INTO CollegeUILinks (CollegeID, LinkText, LinkUrl, LinkTarget) VALUES (@CollegeID, @LinkText, @LinkUrl, '_blank')" InsertCommandType="Text" DeleteCommand="DELETE FROM CollegeUILinks WHERE Id = @Id">
                                <SelectParameters>
                                    <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeID" />
                                </SelectParameters>
                                <UpdateParameters>
                                    <asp:Parameter Name="Id" Type="Int32" />
                                    <asp:Parameter Name="LinkText" Type="String" />
                                    <asp:Parameter Name="LinkUrl" Type="String" />
                                </UpdateParameters>
                                <InsertParameters>
                                    <asp:Parameter Name="LinkText" Type="String" />
                                    <asp:Parameter Name="LinkUrl" Type="String" />
                                    <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeID" />
                                </InsertParameters>
                                <DeleteParameters>
                                    <asp:Parameter Name="Id" Type="Int32" />
                                </DeleteParameters>
                            </asp:SqlDataSource>
                            <h2>Links</h2>
                            <telerik:RadGrid ID="rgLinks" runat="server" CellSpacing="-1" Culture="es-ES" DataSourceID="sqlLinks" Width="100%" AllowAutomaticUpdates="true" AllowAutomaticDeletes="true" AllowAutomaticInserts="true" OnItemDataBound="rgLinks_ItemDataBound">
                                <GroupingSettings CaseSensitive="false" />
                                <MasterTableView AutoGenerateColumns="False" DataKeyNames="Id" DataSourceID="sqlLinks" CommandItemDisplay="Top" EditMode="Batch" PageSize="100" CommandItemSettings-ShowAddNewRecordButton="true" NoMasterRecordsText="No records to display" EnableNoRecordsTemplate="true" ShowHeadersWhenNoRecords="true">
                                    <NoRecordsTemplate>
                                        <p>No records to display</p>
                                    </NoRecordsTemplate>
                                    <BatchEditingSettings EditType="Cell" />
                                    <Columns>
                                        <telerik:GridBoundColumn DataField="Id" UniqueName="Id" Display="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Default" UniqueName="Default" Display="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn SortExpression="LinkText" HeaderText="Link Text" DataField="LinkText" UniqueName="LinkText" AllowFiltering="false" HeaderStyle-Width="35%">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn SortExpression="LinkUrl" HeaderText="Link Url" DataField="LinkUrl" UniqueName="LinkUrl" AllowFiltering="false" HeaderStyle-Width="55%">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridButtonColumn ButtonType="ImageButton" CommandName="Delete" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ConfirmDialogType="RadWindow" ConfirmText="Delete this link ?" ConfirmTitle="Delete" HeaderStyle-Width="10%" HeaderText="Delete" Text="Delete" UniqueName="DeleteColumn">
                                            <HeaderStyle Width="10%" />
                                        </telerik:GridButtonColumn>
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </div>
                    </telerik:RadPageView>
                </telerik:RadMultiPage>
            </div>
            <div class="row d-flex justify-content-center">
                <asp:HiddenField ID="hfFilePath" runat="server" />
                <telerik:RadButton ID="rbSaveChanges" runat="server" Width="200px" Primary="true" Text="Save Changes" OnClick="btnSave_Click"></telerik:RadButton>
            </div>
        </div>
    </div>
    <div class="col-8" style="padding-left: 10px !important;">
        <asp:Literal runat="server" ID="CustomStyles" />
        <div class="template-header" runat="server">
            <div id="logoContainer">
                <img id="logo" src="" alt="" runat="server" />
            </div>
            <div class="template-header-info">
                <h1 id="CollegeName" runat="server"></h1>
                <p class="app-title">Credit for Prior Learning Program</p>
            </div>
            <div>
            </div>
        </div>
        <div class="template-content">
            <div class="template-sidebar">
                <div class="template-contact-info">
                    <ul class="list-group list-group-flush">
                        <li class="list-group-item"><i class="fa fa-globe" aria-hidden="true"></i>
                            <a href="#" class="link"><span id="ContactWebsite" runat="server"></span></a>
                        </li>
                        <li class="list-group-item"><i class="fa fa-envelope-o" aria-hidden="true"></i>
                            <a href="#" class="link"><span id="ContactEmail" runat="server"></span></a>
                        </li>
                        <li class="list-group-item" style="display:none;"><i class="fa fa-phone" aria-hidden="true"></i>
                            <a href="#" class="link"><span id="ContactPhone" runat="server"></span></a>
                        </li>
                    </ul>
                    <div class="d-grid gap-3">
                    <button class="btn btn-secondary full-width">Contact a CPL Couselor</button>
                    <button class="btn btn-secondary full-width">Upload you Joint Services Transcript</button>
                    <button class="btn btn-secondary full-width">CCCApply</button>
                    <button class="btn btn-secondary full-width">FAFSA Application</button>
                    </div>
                </div>
                <div class="template-footer-buttons">
                </div>
            </div>
            <div class="template-main">
                <div>
                    <div class="card" style="width: 100%">
                        <div class="card-header d-flex justify-content-between align-items-center">
                            <h3>Most Common CPL Industry Certifications</h3> 
                            <div class="input-icon" style="width:400px;">
                                <i class="fa fa-search" aria-hidden="true"></i>
                                <input type="search" name="search" placeholder="Search by keyword..." style="border:none;" />
                            </div>
                        </div>
                        <div class="card-body">
                            <table class="table table-bordered">
                                <thead>
                                    <tr class="table-header">
                                        <th scope="col" class="table-header">Title</th>
                                        <th scope="col" class="table-header">Students</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr class="table-row">
                                        <td>Credit By Exam San Diego City College</td>
                                        <td>1877</td>
                                    </tr>
                                    <tr class="table-row">
                                        <td>Credit By Exam at Mesa</td>
                                        <td>1569</td>
                                    </tr>
                                    <tr class="table-row">
                                        <td>Seaman</td>
                                        <td>327</td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
                <div class="card" style="width: 100%; margin-top: 10px;">
                    <div class="card-header">Most Common CPL Courses</div>
                    <div class="card-body">
                        <div class="most-common-cpl-courses">
                            <div class="card">
                                <div class="card-header">ACCT 101 : Bookkeeping</div>
                                <div class="card-body">
                                    <p>Credit : 3 Units</p>
                                    <p>CPL Offered for</p>
                                    <p>CPB Certified Public Bookkeeper</p>
                                    <p>CAP Certified Accounting Paraprofessional</p>
                                </div>
                            </div>
                            <div class="card">
                                <div class="card-header">ACCT 101 : Bookkeeping</div>
                                <div class="card-body">
                                    <p>Credit : 3 Units</p>
                                    <p>CPL Offered for</p>
                                    <p>CPB Certified Public Bookkeeper</p>
                                    <p>CAP Certified Accounting Paraprofessional</p>
                                </div>
                            </div>
                            <div class="card">
                                <div class="card-header">ACCT 101 : Bookkeeping</div>
                                <div class="card-body">
                                    <p>Credit : 3 Units</p>
                                    <p>CPL Offered for</p>
                                    <p>CPB Certified Public Bookkeeper</p>
                                    <p>CAP Certified Accounting Paraprofessional</p>
                                </div>
                            </div>
                            <div class="card">
                                <div class="card-header">ACCT 101 : Bookkeeping</div>
                                <div class="card-body">
                                    <p>Credit : 3 Units</p>
                                    <p>CPL Offered for</p>
                                    <p>CPB Certified Public Bookkeeper</p>
                                    <p>CAP Certified Accounting Paraprofessional</p>
                                </div>
                            </div>
                            <div class="card">
                                <div class="card-header">ACCT 101 : Bookkeeping</div>
                                <div class="card-body">
                                    <p>Credit : 3 Units</p>
                                    <p>CPL Offered for</p>
                                    <p>CPB Certified Public Bookkeeper</p>
                                    <p>CAP Certified Accounting Paraprofessional</p>
                                </div>
                            </div>
                            <div class="card">
                                <div class="card-header">ACCT 101 : Bookkeeping</div>
                                <div class="card-body">
                                    <p>Credit : 3 Units</p>
                                    <p>CPL Offered for</p>
                                    <p>CPB Certified Public Bookkeeper</p>
                                    <p>CAP Certified Accounting Paraprofessional</p>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>
</div>
<script>
    function OnClientColorChange(sender, eventArgs, className) {
        var newColor = sender.get_selectedColor();
        var elements = document.getElementsByClassName(className);
        for (var i = 0; i < elements.length; i++) {
            elements[i].style.backgroundColor = newColor;
        }
    }
    function highlightElement(selector) {
        if (selector == 'component') {
            var elements = document.getElementsByClassName('btn');
            for (var i = 0; i < elements.length; i++) {
                elements[i].classList.add('highlight-effect');
            }
            const element = document.querySelector('.search-panel');
            if (element) {
                element.classList.add('highlight-effect');
            } else {
                console.error('Element not found:', selector);
            }
            var elements = document.getElementsByClassName('card-header');
            for (var i = 0; i < elements.length; i++) {
                elements[i].classList.add('highlight-effect');
            }
        } else {
            var elements = document.getElementsByClassName(selector);
            for (var i = 0; i < elements.length; i++) {
                elements[i].classList.add('highlight-effect');
            }
        }
    }
    function removeHighlight(selector) {
        if (selector == 'component') {
            var elements = document.getElementsByClassName('btn');
            for (var i = 0; i < elements.length; i++) {
                elements[i].classList.remove('highlight-effect');
            }
            const element = document.querySelector('.search-panel');
            if (element) {
                element.classList.remove('highlight-effect');
            } else {
                console.error('Element not found:', selector);
            }
            var elements = document.getElementsByClassName('card-header');
            for (var i = 0; i < elements.length; i++) {
                elements[i].classList.remove('highlight-effect');
            }
        } else {
            var elements = document.getElementsByClassName(selector);
            for (var i = 0; i < elements.length; i++) {
                elements[i].classList.remove('highlight-effect');
            }
        }
    }
</script>
