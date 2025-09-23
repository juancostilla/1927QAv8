<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ArticulationAuditLog.ascx.cs" Inherits="ems_app.UserControls.ArticulationAuditLog" %>

<asp:SqlDataSource ID="sqlArticulationAuditLog" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="spArticulationLog_GetList" SelectCommandType="StoredProcedure">
    <SelectParameters>
        <asp:Parameter Name="Articulation_ID" Type="Int32" DefaultValue="" />
    </SelectParameters>
</asp:SqlDataSource>

<telerik:RadGrid ID="rgAuditTrail" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" Culture="es-ES" DataSourceID="sqlArticulationAuditLog" OnItemDataBound="auditSummary" EnableHeaderContextMenu="True" Width="100%">
    <GroupingSettings CollapseAllTooltip="Collapse all groups" />
    <ClientSettings>
        <ClientEvents OnFilterMenuShowing="FilteringMenu"  />
    </ClientSettings>
    <MasterTableView DataKeyNames="Id,Event,Username,Role" DataSourceID="sqlArticulationAuditLog">
        <Columns>
            <telerik:GridBoundColumn DataField="Id" DataType="System.Int32" ReadOnly="True" SortExpression="Id" UniqueName="Id" Display="false" AllowFiltering="false">
            </telerik:GridBoundColumn>
            <telerik:GridBoundColumn DataField="Event" UniqueName="Event" HeaderText="Action Summary"" HeaderStyle-Font-Bold="true" AllowFiltering="false">
            </telerik:GridBoundColumn>

            <%--<telerik:GridBoundColumn DataField="Event" HeaderText="Action" UniqueName="Action" HeaderStyle-Font-Bold="true" AllowFiltering="false">
            </telerik:GridBoundColumn>
            <telerik:GridBoundColumn DataField="Username" FilterControlAltText="Filter Action By column" HeaderText="Action By" UniqueName="ActionBy" HeaderStyle-Font-Bold="true" CurrentFilterFunction="Contains">
            </telerik:GridBoundColumn>
            <telerik:GridBoundColumn DataField="Role" HeaderText="Role" UniqueName="Role" HeaderStyle-Font-Bold="true" AllowFiltering="false">
            </telerik:GridBoundColumn>--%>

            <%--<telerik:GridTemplateColumn HeaderText="Action Summary" UniqueName="ActionSummary" HeaderStyle-Font-Bold="true" AllowFiltering="false">
                <ItemTemplate>
                    <%# "" %>
                </ItemTemplate>
            </telerik:GridTemplateColumn>--%>

            <telerik:GridBoundColumn DataField="College" UniqueName="College" HeaderText="College" HeaderStyle-Font-Bold="true" AllowFiltering="false">
            </telerik:GridBoundColumn>
            <telerik:GridDateTimeColumn DataField="LogTime" DataType="System.DateTime" HeaderText="Date" SortExpression="LogTime" UniqueName="LogTime" DataFormatString="{0:MM/dd/yyyy hh:mm}" PickerType="DatePicker" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="120px" HeaderStyle-Font-Bold="true" AllowFiltering="false">
                <ItemStyle HorizontalAlign="Center" />
            </telerik:GridDateTimeColumn>
        </Columns>
    </MasterTableView>
</telerik:RadGrid>