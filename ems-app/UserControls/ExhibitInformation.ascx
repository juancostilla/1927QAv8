<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ExhibitInformation.ascx.cs" Inherits="ems_app.UserControls.ExhibitInformation" %>
<div style="display: flex; justify-content: center; align-items: center;">
    <h2 style="text-align: center; width: 100%; font-weight: bold;">Exhibit Information</h2>
    &nbsp;<i id="tooltipExhibitInfo" class="fa-regular fa-circle-info"></i>
    <telerik:RadToolTip RenderMode="Lightweight" runat="server" ID="RadToolTip1" Width="300px" ShowEvent="onmouseover"
        RelativeTo="Element" Animation="Resize" TargetControlID="tooltipExhibitInfo" IsClientID="true" Skin="Material"
        HideEvent="LeaveTargetAndToolTip" Position="TopRight" Text="The Exhibit Information Column identifies the exhibit details outlined in the ACE Military Guide.">
    </telerik:RadToolTip>
</div>
<hr />
<div class="courseDetails">
    <div class="courseDetails">
        <asp:SqlDataSource ID="sqlHighlightedCurrentVersion" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="GetExhibit" SelectCommandType="StoredProcedure">
            <SelectParameters>
                <asp:Parameter Name="ExhibitID" Type="Int32" ConvertEmptyStringToNull="true" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:Repeater ID="rptCurrentVerion" runat="server" DataSourceID="sqlHighlightedCurrentVersion">
            <HeaderTemplate>
                <table>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td>
                        <asp:Label runat="server" ID="Label2" Text='<%# Eval("ExhibitDisplay") %>' /></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>
</div>
