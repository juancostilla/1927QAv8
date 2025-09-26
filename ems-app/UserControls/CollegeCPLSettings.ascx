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

    .RadInputDisabled a, .RadInputDisabled .riTextBox, .RadComboBox .rcbDisabled, .RadInput_Material .riDisabled, .RadInput_Disabled_Material, .RadComboBox .rcbEmptyMessage, .RadComboBox_Material .p-icon::before, .RadInput_Material .riEmpty, .RadInput_Empty_Material {
        color: #c1c1c1 !important;
    }

    .RadGrid .rgEditPopup {
        position: fixed !important;
        top: 50% !important;
        left: 50% !important;
        transform: translate(-50%, -50%) !important;
    }

    .custom-item-template {
        padding:10px;
    }
    .RadGrid_Metro .rgDrag {
        background-image : none !important;
    }
    .RadGrid_Metro .rgInput, .RadGrid_Metro .rgEditRow > td > [type="text"], .RadGrid_Metro .rgEditForm td > [type="text"], .RadGrid_Metro .rgBatchContainer > [type="text"], .RadGrid_Metro .rgFilterBox, .RadComboBox_Metro .rcbReadOnly {
        background-color: lightyellow !important;
    }
</style>
<div class="row">
    <div class="col-5 col-md-4" style="border-right: 1px solid #c1c1c1;">
        <div>
            <asp:HiddenField ID="hfCollegeID" runat="server" />
            <asp:HiddenField ID="hfUserID" runat="server" />
            <telerik:RadTabStrip RenderMode="Lightweight" ID="rtCollegeUI" runat="server" MultiPageID="RadMultiPage1" OnTabClick="rtCollegeUI_TabClick">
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
                            <div class="col-4">Logo (jpg, gif, png, or webp)</div>
                            <div class="col-8">
                                <telerik:RadAsyncUpload ID="RadUpload" runat="server" OnFileUploaded="RadUpload_FileUploaded"
                                    AllowedFileExtensions=".jpg,.jpeg,.png,.gif, .webp"
                                    TargetFolder="~/Common/images/college-logos" OverwriteExistingFiles="true" />
                            </div>
                            <div class="col-4">Custom URL Name</div>
                            <div class="col-8">
                                <telerik:RadTextBox ID="rtbSlug" runat="server" Width="100%" EmptyMessageStyle-ForeColor="LightGray">
                                    <ClientEvents OnKeyPress="OnKeyPress" />
                                </telerik:RadTextBox>
                            </div>
                            <div class="col-12">
                                URL :
                                <asp:HyperLink ID="hlCustomUrl" CssClass="alert alert-light" runat="server" Target="_blank"></asp:HyperLink>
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
                            <div style="display: none;">
                                <div class="col-4 d-flex align-items-center">
                                    Body Background Color
                                </div>
                                <div class="col-2">
                                    <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpBodyBackgroundColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSV">
                                    </telerik:RadColorPicker>
                                </div>
                                <div class="col-4 d-flex align-items-center">
                                    Body Font Color
                                </div>
                                <div class="col-2">
                                    <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpBodyFontColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSV">
                                    </telerik:RadColorPicker>
                                </div>
                                <div class="col-4 d-flex align-items-center">
                                    Header Background Color
                                </div>
                                <div class="col-2">
                                    <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpHeaderBackgroundColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSV">
                                    </telerik:RadColorPicker>
                                </div>
                                <div class="col-4 d-flex align-items-center">
                                    Header Font Color
                                </div>
                                <div class="col-2">
                                    <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpHeaderFontColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSV">
                                    </telerik:RadColorPicker>
                                </div>
                            </div>
                            <div class="col-12 mt-3">
                            </div>
                            <div class="col-4 d-flex align-items-center">
                                Primary Background Color
                            </div>
                            <div class="col-8">
                                <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpCompBackgroundColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSV">
                                </telerik:RadColorPicker>
                            </div>
                            <div class="col-4 d-flex align-items-center">
                                Primary Font Color
                            </div>
                            <div class="col-8">
                                <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpCompFontColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSV">
                                </telerik:RadColorPicker>
                            </div>
                            <div class="col-4">
                                Secondary Background Color
                            </div>
                            <div class="col-8">
                                <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpPanelBackgroundColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSV">
                                </telerik:RadColorPicker>
                            </div>
                            <div class="col-4">
                                Secondary Font Color
                            </div>
                            <div class="col-8">
                                <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpPanelFontColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSV">
                                </telerik:RadColorPicker>
                            </div>
                            <div style="display: none;">
                                <div class="col-4">
                                    Comp Hover Font Color
                                </div>
                                <div class="col-2">
                                    <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpCompHoverFontColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSV">
                                    </telerik:RadColorPicker>
                                </div>
                                <div class="col-4">
                                    Comp Hover Background Color
                                </div>
                                <div class="col-2">
                                    <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpCompHoverBackgroundColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSV">
                                    </telerik:RadColorPicker>
                                </div>
                                <div class="col-4 d-flex align-items-center">
                                    Table Header Background Color
                                </div>
                                <div class="col-2">
                                    <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpTableHeaderBackgroundColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSV">
                                    </telerik:RadColorPicker>
                                </div>
                                <div class="col-4 d-flex align-items-center">
                                    Table Header Font Color
                                </div>
                                <div class="col-2">
                                    <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpTableHeaderFontColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSV">
                                    </telerik:RadColorPicker>
                                </div>
                                <div class="col-4 d-flex align-items-center">
                                    Table Row Background Color
                                </div>
                                <div class="col-2">
                                    <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpTableRowBackgroundColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSV">
                                    </telerik:RadColorPicker>
                                </div>
                                <div class="col-4 d-flex align-items-center">
                                    Table Row Font Color
                                </div>
                                <div class="col-2">
                                    <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpTableRowFontColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSV">
                                    </telerik:RadColorPicker>
                                </div>
                                <div class="col-4 d-flex align-items-center">
                                    Link Color
                                </div>
                                <div class="col-2">
                                    <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpLinkColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSV">
                                    </telerik:RadColorPicker>
                                </div>
                                <div class="col-4 d-flex align-items-center">
                                    Link Hover Color
                                </div>
                                <div class="col-2">
                                    <telerik:RadColorPicker RenderMode="Lightweight" runat="server" ID="rcpLinkHoverColor" ShowIcon="true" Preset="Web216" ShowEmptyColor="true" PaletteModes="HSV">
                                    </telerik:RadColorPicker>
                                </div>
                            </div>
                        </div>
                    </telerik:RadPageView>
                    <telerik:RadPageView ID="Pageview2" runat="server">
                        <div class="row">
                            <div class="col-4">CPL Assistant Email</div>
                            <div class="col-8">
                                <telerik:RadTextBox ID="rtbEmail" runat="server" Width="100%"></telerik:RadTextBox>
                            </div>
                            <div style="display: none;">
                                <div class="col-4">Phone Number</div>
                                <div class="col-8">
                                    <telerik:RadTextBox ID="rtbPhoneNumber" runat="server" Width="100%"></telerik:RadTextBox>
                                </div>
                            </div>
                            <div class="col-4">Website</div>
                            <div class="col-8">
                                <telerik:RadTextBox ID="rtbWebsite" runat="server" Width="100%"></telerik:RadTextBox>
                            </div>
                        </div>
                        <h2 style="padding: 20px 0px;">CPL Contacts</h2>
                        <asp:SqlDataSource ID="sqlCPLContactType" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [dbo].[CPLContactType]" />
                        <asp:SqlDataSource ID="sqlCPLContacts" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT C.*, T.Description FROM [dbo].[CPLContact] C JOIN CPLContactType T ON C.ContactTypeId = T.Id WHERE C.CollegeID = @CollegeID ORDER BY C.ContactOrder" UpdateCommand="UPDATE [dbo].[CPLContact] SET [ContactTypeId] = @ContactTypeId, [ContactName] = @ContactName, [ContactEmail] = @ContactEmail, [UpdatedBy] = @UserId, [HideEmail] = @HideEmail  WHERE Id = @Id" InsertCommand="INSERT INTO [dbo].[CPLContact] ([ContactTypeId], [ContactName], [ContactEmail], [ContactOrder], [CreationDate], [CreatedBy], [CollegeID], [HideEmail]) VALUES (@ContactTypeId, @ContactName, @ContactEmail, (SELECT ISNULL(MAX([ContactOrder]),0)+1 FROM [dbo].[CPLContact] WHERE CollegeID = @CollegeID), GETDATE(), @UserID, @CollegeID, @HideEmail);" DeleteCommand="DELETE FROM [dbo].[CPLContact] WHERE Id = @Id">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeID" />
                            </SelectParameters>
                            <UpdateParameters>
                                <asp:Parameter Name="Id" Type="Int32" />
                                <asp:Parameter Name="ContactTypeId" Type="Int32" />
                                <asp:Parameter Name="ContactName" Type="String" />
                                <asp:Parameter Name="ContactEmail" Type="String" />
                                <asp:Parameter Name="ContactOrder" Type="Int32" />
                                <asp:Parameter Name="HideEmail" Type="Boolean" />
                                <asp:ControlParameter ControlID="hfUserID" PropertyName="Value" Name="UserID" Type="Int32" />
                            </UpdateParameters>
                            <InsertParameters>
                                <asp:Parameter Name="ContactTypeId" Type="Int32" />
                                <asp:Parameter Name="ContactName" Type="String" />
                                <asp:Parameter Name="ContactEmail" Type="String" />
                                <asp:Parameter Name="HideEmail" Type="Boolean" />
                                <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeID" />
                                <asp:ControlParameter ControlID="hfUserID" PropertyName="Value" Name="UserID" Type="Int32" />
                            </InsertParameters>
                            <DeleteParameters>
                                <asp:Parameter Name="Id" Type="Int32" />
                            </DeleteParameters>
                        </asp:SqlDataSource>
                        <telerik:RadGrid ID="rgCPLContacts" runat="server" DataSourceID="sqlCPLContacts" AllowAutomaticUpdates="true" AllowAutomaticDeletes="true" AllowAutomaticInserts="true" Skin="Metro" OnItemCommand="rgCPLContacts_ItemCommand" OnItemDataBound="rgCPLContacts_ItemDataBound" OnRowDrop="rgCPLContacts_RowDrop">
                            <GroupingSettings CollapseAllTooltip="Collapse all groups"></GroupingSettings>
                            <ClientSettings  AllowRowsDragDrop="true" ReorderColumnsOnClient="false">
                                <ClientEvents  />
                                <Selecting AllowRowSelect="true" />
                                <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                            </ClientSettings>
                            <MasterTableView AutoGenerateColumns="False" DataKeyNames="Id" DataSourceID="sqlCPLContacts" EditMode="PopUp" EditFormSettings-PopUpSettings-Modal="true" CommandItemDisplay="Top" ShowHeader="false" CommandItemSettings-AddNewRecordText="Add new contact">
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Id" Display="False" ReadOnly="True" UniqueName="Id">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="CollegeID" Display="False" ReadOnly="True" UniqueName="CollegeID">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Description" Display="False" ReadOnly="True" UniqueName="Description">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="ContactOrder" Display="False" ReadOnly="True" UniqueName="ContactOrder">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridTemplateColumn UniqueName="ContactTemplate">
                                        <ItemTemplate>
                                            <div class="custom-item-template">
                                                <div class="item-row">
                                                    <strong><%# Eval("Description") %></strong>
                                                </div>
                                                <div class="item-row">
                                                    <%# Eval("ContactName") %>
                                                </div>
                                                <div class="item-row">
                                                    <%# Eval("ContactEmail") %>
                                                </div>
                                            </div>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridDropDownColumn DataField="ContactTypeID" FilterControlAltText="Filter ContactTypeID column" HeaderText="CPL Contact" SortExpression="ContactTypeID" UniqueName="ContactTypeID" DataSourceID="sqlCPLContactType" ListTextField="Description" ListValueField="Id" HeaderStyle-Width="150px" AllowFiltering="false" EnableHeaderContextMenu="false" EnableEmptyListItem="true" Display="false">
                                        <ColumnValidationSettings EnableRequiredFieldValidation="true">
                                            <RequiredFieldValidator ForeColor="Red" Text="*This field is required" Display="Dynamic" />
                                        </ColumnValidationSettings>
                                    </telerik:GridDropDownColumn>
                                    <telerik:GridBoundColumn DataField="ContactName" HeaderText="Name" UniqueName="Name" Display="false">
                                        <ColumnValidationSettings EnableRequiredFieldValidation="true">
                                            <RequiredFieldValidator ForeColor="Red" Text="*This field is required" Display="Dynamic" />
                                        </ColumnValidationSettings>
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="ContactEmail" HeaderText="Email" UniqueName="Email" Display="False">
                                        <ColumnValidationSettings EnableRequiredFieldValidation="true">
                                            <RequiredFieldValidator ForeColor="Red" Text="*This field is required" Display="Static" />
                                        </ColumnValidationSettings>
                                    </telerik:GridBoundColumn>
                                    <telerik:GridCheckBoxColumn UniqueName="HideEmail" DataField="HideEmail" Display="false" HeaderText="Hide Email" DefaultInsertValue="true" >
                                    </telerik:GridCheckBoxColumn>
                                    <telerik:GridEditCommandColumn UniqueName="EditCommandColumn" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderText="Edit" HeaderStyle-Width="10%">
                                    </telerik:GridEditCommandColumn>
                                    <telerik:GridButtonColumn ButtonType="ImageButton" CommandName="Delete" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ConfirmDialogType="RadWindow" ConfirmText="Delete this contact ?" ConfirmTitle="Delete" HeaderStyle-Width="10%" HeaderText="Delete" Text="Delete" UniqueName="DeleteColumn" Visible="true">
                                        <HeaderStyle Width="10%" />
                                    </telerik:GridButtonColumn>
                                    <telerik:GridTemplateColumn HeaderText="" UniqueName="DragHandle" HeaderStyle-Width="30px">
                                        <ItemTemplate>
                                            <span style="cursor: move; font-size:24px;margin-top: -20px !important;position: absolute;">&equiv;</span>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>
                                <EditFormSettings EditColumn-ButtonType="PushButton" FormTableButtonRowStyle-CssClass="btn" CaptionFormatString="CPL Contact: {0}" CaptionDataField="Description" FormCaptionStyle-Font-Bold="true" PopUpSettings-ShowCaptionInEditForm="true" ColumnNumber="2" EditColumn-CancelText="Cancel" EditColumn-UpdateText="Save">
                                    <PopUpSettings Height="260px" Modal="True" Width="400px" ScrollBars="None" KeepInScreenBounds="true" OverflowPosition="Center" />
                                </EditFormSettings>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </telerik:RadPageView>
                    <telerik:RadPageView ID="Pageview3" runat="server">
                        <asp:SqlDataSource ID="sqlLinks" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM CollegeUILinks WHERE CollegeID = @CollegeID ORDER BY LinkOrder" UpdateCommand="UPDATE CollegeUILinks SET LinkText = @LinkText , LinkUrl = @LinkUrl, Tooltip = @Tooltip where Id = @ID" UpdateCommandType="Text" InsertCommand="INSERT INTO CollegeUILinks (CollegeID, LinkText, LinkUrl, LinkTarget, Tooltip, LinkOrder) VALUES (@CollegeID, @LinkText, @LinkUrl, '_blank', @Tooltip, (SELECT ISNULL(MAX([LinkOrder]),0)+1 FROM [dbo].[CollegeUILinks] WHERE CollegeID = @CollegeID))" InsertCommandType="Text" DeleteCommand="DELETE FROM CollegeUILinks WHERE Id = @Id">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeID" />
                            </SelectParameters>
                            <UpdateParameters>
                                <asp:Parameter Name="Id" Type="Int32" />
                                <asp:Parameter Name="LinkText" Type="String" />
                                <asp:Parameter Name="LinkUrl" Type="String" />
                                <asp:Parameter Name="Tooltip" Type="String" />
                                <asp:Parameter Name="LinkOrder" Type="Int32" />
                            </UpdateParameters>
                            <InsertParameters>
                                <asp:Parameter Name="LinkText" Type="String" />
                                <asp:Parameter Name="LinkUrl" Type="String" />
                                <asp:Parameter Name="Tooltip" Type="String" />
                                <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeID" />
                            </InsertParameters>
                            <DeleteParameters>
                                <asp:Parameter Name="Id" Type="Int32" />
                            </DeleteParameters>
                        </asp:SqlDataSource>
                        <h2 style="padding: 0px 0px 20px;">Links</h2>
                        <telerik:RadGrid ID="rgCPLLinks" runat="server" DataSourceID="sqlLinks" AllowAutomaticUpdates="true" AllowAutomaticDeletes="true" AllowAutomaticInserts="true" Skin="Metro" Width="100%" OnItemDataBound="rgCPLLinks_ItemDataBound" OnItemCommand="rgCPLLinks_ItemCommand" OnRowDrop="rgCPLLinks_RowDrop">
                            <GroupingSettings CollapseAllTooltip="Collapse all groups"></GroupingSettings>
                            <ClientSettings  AllowRowsDragDrop="true" ReorderColumnsOnClient="false">
                                <ClientEvents  />
                                <Selecting AllowRowSelect="true" />
                                <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                            </ClientSettings>
                            <MasterTableView AutoGenerateColumns="False" DataKeyNames="Id" DataSourceID="sqlLinks" EditMode="PopUp" EditFormSettings-PopUpSettings-Modal="true" CommandItemDisplay="Top" ShowHeader="false" CommandItemSettings-AddNewRecordText="Add new link">
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="ContactTemplate" HeaderStyle-Width="100px">
                                        <ItemTemplate>
                                            <div class="custom-item-template">
                                                <div class="item-row">
                                                    <strong><%# Eval("LinkText") %></strong>
                                                </div>
                                            </div>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="Id" Display="False" ReadOnly="True" UniqueName="Id">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn HeaderText="Default" DataField="Default" ReadOnly="True" UniqueName="Default" Display="False">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="LinkText" HeaderText="Link Text" UniqueName="LinkText" Display="False">
                                        <ColumnValidationSettings EnableRequiredFieldValidation="true">
                                            <RequiredFieldValidator ForeColor="Red" Text="*This field is required" Display="Dynamic" />
                                        </ColumnValidationSettings>
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="LinkUrl" HeaderText="Link Url" UniqueName="LinkUrl" Display="False">
                                        <ColumnValidationSettings EnableRequiredFieldValidation="true">
                                            <RequiredFieldValidator ForeColor="Red" Text="*This field is required" Display="Dynamic" />
                                        </ColumnValidationSettings>
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Tooltip" HeaderText="Tooltip" UniqueName="Tooltip" Display="False">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="isCCC" Display="False" ReadOnly="True" UniqueName="isCCC">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridEditCommandColumn ButtonType="ImageButton" UniqueName="EditCommandColumn" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderText="Edit" HeaderStyle-Width="10%">
                                    </telerik:GridEditCommandColumn>
                                    <telerik:GridButtonColumn ButtonType="ImageButton" CommandName="Delete" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ConfirmDialogType="RadWindow" ConfirmText="Delete this link ?" ConfirmTitle="Delete" HeaderStyle-Width="10%" HeaderText="Delete" Text="Delete" UniqueName="DeleteColumn" Visible="true">
                                        <HeaderStyle Width="10%" />
                                    </telerik:GridButtonColumn>
                                    <telerik:GridBoundColumn DataField="LinkOrder" Display="False" ReadOnly="True" UniqueName="LinkOrder" />
                                    <telerik:GridTemplateColumn HeaderText="" UniqueName="DragHandle" HeaderStyle-Width="30px">
                                        <ItemTemplate>
                                            <span style="cursor: move; font-size:24px;margin-top: -20px !important;position: absolute;">&equiv;</span>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>
                                <EditFormSettings EditColumn-ButtonType="PushButton" FormTableButtonRowStyle-CssClass="btn" CaptionFormatString="CPL Links: {0}" CaptionDataField="LinkText" FormCaptionStyle-Font-Bold="true" PopUpSettings-ShowCaptionInEditForm="true" ColumnNumber="2" EditColumn-CancelText="Cancel" EditColumn-UpdateText="Save">
                                    <PopUpSettings Height="260px" Modal="True" Width="400px" ScrollBars="None" KeepInScreenBounds="true" OverflowPosition="Center" />
                                </EditFormSettings>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </telerik:RadPageView>
                </telerik:RadMultiPage>
                </div>
            <div class="row d-flex justify-content-center">
                <telerik:RadLabel ID="rlMessage" runat="server" Text="" Visible="false" CssClass="p-4 mb-4" />
                <asp:HiddenField ID="hfFilePath" runat="server" />
                <telerik:RadButton ID="rbSaveChanges" runat="server" Width="200px" Primary="true" Text="Save Changes" OnClick="btnSave_Click" CssClass="mt-4"></telerik:RadButton>
            </div>
        </div>
    </div>
    <div class="col-7 col-md-7" style="padding-left: 10px !important;">
        <asp:Literal runat="server" ID="CustomStyles" />
        <iframe
            id="inlineFramePreview"
            title="Inline Frame Example"
            style="width: 100%; height: 900px;"
            src="#"
            runat="server"></iframe>
    </div>
</div>
<script>
    function OnKeyPress(sender, eventArgs) {
        var keyCode = eventArgs.get_keyCode();
        if (keyCode == 8 || keyCode == 46 || keyCode == 110) {
            return;
        }
        var keyChar = String.fromCharCode(keyCode);
        if (!/^[a-zA-Z-]$/.test(keyChar) || keyChar === '.') {
            eventArgs.set_cancel(true);
        }
    }
</script>
