<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TreeviewMenu.ascx.cs" Inherits="ems_app.UserControls.UI.TreeviewMenu" %>
<style>    
    .lds-ellipsis,
    .lds-ellipsis div {
      box-sizing: border-box;
    }
    .lds-ellipsis {
      display: inline-block;
      position: relative;
      width: 80px;
      height: 80px;
    }
    .lds-ellipsis div {
      position: absolute;
      top: 33.33333px;
      width: 13.33333px;
      height: 13.33333px;
      border-radius: 50%;
      background: currentColor;
      animation-timing-function: cubic-bezier(0, 1, 1, 0);
    }
    .lds-ellipsis div:nth-child(1) {
      left: 8px;
      animation: lds-ellipsis1 0.6s infinite;
    }
    .lds-ellipsis div:nth-child(2) {
      left: 8px;
      animation: lds-ellipsis2 0.6s infinite;
    }
    .lds-ellipsis div:nth-child(3) {
      left: 32px;
      animation: lds-ellipsis2 0.6s infinite;
    }
    .lds-ellipsis div:nth-child(4) {
      left: 56px;
      animation: lds-ellipsis3 0.6s infinite;
    }
    @keyframes lds-ellipsis1 {
      0% {
        transform: scale(0);
      }
      100% {
        transform: scale(1);
      }
    }
    @keyframes lds-ellipsis3 {
      0% {
        transform: scale(1);
      }
      100% {
        transform: scale(0);
      }
    }
    @keyframes lds-ellipsis2 {
      0% {
        transform: translate(0, 0);
      }
      100% {
        transform: translate(24px, 0);
      }
    }
</style>
<asp:Panel ID="pnlLoading" runat="server" style="text-align:center; display:none;">
    <div class="lds-ellipsis"><div></div><div></div><div></div><div></div></div>
</asp:Panel>
<telerik:RadTreeView RenderMode="Lightweight" ID="rtvMenu" runat="server" Width="280px" Height="550px" DataFieldID="MenuID" DataFieldParentID="ParentMenuID" DataTextField="Title" DataValueField="MenuID" DataSourceID="sqlMenu" DataNavigateUrlField="url" OnContextMenuItemClick="rtvMenu_ContextMenuItemClick" OnClientLoad="TreeviewLoad" OnClientNodeClicked="onClientNodeClickedHandler">
    <ContextMenus>
        <telerik:RadTreeViewContextMenu ID="MainContextMenu" runat="server" RenderMode="Lightweight">
            <Items>
                <telerik:RadMenuItem Value="Add" Text="Add/Remove Favorite" ImageUrl="~/Common/images/favorite-on-12px.png">
                </telerik:RadMenuItem>
            </Items>
            <CollapseAnimation Type="none"></CollapseAnimation>
        </telerik:RadTreeViewContextMenu>
    </ContextMenus>
    <DataBindings>
        <telerik:RadTreeNodeBinding Expanded="false" ImageUrlField="imageURL"></telerik:RadTreeNodeBinding>
    </DataBindings>
</telerik:RadTreeView>
<asp:HiddenField runat="server" ID="hfUserID" />
<asp:SqlDataSource runat="server" ID="sqlMenu" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>"
    SelectCommand="GetMenuOptions" SelectCommandType="StoredProcedure">
    <SelectParameters>
        <asp:Parameter Name="CollegeID" Type="Int32" />
        <asp:Parameter Name="RoleID" Type="Int32" />
        <asp:Parameter Name="ApplicationID" Type="Int32" />
        <asp:Parameter Name="UserID" Type="Int32" />
    </SelectParameters>
</asp:SqlDataSource>
<script>
    function TreeviewLoad() {
        var tree = $find("<%= rtvMenu.ClientID %>");
        var nodes = tree.get_allNodes();
        for (var i = 0; i < nodes.length; i++) {
            if (nodes[i].get_level() == 0) {
                nodes[i].set_cssClass("bold");
                nodes[i].set_toolTip("Click on the > icon to expand and then select the menu item");
            }
            //if (nodes[i].get_text() == "MAP Uniform Credit Recommendations") {
            //    nodes[i].disable();
            //}
            if (nodes[i].get_text() == "Archived Articulations") {
                nodes[i].disable();
            }
            if (nodes[i].get_text() == "Veterans Units Awarded") {
                nodes[i].disable();
            }
            //if (nodes[i].get_text() == "Programs of Study") {
            //    nodes[i].disable();
            //}
            if (nodes[i].get_text() == "Current Military Students") {
                nodes[i].disable();
            }
        }
        
        
    }
    function onClientNodeClickedHandler(sender, eventArgs) {
        var node = eventArgs.get_node();

        if (node.get_nodes().get_count() === 0) {
            var loadingPanel = document.getElementById("<%= pnlLoading.ClientID %>");        
            loadingPanel.style.display = "block";
            window.onload = function () {
                loadingPanel.style.display = "none";
            };
        }

        node.toggle();
    }
    
    Sys.Application.add_load(function () {
        var loadingPanel = document.getElementById("<%= pnlLoading.ClientID %>");
        loadingPanel.style.display = "none";
    });
</script>