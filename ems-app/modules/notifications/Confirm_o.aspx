%@ Page Title="" Language="C#" MasterPageFile="~/Common/templates/mainNotification.Master" AutoEventWireup="true" CodeBehind="Confirm_o.aspx.cs" Inherits="ems_app.modules.notifications.Confirm_o" %>

<%@ Register Src="~/UserControls/UnknownOccupationsNotification.ascx" TagPrefix="uc" TagName="UnknownOccupations" %>
<%@ Register Src="../../UserControls/UI/Favorites.ascx" TagName="Favorites" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/CollegeSummary.ascx" TagName="CollegeSummary" TagPrefix="uc2" %>
<%@ Register Src="../../UserControls/AuditTrail.ascx" TagName="AuditTrail" TagPrefix="uc3" %>
<%@ Register Src="~/UserControls/CollegeArticulationStats.ascx" TagPrefix="uc" TagName="CollegeArticulationStats" %>
<%@ Register Src="~/UserControls/QualifiedVetsButtons.ascx" TagPrefix="uc" TagName="QualifiedVetsButtons" %>
<%@ Register Src="~/UserControls/TopCollegeArticulations.ascx" TagPrefix="uc" TagName="TopCollegeArticulations" %>
<%@ Register Src="~/UserControls/CreateArticulationRecommendation.ascx" TagPrefix="uc" TagName="CreateArticulationByCriteria" %>
<%@ Register Src="~/UserControls/notifications/Messages.ascx" TagPrefix="uc8" TagName="NotificationMessages" %>
<%@ Register Src="~/UserControls/OtherCollegesNotes.ascx" TagPrefix="uc" TagName="OtherCollegesNotes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
    <style>
        html, body, form {
            height: 100% !important;
            margin: 0px;
            padding: 0px;
        }

        .RadGrid .rgSelectedRow td {
            background: none !important;
        }

        .RadGrid_Material .rgRow > td, .RadGrid_Material .rgAltRow > td, .RadGrid_Material .rgEditRow > td {
            border-bottom: 1px solid #ccc !important;
        }

        .RadSplitter_Material .rspSlideHeader, .RadSplitter_Material .rspSlideTitleContainer, .RadSplitter_Material .rspSlideTitleContainer, .RadSplitter_Material .rspSlideHeaderIconWrapper, .RadSplitter_Material .rspSlideTitleContainer, .RadSplitter_Material .rspSlideHeaderIconWrapper, .RadSplitter_Material .rspSlideTitleContainer, .RadSplitter_Material .rspSlideHeaderIconWrapper {
            background-color: #203864 !important;
            border-top: 1px solid #203864 !important;
            border-bottom: 1px solid #203864 !important;
        }

        .rspSlideHeaderUndockIcon, .RadSplitter .rspSlideHeaderCollapseIcon {
            height: 35px !important;
        }

        .RadSplitter .rspSlideHeaderUndockIcon:before {
            content: "\f053" !important;
            font-family: "FontAwesome" !important;
        }

        .section-to-print-title2 {
            /*display: none;*/
            visibility: hidden;
        }

        .RadButton {
            background-color: #203864;
            color: white;
            font-weight: bold;
            font-size: 14px;
            width: 100px;
            height: 40px;
            border-style: solid;
            border-width: 1px;
            border-radius: 0px;
            position: relative;
        }

        .button_nv_secundary {
            background-color: #d9d9d9;
            color: #203864;
            font-weight: bold;
            border: solid;
            border-color: #203864;
            border-width: thin;
            font-size: 14px;
            width: 90px;
            height: 40px;
        }
        .my-radbutton-style {
            background-color: #007acc; 
            color: #fff;
            border: 1px solid #007acc; 
            padding: 6px 12px; 
            border-radius: 3px; 
            font-size: 14px; 
            cursor: pointer; 
            text-align: center; 
            text-decoration: none; 
            display: inline-block; 
        }
        .Column_Header {
            background-color: white;
            border-top-style: solid;
            border-bottom-style: solid;
            border-color: #203864;
            border-width: thin;
            height: 40px;
            font-weight: bold;
            font-size: 14px;
        }

        @media print {

            @-moz-document url-prefix() {
                body * {
                    font-size: 25pt !important;
                }

                .specific-class {
                    /*font-size: 50pt !important;*/
                    margin-top: -200px;
                }

                .print-container {
                    position: absolute !important;
                    top: 20px !important;
                }

                .section-to-print {
                    position: absolute !important;
                    top: 420px !important;
                }

                .section-to-print2 {
                    position: absolute;
                    left: 0;
                    top: 1600px !important;
                    width: 120% !important;
                }

                .section-to-print3 {
                    position: absolute;
                    left: 0px;
                    top: 1060px !important;
                    border-bottom: 0px solid black;
                    width: 120%;
                }

            }
            
            
            body * {
                visibility: hidden;
                font-size: 14pt;
                margin-top: 0px;
            }
            
/*            .print-container {
                position: absolute;
                top: 100px;
            }*/

            .print-container {
                position: absolute !important;
                top: 500px !important;
            }

            .section-to-print-title, .section-to-print-title * {
                /*visibility: visible;*/
                visibility: hidden;
            }

            .section-to-print-title {
                /*position: absolute;*/
                left: 0px;
                top: 50px;
            }

            .section-to-print, .section-to-print * {
                visibility: visible;
            }

            .section-to-print {
/*                position: absolute;
                left: 0;
                top: 180px;
                border-bottom: 1px solid black;*/
                position: absolute;
                top: 300px;
            }

            .section-to-print2, .section-to-print2 * {
                visibility: visible;
            }

            .section-to-print2 {
                position: absolute;
                left: 0;
                top: 1100px;
                border-bottom: 0px solid black;
                width: 100%;
            }

/*            .section-to-print-central {
                flex: 0 0 50% !important;
                max-width: 50% !important;
            }*/

            .section-to-print3, .section-to-print3 * {
                visibility: visible;
            }

            .section-to-print3 {
                position: absolute;
                left: 0px;
                top: 660px;
                border-bottom: 0px solid black;
                width: 120%;
            }

            .section-to-print_matrix {
                position: absolute;
                left: 120px;
                top: 70px;
                width: 100%;
            }

                .section-to-print_matrix, .section-to-print_matrix * {
                    visibility: visible;
                }

            .section-to-print-title2 {
                visibility: visible;
                position: absolute;
                margin-top: -140px;
            }

                .section-to-print-title2 label {
                    visibility: visible;
                    font-weight: bolder;
                }
            

        }
        /*.RadGrid_Material .rgRow > td, .RadGrid_Material .rgAltRow > td, .RadGrid_Material .rgEditRow > td {
            padding: 5px !important;
        }

        #ctl00_ContentPlaceHolder1_rgArticulationCourses_rghcMenu_i10_HCFMRCMBFirstCond, #ctl00_ContentPlaceHolder1_rgArticulationCourses_rghcMenu_i10_HCFMRTBSecondCond_wrapper, #ctl00_ContentPlaceHolder1_rgArticulationCourses_rghcMenu_i10_HCFMRCMBSecondCond, .rgHCMShow, .rgHCMAnd {*/
        /*display:none !important;*/
        /*}

        #ctl00_ContentPlaceHolder1_rgArticulationCourses_rghcMenu_i10_HCFMRCMBSecondCond, .GridContextMenu_Material .rgHCMShow, .GridContextMenu_Material .rgHCMAnd, #ctl00_ContentPlaceHolder1_rgArticulationCourses_rghcMenu_i10_HCFMRTBSecondCond_wrapper {
            display: none !important;
        }
        .row-buttons a {
            display:block !important;
            width:max-content !important;
        }*/
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="appTitle" id="SystemTitle" runat="server"></p>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div id="mainContent" class="specific-class">
    <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server"></telerik:RadAjaxManager>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" Height="100%" LoadingPanelID="RadAjaxLoadingPanel1">
        <telerik:RadWindowManager ID="RadWindowManager1" runat="server" EnableViewState="false" Modal="false" Left="500px" Top="50px"></telerik:RadWindowManager>
        <telerik:RadToolTip runat="server" ID="RadToolTip1" Width="580px" Height="120px" OffsetX="-50" OffsetY="-50" IsClientID="false" EnableViewState="true" ShowCallout="false" RenderInPageRoot="true" RelativeTo="BrowserWindow" ContentScrolling="Auto" Position="BottomRight" Animation="Fade" HideEvent="ManualClose">
            <p id="divMsgs" runat="server">
                <asp:Label ID="Label1" runat="server" EnableViewState="true" Font-Bold="True">
                </asp:Label>
                <asp:Label ID="Label2" runat="server" EnableViewState="true" Font-Bold="True">
                </asp:Label>
            </p>
        </telerik:RadToolTip>
        <asp:HiddenField runat="server" ID="hfUserID" />
        <asp:HiddenField runat="server" ID="hfMessageID" />
        <asp:HiddenField runat="server" ID="hfActionTaken" />
        <asp:HiddenField runat="server" ID="hfArticulations" />
        <asp:HiddenField runat="server" ID="hfArticulationsID" />
        <asp:HiddenField ID="hvUserName" runat="server" />
        <asp:HiddenField ID="hvUserID" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hvCollegeID" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hvAppID" runat="server" />
        <asp:HiddenField ID="hvUserStage" runat="server" />
        <asp:HiddenField ID="hvUserStageOrder" runat="server" />
        <asp:HiddenField ID="hvExcludeArticulationOverYears" runat="server" />
        <asp:HiddenField ID="hvFirstStage" runat="server" />
        <asp:HiddenField ID="hvLastStage" runat="server" />
        <asp:HiddenField ID="hvFromUserCollegeID" runat="server" />
        <asp:HiddenField ID="hvFromUserStageID" runat="server" />
        <asp:HiddenField ID="hvDisabledArticulationsCount" runat="server" Value="0" />
        <asp:HiddenField ID="hvMessageCount" runat="server" ClientIDMode="Static" />


            <div class="row">
                <div class="col-md-7">
                    <div class="row print-container">
                        <div class="col-md-6 d-flex align-items-center">
                            <label style="font-weight: bolder; color: #203864; font-weight: bold; display: inline-block; margin-right: 10px;">Articulate:</label>
                            <textarea readonly="readonly" type="text" id="txtATitle" runat="server" style="color: #203864; font-weight: bold; background-color: #d9d9d9; font-size: 13px; align-content: center; align-items: center; display: inline; padding: 9px; width:82%; height: 45px; word-wrap: break-word; border: hidden; max-height: 70px; min-height: 45px"></textarea>
                        </div>
                        <div class="col-md-6 d-flex align-items-center">
                            <label style="font-weight: bolder; color: #203864; font-weight: bold; display: inline-block; margin-right: 10px;">with</label>
                            <textarea readonly="readonly" type="text" id="txtACriteria" runat="server" style="color: #203864; font-weight: bold; background-color: #d9d9d9; font-size: 13px; align-content: center; align-items: center; display: inline; padding: 9px; width:90%; height: 45px; word-wrap: break-word; border: hidden; max-height: 70px; min-height: 45px"></textarea>
                        </div>
                    </div>
                </div>
                <div class="col-md-5">
                    <div class="row">
                        <div class="col-md-4">
                            <asp:SqlDataSource runat="server" ID="SqlMatrix" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
                                SelectCommand="SELECT top 1 [dbo].[GetArticulationMatrix](ac.id) 'Matrix' FROM Articulation ac WHERE ac.id in (select value from [dbo].fn_split(@Articulations,','))">
                                <SelectParameters>
                                    <asp:ControlParameter Name="Articulations" ControlID="hfArticulations" Type="String" PropertyName="Value" DefaultValue="" />
                                </SelectParameters>
                            </asp:SqlDataSource>
                            <asp:Repeater ID="rptMatrix" runat="server" DataSourceID="SqlMatrix">
                                <ItemTemplate>
                                    <%# Eval("Matrix") %>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                        <div class="col-md-8">
                            <telerik:RadButton ID="rbAction" ValidationGroup="ConfirmAction" CausesValidation="true" runat="server" Text="" AutoPostBack="true" Primary="true" OnClick="rbAction_Click"></telerik:RadButton>
                            <telerik:RadButton ID="rbDeny" ValidationGroup="ConfirmAction" CausesValidation="true" runat="server" Text="" AutoPostBack="true" Primary="true" OnClick="rbDeny_Click"></telerik:RadButton>
                            <telerik:RadButton ID="RadButton1" runat="server" Text="Print" AutoPostBack="false" Primary="false" OnClientClicked="printContent"></telerik:RadButton>
                            <telerik:RadButton ID="RadButton2" runat="server" Text="Close" AutoPostBack="false" Primary="false" OnClientClicked="closeConfirm_o"></telerik:RadButton>
                            <%--<button type="button" class="my-radbutton-style" onclick="window.print();">Print</button>--%>
                            <button type="button" id="btnClose" onclick="window.open('', '_self', ''); window.close();" style="display:none;">Close</button>
                        </div>
                    </div>
                </div>
            </div>


