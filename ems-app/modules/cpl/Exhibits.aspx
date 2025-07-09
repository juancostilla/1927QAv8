<%@ Page Title="" Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="Exhibits.aspx.cs" Inherits="ems_app.modules.cpl.Exhibits" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
    <style>
        .buttons {
            top: 80px !important;
            padding: 5px !important;
        }

            .buttons .btn {
                line-height: 1.42857143em !important;
                font-weight: 500 !important;
                border-color: #CFD8DC;
                color: #455A64;
                background-color: #f4f7f8;
                transition: all .2s ease-in-out;
                box-shadow: 0 1px 3px rgba(0,0,0,0.12), 0 1px 2px rgba(0,0,0,0.2);
            }

        .btnHidden {
            display: none !important;
        }

        .RadComboBox_Material {
            margin: 0 !important;
        }

        .dropdownLightYellow {
            background-color: lightyellow !important;
        }

        .RadUpload_Material .ruSelectWrap .ruBrowse {
            background-color: #203864 !important;
            color: white !important;
            box-shadow: 0 1px 3px rgba(0,0,0,0.12), 0 1px 2px rgba(0,0,0,0.2) !important;
            font-weight: 500 !important;
        }

        .remove-border {
            border: none !important;
        }

        .rad-checkbox .rbText, .rad-checkbox.RadButton.rbDisabled {
            font-size: 13px !important;
            font-weight: normal !important;
            color: #455A64 !important;
            opacity: 1 !important;
        }

        .RadGrid button, .RadGrid [type="button"] {
            line-height: 1.42857143em !important;
            font-weight: 500 !important;
            border-color: #CFD8DC;
            color: #455A64;
            background-color: #f4f7f8;
            transition: all .2s ease-in-out;
            box-shadow: 0 1px 3px rgba(0,0,0,0.12), 0 1px 2px rgba(0,0,0,0.2);
            border: none;
            padding: 5px;
            text-transform: uppercase;
        }

        .reToolBarWrapper {
            display: block !important;
        }
        .RadNotification .rnContentWrapper {
            overflow: auto !important;
        }
        .badge {
            font-weight: normal !important;
            font-size: 13px;
        }
        .grid-badge {
          display: inline-block;
          font-size: 13px;
          font-weight: normal;
          padding: 3px 6px;
          border: 2px solid transparent;
          min-width: 10px;
          line-height: 1;
          color: #000;
          text-align: center;
          white-space: nowrap;
          vertical-align: middle;
          border-radius: 4px;
          width:90px;
        }
        .grid-badge.grid-badge-success {
          background-color: #02980a
        }
        .grid-badge.grid-badge-warning {
          background-color: #ffd304
        }
        .grid-badge.grid-badge-danger {
          background-color: #ce0202
        }
        .grid-badge.grid-badge-outlined {
          background-color: transparent
        }
        .grid-badge.grid-badge-outlined.grid-badge-success {
          border-color: #02980a;
          /*color: #1b7100;*/
        }
        .grid-badge.grid-badge-outlined.grid-badge-warning {
          border-color: #ffd304;
          /*color: #c69601;*/
        }
        .grid-badge.grid-badge-outlined.grid-badge-danger {
          border-color: #ce0202;
          /*color: #910000;*/
        }
        .RadDropDownList .rddlEmptyMessage, .RadDropDownList .rddlDefaultMessage {
         font-style: normal !important; 
         filter: alpha(opacity = 100);
         opacity:unset; 
}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="h2">Credit for Prior Learning (CPL) Exhibits</p>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
    <telerik:RadWindowManager ID="RadWindowManager1" runat="server" OnClientClose="closeRadWindow">
        <Windows>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalConfirm" runat="server" Title="" Width="550px" Height="300px" Behaviors="None" Modal="true" VisibleStatusbar="false" OnPreRender="modalConfirm_PreRender">
                <ContentTemplate>
                    <div class="row">
                        <div class="col text-center m-4">
                            <h4> <label id="lblMessage" runat="server"/> </h4>
                        </div>
                    </div>
                    <div class="container d-flex justify-content-center gap-2" style="display:flex; justify-content:center; gap:10px; margin-top:20px;">
                        <telerik:RadButton ID="btnConfirm" runat="server"  Primary="true" OnClick="btnConfirm_Click" Text="Yes" ToolTip=""></telerik:RadButton>
                        <telerik:RadButton ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancelConfirm_Click"></telerik:RadButton>
                    </div>                    
                </ContentTemplate>
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="rw_customConfirm" Modal="true" Behaviors="Close, Move" VisibleStatusbar="false"
                Width="500px" Height="300px" runat="server" Title="Edit Exhibit">
                <ContentTemplate>
                    <div class="rwDialogPopup radconfirm">
                        <div class="rwDialogText text-center">
                            <p>This MAP ID you want to update already exists, Do you want to Create a New Version or make a Revision ?</p>
                        </div>
                        <div style="margin-top: 10px;" class="text-center">
                            <telerik:RadButton RenderMode="Lightweight" runat="server" ID="rbConfirmNewVersion_OK" Text="Create a New Version" OnClick="rbConfirmNewVersion_OK_Click">
                            </telerik:RadButton>
                            <telerik:RadButton RenderMode="Lightweight" runat="server" ID="rbConfirmRevision_OK" Text="Create a Revision" OnClick="rbConfirmRevision_OK_Click">
                            </telerik:RadButton>
                            <telerik:RadLinkButton RenderMode="Lightweight" runat="server" ID="rbViewExhibit" Text="View" Target="_blank" OnClientClicked="OnClientClicked">
                            </telerik:RadLinkButton>
                        </div>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="modalWorkflow" runat="server" Title="Workflow Actions" Width="700px" Height="250px" Behaviors="Close" Modal="true" VisibleStatusbar="false">
                <ContentTemplate>
                    <div class="row">
                        <div class="col text-center m-4">
                            <h4>Please select an action to take on this credit recommendation</h4>
                        </div>
                    </div>
                    <div class="container d-flex justify-content-center gap-2">
                        <telerik:RadButton ID="btnArticulate" runat="server" CommandArgument="Articulate" Primary="true" OnClick="btnArticulateWorkflow_Click" Text="Request to Articulate" ToolTip="This will begin the articulation at the workflow stage of your choice"></telerik:RadButton>
                        <telerik:RadButton ID="btnOverride" runat="server" CommandArgument="Override" Primary="true" OnClick="btnArticulateWorkflow_Click" Text="Override Approval Process" ToolTip="Send articulation to implementation stage. Use this action if this CPL has already been approved at your school"></telerik:RadButton>
                        <telerik:RadButton ID="btnNoAction" runat="server" CommandArgument="NoAction" OnClick="btnArticulateWorkflow_Click" Text="Review Later" ToolTip="Credit recommendation will be saved. This credit recommendation can be articulated later."></telerik:RadButton>
                    </div>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>
    <telerik:RadWindowManager runat="server" ID="RadWindowManager2">
        <Windows>
            <telerik:RadWindow ID="rwArticulationPresubmission" runat="server" Modal="true" Width="800px" Height="650px" Behaviors="Move, Resize, Close" KeepInScreenBounds="true" VisibleStatusbar="false" Title="Pre-submission Validation" OnClientClose="showModalRequest"/>
        </Windows>
    </telerik:RadWindowManager>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1">
        <%--<p class="alert alert-warning mt-3" style="text-align: center; font-weight: bold">*** Beta Release ***</p>--%>
        <div id="readOnlyBanner" runat="server" visible="false" class="alert alert-info" style="margin: 10px 0; padding: 10px; background-color: #d1ecf1; border: 1px solid #bee5eb; color: #0c5460; border-radius: 4px;">
            <i class="fa fa-info-circle"></i> <strong>View Only Mode:</strong> You have read-only access to this module. You can view exhibits but cannot create or modify them.
        </div>
        <asp:HiddenField ID="hfCollegeID" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfExhibitCollegeID" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfAceID" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfExhibitID" runat="server" ClientIDMode="Static" Value="9999999" />
        <asp:HiddenField ID="hfUserID" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfOutlineID" runat="server" />
        <asp:HiddenField ID="hfCriteria" runat="server" />
        <asp:HiddenField ID="hfCriteriaID" runat="server" />
        <asp:HiddenField ID="hfTeamRevd" runat="server" />
        <asp:HiddenField ID="hfTitle" runat="server" />
        <asp:HiddenField ID="hfAceType" runat="server" />
        <asp:HiddenField ID="hfSourceID" runat="server" />
        <asp:HiddenField ID="hfWorkflow" runat="server" />
        <asp:HiddenField ID="hfSubWorkflow" runat="server" />
        <div class="align-items-center">
            <div class="flex-fill text-center">
                <p style="margin-top: 20px; background-color: red; padding: 15px; color:white;">
                    WARNING: All exhibit information will be visible in various public views. Before adding information, verify that your data is free from Personal identifiable information (PII), confidential, or sensitive content.
                </p>
            </div>
        </div>
        
        <div class="row">
            <div class="container d-flex justify-content-between align-items-center">
                <div class="flex-fill text-center">
                    <p style="margin-top: 10px; color:red;">
                        WARNING: All exhibit information will be visible in various public views. Before adding information, verify that your data is free from Personal identifiable information (PII), confidential, or sensitive content.
                    </p>
                </div>
            </div>
            <div class="container d-flex justify-content-end">
                <div class="bg-white buttons p-3">
                        <telerik:RadButton ID="rbUpdate" runat="server" Text="Save" ToolTip="Click here to save/update Exhibit" Width="80px" Primary="true" CausesValidation="true" ValidationGroup="ExhibitValidation" OnClick="rbUpdate_Click" AutoPostBack="true">
                        </telerik:RadButton>
                    &nbsp;
                    <asp:LinkButton runat="server" class="btn btn-secondary" ToolTip="Print" ID="btnPrintExhibit" Width="80px" Height="35px" Text='PRINT' />&nbsp;
                    &nbsp;
                    <asp:LinkButton runat="server" class="btn btn-light" ToolTip="Close" ID="btnClose" OnClientClick="closeCurrentTab();" Width="80px" Height="35px" Text='CLOSE' />&nbsp;
                </div>
            </div>
            <div class="container">
                <div class="row" style="border-bottom: 1px solid #ccc;">
                    <div class="col-4 d-flex">
                        <telerik:RadLabel ID="rlArticulatedAt" runat="server" Text="Articulated at:" Font-Size="Small" Font-Bold="false" Width="120px"></telerik:RadLabel>
                        <telerik:RadTextBox Enabled="false" ID="rtArticulatedAt" CssClass="mb-3 remove-border" runat="server" Width="100%" ClientIDMode="Static"></telerik:RadTextBox>
                    </div>
                    <div class="col-5" style="display: flex; justify-content: end;">
                        <telerik:RadLabel ID="RadLabel14" runat="server" Text="Collaborative:" ToolTip="If the exhibit was developed through collaboration of subject matter experts from diverse institutions, please check all that apply and add notes to clarify as needed." Font-Size="Small" Font-Bold="false" Width="110px"></telerik:RadLabel>
                    <%--</div>
                    <div class="col-3 d-flex align-content-center">--%>
                        <asp:SqlDataSource ID="sqlCollaborative" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [CPLCollaborative] ORDER BY SortOrder"></asp:SqlDataSource>
                        <telerik:RadComboBox ID="rcbCollaborative" DataSourceID="sqlCollaborative" DataTextField="Description" DataValueField="ID" runat="server" Width="200px" CheckBoxes="true" ToolTip="If the exhibit was developed through collaboration of subject matter experts from diverse institutions, please check all that apply and add notes to clarify as needed.">
                        </telerik:RadComboBox>
                        <telerik:RadTextBox ID="rtCollaborativeNotes" CssClass="mb-3" EmptyMessage="Collaborative Notes" runat="server" Width="300px" ClientIDMode="Static" ToolTip="Collaborative Notes" Height="36px"></telerik:RadTextBox>
                    </div>
                    <div class="col-2" style="display:flex; align-items:center; justify-content: center; gap:5px; display:none;">
                        <telerik:RadLabel ID="RadLabel18" ToolTip="If the exhibit is made public, other schools can view/adopt." runat="server" Text="Public" Font-Size="Small" Font-Bold="false"></telerik:RadLabel>
                        <telerik:RadSwitch ID="rsIsPrivate" runat="server" AutoPostBack="false" Checked="false" Width="45px">
                            <ToggleStates>
                                <ToggleStateOn Text="" Value="true" />
                                <ToggleStateOff Text="" Value="false" />
                            </ToggleStates>
                        </telerik:RadSwitch>
                        <div style="display:block; margin-left:20px;">
                          <telerik:RadLabel ID="RadLabel19" ToolTip="If the exhibit is made private, only your school can view/use this exhibit." runat="server" Text="Private" Font-Size="Small" Font-Bold="false"></telerik:RadLabel>                          
                        </div>
                    </div>
                    <div class="col-1" style="display: flex; justify-content: end;">
                        <telerik:RadLabel ID="rlOriginInstitution" runat="server" Text="Exhibit Originator:" Font-Size="Small" Font-Bold="false"></telerik:RadLabel>
                    </div>
                    <div class="col-2">
                        <telerik:RadTextBox ID="rtOrigin" Enabled="false" CssClass="mb-3 remove-border" runat="server" Width="100%" ClientIDMode="Static"></telerik:RadTextBox>
                    </div>
                </div>
                <div class="row" style="margin-top: 10px !important;">
                    <div class="col-4 col-lg-4 d-flex">
                        <telerik:RadLabel ID="RadLabel7" runat="server" Text="Source : " Font-Size="Small" Font-Bold="false" Width="110px"></telerik:RadLabel>
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rcbSourceCode" ErrorMessage="*" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                        <asp:SqlDataSource ID="sqlSource" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM ACEExhibitSource where CPLSource = 1 ORDER BY id"></asp:SqlDataSource>
                        <telerik:RadComboBox ID="rcbSourceCode" DataSourceID="sqlSource" CssClass="mb-3" DataTextField="SourceName" DataValueField="id" runat="server" Width="100%" DefaultMessage="" DropDownAutoWidth="Enabled" AppendDataBoundItems="true" EmptyMessage="Select a Exhibit Source">
                            <Items>
                                <telerik:RadComboBoxItem Text="" Value="" />
                            </Items>
                        </telerik:RadComboBox>
                    </div>
                    <div class="col-4 col-lg-1">
                        <div style="display: flex; justify-content: end;">
                            <telerik:RadLabel ID="RadLabel1" runat="server" Text="Type : " Font-Size="Small" Font-Bold="false"></telerik:RadLabel>
                        </div>
                    </div>
                    <div class="col-2 col-lg-2">
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rcbCPLType" ErrorMessage="<i class='fa fa-times-circle' title='Select a CPL Type' aria-hidden='true'></i>" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                        <asp:SqlDataSource ID="sqlCPLType" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT ID, CONCAT(CPLTypeDescription, ' (', CPLTypeCode, ')')  AS CPLTypeDescription, CreatedBy, CreatedOn, Active, SortOrder, CPLTypeCode FROM [CPLType] WHERE Active = 1 ORDER BY SortOrder"></asp:SqlDataSource>
                        <telerik:RadComboBox ID="rcbCPLType" DataSourceID="sqlCPLType" CssClass="mb-3" DataTextField="CPLTypeDescription" DataValueField="id" runat="server" Width="100%" DefaultMessage="" DropDownAutoWidth="Enabled" AppendDataBoundItems="true" EmptyMessage="Select a CPL Type" AutoPostBack="true" OnSelectedIndexChanged="ExhibitID_SelectedIndexChanged">
                            <Items>
                                <telerik:RadComboBoxItem Text="" Value="" />
                            </Items>
                        </telerik:RadComboBox>
                    </div>
                    <div class="col-3 col-lg-1" style="display: flex; justify-content: end;">
                        <telerik:RadLabel ID="RadLabel2" runat="server" Text="Learning Mode : " Font-Size="Small" Font-Bold="false"></telerik:RadLabel>
                    </div>
                    <div class="col-4 col-lg-2">
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rcbModelLearning" ErrorMessage="<i class='fa fa-times-circle' title='Select a Model of Learning' aria-hidden='true'></i>" Font-Bold="true" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                        <asp:SqlDataSource ID="sqlModelLearning" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [CPLModeofLearning] WHERE Active = 1 ORDER BY SortOrder"></asp:SqlDataSource>
                        <telerik:RadComboBox ID="rcbModelLearning" DataSourceID="sqlModelLearning" CssClass="mb-3" DataTextField="CPLModeofLearningDescription" DataValueField="id" runat="server" Width="100%" DefaultMessage="" DropDownAutoWidth="Enabled" AppendDataBoundItems="true" EmptyMessage="Select a Model of Learning" AutoPostBack="true" OnSelectedIndexChanged="ExhibitID_SelectedIndexChanged">
                            <Items>
                                <telerik:RadComboBoxItem Text="" Value="" />
                            </Items>
                        </telerik:RadComboBox>
                    </div>
                    <div class="col-4 col-lg-2" style="display: flex; justify-content: end;">
                        <div id="divCPLStatus" runat="server">
                            <telerik:RadLabel ID="RadLabel17" runat="server" Text="Status : " Width="70px" Font-Size="Small" Font-Bold="false"></telerik:RadLabel>
                            <asp:SqlDataSource ID="sqlStatus" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM ViewExhibitStatus WHERE Active = 1 ORDER BY SortOrder"></asp:SqlDataSource>
                            <telerik:RadComboBox ID="rcbStatus" DataSourceID="sqlStatus" CssClass="mb-3" DataTextField="Description" DataValueField="Status" runat="server" Width="150px" DefaultMessage="" DropDownAutoWidth="Enabled" AppendDataBoundItems="true" EmptyMessage="Select a Status">
                                <Items>
                                    <telerik:RadComboBoxItem Text="" Value="" />
                                </Items>
                            </telerik:RadComboBox>
                        </div>
                    </div>
                </div>
                 <div id="divHideBtnUniformTitle" hidden="hidden">
                   <asp:Button ID="btnHideOnChange" runat="server" Text="" onclick="rtUniformTitle_TextChanged"/>
                </div>
                <div class="row">
                    <div class="col-12 d-flex align-items-center">
                        <telerik:RadLabel ID="RadLabel5" runat="server" Text="Exhibit Title : " Font-Size="Small" Font-Bold="false" Width="100px"></telerik:RadLabel>
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rtUniformTitle" ErrorMessage="<i class='fa fa-times-circle' title='Please enter exhibit title here; the initials of the  first four words will be used to construct the Exhibit ID' aria-hidden='true'></i>" Display="Dynamic" ValidationGroup="ExhibitValidation" EnableClientScript="true" />
                        <telerik:RadTextBox ID="rtUniformTitle" LabelWidth="100px"  runat="server" Width="100%" ClientIDMode="Static" ToolTip="The initials of the  first four words will be used to construct the Exhibit ID" AutoPostBack="true" OnTextChanged="rtUniformTitle_TextChanged" EmptyMessage="Please enter exhibit title here; the initials of the  first four words will be used to construct the Exhibit ID" EmptyMessageStyle-Font-Italic="true" CausesValidation="true" ValidationGroup="ExhibitValidation"></telerik:RadTextBox>
                    </div>
                </div>
                <div class="row" style="display: flex;">
                    <div class="col-4 col-lg-3">
                        <telerik:RadLabel ID="RadLabel10" runat="server" Width="90px" Font-Size="Small" Font-Bold="false" Text="Review Date : "></telerik:RadLabel>
                        <telerik:RadDatePicker ID="rtbTeamRevd" runat="server" Width="145px" Font-Size="Small" Font-Bold="false"></telerik:RadDatePicker>
                    </div>
                    <div class="col-4 col-lg-3">
                        <telerik:RadLabel ID="RadLabel11" runat="server" Font-Size="Small" Font-Bold="false" Text=" Start Date : "></telerik:RadLabel>
                        <telerik:RadDatePicker ID="rtStartDate" runat="server" Width="145px" Font-Size="Small" Font-Bold="false"></telerik:RadDatePicker>
                    </div>
                    <div class="col-4 col-lg-3">
                        <telerik:RadLabel ID="RadLabel12" runat="server" Font-Size="Small" Font-Bold="false" Text="End Date : "></telerik:RadLabel>
                        <telerik:RadDatePicker ID="rtEndDate" runat="server" Width="145px" Font-Size="Small" Font-Bold="false"></telerik:RadDatePicker>
                    </div> 
                </div>
                <div class="row" style="display: flex;">
                    <div class="col-3 col-lg-3">
                        <telerik:RadLabel ID="RadLabel3" runat="server" Font-Size="Small" Font-Bold="false" Text="Estimated Hours : "></telerik:RadLabel>
                        <telerik:RadNumericTextBox ID="rtEstimatedHours" runat="server" Width="70px" ClientIDMode="Static" ></telerik:RadNumericTextBox>
                    </div>
                    <div class="col-2 col-lg-3">
                        <telerik:RadLabel ID="RadLabel4" runat="server" Font-Size="Small" Font-Bold="false" Text="Version : "></telerik:RadLabel>
                        <telerik:RadTextBox ID="rtVersion" Enabled="false" runat="server" Width="70px" ClientIDMode="Static"></telerik:RadTextBox>
                    </div>
                    <div class="col-3 col-lg-2">
                        <telerik:RadLabel ID="RadLabel8" runat="server" Font-Size="Small" Font-Bold="false" Text="Revision : "></telerik:RadLabel>
                        <telerik:RadTextBox ID="rtRevision" Enabled="false" runat="server" Width="70px" ClientIDMode="Static"></telerik:RadTextBox>
                    </div>
                    <div class="col-4 col-lg-4">
                        <telerik:RadLabel ID="rlAceID" runat="server" Font-Size="Medium" Font-Bold="false" Text="<i class='fa fa-question-circle'></i>"></telerik:RadLabel>
                        <telerik:RadLabel ID="RadLabel9" runat="server" Font-Size="Small" Font-Bold="true" Text="Exhibit ID : "></telerik:RadLabel>
                        <telerik:RadLabel ID="rlExhibitID" runat="server" Font-Size="Small" Text=""></telerik:RadLabel>
                        <telerik:RadTextBox ID="rtAceID" Font-Bold="true" Enabled="false" runat="server" Width="170px" ClientIDMode="Static"></telerik:RadTextBox>
                        <telerik:RadToolTip ID="RadToolTip1" TargetControlID="rlAceID" runat="server" Text="Source - Type - Learning Mode Code - Uniform Title Code - Version - Revision" Width="310px"></telerik:RadToolTip>
                    </div>
                </div>
                <div class="col-12 d-flex">
                    <telerik:RadLabel ID="RadLabel6" runat="server" Text="Notes : " Font-Size="Small" Font-Bold="false" Width="100px"></telerik:RadLabel>
                    <telerik:RadTextBox ID="rtbNotes" LabelWidth="100px" CssClass="mb-3" runat="server" Width="100%" ClientIDMode="Static" BackColor="LightYellow"></telerik:RadTextBox>
                </div>
                <div class="col-8 d-flex">
                    <telerik:RadLabel ID="RadLabel15" runat="server" Text="Reviewed By : " Font-Size="Small" Font-Bold="false" Width="100px"></telerik:RadLabel>
                    <telerik:RadTextBox ID="rtbRevisedBy" LabelWidth="100px" CssClass="mb-3" runat="server" Width="100%" ClientIDMode="Static" BackColor="LightYellow"></telerik:RadTextBox>
                </div>
                <div class="col-1" style="display: flex;">
                    <telerik:RadLabel ID="RadLabel16" runat="server" Text="Last Updated by : " Font-Size="Small" Font-Bold="false"></telerik:RadLabel>
                </div>
                <div class="col-3 d-flex">
                    <telerik:RadTextBox ID="rtbLastUpdated" CssClass="mb-3" runat="server" Width="100%" ClientIDMode="Static" Enabled="false"></telerik:RadTextBox>
                </div>
            </div>
            <telerik:RadNotification RenderMode="Lightweight" ID="rnMessage" runat="server" Text="" Position="Center" AutoCloseDelay="0" Width="400" Height="210" Title="Notification" EnableRoundedCorners="false">
                <ContentTemplate>
                    <asp:Literal ID="rnLiteral" runat="server"></asp:Literal>
                </ContentTemplate>
            </telerik:RadNotification>
            <div class="container mb-3 mt-3">
                <div id="pnlExhibit" runat="server">

                    <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbCreditRecommendations" Width="100%" CssClass="mb-2">
                        <Items>
                            <telerik:RadPanelItem Text="Credit Recommendations" Expanded="false" EnableTheming="false" ToolTip="" CssClass="bg-light">
                                <HeaderTemplate>
                                    <div class="d-flex justify-content-between align-items-center">
                                        <div class="col-3" style="font-weight: bold;">
                                            Credit Recommendations
                                        </div>
                                        <div class="col-8 d-flex justify-content-end fs-6 gap-3">
                                        </div>
                                        <div class="col-1">
                                            <a class="rpExpandable" style="color: #fff !important;">
                                                <span class="rpExpandHandle"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                                            </a>
                                        </div>
                                    </div>
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <div class="row">
                                        <div class="col-12" style="display: flex; align-items: center; justify-content: start;">
                                            <telerik:RadLabel ID="RadLabel13" runat="server" Font-Size="Small" Font-Bold="true" Text="Add Credit Recommendations based on Course Titles"></telerik:RadLabel>
                                            &nbsp;&nbsp;
                            <telerik:RadComboBox ID="rcbCourses" DataSourceID="sqlCourses" DataTextField="CourseDescription" DataValueField="outline_id" MaxHeight="200px" Width="950px" AppendDataBoundItems="true" EmptyMessage="Please enter keyword to select course(s) (Multiple courses can be selected)." ToolTip="Search for a college course you wish to select. " runat="server" MarkFirstMatch="false" Filter="Contains" DropDownAutoWidth="Disabled" CheckBoxes="true" CheckedItemsTexts="FitInInput" BackColor="LightYellow" ClientIDMode="Static">
                                <Items>
                                </Items>
                            </telerik:RadComboBox>
                                            <asp:RequiredFieldValidator ID="rfCourse" runat="server" ControlToValidate="rcbCourses" Display="Dynamic" ValidationGroup="AddCourses" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <asp:SqlDataSource runat="server" ID="sqlCourses" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" ProviderName="System.Data.SqlClient" SelectCommand="sp_SearchCoursesCID" SelectCommandType="StoredProcedure">
                                                <SelectParameters>
                                                    <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" DbType="Int32" />
                                                    <asp:Parameter Name="CourseType" DbType="Int32" DefaultValue="1" />
                                                    <asp:Parameter Name="All" DbType="Int32" DefaultValue="1" />
                                                </SelectParameters>
                                            </asp:SqlDataSource>
                                            &nbsp;&nbsp;
                            <telerik:RadButton ID="rbAddCourses" runat="server" Text="Add" ToolTip="Click here to create the credit recommendations" Width="70px" Primary="true" OnClick="rbAddCourses_Click" CausesValidation="true" ValidationGroup="AddCourses" AutoPostBack="true"></telerik:RadButton>
                                            &nbsp;&nbsp;&nbsp;
                            <telerik:RadButton ID="rbClear" runat="server" Text="Clear" ToolTip="Click here to clear the selected course(s)" Width="70px" Primary="false" OnClick="rbClear_Click" AutoPostBack="true"></telerik:RadButton>
                                        </div>
                                    </div>
                                    <div class="mb-3">
                                        <asp:SqlDataSource ID="sqlCreditRecommendations" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT (SELECT CASE WHEN ( (CIF.CIDNumber IS NULL OR CIF.CIDNumber = '') AND ISNULL((SELECT TOP 1 [C-ID_Descriptor] from MASTER_CID WHERE [C-ID]= CIF.CIDNumber AND Institution LIKE '%' + COL.College + '%' ORDER BY Approval_date DESC ),'') = '' ) THEN 'College' ELSE 'C-ID' END FROM   course_issuedform CIF  LEFT OUTER JOIN LookupColleges COL ON CIF.college_id = COL.CollegeID WHERE  CIF.outline_id = ec.OutlineID) CRType, ec.* FROM [ExhibitCriteria] ec WHERE ExhibitID = @ExhibitID ORDER BY ec.Criteria" DeleteCommand="DELETE FROM [ExhibitCriteria] WHERE CriteriaID = @CriteriaID" DeleteCommandType="Text" UpdateCommand="UPDATE [ExhibitCriteria] SET Criteria = @Criteria, Notes = @Notes WHERE CriteriaID = @CriteriaID" UpdateCommandType="Text">
                                            <SelectParameters>
                                                <asp:ControlParameter ControlID="hfExhibitID" PropertyName="Value" Name="ExhibitID" Type="Int32" />
                                            </SelectParameters>
                                            <UpdateParameters>
                                                <asp:Parameter Name="Criteria" Type="String" />
                                                <asp:Parameter Name="Notes" Type="String" />
                                                <asp:Parameter Name="CriteriaID" Type="Int32" />
                                            </UpdateParameters>
                                            <DeleteParameters>
                                                <asp:Parameter Name="CriteriaID" Type="Int32" />
                                            </DeleteParameters>
                                        </asp:SqlDataSource>
                                        <div class="mt-3 mb-3">
                                            <telerik:RadGrid ID="rgCreditRecommendations" runat="server" CellSpacing="-1" DataSourceID="sqlCreditRecommendations" AllowFilteringByColumn="False" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" GroupPanelPosition="Top" Width="100%" AllowAutomaticInserts="true" AllowAutomaticUpdates="true" OnItemDeleted="rgCreditRecommendations_ItemDeleted" OnItemCommand="rgCreditRecommendations_ItemCommand" AllowAutomaticDeletes="true" OnItemDataBound="rgCreditRecommendations_ItemDataBound">
                                                <ExportSettings ExportOnlyData="true" FileName="CreditRecommendations" IgnorePaging="true" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Biff" OpenInNewWindow="true">
                                                </ExportSettings>
                                                <GroupingSettings CaseSensitive="false" />
                                                <ClientSettings AllowColumnsReorder="true" ReorderColumnsOnClient="true" EnableRowHoverStyle="true">
                                                    <Selecting AllowRowSelect="True" EnableDragToSelectRows="false"></Selecting>
                                                    <ClientEvents OnRowClick="OnRowClickCreditRecommendations" />
                                                </ClientSettings>
                                                <MasterTableView DataSourceID="sqlCreditRecommendations" DataKeyNames="CriteriaID" CommandItemDisplay="Top" PageSize="12" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" CommandItemSettings-SaveChangesText="Save" EditFormSettings-EditColumn-EditText="Save" EditFormSettings-PopUpSettings-Modal="true">
                                                    <CommandItemSettings ShowExportToExcelButton="false" ShowAddNewRecordButton="false" ShowRefreshButton="false" />
                                                    <NoRecordsTemplate>
                                                        <p>No records to display</p>
                                                    </NoRecordsTemplate>
                                                    <BatchEditingSettings EditType="Row" />
                                                    <Columns>
                                                        <telerik:GridBoundColumn DataField="CriteriaID" UniqueName="CriteriaID" Display="false" ReadOnly="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridTemplateColumn UniqueName="TemplateColumn" HeaderText="" HeaderStyle-Width="80px" ReadOnly="true">
                                                            <ItemTemplate>
                                                                <asp:LinkButton runat="server" ToolTip="Credit Recommendation" CommandName="StudentIntake" ID="btnStudentIntake" Text='View Stus' CssClass="d-block" />
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <telerik:GridBoundColumn SortExpression="CRType" HeaderText="Type" DataField="CRType" UniqueName="CRType" AllowFiltering="false" AutoPostBackOnFilter="true" HeaderStyle-Width="80px" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ReadOnly="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn SortExpression="Criteria" HeaderText="Credit Recommendation" DataField="Criteria" UniqueName="Criteria" AllowFiltering="false" AutoPostBackOnFilter="true" HeaderStyle-Width="700px" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false">
                                                        </telerik:GridBoundColumn>
                                                        <%--<telerik:GridBoundColumn DataField="Notes" HeaderText="Notes" UniqueName="Notes" EmptyDataText="Enter any detail that might be used for this credit recommendation">
                                                            </telerik:GridBoundColumn>--%>
                                                        <telerik:GridHTMLEditorColumn UniqueName="Notes" DataField="Notes" HeaderText="Skills, Competencies, and Notes">
                                                        </telerik:GridHTMLEditorColumn>
                                                        <telerik:GridButtonColumn ButtonType="FontIconButton" CommandName="Delete" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ConfirmDialogType="RadWindow" ConfirmText="Delete this credit recommendation ?" ConfirmTitle="Delete" HeaderStyle-Width="50px" HeaderText="Delete" Text="Delete" UniqueName="DeleteColumn">
                                                            <HeaderStyle Width="50px" />
                                                        </telerik:GridButtonColumn>
                                                    </Columns>
                                                    <EditFormSettings EditColumn-ButtonType="PushButton" CaptionFormatString="Credit Recommendation: {0}" CaptionDataField="CreditRecommendation" FormCaptionStyle-Font-Bold="true" PopUpSettings-ShowCaptionInEditForm="true" ColumnNumber="2" EditColumn-CancelText="Cancel" EditColumn-UpdateText="Save">
                                                        <PopUpSettings Height="300px" Modal="True" Width="800px" ScrollBars="None" KeepInScreenBounds="true" OverflowPosition="Center" />
                                                    </EditFormSettings>
                                                </MasterTableView>
                                            </telerik:RadGrid>
                                        </div>

                                    </div>
                                </ContentTemplate>
                            </telerik:RadPanelItem>
                        </Items>
                    </telerik:RadPanelBar>
                    <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbArticulations" Width="100%" CssClass="mb-2">
                        <Items>
                            <telerik:RadPanelItem Text="College Course(s) Articulated To This Exhibit" Expanded="false" EnableTheming="false" ToolTip="" CssClass="bg-light">
                                <HeaderTemplate>
                                    <div class="d-flex justify-content-between align-items-center">
                                        <div class="col-3" style="font-weight: bold;">
                                            College Course(s) Articulated To This Exhibit
                                        </div>
                                        <div class="col-8 d-flex justify-content-end fs-6 gap-3">
                                        </div>
                                        <div class="col-1">
                                            <a class="rpExpandable" style="color: #fff !important;">
                                                <span class="rpExpandHandle"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                                            </a>
                                        </div>
                                    </div>
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <!-- Articulations List -->
                                    <asp:SqlDataSource ID="sqlCoursesArticulated" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetExhibitCollegeCourses" SelectCommandType="StoredProcedure">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="hfExhibitID" PropertyName="Value" Name="ExhibitID" Type="Int32" />
                                        </SelectParameters>
                                    </asp:SqlDataSource>
                                    <telerik:RadWindow RenderMode="Lightweight" ID="modalRequestArticulate" runat="server" Title="Request to Articulate" Width="700px" Height="350px" Behaviors="None" Modal="true" VisibleStatusbar="false" >
                                        <ContentTemplate>
                                            <div class="row">
                                                <div class="col text-center m-4">
                                                    <h4>Which stage would you like this articulation to begin in?</h4>
                                                    <asp:SqlDataSource ID="sqlRoles" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT ST.ID, R.ROLEName FROM Stages ST JOIN ROLES R ON ST.RoleID = R.RoleID WHERE ST.CollegeID = @CollegeID AND ST.[Order] < 4 ORDER BY ST.[Order]">
                                                        <SelectParameters>
                                                            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" DbType="Int32" />
                                                        </SelectParameters>
                                                    </asp:SqlDataSource>
                                                    <div class="m-4">
                                                        <div class="container">
                                                            <div class="col-md-2 d-flex justify-content-end">Stage : </div>
                                                            <div class="col-md-10 d-flex align-items-center">
                                                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="rcbRoles" ErrorMessage="*" Display="Dynamic" ValidationGroup="RequestArticulateValidation" EnableClientScript="true" />
                                                                <telerik:RadComboBox ID="rcbRoles" Text="" runat="server" DataSourceID="sqlRoles" DataTextField="RoleName" DataValueField="ID" Width="100%" RenderMode="Lightweight" ToolTip="Please select the role you would like to use as default" DropDownAutoWidth="Enabled" BorderStyle="None" EmptyMessage="Select a stage" OnSelectedIndexChanged="rcbRoles_OnSelectedIndexChanged" AutoPostBack="true" BackColor="LightYellow">
                                                                </telerik:RadComboBox>
                                                            </div>
                                                        </div>
                                                        <div class="container">
                                                            <div class="col-md-2 d-flex justify-content-end">Notes : </div>
                                                            <div class="col-md-10 d-flex">
                                                                <telerik:RadTextBox ID="rtbRequestNotes" EmptyMessage="" runat="server" InputType="Text" TextMode="MultiLine"  Rows="3" Width="100%"></telerik:RadTextBox>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="container d-flex justify-content-end gap-2">
                                                <telerik:RadButton ID="rbConfirmArticulate" runat="server" ValidationGroup="RequestArticulateValidation" OnClick="btnArticulate_Click" Primary="true" Text="OK" Enabled="false"></telerik:RadButton>
                                                <telerik:RadButton ID="RadButton3" runat="server" Text="Cancel" OnClick="btnCancelConfirm_Click"></telerik:RadButton>
                                            </div>
                                        </ContentTemplate>
                                    </telerik:RadWindow>
                                    <telerik:RadWindow RenderMode="Lightweight" ID="modalOverride" runat="server" Title="Override Approval Process" Width="700px" Height="350px" Behaviors="None" Modal="true" VisibleStatusbar="false">
                                        <ContentTemplate>
                                            <div class="row">
                                                <div class="col text-center m-4">
                                                    <h4>Please understand that this articulation will bypass the approval workflow and go straight into implementation.</h4>
                                                </div>
                                                <div class="mb-4">
                                                    <div class="container">
                                                        <div class="col-md-2 d-flex justify-content-end">Notes : </div>
                                                        <div class="col-md-10 d-flex">
                                                            <telerik:RadTextBox ID="rtOverrideNotes" EmptyMessage="" runat="server" InputType="Text" TextMode="MultiLine"  Rows="3" Width="100%"></telerik:RadTextBox>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="container d-flex justify-content-end gap-2">
                                                <telerik:RadButton ID="rbConfirmOverride" runat="server" ValidationGroup="OverrideValidation" OnClick="btnOverride_Click" Primary="true" Text="OK"></telerik:RadButton>
                                                <telerik:RadButton ID="RadButton6" runat="server" Text="Cancel" OnClick="btnCancelConfirm_Click"></telerik:RadButton>
                                            </div>
                                        </ContentTemplate>
                                    </telerik:RadWindow>
                                    <telerik:RadGrid ID="rgCoursesArticulated" runat="server" CellSpacing="-1" DataSourceID="sqlCoursesArticulated" AllowFilteringByColumn="False" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" GroupPanelPosition="Top" Width="100%" AllowAutomaticInserts="true" AllowAutomaticUpdates="true" OnItemCommand="rgCoursesArticulated_ItemCommand" OnItemDataBound="rgCoursesArticulated_ItemDataBound">
                                        <ExportSettings ExportOnlyData="true" FileName="Articulations" IgnorePaging="true" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Biff" OpenInNewWindow="true">
                                        </ExportSettings>
                                        <GroupingSettings CaseSensitive="false" />
                                        <ClientSettings AllowColumnsReorder="true" ReorderColumnsOnClient="true" EnableRowHoverStyle="true">
                                            <Selecting AllowRowSelect="True" EnableDragToSelectRows="false"></Selecting>
                                            <Scrolling AllowScroll="True" ScrollHeight=""/>
                                        </ClientSettings>
                                        <MasterTableView DataSourceID="sqlCoursesArticulated" DataKeyNames="ID, CollegeID" CommandItemDisplay="None" PageSize="12" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HierarchyLoadMode="Client">
                                            <CommandItemSettings ShowExportToExcelButton="false" ShowRefreshButton="false" />
                                            <ColumnGroups>
                                                <telerik:GridColumnGroup HeaderText="College Course" Name="CollegeCourse" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="33%">
                                                </telerik:GridColumnGroup>
                                                <telerik:GridColumnGroup HeaderText="C-ID" Name="CID" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="33%">
                                                </telerik:GridColumnGroup>
                                            </ColumnGroups>
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="AceType" UniqueName="AceType" Display="false" ReadOnly="true">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="SourceID" UniqueName="SourceID" Display="false" ReadOnly="true">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="ID" UniqueName="ID" Display="false" ReadOnly="true">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="AceID" UniqueName="AceID" Display="false" ReadOnly="true">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="TeamRevd" UniqueName="TeamRevd" Display="false" ReadOnly="true">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="Title" UniqueName="Title" Display="false" ReadOnly="true">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="ExhibitID" UniqueName="ExhibitID" Display="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="outline_id" UniqueName="outline_id" Display="false" ReadOnly="true">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="outline_id_cid" UniqueName="outline_id_CID" Display="false" ReadOnly="true">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="CriteriaID" UniqueName="CriteriaID" Display="false" ReadOnly="true">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridTemplateColumn UniqueName="Actions" HeaderText="" HeaderStyle-Width="150px" AllowFiltering="false" EnableHeaderContextMenu="false" Exportable="false" Visible="true" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ToolTip="View Articulation" CommandName="View" ID="btnView" Text='View Details' CssClass="d-block badge text-bg-light p-2"  />
                                                        <telerik:RadDropDownList ID="ddlAction" runat="server" AppendDataBoundItems="true" Width="100%" AutoPostBack="True" OnSelectedIndexChanged="ddlAction_SelectedIndexChanged" DropDownAutoWidth="Enabled" DefaultMessage="Action">
                                                            <Items>
                                                                <telerik:DropDownListItem Text="" Value="0" />
                                                                <telerik:DropDownListItem Text="Request to Articulate" Value="1" />
                                                                <telerik:DropDownListItem Text="Override Approval Process" Value="2" />
                                                            </Items>
                                                        </telerik:RadDropDownList>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>                                                
                                                <telerik:GridBoundColumn SortExpression="StageIcon" HeaderText="Status" DataField="StageIcon" UniqueName="StageIcon" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn SortExpression="College" HeaderText="College" DataField="College" UniqueName="College" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn SortExpression="RoleName" HeaderText="Stage" DataField="RoleName" UniqueName="RoleName" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" HeaderStyle-Width="5%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn SortExpression="Criteria" HeaderText="Credit Recommendation" DataField="Criteria" UniqueName="Criteria" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" HeaderStyle-Width="25%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn SortExpression="subject" HeaderText="Subject" HeaderStyle-Width="60px" DataField="subject" UniqueName="subject" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="CollegeCourse" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn SortExpression="course_number" HeaderText="Course" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="70px" DataField="course_number" UniqueName="course_number" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="CollegeCourse" ItemStyle-HorizontalAlign="Center">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn SortExpression="course_title" HeaderText="Course Title" DataField="course_title" UniqueName="course_title" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="CollegeCourse" HeaderStyle-Width="300px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn SortExpression="unit" HeaderText="Units" DataField="unit" HeaderStyle-Width="40px" UniqueName="unit" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="CollegeCourse" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn SortExpression="CIDNumber" HeaderStyle-Width="90px" HeaderStyle-HorizontalAlign="Center" HeaderText="CID Number" DataField="CIDNumber" UniqueName="CIDNumber" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="CID" ItemStyle-HorizontalAlign="Center">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn SortExpression="CIDDescriptor" HeaderText="CID Course" DataField="CIDDescriptor" UniqueName="CIDDescriptor" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false" ColumnGroupName="CID" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                </telerik:GridBoundColumn>
                                            </Columns>
                                            <NestedViewTemplate>
                                                <asp:Label ID="lblOutlineID" Font-Bold="true" Font-Italic="true" Text='<%# Eval("outline_id") %>' runat="server" Visible="false" />
                                                <asp:Label ID="lblOutlineIDCID" Font-Bold="true" Font-Italic="true" Text='<%# Eval("outline_id_CID") %>' runat="server" Visible="false" />
                                                <asp:Label ID="lblCriteriaID" Font-Bold="true" Font-Italic="true" Text='<%# Eval("CriteriaID") %>' runat="server" Visible="false" />
                                                <asp:SqlDataSource ID="sqlCoursesDetails" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="PCCCourseDataSelect" SelectCommandType="StoredProcedure">
                                                    <SelectParameters>
                                                        <asp:ControlParameter ControlID="lblOutlineID" PropertyName="Text" Type="Int32" Name="outline_id" />
                                                    </SelectParameters>
                                                </asp:SqlDataSource>
                                                <asp:SqlDataSource ID="sqlCourseCID" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="PCCCourseDataSelect" SelectCommandType="StoredProcedure">
                                                    <SelectParameters>
                                                        <asp:ControlParameter ControlID="lblOutlineIDCID" PropertyName="Text" Type="Int32" Name="outline_id" />
                                                    </SelectParameters>
                                                </asp:SqlDataSource>
                                                <table>
                                                    <tr>
                                                        <td style="width: 33%; vertical-align: top; padding-left: 40px; padding-top: 10px;">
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
                                                        </td>
                                                        <td style="width: 33%; vertical-align: top; padding-left: 20px; padding-top: 10px;">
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
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                    </table>
                                                                </FooterTemplate>
                                                            </asp:Repeater>
                                                            <h3 class="mt-3 mb-3">Student Learning Outcomes</h3>
                                                            <asp:SqlDataSource ID="sqlStudentLearningOutcome" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [StudentLearningOutcome] WHERE ([outline_id] = @outline_id) ORDER BY [id]">
                                                                <SelectParameters>
                                                                    <asp:ControlParameter ControlID="lblOutlineID" PropertyName="Text" Type="Int32" Name="outline_id" />
                                                                </SelectParameters>
                                                            </asp:SqlDataSource>
                                                            <telerik:RadGrid ID="rgStudentLearningOutcomes" runat="server" CellSpacing="-1" Culture="es-ES" DataSourceID="sqlStudentLearningOutcome" Width="100%">
                                                                <GroupingSettings CaseSensitive="false" />
                                                                <MasterTableView AutoGenerateColumns="False" DataKeyNames="ID" DataSourceID="sqlStudentLearningOutcome" CommandItemDisplay="None" PageSize="10">
                                                                    <BatchEditingSettings EditType="Row" />
                                                                    <Columns>
                                                                        <telerik:GridBoundColumn DataField="id" HeaderText="ID" UniqueName="id" Display="false">
                                                                        </telerik:GridBoundColumn>
                                                                        <telerik:GridBoundColumn DataField="outline_id" HeaderText="Outline ID" UniqueName="outline_id" Display="false">
                                                                        </telerik:GridBoundColumn>
                                                                        <telerik:GridTemplateColumn UniqueName="RowNumber" HeaderText="">
                                                                            <ItemTemplate>
                                                                                <%#Container.ItemIndex+1%>
                                                                            </ItemTemplate>
                                                                            <HeaderStyle Width="40px" />
                                                                        </telerik:GridTemplateColumn>
                                                                        <telerik:GridBoundColumn DataField="SLODescription" HeaderText="SLO Description" UniqueName="SLODescription" ColumnEditorID="TextEditor">
                                                                        </telerik:GridBoundColumn>
                                                                    </Columns>
                                                                </MasterTableView>
                                                            </telerik:RadGrid>
                                                        </td>
                                                        <td style="width: 33%; vertical-align: top; padding-left: 20px; padding-top: 10px;">
                                                            <h3>CID Information</h3>
                                                            <asp:Repeater ID="Repeater1" runat="server" DataSourceID="sqlCourseCID">
                                                                <HeaderTemplate>
                                                                    <table>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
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
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label runat="server" ID="Label1" Text='C-ID Descriptor : ' Font-Bold="true" /></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <div><%# Eval("_CIDDescriptor") %></div>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label runat="server" ID="Label5" Text='Evaluation Methods : ' Font-Bold="true" /></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <div><%# Eval("_EvalutionMethods") %></div>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label runat="server" ID="Label17" Text='Course Objectives : ' Font-Bold="true" /></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <div><%# Eval("_CourseObejctives") %></div>
                                                                        </td>
                                                                    </tr>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                    </table>
                                                                </FooterTemplate>
                                                            </asp:Repeater>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </NestedViewTemplate>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                    <!-- Articulations List -->
                                </ContentTemplate>
                            </telerik:RadPanelItem>
                        </Items>
                    </telerik:RadPanelBar>
                    <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbEvidenceCompetency" Width="100%" CssClass="mb-2">
                        <Items>
                            <telerik:RadPanelItem Text="Required Evidence" Expanded="false" EnableTheming="false" ToolTip="" CssClass="bg-light">
                                <HeaderTemplate>
                                    <div class="d-flex justify-content-between align-items-center">
                                        <div class="col-3" style="font-weight: bold;">
                                            Required Evidence
                                        </div>
                                        <div class="col-8 d-flex justify-content-end fs-6 gap-3">
                                        </div>
                                        <div class="col-1">
                                            <a class="rpExpandable" style="color: #fff !important;">
                                                <span class="rpExpandHandle"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                                            </a>
                                        </div>
                                    </div>
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <asp:SqlDataSource ID="sqlEvidence" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [EvidenceType] WHERE Active = 1 ORDER BY SortOrder"></asp:SqlDataSource>
                                    <asp:SqlDataSource ID="sqlCPLEvidenceCompetency" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM [ExhibitEvidence] WHERE ExhibitID = @ExhibitID" InsertCommand="INSERT INTO [dbo].[ExhibitEvidence] ([ExhibitID], [EvidenceTypeID], [Description], [SubmissionGuidelines], [CreatedBy] ,[CreatedOn], [Active]) VALUES (@ExhibitID, @EvidenceTypeID, (SELECT [Description] FROM EvidenceType WHERE EvidenceTypeID = @EvidenceTypeID), @SubmissionGuidelines, @CreatedBy ,GETDATE(), @Active)" InsertCommandType="Text" UpdateCommand="UPDATE [dbo].[ExhibitEvidence]  SET [EvidenceTypeID] = @EvidenceTypeID, [Description] = (SELECT [Description] FROM EvidenceType WHERE EvidenceTypeID = @EvidenceTypeID), [SubmissionGuidelines] = @SubmissionGuidelines, Active = @Active, [UpdatedBy] = @UpdatedBy, [UpdatedOn] = GETDATE() WHERE ExhibitEvidenceID = @ExhibitEvidenceID" UpdateCommandType="Text" DeleteCommand="DELETE FROM [ExhibitEvidence] WHERE ExhibitEvidenceID = @ExhibitEvidenceID" DeleteCommandType="Text">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="hfExhibitID" PropertyName="Value" Name="ExhibitID" Type="Int32" />
                                        </SelectParameters>
                                        <UpdateParameters>
                                            <asp:Parameter Name="ExhibitEvidenceID" Type="Int32" />
                                            <asp:Parameter Name="EvidenceTypeID" Type="Int32" />
                                            <asp:Parameter Name="SubmissionGuidelines" Type="String" />
                                            <asp:Parameter Name="Active" Type="Boolean" />
                                            <asp:ControlParameter ControlID="hfUserID" PropertyName="Value" Name="UpdatedBy" Type="Int32" />
                                        </UpdateParameters>
                                        <InsertParameters>
                                            <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeID" Type="Int32" />
                                            <asp:ControlParameter ControlID="hfExhibitID" PropertyName="Value" Name="ExhibitID" Type="Int32" />
                                            <asp:Parameter Name="EvidenceTypeID" Type="Int32" />
                                            <asp:Parameter Name="SubmissionGuidelines" Type="String" />
                                            <asp:Parameter Name="Active" Type="Boolean" />
                                            <asp:ControlParameter ControlID="hfUserID" PropertyName="Value" Name="CreatedBy" Type="Int32" />
                                        </InsertParameters>
                                        <DeleteParameters>
                                            <asp:Parameter Name="ExhibitEvidenceID" Type="Int32" />
                                        </DeleteParameters>
                                    </asp:SqlDataSource>
                                    <telerik:RadGrid ID="rgEvidenceCompetency" runat="server" CellSpacing="-1" DataSourceID="sqlCPLEvidenceCompetency" AllowFilteringByColumn="False" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" GroupPanelPosition="Top" Width="100%" AllowAutomaticInserts="true" AllowAutomaticUpdates="true" AllowAutomaticDeletes="true" OnItemDataBound="rgEvidenceCompetency_ItemDataBound">
                                        <ExportSettings ExportOnlyData="true" FileName="EvidenceCompetency" IgnorePaging="true" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Biff" OpenInNewWindow="true">
                                        </ExportSettings>
                                        <GroupingSettings CaseSensitive="false" />
                                        <ClientSettings AllowColumnsReorder="true" ReorderColumnsOnClient="true" EnableRowHoverStyle="true">
                                            <Selecting AllowRowSelect="True" EnableDragToSelectRows="false"></Selecting>
                                            <ClientEvents OnRowClick="OnRowClickEvidence" />
                                        </ClientSettings>

                                        <MasterTableView DataSourceID="sqlCPLEvidenceCompetency" DataKeyNames="ExhibitEvidenceID" CommandItemDisplay="Top" PageSize="12" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" CommandItemSettings-SaveChangesText="Save" EditFormSettings-EditColumn-EditText="Save" EditFormSettings-PopUpSettings-Modal="true" CommandItemSettings-AddNewRecordText="Add Required Evidence" AllowAutomaticInserts="true" AllowAutomaticDeletes="true" EditFormSettings-FormCaptionStyle-Width="300px">
                                            <CommandItemSettings ShowExportToExcelButton="false" ShowAddNewRecordButton="true" ShowRefreshButton="false" />
                                            <NoRecordsTemplate>
                                                <p>No records to display</p>
                                            </NoRecordsTemplate>
                                            <BatchEditingSettings EditType="Row" />
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="ExhibitEvidenceID" UniqueName="ExhibitEvidenceID" Display="false" ReadOnly="true">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridDropDownColumn DataField="EvidenceTypeID" FilterControlAltText="Filter EvidenceTypeID column" HeaderText="Required Evidence Type" SortExpression="EvidenceTypeID" UniqueName="EvidenceTypeID" DataSourceID="sqlEvidence" ListTextField="Description" ListValueField="EvidenceTypeID" HeaderStyle-Width="450px" AllowFiltering="false" EnableHeaderContextMenu="false" EnableEmptyListItem="true">
                                                    <ColumnValidationSettings EnableRequiredFieldValidation="true">
                                                        <RequiredFieldValidator ForeColor="Red" Text="*required" Display="Dynamic" />
                                                    </ColumnValidationSettings>
                                                </telerik:GridDropDownColumn>
                                                <telerik:GridBoundColumn DataField="SubmissionGuidelines" HeaderText="Submission Guidelines" UniqueName="SubmissionGuidelines" EmptyDataText="Please add notes">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridCheckBoxColumn UniqueName="Active" DataField="Active" HeaderText="Current / Active">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridButtonColumn ButtonType="FontIconButton" CommandName="Delete" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ConfirmDialogType="RadWindow" ConfirmText="Delete this credit recommendation ?" ConfirmTitle="Delete" HeaderStyle-Width="70px" HeaderText="Delete" Text="Delete" UniqueName="DeleteColumn">
                                                    <HeaderStyle Width="70px" />
                                                    <ItemStyle Width="200px" />
                                                </telerik:GridButtonColumn>
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </ContentTemplate>
                            </telerik:RadPanelItem>
                        </Items>
                    </telerik:RadPanelBar>
                    <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbRubic" Width="100%" CssClass="mb-2">
                        <Items>
                            <telerik:RadPanelItem Text="Rubric Items" Expanded="false" EnableTheming="false" ToolTip="" CssClass="bg-light">
                                <HeaderTemplate>
                                    <div class="d-flex justify-content-between align-items-center">
                                        <div class="col-3" style="font-weight: bold;">
                                            Rubric Items
                                        </div>
                                        <div class="col-8 d-flex justify-content-end fs-6 gap-3">
                                        </div>
                                        <div class="col-1">
                                            <a class="rpExpandable" style="color: #fff !important;">
                                                <span class="rpExpandHandle"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                                            </a>
                                        </div>
                                    </div>
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <asp:SqlDataSource ID="sqlRubricItems" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM CPLRubric WHERE ExhibitID = @ExhibitID " InsertCommand="INSERT INTO [dbo].[CPLRubric] ([ExhibitID] ,[CollegeID] ,[Rubric] ,[ScoreRange] ,[MinScore] ,[CreatedBy] ,[CreatedOn]) VALUES (@ExhibitID ,@CollegeID ,@Rubric ,@ScoreRange ,@MinScore ,@CreatedBy ,GETDATE())" InsertCommandType="Text" UpdateCommand="UPDATE [dbo].[CPLRubric]  SET [Rubric] = @Rubric, [ScoreRange] = @ScoreRange ,[MinScore] = @MinScore, [UpdatedBy] = @UpdatedBy, [UpdatedOn] = GETDATE() WHERE ID = @ID" UpdateCommandType="Text" DeleteCommand="DELETE FROM [CPLRubric] WHERE ID = @ID" DeleteCommandType="Text">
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
                                    <telerik:RadGrid ID="rgRubricItems" runat="server" CellSpacing="-1" DataSourceID="sqlRubricItems" AllowFilteringByColumn="False" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" GroupPanelPosition="Top" Width="100%" AllowAutomaticInserts="true" AllowAutomaticUpdates="true" AllowAutomaticDeletes="true" OnItemDataBound="rgRubricItems_ItemDataBound">
                                        <ExportSettings ExportOnlyData="true" FileName="RubricItems" IgnorePaging="true" Excel-DefaultCellAlignment="Left" Excel-FileExtension="xls" Excel-Format="Biff" OpenInNewWindow="true">
                                        </ExportSettings>
                                        <GroupingSettings CaseSensitive="false" />
                                        <ClientSettings AllowColumnsReorder="true" ReorderColumnsOnClient="true" EnableRowHoverStyle="true">
                                            <Selecting AllowRowSelect="True" EnableDragToSelectRows="false"></Selecting>
                                            <ClientEvents OnRowClick="OnRowClickRubric" />
                                        </ClientSettings>
                                        <MasterTableView DataSourceID="sqlRubricItems" DataKeyNames="ID" CommandItemDisplay="Top" PageSize="12" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" CommandItemSettings-SaveChangesText="Save" CommandItemSettings-AddNewRecordText="Add Rubric Item">
                                            <CommandItemSettings ShowExportToExcelButton="false" ShowAddNewRecordButton="true" ShowRefreshButton="false" />
                                            <NoRecordsTemplate>
                                                <p>No records to display</p>
                                            </NoRecordsTemplate>
                                            <BatchEditingSettings EditType="Row" />
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="ID" UniqueName="ID" Display="false" ReadOnly="true">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn SortExpression="Rubric" HeaderText="Rubric Item" DataField="Rubric" UniqueName="Rubric" AllowFiltering="false" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridNumericColumn SortExpression="ScoreRange" HeaderText="Score Range" DataField="ScoreRange" UniqueName="ScoreRange" AllowFiltering="false" HeaderStyle-Width="100px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false">
                                                </telerik:GridNumericColumn>
                                                <telerik:GridNumericColumn SortExpression="MinScore" HeaderText="Min Score" DataField="MinScore" UniqueName="MinScore" AllowFiltering="false" HeaderStyle-Width="100px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" EnableHeaderContextMenu="false">
                                                </telerik:GridNumericColumn>
                                                <telerik:GridButtonColumn ButtonType="FontIconButton" CommandName="Delete" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ConfirmDialogType="RadWindow" ConfirmText="Delete this credit recommendation ?" ConfirmTitle="Delete" HeaderStyle-Width="70px" HeaderText="Delete" Text="Delete" UniqueName="DeleteColumn">
                                                    <HeaderStyle Width="70px" />
                                                </telerik:GridButtonColumn>
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </ContentTemplate>
                            </telerik:RadPanelItem>
                        </Items>
                    </telerik:RadPanelBar>
                    <telerik:RadPanelBar RenderMode="Lightweight" runat="server" ID="rpbDocuments" Width="100%" CssClass="mb-2">
                        <Items>
                            <telerik:RadPanelItem Text="Documents" Expanded="false" EnableTheming="false" ToolTip="" CssClass="bg-light">
                                <HeaderTemplate>
                                    <div class="d-flex justify-content-between align-items-center">
                                        <div class="col-3" style="font-weight: bold;">
                                            Documents
                                        </div>
                                        <div class="col-8 d-flex justify-content-end fs-6 gap-3">
                                        </div>
                                        <div class="col-1">
                                            <a class="rpExpandable" style="color: #fff !important;">
                                                <span class="rpExpandHandle"><i class="fa fa-angle-down" aria-hidden="true"></i></span>
                                            </a>
                                        </div>
                                    </div>
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <asp:SqlDataSource ID="sqlDocuments" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" DeleteCommand="DELETE FROM [ExhibitDocument] WHERE ExhibitDocumentID = @ExhibitDocumentID" DeleteCommandType="Text" SelectCommand="SELECT ed.ExhibitDocumentID, ed.FileName, ed.FileName AS filedescription, ed.BinaryData, concat(u.firstname , ', ' , u.lastname ) as 'FullName', ed.CreatedBy FROM [ExhibitDocument] ed left outer join tblusers u on ed.CreatedBy = u.userid  where ed.ExhibitID = @ExhibitID">
                                        <SelectParameters>
                                            <asp:ControlParameter Name="ExhibitID" ControlID="hfExhibitID" PropertyName="Value" Type="Int32" />
                                        </SelectParameters>
                                    </asp:SqlDataSource>
                                    <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
                                        SelectCommand="SELECT [ExhibitDocumentID], [BinaryData] FROM [ExhibitDocument] WHERE [ExhibitDocumentID] = @ExhibitDocumentID">
                                        <SelectParameters>
                                            <asp:Parameter Name="ExhibitDocumentID" Type="Int32"></asp:Parameter>
                                        </SelectParameters>
                                    </asp:SqlDataSource>
                                    <div class="row mb-5" id="divUpload" runat="server">
                                        <div class="col-6">
                                            <telerik:RadAsyncUpload RenderMode="Lightweight" runat="server" ID="AsyncUpload1" Localization-Select="Upload Document" Font-Bold="true" MultipleFileSelection="Automatic" AutoAddFileInputs="false" AllowedFileExtensions=".pdf,.doc,.docx,.xls,.xlsx" Width="100%" ToolTip="Upload supporting course documents" MaxFileSize="10000000" OnClientFileUploaded="OnClientFileUploaded" ClientIDMode="Static" />
                                        </div>
                                        <div class="col-6">
                                            <telerik:RadButton ID="btnComple" runat="server" OnClick="btnComplete_Click" Text="Complete Upload" Skin="Material" Width="180px" Font-Bold="true" Font-Size="12px" Height="35px" CssClass="btnHidden" ClientIDMode="Static" AutoPostBack="true"></telerik:RadButton>
                                        </div>
                                    </div>
                                    <telerik:RadGrid ID="rgCPLExhibitDocs" DataSourceID="sqlDocuments" AllowPaging="True" Width="100%" runat="server" AutoGenerateColumns="False" AllowSorting="True" PageSize="10" OnItemCommand="rgCPLExhibitDocs_ItemCommand" EditItemStyle-BackColor="#ffff66">
                                        <ClientSettings AllowDragToGroup="false">
                                            <Selecting AllowRowSelect="True" EnableDragToSelectRows="false" />
                                        </ClientSettings>
                                        <MasterTableView DataKeyNames="ExhibitDocumentID" AutoGenerateColumns="false" CommandItemDisplay="None">
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="ExhibitDocumentID" UniqueName="ExhibitDocumentID" Display="false">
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
                                                <telerik:GridAttachmentColumn SortExpression="FileName" UploadControlType="RadAsyncUpload" DataSourceID="SqlDataSource1" MaxFileSize="10485760" EditFormHeaderTextFormat="Upload File:" HeaderText="" AttachmentDataField="BinaryData" AttachmentKeyFields="ExhibitDocumentID" ForceExtractValue="Always" FileNameTextField="FileName" DataTextField="FileName" UniqueName="AttachmentColumnIcon" ButtonType="ImageButton" ImageUrl="~/Common/images/icons/baseline_attachment_black_18dp.png" ReadOnly="true" Display="false">
                                                </telerik:GridAttachmentColumn>
                                                <telerik:GridAttachmentColumn SortExpression="FileName" UploadControlType="RadAsyncUpload" DataSourceID="SqlDataSource1" MaxFileSize="10048576" EditFormHeaderTextFormat="Upload File:" HeaderText="Attachment" AttachmentDataField="BinaryData" AttachmentKeyFields="ExhibitDocumentID" ForceExtractValue="Always" FileNameTextField="FileName" DataTextField="FileName" UniqueName="AttachmentColumn" Display="false">
                                                </telerik:GridAttachmentColumn>
                                                <telerik:GridBoundColumn SortExpression="FullName" HeaderText="Uploaded by" DataField="FullName" UniqueName="FullName" AllowFiltering="false" ReadOnly="true" HeaderStyle-Width="80px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridButtonColumn ButtonType="FontIconButton" CommandName="Delete" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ConfirmDialogType="RadWindow" ConfirmText="Delete this document ?" ConfirmTitle="Delete" HeaderStyle-Width="50px" HeaderText="Delete" Text="Delete" UniqueName="DeleteColumn">
                                                    <HeaderStyle Width="50px" />
                                                </telerik:GridButtonColumn>
                                            </Columns>
                                            <EditFormSettings ColumnNumber="2" FormMainTableStyle-CellPadding="5" FormTableStyle-CellPadding="5" EditColumn-ButtonType="ImageButton"></EditFormSettings>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                    <div class="mt-3 w-100">
                                        <p class="alert alert-danger mt-3 w-100" style="text-align: center; font-weight: bold">Warning: All documents uploaded for the MAP exhibits will be visible across every MAP participating college. Before uploading, verify that your documents are free from Personal identifiable information (PII), Confidential or sensitive content.</p>
                                    </div>
                                </ContentTemplate>
                            </telerik:RadPanelItem>
                        </Items>
                    </telerik:RadPanelBar>


                </div>
            </div>
        </div>
    </telerik:RadAjaxPanel>

