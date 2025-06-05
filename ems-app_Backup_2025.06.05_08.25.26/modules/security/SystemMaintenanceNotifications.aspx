<%@ Page Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="SystemMaintenanceNotifications.aspx.cs" Inherits="ems_app.modules.security.SystemMaintenanceNotifications" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
    <style>
        .changeDetail{
            white-space: pre-wrap;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="h2 headerMainTitle">System Maintenance Notifications</p>
</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function openCreateNotificationWindow() {
            var win = $find("<%=rwCreateNotification.ClientID %>");
            win.show();
            return false;
        }
        function closeNotificationWindow() {
            location.reload();
        }
    </script>
    <telerik:RadWindowManager RenderMode="Lightweight" ID="rwmNotifications" runat="server">
        <Windows>
            <telerik:RadWindow RenderMode="Lightweight" ID="rwCreateNotification" runat="server" Title="Create System Notification" Height="475px" Width="750px" Modal="true" VisibleStatusbar="false" KeepInScreenBounds="true" NavigateUrl="../popups/CreateSystemNotification.aspx" OnClientClose="closeNotificationWindow">
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="rwEditNotification" runat="server" Title="Edit System Notification" Height="575px" Width="750px" Modal="true" VisibleStatusbar="false" KeepInScreenBounds="true" OnClientClose="closeNotificationWindow">
            </telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>

    <div class="container-fluid">
        <div class="row">
            <div>
                <div class="form-group">
                    <asp:LinkButton ID="lblNewNotification" OnClientClick="return openCreateNotificationWindow();" CssClass="btn btn-default" runat="server">
                        <i class="fa fa-plus-circle"></i> Add New Notification
                    </asp:LinkButton>
                </div>
                <telerik:RadGrid ID="rgNotifications" runat="server" AllowFilteringByColumn="false" AllowPaging="true" AllowSorting="True" Culture="es-ES" DataSourceID="odsSystemMaintenance" Width="100%" OnItemCommand="rgNotifications_ItemCommand" OnItemDataBound="rgNotifications_ItemDataBound">
                    <GroupingSettings CaseSensitive="false" />
                    <MasterTableView AutoGenerateColumns="false" DataKeyNames="SystemMaintenanceID, IsNotificationEnabled" DataSourceID="odsSystemMaintenance" PageSize="10" AllowSorting="true" AllowPaging="true" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true">
                        <%-- Add columns here --%>
                        <Columns> 
                            <%-- Add Edit and enable/disable columns here --%>
                            <telerik:GridButtonColumn ButtonType="LinkButton" ButtonCssClass="btn-link" Text="Edit" UniqueName="colEditNotification" CommandName="EditNotification" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="50px">
                            </telerik:GridButtonColumn>
                            <telerik:GridBoundColumn  DataField="IsNotificationEnabled" HeaderText="Status" UniqueName="colDisableNotification" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="50px" AllowFiltering="false" >
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="MaintenanceStartDate" HeaderText="Start Date" HeaderStyle-HorizontalAlign="Center" UniqueName="MaintenanceStartDate" AutoPostBackOnFilter="true" AllowFiltering="false" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="120px">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="MaintenanceEndDate" HeaderText="End Date" HeaderStyle-HorizontalAlign="Center" UniqueName="MaintenanceEndDate" AutoPostBackOnFilter="true" AllowFiltering="false" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="120px">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="NotificationType" HeaderText="Type" HeaderStyle-HorizontalAlign="Center" UniqueName="colNotificationType" AutoPostBackOnFilter="true" AllowFiltering="false" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="50px">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ChangeDetails" HeaderText="Description" HeaderStyle-HorizontalAlign="Center" UniqueName="ChangeDetails" ItemStyle-HorizontalAlign="Left" AllowFiltering="false">
                                <ItemStyle CssClass="changeDetail" />
                            </telerik:GridBoundColumn>
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </div>
        </div>
    </div>

    <asp:ObjectDataSource ID="odsSystemMaintenance" runat="server" SelectMethod="GetList" TypeName="ems_app.Common.models.GenericLookup">
        <SelectParameters>
            <asp:Parameter Name="storedProcedure" Type="String" DefaultValue="spSystemMaintenance_List" />
        </SelectParameters>
    </asp:ObjectDataSource>
</asp:Content>