<%--        <div class="row" style="margin-bottom: 30px; margin-top: -30px">
            <div class="col">
                <div class="section-to-print-title" style="width: 1030px; margin-top: 30px">
                    <label style="font-weight: bolder; color: #203864; font-weight: bold; margin-left:10px; margin-right: 20px;">Articulate:</label>
                    <textarea readonly="readonly" id="txtATitle" runat="server" style="margin-top: -15px; color: #203864; font-weight: bold; background-color: #d9d9d9; font-size: 13px; align-content: center; align-items: center; display: inline; padding: 9px; margin-right: 12px; width: 425px; height: 45px; word-wrap: break-word; border: hidden; max-height: 70px; min-height: 45px"></textarea>
                    <label style="font-weight: bolder; color: #203864; font-weight: bold; margin-right: 20px;">with</label>
                    <textarea readonly="readonly" type="text" id="txtACriteria" runat="server" style="margin-top: -15px; color: #203864; font-weight: bold; background-color: #d9d9d9; font-size: 13px; align-content: center; align-items: center; display: inline; padding: 9px; margin-right: 12px; width: 430px; height: 45px; word-wrap: break-word; border: hidden; max-height: 70px; min-height: 45px"></textarea>

                </div>
            </div>

            <div class="col">
                <asp:SqlDataSource runat="server" ID="SqlMatrix" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
                    SelectCommand="SELECT top 1 [dbo].[GetArticulationMatrix](ac.id) 'Matrix' FROM Articulation ac WHERE ac.id in (select value from [dbo].fn_split(@Articulations,','))">
                    <SelectParameters>
                        <asp:ControlParameter Name="Articulations" ControlID="hfArticulations" Type="String" PropertyName="Value" DefaultValue="" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </div>

            <div class="col-5">
                <div style="border: none; border-width: 0px; margin-top: 0px; margin-right: 5px;margin-left: 5px; width: 180px; display: flex;position:relative;">
                    <div class="section-to-print_matrix">
                        <asp:Repeater ID="rptMatrix" runat="server" DataSourceID="SqlMatrix">
                            <ItemTemplate>
                                <p class="bold"></p>
                                <%# Eval("Matrix") %>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
                <div style="text-align: right; margin-top: -60px; margin-right: 25px">
                    <telerik:RadButton ID="rbAction" ValidationGroup="ConfirmAction" CausesValidation="true" runat="server" Text="" AutoPostBack="true" Primary="true" OnClick="rbAction_Click"></telerik:RadButton>
                    <telerik:RadButton ID="rbDeny" ValidationGroup="ConfirmAction" CausesValidation="true" runat="server" Text="" AutoPostBack="true" Primary="true" OnClick="rbDeny_Click"></telerik:RadButton>
                    <button type="button" class="button_nv_secundary" onclick="window.print();">Print</button>
                    <button type="button" class="button_nv_secundary" onclick="window.open('', '_self', ''); window.close();">Close</button>
                </div>
            </div>

        </div>--%>

        <div class="row" style="margin-bottom: 50px; height: 50px">
            <div class="col-12">
                <span class="section-to-print-title2">The Articulation between course 
                       <label id="lblCourse" runat="server" style="margin: 3px;"></label>
                    and the credit recommendation
                       <label id="lblCriteria2" runat="server" style="margin: 3px;"></label>
                    is
                    <label id="lblResult" runat="server" style="margin: 3px;"></label>
                    Please see below for any notes associated with this action.
                </span>
            </div>

        </div>


        <div class="container-fluid">
            <telerik:RadSplitter RenderMode="Lightweight" ID="RadSplitter1" runat="server" Height="700px" Width="100%" LiveResize="true" BorderStyle="None" BorderWidth="0px">
                <telerik:RadPane ID="LeftPane" runat="server" Width="300" Scrolling="None" BorderStyle="None" BorderWidth="0px">
                    <asp:SqlDataSource ID="sqlCoursesDetails" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="PCCCourseDataSelect" SelectCommandType="StoredProcedure">
                        <SelectParameters>
                            <asp:ControlParameter Name="outline_id" ControlID="hfOutlineID" PropertyName="Value" Type="Int32" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <div class="section-to-print" style="border: none; border-width: 0px; margin-top: 7px">
                        <asp:Repeater ID="rptCourseDetails" runat="server" DataSourceID="sqlCoursesDetails">
                            <ItemTemplate>
                                <div class="row" style="font-size: 12px; color: #203864; border: solid; border-color: #203864; border-width: thin; height: 40px; text-align: center; display: flex; align-content: center; align-items: center;">
                                    <div class="col-12"><b>Course Information</b></div>
                                </div>
                                <div class="row" style="color: #203864; border: none; border-width: 0px;">
                                    <div class="col-3"><b>Course :</b></div>
                                    <div class="col-9"><%# String.Concat(Eval("_Subject"), " ", Eval("_CourseNumber")) %></div>
                                    <div class="col-3"><b>Title :</b></div>
                                    <div class="col-9"><%# Eval("_CourseTitle") %></div>
                                    <div class="col-3"><b>Units :</b></div>
                                    <div class="col-9"><%# Eval("_Units") %></div>
                                    <%--                                <div class="col-3"><b>Division :</b></div>
                                <div class="col-9"><%# Eval("_Division") %></div>--%>
                                    <div class="col-12"><b>Catalog Description :</b></div>
                                    <div class="col-12" style="text-align: justify;"><%# Eval("_CatalogDescription") %></div>
                                    <div class="col-12"><b>Taxonomy of Program Code (TOP CODE) :</b></div>
                                    <div class="col-12"><%# Eval("_TopsCode") %></div>
                                </div>
                            </ItemTemplate>
                            <FooterTemplate>
                            </FooterTemplate>
                        </asp:Repeater>
                    </div>
                    <asp:SqlDataSource runat="server" ID="sqlOtherMessages" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
                        SelectCommand="select distinct cpc.Criteria, concat(s.subject, '-',c.course_number,' ',course_title, ' ', u.unit, ' Unit(s)' ) 'Course', concat('This credit recommendation occurs in',(select count(*) from ACEExhibitCriteria where Criteria = cpc.Criteria),' Exhibit(s) course(s)') 'Ocurrences', cp.outline_id  from CriteriaPackageCriteria cpc join CriteriaPackage cp on cpc.PackageID = cp.Id join Course_IssuedForm c on cp.outline_id = c.outline_id join tblSubjects s on c.subject_id = s.subject_id join tblLookupUnits u on c.unit_id = u.unit_id join Messages m on  cp.id = m.CriteriaPackageID where m.ToUserID = 40 and cp.outline_id <> 10131  order by cpc.Criteria desc">
                        <SelectParameters>
                            <asp:ControlParameter Name="outline_id" ControlID="hfOutlineID" Type="Int32" PropertyName="Value" DefaultValue="" />
                            <asp:ControlParameter Name="ToUserID" ControlID="hfUserID" Type="Int32" PropertyName="Value" DefaultValue="0" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <div style="display: none !important">
                        <h2>Other Credit Recommendation Articulation(s) in your queue</h2>
                        <br />
                        <telerik:RadGrid ID="rgOtherMessages" runat="server" AllowSorting="True" AutoGenerateColumns="False" Culture="es-ES" DataSourceID="sqlOtherMessages" AllowFilteringByColumn="false" AllowPaging="false" GroupingSettings-CaseSensitive="false" RenderMode="Lightweight" AllowMultiRowSelection="true">
                            <ClientSettings AllowRowsDragDrop="false" AllowColumnsReorder="true" ReorderColumnsOnClient="true" EnableRowHoverStyle="false" EnableAlternatingItems="false">
                                <Selecting AllowRowSelect="True" EnableDragToSelectRows="false" />
                                <ClientEvents OnRowContextMenu="demo.RowContextMenu" />
                            </ClientSettings>
                            <MasterTableView Name="ParentGrid" DataSourceID="sqlOtherMessages" CommandItemDisplay="Top" CommandItemSettings-ShowAddNewRecordButton="false" CommandItemSettings-ShowExportToExcelButton="true" AllowFilteringByColumn="false" AllowMultiColumnSorting="true" HeaderStyle-Font-Bold="true" EnableHierarchyExpandAll="true" ItemStyle-BackColor="#f1f1f1" AlternatingItemStyle-BackColor="#f1f1f1" EnableHeaderContextMenu="true" AllowPaging="false">
                                <CommandItemTemplate>
                                    <div class="commandItems" style="padding: 5px;">
                                        <div class="row">
                                            <div class="col-sm-8">
                                                <telerik:RadButton runat="server" ID="btnMoveForward" OnClientClick="javascript:if(!confirm('Are you sure you want to approve this articulation(s) ?')){return false;}" ButtonType="StandardButton" Text="MoveForward" CommandName="MoveForward" ToolTip="Approve selected articulation(s)">
                                                    <ContentTemplate>
                                                        <i class='fa fa-send'></i><span class="txtMoveForward">Approve</span>
                                                    </ContentTemplate>
                                                </telerik:RadButton>
                                                <telerik:RadButton runat="server" ID="btnReturn" OnClientClick="javascript:if(!confirm('Are you sure you want to Return this articulation(s) ?')){return false;}" ButtonType="StandardButton" Text="Return" CommandName="Return" ToolTip="Return selected articulation(s)">
                                                    <ContentTemplate>
                                                        <i class='fa fa-hand-o-left'></i>Return
                                           
                                                    </ContentTemplate>
                                                </telerik:RadButton>
                                                <telerik:RadButton runat="server" ID="btnDenied" OnClientClick="javascript:if(!confirm('Are you sure you want to Deny this articulation(s) ?')){return false;}" ButtonType="StandardButton" Text="Deny" CommandName="Denied" ToolTip="Deny selected articulation(s)">
                                                    <ContentTemplate>
                                                        <i class='fa fa-ban'></i>Deny
                                           
                                                    </ContentTemplate>
                                                </telerik:RadButton>
                                            </div>
                                        </div>
                                    </div>
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridClientSelectColumn UniqueName="ClientSelectColumn" HeaderStyle-Width="20px">
                                    </telerik:GridClientSelectColumn>
                                    <telerik:GridBoundColumn SortExpression="Course" HeaderText="Course" DataField="Course" UniqueName="Course" AllowFiltering="false" ReadOnly="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Center" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" ShowFilterIcon="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn SortExpression="Criteria" HeaderText="Credit Recommendation" DataField="Criteria" UniqueName="Criteria" AllowFiltering="false" ReadOnly="true" ItemStyle-Font-Bold="false" HeaderStyle-Width="150px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn SortExpression="Ocurrences" HeaderText="Ocurrences" DataField="Ocurrences" UniqueName="Ocurrences" AllowFiltering="false" ReadOnly="true" ItemStyle-Font-Bold="false" HeaderStyle-Font-Bold="true" HeaderStyle-Width="100px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="outline_id" UniqueName="outline_id" Display="false"></telerik:GridBoundColumn>
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </div>
                </telerik:RadPane>
                <telerik:RadSplitBar ID="RadSplitbar1" runat="server" Height="100%">
                </telerik:RadSplitBar>

                <telerik:RadPane ID="MainPane" runat="server" Height="100%">

                    <!-- <telerik:RadLabel ID="rlMessage" runat="server"></telerik:RadLabel> -->
                    <asp:HiddenField ID="hfOutlineID" runat="server" />
                    <asp:SqlDataSource runat="server" ID="sqlFacultyReviewArticulations" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
                        SelectCommand="SELECT ac.ExhibitID, [dbo].[CourseExistInCollege] (@CollegeID,sub.subject,cif.course_number) AS 'CourseExists', [dbo].[CheckArticulationExistInCollege](@CollegeID,sub.subject,cif.course_number, ac.AceID, ac.TeamRevd) AS 'ArticulationExists', [dbo].[GetArticulationMatrix](ac.id) 'Matrix', ac.id, ac.LastSubmittedOn as LastSubmitted, (SELECT STUFF((SELECT ', ' + criteria FROM (select ArticulationID, ArticulationType, Criteria from ArticulationCriteria join tblLookupConditions con on ConditionID = con.id) a where a.ArticulationID = ac.ArticulationID	and a.ArticulationType = ac.ArticulationType FOR XML PATH('')) ,1,1,'')) AS SelectedCriteria, sub.subject , cif.course_number , cif.course_title, case when ac.ArticulationType = 1 then 'ACE Course' else 'Occupation' end as 'ArticulationTypeName', ac.ArticulationID, ac.ArticulationType articulation_type, ac.outline_id, ac.AceID, cc.Exhibit, ac.Title, ac.TeamRevd, ac.CreatedOn, cc.Occupation , ac.outline_id, s.RoleID, ac.id, ac.ArticulationType, ac.ArticulationStatus, ac.ArticulationStage ,  case when ( ac.Notes = '' or ac.Notes is null) and (ac.Justification = '' or ac.Justification is null)  and (ac.ArticulationOfficerNotes = '' or ac.ArticulationOfficerNotes is null) then '' else CONCAT('Initiator Notes : ', ISNULL(NULLIF(ac.Notes, ''), 'None') , ' - Faculty Notes : ', ISNULL(NULLIF(ac.Justification, ''), 'None'), ' - Articulation Office Notes : ', ISNULL(NULLIF(ac.ArticulationOfficerNotes, ''), 'None') ) end as ArticulationNotes,  ISNULL(NULLIF(ac.Notes, ''), 'None') as Notes, ISNULL(NULLIF(ac.Justification, ''), 'None') as Justification,ISNULL(NULLIF(ac.ArticulationOfficerNotes, ''), 'None') as  ArticulationOfficerNotes,  ac.ArticulationType as 'articulation_type', ac.ArticulationStatus as 'status_id', ac.ArticulationStage as 'stage_id', cc.Exhibit,   concat(mu.firstname , ', ' , mu.lastname) as 'FullName' , cc.Occupation, ac.ModifiedBy, ac.Articulate, ac.CollegeID, c.CollegeAbbreviation as 'ArticulationCollege', STUFF((SELECT ',' + Criteria FROM ArticulationCriteria a where a.ArticulationID = ac.ArticulationID and a.ArticulationType =ac.ArticulationType FOR XML PATH('') ), 1, 1, '') Criteria FROM Articulation ac LEFT OUTER JOIN AceExhibit cc on ac.ExhibitID = cc.ID LEFT OUTER JOIN tblusers u on ac.CreatedBy = u.userid LEFT OUTER JOIN TBLUSERS mu on ac.LastSubmittedBy = mu.UserID LEFT OUTER JOIN Stages s on ac.ArticulationStage = s.Id LEFT OUTER JOIN Course_IssuedForm cif on ac.outline_id = cif.outline_id LEFT OUTER JOIN tblsubjects sub ON cif.subject_id = sub.subject_id LEFT OUTER JOIN LookupColleges C ON ac.CollegeID = C.CollegeID WHERE ac.id in (select value from [dbo].fn_split(@Articulations,',')) ORDER BY ac.LastSubmittedOn DESC">
                        <SelectParameters>
                            <asp:ControlParameter Name="Articulations" ControlID="hfArticulations" Type="String" PropertyName="Value" DefaultValue="" />
                            <asp:ControlParameter Name="CollegeID" ControlID="hvCollegeID" Type="Int32" PropertyName="Value" DefaultValue="0" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <label id="lblMessages" visible="false" runat="server" class="alert alert-info" style="margin-top: 5px; margin-bottom: 6px;"><i class="fa fa-exclamation-triangle" aria-hidden="true"></i></label>
                    <asp:Label ID="lConfirmText" runat="server" CssClass="d-block alert alert-success"></asp:Label>
                    <asp:Panel ID="pnlCriteriaPackage" runat="server" Visible="false">
                        <div class="row rounded-2 bg-light mb-2 p-2">
                            <div class="col-md-6">
                                <h3>Course(s)</h3>
                                <telerik:RadLabel ID="rlCourses" runat="server"></telerik:RadLabel>
                            </div>
                            <div class="col-md-6">
                                <h3>Credit Recommendation(s)</h3>
                                <telerik:RadLabel ID="rlCriteria" runat="server"></telerik:RadLabel>
                            </div>
                        </div>
                    </asp:Panel>
                    <%--<telerik:RadTextBox ID="rtbNotes" ValidationGroup="ConfirmAction" EmptyMessage="Please add some notes..." runat="server" InputType="Text" TextMode="MultiLine" Rows="4" Skin="Metro" Width="100%" BackColor="LightYellow"></telerik:RadTextBox>--%>

                    <div class="section-to-print2">
                        <div class="row">
                            <div class="col-12 col-sm-6 col-md-6">
                                <asp:HiddenField ID="hiddenFieldTrue" runat="server" />
                                <telerik:RadGrid ID="rgFacultyReviewArticulations" Skin="Metro" BorderStyle="None" runat="server" AllowSorting="True" AutoGenerateColumns="False" Culture="es-ES" DataSourceID="sqlFacultyReviewArticulations" AllowFilteringByColumn="false" AllowPaging="false" GroupingSettings-CaseSensitive="false" OnItemCommand="rgFacultyReviewArticulations_ItemCommand" RenderMode="Lightweight" OnItemDataBound="rgFacultyReviewArticulations_ItemDataBound" AllowMultiRowSelection="true" OnPreRender="rgFacultyReviewArticulations_PreRender" SelectedItemStyle-BorderStyle="None" SelectedItemStyle-ForeColor="Black">
                                    <ClientSettings AllowRowsDragDrop="false" AllowColumnsReorder="true" ReorderColumnsOnClient="true" EnableRowHoverStyle="false" EnableAlternatingItems="false">
                                        <Selecting AllowRowSelect="True" EnableDragToSelectRows="false" />
                                        <%--<ClientEvents OnRowDblClick="RowDblClickHighlightCriteria" OnRowContextMenu="demo.RowContextMenu" />--%>
                                        <ClientEvents OnRowContextMenu="demo.RowContextMenu" />
                                    </ClientSettings>
                                    <MasterTableView Name="ParentGrid" Width="140%" DataSourceID="sqlFacultyReviewArticulations" CommandItemDisplay="Top" CommandItemSettings-ShowAddNewRecordButton="false" CommandItemSettings-ShowExportToExcelButton="true" AllowFilteringByColumn="false" AllowMultiColumnSorting="true" EnableHierarchyExpandAll="false" HierarchyDefaultExpanded="false" HierarchyLoadMode="Client" DataKeyNames="id" AlternatingItemStyle-BorderWidth="0px" ItemStyle-BackColor="#f1f1f1" AlternatingItemStyle-BackColor="#f1f1f1" ItemStyle-BorderColor="#f1f1f1" AlternatingItemStyle-BorderColor="#f1f1f1" ItemStyle-ForeColor="Black" AlternatingItemStyle-ForeColor="Black" HeaderStyle-Font-Bold="true" HeaderStyle-Height="40px" HeaderStyle-ForeColor="#203864" HeaderStyle-Font-Size="16px" HeaderStyle-BorderWidth="1px" EnableHeaderContextMenu="true" AllowPaging="false">
                                        <CommandItemTemplate>
                                            <div class="commandItems" style="padding: 5px;">
                                                <div class="row">
                                                    <div class="col-sm-8">
                                                        <telerik:RadButton runat="server" ID="btnAdopt" ToolTip="Check to adopt selected articulations." CommandName="Adopt" Text=" Adopt selected articulations" ButtonType="LinkButton">
                                                            <ContentTemplate>
                                                                <i class="fa fa-clone"></i>Adopt 
                                           
                                                            </ContentTemplate>
                                                        </telerik:RadButton>
                                                        <telerik:RadButton runat="server" ID="btnMoveForward" OnClientClick="javascript:if(!confirm('Are you sure you want to approve this articulation(s) ?')){return false;}" ButtonType="StandardButton" Text="MoveForward" CommandName="MoveForward" ToolTip="Approve selected articulation(s)">
                                                            <ContentTemplate>
                                                                <i class='fa fa-send'></i><span class="txtMoveForward">Approve</span>
                                                            </ContentTemplate>
                                                        </telerik:RadButton>
                                                        <telerik:RadButton runat="server" ID="btnReturn" OnClientClick="javascript:if(!confirm('Are you sure you want to Return this articulation(s) ?')){return false;}" ButtonType="StandardButton" Text="Return" CommandName="Return" ToolTip="Return selected articulation(s)">
                                                            <ContentTemplate>
                                                                <i class='fa fa-hand-o-left'></i>Return
                                           
                                                            </ContentTemplate>
                                                        </telerik:RadButton>
                                                        <telerik:RadButton runat="server" ID="btnDenied" OnClientClick="javascript:if(!confirm('Are you sure you want to Deny this articulation(s) ?')){return false;}" ButtonType="StandardButton" Text="Deny" CommandName="Denied" ToolTip="Deny selected articulation(s)">
                                                            <ContentTemplate>
                                                                <i class='fa fa-ban'></i>Deny
                                           
                                                            </ContentTemplate>
                                                        </telerik:RadButton>
                                                    </div>
                                                    <div class="col-sm-4 text-right" style="padding-top: 5px;">
                                                        <asp:Label runat="server" ID="lblDanger" CssClass="alert"></asp:Label>
                                                        &nbsp;
                                               
                                            <asp:Label runat="server" ID="lblWarning" CssClass="alert"></asp:Label>
                                                        &nbsp;
                                               
                                            <asp:Label runat="server" ID="lblSuccess" CssClass="alert"></asp:Label>
                                                        &nbsp;
                                   
                                                    </div>
                                                </div>
                                            </div>
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridClientSelectColumn UniqueName="ClientSelectColumn" Display="false">
                                            </telerik:GridClientSelectColumn>
                                            <telerik:GridTemplateColumn UniqueName="MyCheckbox" HeaderText="" HeaderStyle-BorderColor="#203864" Display="false">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="mycheckbox" runat="server" Enabled="false" Checked="true" />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="CollegeID" UniqueName="CollegeID" HeaderText="College ID" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="#203864" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="White" Display="false"></telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="ExhibitID" UniqueName="ExhibitID" Display="false"></telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="CourseExists" UniqueName="CourseExists" Display="false"></telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="ArticulationExists" UniqueName="ArticulationExists" Display="false"></telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="ArticulationCollege" UniqueName="ArticulationCollege" HeaderText="College" HeaderStyle-Width="60px" FilterControlWidth="60px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" ShowFilterIcon="true" AllowFiltering="false" ShowSortIcon="true" AllowSorting="false" Visible="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="subject" UniqueName="subject" HeaderText="Subject" HeaderStyle-Width="60px" FilterControlWidth="60px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" ShowFilterIcon="true" AllowFiltering="false" ShowSortIcon="true" AllowSorting="false" Display="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="course_number" UniqueName="course_number" HeaderText="Course Number" HeaderStyle-Width="40px" FilterControlWidth="40px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" ShowFilterIcon="true" AllowFiltering="false" ShowSortIcon="true" AllowSorting="true" Display="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="course_title" UniqueName="course_title" HeaderText="Course Title" FilterControlWidth="100px" AutoPostBackOnFilter="true" ShowFilterIcon="true" CurrentFilterFunction="Contains" AllowFiltering="false" Display="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="ArticulationTypeName" UniqueName="ArticulationTypeName" ItemStyle-Width="80px" HeaderText="Type" AllowFiltering="false" Display="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn SortExpression="AceID" HeaderText="ACE ID" DataField="AceID" UniqueName="AceID" HeaderStyle-Width="90px" FilterControlWidth="80px" AllowFiltering="false" Display="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridTemplateColumn UniqueName="ExhibitLink" HeaderText="Exhibit Title" SortExpression="Title" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderColor="#203864" HeaderStyle-Width="55%" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="White" ItemStyle-ForeColor="Black">
                                                <ItemTemplate>
                                                    <asp:HyperLink NavigateUrl="javascript:showExhibit();" runat="server" ID="hlExhibit" Text="" Font-Underline="true" HeaderStyle-BorderColor="#203864" ForeColor="Blue"></asp:HyperLink>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridBoundColumn DataField="Notes" UniqueName="Notes" ItemStyle-Width="80px" HeaderText="Type" AllowFiltering="false" Display="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Justification" UniqueName="Justification" ItemStyle-Width="80px" HeaderText="Type" AllowFiltering="false" Display="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="ArticulationOfficerNotes" UniqueName="ArticulationOfficerNotes" ItemStyle-Width="80px" HeaderText="Type" AllowFiltering="false" Display="false">
                                            </telerik:GridBoundColumn>
                                            <%--        <telerik:GridTemplateColumn AllowFiltering="false" ItemStyle-HorizontalAlign="Center" HeaderText="Initiator Notes" HeaderStyle-Width="100px" EnableHeaderContextMenu="false" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderColor="#203864" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="White">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="btnRadToolTipIN" Text='<i class="fa fa-commenting" aria-hidden="true" style="font-size: 1.5em;text-align:Center"></i>' />
                                            <telerik:RadToolTip ManualClose="true" ID="RadToolTipIN" TargetControlID="btnRadToolTipIN" runat="server" Width="800px" Title="Initiator Notes" RelativeTo="Element" Position="MiddleRight" HideEvent="LeaveTargetAndToolTip" Text='<%# DataBinder.Eval(Container, "DataItem.Notes") %>'></telerik:RadToolTip>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" ItemStyle-HorizontalAlign="Center" HeaderText="Faculty Notes" HeaderStyle-Width="100px" EnableHeaderContextMenu="false" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderColor="#203864" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="White">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="btnRadToolTipFN" Text='<i class="fa fa-commenting" aria-hidden="true" style="font-size: 1.5em;text-align:Center"></i>' />
                                            <telerik:RadToolTip ManualClose="true" ID="RadToolTipFN" TargetControlID="btnRadToolTipFN" runat="server" Width="800px" Title="Faculty Notes" RelativeTo="Element" Position="MiddleRight" HideEvent="LeaveTargetAndToolTip" Text='<%# DataBinder.Eval(Container, "DataItem.Justification") %>'></telerik:RadToolTip>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn AllowFiltering="false" ItemStyle-HorizontalAlign="Center" HeaderText="Articulation Officer Notes" HeaderStyle-Width="120px" EnableHeaderContextMenu="false" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderColor="#203864" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="White">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="btnRadToolTipAO" Text='<i class="fa fa-commenting" aria-hidden="true" style="font-size: 1.5em;text-align:Center"></i>' />
                                            <telerik:RadToolTip ManualClose="true" ID="RadToolTipAO" TargetControlID="btnRadToolTipAO" runat="server" Width="800px" Title="Articulation Officer Notes" RelativeTo="Element" Position="MiddleRight" HideEvent="LeaveTargetAndToolTip" Text='<%# DataBinder.Eval(Container, "DataItem.ArticulationOfficerNotes") %>'></telerik:RadToolTip>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>--%>
                                            <telerik:GridTemplateColumn UniqueName="AceIDExhibitLink" HeaderText="ID" SortExpression="AceID" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="#203864" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="White">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAceIDExhibit" runat="server" />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridDateTimeColumn DataField="TeamRevd" DataType="System.DateTime" FilterControlAltText="Filter TeamRevd column" HeaderText="TeamRevd Date" SortExpression="TeamRevd" UniqueName="TeamRevd" DataFormatString="{0:MM/dd/yyyy}" AutoPostBackOnFilter="true" PickerType="DatePicker" FilterControlWidth="110px" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="120px" HeaderStyle-BorderWidth="1px" AllowFiltering="false" HeaderStyle-BorderColor="#203864" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="White">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </telerik:GridDateTimeColumn>
                                            <telerik:GridBoundColumn SortExpression="Occupation" HeaderText="Occupation" DataField="Occupation" UniqueName="Occupation" AllowFiltering="false" FilterControlWidth="50px" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Center" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" ShowFilterIcon="true" Display="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn SortExpression="Title" HeaderText="Title" HeaderStyle-BorderColor="#203864" DataField="Title" UniqueName="Title" AutoPostBackOnFilter="true" ShowFilterIcon="true" CurrentFilterFunction="Contains" AllowFiltering="false" Display="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn SortExpression="ArticulationNotes" HeaderText="Notes" DataField="ArticulationNotes" UniqueName="ArticulationNotes" AllowFiltering="false" ReadOnly="true" ItemStyle-Font-Bold="false" HeaderStyle-Font-Bold="true" HeaderStyle-Width="200px" Display="false" EmptyDataText="">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Notes" Display="false">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ToolTip="Articulation Notes" ID="lblArticulationNotes" Visible="false" Text="<i class='fa fa-commenting fa-lg'></i>" />
                                                    <telerik:RadToolTip RenderMode="Lightweight" ID="RadToolTip11" runat="server" TargetControlID="lblArticulationNotes" Width="450px" RelativeTo="Element" Position="MiddleRight" ManualClose="false" HideEvent="LeaveTargetAndToolTip">
                                                        <%# DataBinder.Eval(Container, "DataItem.ArticulationNotes") %>
                                                    </telerik:RadToolTip>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn SortExpression="SelectedCriteria" HeaderText="Credit Recommendation" DataField="SelectedCriteria" UniqueName="SelectedCriteria" AllowFiltering="false" ReadOnly="true" ItemStyle-Font-Bold="true" HeaderStyle-Font-Bold="true" HeaderStyle-Width="200px" Display="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn SortExpression="FullName" HeaderText="Submitted By" DataField="FullName" UniqueName="FullName" AllowFiltering="false" ReadOnly="true" ItemStyle-Font-Bold="false" HeaderStyle-Font-Bold="true" HeaderStyle-Width="100px" Display="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridDateTimeColumn DataField="CreatedOn" DataType="System.DateTime" FilterControlAltText="Filter CreatedOn column" HeaderText="Created On" SortExpression="CreatedOn" UniqueName="CreatedOn" DataFormatString="{0:MM/dd/yyyy}" AutoPostBackOnFilter="true" PickerType="DatePicker" FilterControlWidth="110px" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true" CurrentFilterFunction="EqualTo" ShowFilterIcon="true" Display="false">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </telerik:GridDateTimeColumn>
                                            <telerik:GridDateTimeColumn DataField="LastSubmitted" DataType="System.DateTime" FilterControlAltText="Filter LastSubmitted column" HeaderText="Last Submitted" SortExpression="LastSubmitted" UniqueName="LastSubmitted" DataFormatString="{0:MM/dd/yyyy}" AutoPostBackOnFilter="true" PickerType="DatePicker" FilterControlWidth="110px" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true" CurrentFilterFunction="EqualTo" ShowFilterIcon="true" Display="false">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </telerik:GridDateTimeColumn>
                                            <telerik:GridBoundColumn DataField="outline_id" UniqueName="outline_id" Display="false"></telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="id" UniqueName="id" Display="false"></telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="ExhibitID" UniqueName="ExhibitID" Display="false"></telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="ArticulationID" UniqueName="ArticulationID" Display="false"></telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="ArticulationStage" UniqueName="ArticulationStage" Display="false"></telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="ArticulationStatus" UniqueName="ArticulationStatus" Display="false"></telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="ArticulationType" UniqueName="ArticulationType" Display="false"></telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="ArticulationType" UniqueName="EntityType" Display="false"></telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn DataField="StartDate" DataType="System.DateTime" UniqueName="StartDate" DataFormatString="{0:MM/dd/yyyy}" HeaderStyle-BorderColor="#203864" Display="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="EndDate" DataType="System.DateTime" UniqueName="EndDate" DataFormatString="{0:MM/dd/yyyy}" HeaderStyle-BorderColor="#203864" Display="false">
                                            </telerik:GridBoundColumn>
                                        </Columns>
                                        <%--  <NestedViewTemplate>
                                    <div class="row" style="padding: 5px; font-size: 10px;">
                                        <div class="col-sm-4">
                                            <p class="bold"></p>
                                            <%# Eval("Matrix") %>
                                        </div>
                                        <div class="col-sm-4">
                                            <p class="bold">Initiator Notes</p>
                                            <%# Eval("Notes") %>
                                            <p class="bold">Faculty Notes</p>
                                            <%# Eval("Justification") %>
                                            <p class="bold">Articulation Officer Notes</p>
                                            <%# Eval("ArticulationOfficerNotes") %>
                                        </div>
                                        <div class="col-sm-4">
                                            <p class="bold"></p>
                                            <%# Eval("SelectedCriteria") %>
                                        </div>
                                    </div>
                                </NestedViewTemplate>--%>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </div>
                        </div>
                    </div>
                    <input type="hidden" id="radGridClickedRowIndex" name="radGridClickedRowIndex" runat="server" />
                    <input type="hidden" id="radGridClickedRowIndexAdopt" name="radGridClickedRowIndexAdopt" runat="server" />
                    <input type="hidden" id="hvOutlineID" name="hvOutlineID" runat="server" />
                    <input type="hidden" id="hvID" name="hvID" runat="server" />
                    <input type="hidden" id="hvArticulationID" name="hvArticulationID" runat="server" />
                    <input type="hidden" id="hvArticulationType" name="hvArticulationType" runat="server" />
                    <input type="hidden" id="hvArticulationStage" name="hvArticulationStage" runat="server" />
                    <input type="hidden" id="hvAceID" name="hvAceID" runat="server" />
                    <input type="hidden" id="hvTeamRevd" name="hvTeamRevd" runat="server" />
                    <input type="hidden" id="hvTitle" name="hvTitle" runat="server" />
                    <input type="hidden" id="hvCriteriaPackageID" name="hvCriteriaPackageID" runat="server" />
                    <input type="hidden" id="hvExhibitID" name="hvExhibitID" runat="server" />
                    <telerik:RadContextMenu ID="RadMenu1" runat="server" OnItemClick="RadMenu1_ItemClick" EnableRoundedCorners="true" EnableShadows="true">
                        <Items>
                            <telerik:RadMenuItem Text="Approve" Value="MoveForward">
                            </telerik:RadMenuItem>
                            <telerik:RadMenuItem Text="Archive" Value="Archive">
                            </telerik:RadMenuItem>
                            <telerik:RadMenuItem Text="Deny" Value="Denied">
                            </telerik:RadMenuItem>
                            <telerik:RadMenuItem Text="Edit Articulation" Value="Edit">
                            </telerik:RadMenuItem>
                            <telerik:RadMenuItem Text="Return" Value="Return">
                            </telerik:RadMenuItem>
                            <telerik:RadMenuItem Text="View Articulation" Value="View">
                            </telerik:RadMenuItem>
                            <telerik:RadMenuItem Text="View Exhibit" Value="ViewExhibit">
                            </telerik:RadMenuItem>
                        </Items>
                    </telerik:RadContextMenu>
                    <telerik:RadContextMenu ID="RadMenuAdopt" runat="server" OnItemClick="RadMenu1_ItemClick" EnableRoundedCorners="true" EnableShadows="true">
                        <Items>
                            <telerik:RadMenuItem Text="Adopt" Value="Adopt">
                            </telerik:RadMenuItem>
                            <telerik:RadMenuItem Text="View" Value="View">
                            </telerik:RadMenuItem>
                        </Items>
                    </telerik:RadContextMenu>
                </telerik:RadPane>


                <telerik:RadPane ID="RadPaneRight" runat="server" Height="100%">
                    <div class="section-to-print3">
                        <div class="row">
                            <div class="col-12">
                                <asp:Panel ID="pnlNotes" runat="server">
                                    <div class="row" style="padding: 10px 0;">
                                        <div class="col-sm-3">
                                            <h3 style="color: #203864">Initiator Notes :</h3>
                                        </div>
                                        <div class="col-sm-6">
                                            <textarea readonly="readonly" id="txtAInitiatorNotes" runat="server" style="color: #203864; font-weight: bold; background-color: #d9d9d9; font-size: 13px; display: inline; padding: 9px; margin-right: 12px; width: 350px; height: 70px; word-wrap: break-word; border: hidden; max-height: 70px; min-height: 70px"></textarea>

                                        </div>
                                    </div>
                                    <div class="row" style="padding: 10px 0;">
                                        <div class="col-sm-3">
                                            <h3 style="color: #203864">Faculty Notes :</h3>
                                        </div>
                                        <div class="col-sm-6">
                                            <textarea readonly="readonly" id="txtAFacultyNotes" runat="server" style="color: #203864; font-weight: bold; background-color: #d9d9d9; font-size: 13px; display: inline; padding: 9px; margin-right: 12px; width: 350px; height: 70px; word-wrap: break-word; border: hidden; max-height: 70px; min-height: 70px"></textarea>

                                        </div>
                                    </div>
                                    <div class="row" style="padding: 10px 0;">
                                        <div class="col-sm-3">
                                            <h3 style="color: #203864">Articulation Officer Notes :</h3>
                                        </div>
                                        <div class="col-sm-6">
                                            <textarea readonly="readonly" id="txtAAONotes" runat="server" style="color: #203864; font-weight: bold; background-color: #d9d9d9; font-size: 13px; display: inline; padding: 9px; margin-right: 12px; width: 350px; height: 70px; word-wrap: break-word; border: hidden; max-height: 70px; min-height: 70px"></textarea>

                                        </div>
                                    </div>
                                    <div class="row" id="dcNotes" runat="server" style="padding: 10px 0;">
                                        <div class="col-sm-6">
                                            <h3 style="color: #203864">District Colleges Notes :</h3>
                                        </div>

                                        <asp:SqlDataSource ID="sqlNotes" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT * FROM ( SELECT DISTINCT CONCAT (CASE WHEN A.Notes IS NULL OR A.Notes = '' THEN '' ELSE CONCAT('<b>Initiator Notes : </b>',A.Notes,'<BR/>') END , CASE WHEN A.Justification IS NULL OR A.Justification = '' THEN '' ELSE CONCAT('<b>Faculty Notes : </b>',A.Justification,'<BR/>') END ,CASE WHEN A.ArticulationOfficerNotes IS NULL OR A.ArticulationOfficerNotes = '' THEN '' ELSE CONCAT('<b>Articulation Officer Notes : </b>',A.ArticulationOfficerNotes,'<BR/>') END ) AS Notes, col.College FROM Articulation a JOIN Course_IssuedForm c ON a.outline_id = c.outline_id JOIN tblSubjects s ON c.subject_id = s.subject_id JOIN LookupColleges col ON A.CollegeID = col.CollegeID join mapcohort mc on col.college= mc.college_name  WHERE A.Id in (select value from [dbo].fn_split(@Articulations,',')) and A.ArticulationStatus = 1) A WHERE Notes <> '' ">
                                            <SelectParameters>
                                                <asp:ControlParameter Name="Articulations" ControlID="hfArticulations" Type="String" PropertyName="Value" DefaultValue="" />
                                                <asp:ControlParameter Name="CollegeID" ControlID="hvCollegeID" Type="Int32" PropertyName="Value" DefaultValue="0" />
                                            </SelectParameters>
                                        </asp:SqlDataSource>
                                        <telerik:RadGrid ID="rgNotes" DataSourceID="sqlNotes" AllowPaging="True" Width="100%" runat="server" AutoGenerateColumns="False" AllowSorting="True" PageSize="10" AllowAutomaticInserts="false" AllowAutomaticUpdates="false" AllowAutomaticDeletes="false" EditItemStyle-BackColor="#ffff66" Skin="Metro" BorderStyle="None" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#203864">
                                            <ClientSettings AllowDragToGroup="false">
                                                <Selecting AllowRowSelect="True" EnableDragToSelectRows="false" />
                                            </ClientSettings>
                                            <MasterTableView AutoGenerateColumns="false" CommandItemDisplay="Top">
                                                <Columns>
                                                    <telerik:GridBoundColumn SortExpression="Notes" HeaderText="Notes" DataField="Notes" UniqueName="Notes" AllowFiltering="false" ReadOnly="true" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderColor="#203864" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="White" ItemStyle-ForeColor="Black">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn SortExpression="College" HeaderText="College" DataField="College" UniqueName="College" AllowFiltering="false" ReadOnly="true" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderColor="#203864" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="White" ItemStyle-ForeColor="Black">
                                                    </telerik:GridBoundColumn>
                                                </Columns>
                                                <EditFormSettings ColumnNumber="2" FormMainTableStyle-CellPadding="5" FormTableStyle-CellPadding="5" EditColumn-ButtonType="ImageButton"></EditFormSettings>
                                            </MasterTableView>
                                        </telerik:RadGrid>

                                    </div>

                                    <div class="row" style="padding: 10px 0;">

                                        <div class="col-sm-10">
                                            <h3 style="color: #203864">Articulation Documents :</h3>
                                        <asp:SqlDataSource ID="sqlDocuments" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
                                            SelectCommand="SELECT distinct ad.id, ad.filename, ad.filedescription, ad.binarydata, concat(u.lastname, ', ' , u.firstname ) as 'FullName', ad.CreatedBy FROM [ArticulationDocuments] ad left outer join tblusers u on ad.CreatedBy = u.userid  where ad.ArticulationID in (select value from [dbo].fn_split(@ArticulationsID,','))">
                                            <SelectParameters>
                                                <asp:ControlParameter Name="ArticulationsID" ControlID="hfArticulationsID" Type="String" PropertyName="Value" DefaultValue="" />
                                            </SelectParameters>
                                        </asp:SqlDataSource>
                                        <telerik:RadGrid ID="rgArticulationDocs" DataSourceID="sqlDocuments" AllowPaging="True" Width="100%" runat="server" AutoGenerateColumns="False" AllowSorting="True" PageSize="10" AllowAutomaticInserts="false" AllowAutomaticUpdates="false" AllowAutomaticDeletes="false" EditItemStyle-BackColor="#ffff66" Skin="Metro" OnItemCommand="rgArticulationDocs_ItemCommand" BorderStyle="None" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#203864">
                                            <ClientSettings AllowDragToGroup="false">
                                                <Selecting AllowRowSelect="True" EnableDragToSelectRows="false" />
                                            </ClientSettings>
                                            <MasterTableView DataKeyNames="id" AutoGenerateColumns="false" CommandItemDisplay="Top">
                                                <CommandItemSettings ShowAddNewRecordButton="true" ShowRefreshButton="true" />
                                                <Columns>
                                                    <telerik:GridBoundColumn DataField="id" FilterControlAltText="Filter id column" HeaderText="id" SortExpression="id" UniqueName="id" Display="false" ReadOnly="true">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridTemplateColumn AllowFiltering="false" HeaderStyle-Width="10px" ItemStyle-Width="10px" Exportable="false" EnableHeaderContextMenu="false" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderColor="#203864" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="White" ItemStyle-ForeColor="Black">
                                                        <ItemTemplate>
                                                            <asp:LinkButton runat="server" ToolTip="Downloaad/View file" CommandName="Download" ID="btnDownload" Text='<i class="fa fa-download" aria-hidden="true"></i>' />
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridBoundColumn DataField="FileDescription" FilterControlAltText="Filter FileDescription column" HeaderText="File Description" SortExpression="FileDescription" UniqueName="FileDescription" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderColor="#203864" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="White" ItemStyle-ForeColor="Black">
                                                    </telerik:GridBoundColumn>

                                                    <telerik:GridBoundColumn SortExpression="FullName" HeaderText="Uploaded by" DataField="FullName" UniqueName="FullName" AllowFiltering="false" ReadOnly="true" HeaderStyle-Width="80px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderColor="#203864" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="White" ItemStyle-ForeColor="Black">
                                                    </telerik:GridBoundColumn>
                                                </Columns>
                                            </MasterTableView>
                                        </telerik:RadGrid>

                                        </div>



                                    </div>


                                </asp:Panel>

                            </div>
                        </div>
                    </div>

                </telerik:RadPane>
            </telerik:RadSplitter>
        </div>

