<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ShowExhibit.aspx.cs" Inherits="ems_app.modules.popups.ShowExhibit" ValidateRequest="false" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Exhibit Information</title>
    <!-- Bootstrap -->
    <link href="<%= this.ResolveUrl("~/Common/vendors/bootstrap/dist/css/bootstrap.min.css") %>" rel="stylesheet" />
    <!-- Font Awesome -->
    <link href="<%= this.ResolveUrl("~/Common/vendors/font-awesome/css/font-awesome.min.css") %>" rel="stylesheet" />
    <!-- Custom Theme Style -->
    <link href="<%= this.ResolveUrl("~/Common/build/css/custom.css") %>?v=<%=DateTime.Now.Ticks.ToString()%>" rel="stylesheet" />
</head>
<body style="background-color: #fff;">
    <div style="padding: 15px !important;">
        <form id="form1" runat="server">
            <telerik:RadScriptManager ID="RadScriptManager1" runat="server"></telerik:RadScriptManager>
            <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1">
                <div class="row context">
                    <div class="col-md-12 col-sm-12 col-xs-12">
                               <asp:SqlDataSource ID="sqlCurrentVersion" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT replace(ExhibitDisplay,'hour(s)','hours') ExhibitDisplay FROM AceExhibit WHERE id = @AceID" SelectCommandType="Text" CancelSelectOnNullParameter="false">
                                    <SelectParameters>
                                        <asp:QueryStringParameter DefaultValue="0" Name="AceID" QueryStringField="ID" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                                <div class="courseDetails">
                                    <asp:Repeater ID="rptCurrentVerion" runat="server" DataSourceID="sqlCurrentVersion">
                                        <HeaderTemplate>
                                            <table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td>
                                                    <asp:Label runat="server" ID="Label2" Text='<%# Eval("ExhibitDisplay").ToString().Replace("null","#") %>' /></td>
                                            </tr>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            </table>
                                        </FooterTemplate>
                                    </asp:Repeater>
                                </div>
                    </div>
                </div>
            </telerik:RadAjaxPanel>
            <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
        </form>
    </div>
    <!-- jQuery -->
    <script src="<%= this.ResolveUrl("~/Common/vendors/jquery/dist/jquery.min.js") %>"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/mark.js/8.11.1/jquery.mark.es6.js"></script>
    <script>
        $(document).ready(function () {


                        const queryString = window.location.search;
            const urlParams = new URLSearchParams(queryString);
            const criteria = urlParams.get('AdvancedSearch')
            var criteriaArray = criteria.split(',');
            $("div.context").mark(criteriaArray, {			  
                "separateWordSearch": false,
                "ignoreJoiners": true,
                "acrossElements": true
            });
        });


    </script>
</body>
</html>