</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
    <script>
        function pageLoad() {
            let timeout
            btnHiddenUT = document.getElementById("<%= btnHideOnChange.ClientID %>");
            var brtUniformTitle = document.getElementById("<%= rtUniformTitle.ClientID %>");
            brtUniformTitle.addEventListener("keypress", function (e) {
                var btnSave = $find("<%= rbUpdate.ClientID %>");
                btnSave.set_enabled(false);
            });

            brtUniformTitle.addEventListener("keydown", () => {
                clearTimeout(timeout)
                timeout = setTimeout(() => {
                    btnHiddenUT.click();
                    clearTimeout(timeout)
                }, 2000)
            })

            var comboBox = $find("<%= rcbCourses.ClientID %>");
            if (comboBox) {
                // Override the handleKeyPress function of RadComboBox
                var originalKeyPress = comboBox._onKeyPress;
                comboBox._onKeyPress = function (e) {
                    // Check if the pressed key is the spacebar
                    if (e.keyCode === 32 && comboBox.get_inputDomElement() === document.activeElement) {
                        e.preventDefault(); // Prevent the default action
                        e.stopPropagation(); // Stop the event from propagating further
                        return false; // Stop the key event handling
                    }
                    // Call the original key press function for other keys
                    return originalKeyPress.apply(this, arguments);
                };
            }
        }
        function closeCurrentTab() {
            const currentWindow = window.open('', '_self');
            currentWindow.close();
        }
        function OnClientFileUploaded(sender, args) {
            $('#btnComple').trigger('click');
        }
        function OnClientClicked(sender, args) {
            var window = $find('<%=rw_customConfirm.ClientID %>');
            window.close();
        }
        function OnRowClickCreditRecommendations(sender, eventArgs) {
            var hfCollegeID = document.getElementById('hfCollegeID');
            var hfExhibitCollegeID = document.getElementById('hfExhibitCollegeID');
            if (hfCollegeID.value === hfExhibitCollegeID.value) {
                editedRow = eventArgs.get_itemIndexHierarchical();
                $find("<%= rgCreditRecommendations.ClientID %>").get_masterTableView().editItem(editedRow);
            }
        }
        function OnRowClickEvidence(sender, eventArgs) {
            var hfCollegeID = document.getElementById('hfCollegeID');
            var hfExhibitCollegeID = document.getElementById('hfExhibitCollegeID');
            if (hfCollegeID.value === hfExhibitCollegeID.value) {
                editedRow = eventArgs.get_itemIndexHierarchical();
                $find("<%= rgEvidenceCompetency.ClientID %>").get_masterTableView().editItem(editedRow);
            }
        }
        function OnRowClickRubric(sender, eventArgs) {
            var hfCollegeID = document.getElementById('hfCollegeID');
            var hfExhibitCollegeID = document.getElementById('hfExhibitCollegeID');
            if (hfCollegeID.value === hfExhibitCollegeID.value) {
                editedRow = eventArgs.get_itemIndexHierarchical();
                $find("<%= rgRubricItems.ClientID %>").get_masterTableView().editItem(editedRow);
            }
        }
        function CancelWorkflow() {
            var wnd = $find("<%= modalWorkflow.ClientID %>");
            wnd.close();
        }
        function CancelRequestArticulate() {
            var wnd = $find("<%= modalRequestArticulate.ClientID %>");
            wnd.close();
        }
        function CancelOverride() {
            var wnd = $find("<%= modalOverride.ClientID %>");
            wnd.close();
        }
        function refreshGrid() {
            var radGrid = $find("<%= rgCoursesArticulated.ClientID %>");
            radGrid.get_masterTableView().rebind();
        }
        function CancelChangeRole(sender, args) {
            var wnd = $find("<%= modalConfirm.ClientID %>");
            wnd.close();
        }
        function showModalRequest(sender, args) {
            // X button clicked
            if (args.get_argument() == null) {
                // full refresh (not location.reload() since it presubmission popup again)
                location.href = location.href;
            }
            // submit button in the articulation presubmission was pressed
            else {
                var wnd = $find("<%= modalRequestArticulate.ClientID %>");
                wnd.show();
            }
        }
    </script>
</asp:Content>
