<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="HistoryUpdateSystemNotification.aspx.cs" Inherits="HistoryUpdateSystemNotification" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <telerik:RadStyleSheetManager id="RadStyleSheetManager1" runat="server" />
    <style>
        .do-not-show-again {
            font-weight: 400 !important;
            color: #007bff !important;
            text-decoration: none !important;
            background-color: transparent !important;
            border: none !important;
            padding: 0 !important;
            cursor: pointer !important;
        }

        .do-not-show-again:hover {
            color: #0056b3 !important;
            text-decoration: underline !important;
        }

        .do-not-show-again:focus, .do-not-show-again:active {
            outline: none !important;
            box-shadow: none !important;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
        <Scripts>
        </Scripts>
    </telerik:RadScriptManager>
    <div>
        <telerik:RadGrid ID="rgUpdates" runat="server" AllowFilteringByColumn="false" AllowPaging="true" AllowSorting="True" Culture="es-ES" DataSourceID="odsUpdates" Width="100%" OnItemCommand="rgUpdates_ItemCommand">
            <ClientSettings>
                <Scrolling AllowScroll="true" />
            </ClientSettings>
            <GroupingSettings CaseSensitive="false" />
            <MasterTableView AutoGenerateColumns="false" DataKeyNames="SystemMaintenanceID" DataSourceID="odsUpdates" PageSize="10" AllowSorting="true" AllowPaging="true" AllowMultiColumnSorting="true" EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true">
                <Columns>
                    <telerik:GridBoundColumn DataField="MaintenanceStartDate" HeaderText="Date" UniqueName="MaintenanceDeploymentDate" AllowFiltering="false" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="110px" ItemStyle-VerticalAlign="Middle" DataFormatString="{0:MM/dd/yyyy}">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="ChangeDetails" HeaderText="Description" UniqueName="ChangeDetails" AllowFiltering="false" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="50%" ItemStyle-Width="50%">
                        <ItemStyle CssClass="changeDetail" />
                    </telerik:GridBoundColumn>
                    <telerik:GridButtonColumn ButtonType="LinkButton" ButtonCssClass="do-not-show-again" Text="Do Not Show Again" UniqueName="colDismissUpdate" CommandName="DismissUpdate" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ItemStyle-Width="170px">
                    </telerik:GridButtonColumn>
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>
        <asp:ObjectDataSource ID="odsUpdates" runat="server" SelectMethod="GetList" TypeName="ems_app.Common.models.GenericLookup">
        <SelectParameters>
            <asp:Parameter Name="storedProcedure" Type="String" DefaultValue="spSystemMaintenance_ListPastForUser" />
            <asp:Parameter Name="parameter1Name" Type="String" DefaultValue="@UserID" />
            <asp:SessionParameter Name="parameter1Value" SessionField="UserID" Type="String" ></asp:SessionParameter >
        </SelectParameters>
    </asp:ObjectDataSource>
    </div>
    </form>
</body>
</html>