</div>
    </telerik:RadAjaxPanel>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>

</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">

    <script type="text/javascript">
        ; (function ($, undefined) {
            var menu;
            var grid;
            var demo = window.demo = {};

            Sys.Application.add_load(function () {
                grid = $telerik.findControl(document, "rgFacultyReviewArticulations");
                menu = $telerik.findControl(document, "RadMenu1");
                menu_adopt = $telerik.findControl(document, "RadMenuAdopt");
            });

            demo.RowContextMenu = function (sender, eventArgs) {
                var evt = eventArgs.get_domEvent();
                if (evt.target.tagName == "INPUT" || evt.target.tagName == "A") {
                    return;
                }

                var index = eventArgs.get_itemIndexHierarchical();

                sender.get_masterTableView().selectItem(sender.get_masterTableView().get_dataItems()[index].get_element(), true);

                var selectedRow = sender.get_masterTableView().get_selectedItems()[0];

                var outline_id = sender.get_masterTableView().getCellByColumnUniqueName(selectedRow, "outline_id").innerHTML;
                var id = sender.get_masterTableView().getCellByColumnUniqueName(selectedRow, "id").innerHTML;
                var articulation_id = sender.get_masterTableView().getCellByColumnUniqueName(selectedRow, "ArticulationID").innerHTML;
                var articulation_type = sender.get_masterTableView().getCellByColumnUniqueName(selectedRow, "ArticulationType").innerHTML;
                var articulation_stage = sender.get_masterTableView().getCellByColumnUniqueName(selectedRow, "ArticulationStage").innerHTML;
                var ace_id = sender.get_masterTableView().getCellByColumnUniqueName(selectedRow, "AceID").innerHTML;
                var team_revd = sender.get_masterTableView().getCellByColumnUniqueName(selectedRow, "TeamRevd").innerHTML;
                var title = sender.get_masterTableView().getCellByColumnUniqueName(selectedRow, "Title").innerHTML;
                var exhibit_id = sender.get_masterTableView().getCellByColumnUniqueName(selectedRow, "ExhibitID").innerHTML;

                $('#<%=hvOutlineID.ClientID%>').val(outline_id);
                $('#<%=hvID.ClientID%>').val(id);
                $('#<%=hvArticulationID.ClientID%>').val(articulation_id);
                $('#<%=hvArticulationType.ClientID%>').val(articulation_type);
                $('#<%=hvArticulationStage.ClientID%>').val(articulation_stage);
                $('#<%=hvAceID.ClientID%>').val(ace_id);
                $('#<%=hvTeamRevd.ClientID%>').val(team_revd);
                $('#<%=hvTitle.ClientID%>').val(title);
                $('#<%=hvExhibitID.ClientID%>').val(exhibit_id);

                var college_id = $('#<%=hvCollegeID.ClientID%>').val();
                var from_college_id = $('#<%=hvFromUserCollegeID.ClientID%>').val();

                if (college_id != from_college_id) {
                    menu_adopt.show(evt);
                } else {
                    menu.show(evt);
                }

                evt.cancelBubble = true;
                evt.returnValue = false;

                if (evt.stopPropagation) {
                    evt.stopPropagation();
                    evt.preventDefault();
                }
            };

        })($telerik.$);


        function readMessageCommand(sender, args) {
            var index = args.get_itemIndexHierarchical();
            sender.get_masterTableView().fireCommand("View", index);
        }

        function markAllCheckboxes() {
            var grid = $find("<%= rgFacultyReviewArticulations.ClientID %>");
            var masterTable = grid.get_masterTableView();
            var rows = masterTable.get_dataItems();
            var conta = 0;

            for (var i = 0; i < rows.length; i++) {
                var row = rows[i];
                //var checkbox = row.findElement("ClientSelectColumn");
                var checkbox = row.get_element().querySelector('input[type="checkbox"]');
                if (checkbox) {
                    checkbox.checked = true;
                }
            }
        }

        function selectHeaderCheckbox() {
            var grid = $find("<%= rgFacultyReviewArticulations.ClientID %>");
            var masterTable = grid.get_masterTableView();
            var headerCheckbox = document.querySelector("#<%= rgFacultyReviewArticulations.ClientID %> .rgHeader input[type='checkbox']");

            if (headerCheckbox) {
                headerCheckbox.checked = true;

                var rows = masterTable.get_dataItems();
                for (var i = 0; i < rows.length; i++) {
                    var row = rows[i];
                    //var rowCheckbox = row.findElement("ClientSelectColumn").querySelector("input[type='checkbox']");
                    var rowCheckbox = row.get_element().querySelector('input[type="checkbox"]');
                    if (rowCheckbox) {
                        rowCheckbox.checked = true;
                        row.set_selected(true);
                    }
                }
                grid.updateClientState();
            }
        }

        function printContent() {
            window.print();
        }

        function closeConfirm_o() {
            //window.open('', '_self', '');
            //window.close();
            var button1 = document.getElementById('btnClose');
            button1.click();
        }

        function getValueHiddenField() {
            var hiddenField = document.getElementById('<%= hiddenFieldTrue.ClientID %>');
            var valflag = hiddenField.value;
            if (valflag = true) {
                selectHeaderCheckbox();
            }
        }


        Sys.Application.add_load(getValueHiddenField);


    </script>
</asp:Content>


