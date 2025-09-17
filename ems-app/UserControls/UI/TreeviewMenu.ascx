<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TreeviewMenu.ascx.cs" Inherits="ems_app.UserControls.UI.TreeviewMenu" %>
<style>    
    /* Menu Title */
    .menu-header-title {
        font-size: 18px;
        font-weight: 600;
        color: #203864;
        margin: 10px 0 16px 0;  /* Reduced side margins */
        opacity: 0.9;
        justify-content: centers;
        letter-spacing: -0.2px;
        text-align: center;  /* Changed from center to left */
        padding-left: 10px;  /* Add some left padding */
    }

    /* Menu Icon Styling */
    .menu-icon {
        color: #203864 !important;
        margin-right: 8px;
        font-size: 14px;
        width: 16px;
        text-align: center;
        display: inline-block;
    }

    /* Hover effect for icons */
    .rtIn:hover .menu-icon {
        color: #203864 !important;
    }

    /* Selected state for icons */
    .rtSelected .rtIn .menu-icon {
        color: #203864 !important;
    }

    /* Loading Animation - Updated */
    .lds-ellipsis,
    .lds-ellipsis div {
        box-sizing: border-box;
    }
    .lds-ellipsis {
        display: inline-block;
        position: relative;
        width: 60px;
        height: 60px;
    }
    .lds-ellipsis div {
        position: absolute;
        top: 27px;
        width: 11px;
        height: 11px;
        border-radius: 50%;
        background: #203864;
        animation-timing-function: cubic-bezier(0, 1, 1, 0);
    }
    .lds-ellipsis div:nth-child(1) {
        left: 6px;
        animation: lds-ellipsis1 0.6s infinite;
    }
    .lds-ellipsis div:nth-child(2) {
        left: 6px;
        animation: lds-ellipsis2 0.6s infinite;
    }
    .lds-ellipsis div:nth-child(3) {
        left: 26px;
        animation: lds-ellipsis2 0.6s infinite;
    }
    .lds-ellipsis div:nth-child(4) {
        left: 45px;
        animation: lds-ellipsis3 0.6s infinite;
    }
    @keyframes lds-ellipsis1 {
        0% { transform: scale(0); }
        100% { transform: scale(1); }
    }
    @keyframes lds-ellipsis3 {
        0% { transform: scale(1); }
        100% { transform: scale(0); }
    }
    @keyframes lds-ellipsis2 {
        0% { transform: translate(0, 0); }
        100% { transform: translate(19px, 0); }
    }

    /* RadTreeView Base Styling */
    .RadTreeView {
        background: transparent !important;
        border: none !important;
        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif !important;
        padding: 0 10px 20px 10px;
    }

    /* Tree Structure Elements */
    .rtLI {
        margin: 2px 0 !important;
        padding: 0 !important;
    }

    .rtTop, .rtMid, .rtBot {
        background: none !important;
        border: none !important;
        padding: 0 !important;
        margin: 0 !important;
    }

    /* Node Text Styling */
    .rtIn {
        display: flex !important;
        align-items: center !important;
        padding: 12px 16px !important;
        color: #4a5568 !important;
        text-decoration: none !important;
        font-size: 15px !important;
        font-weight: 500 !important;
        transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1) !important;
        position: relative !important;
        border-left: 3px solid transparent !important;
        cursor: pointer !important;
        border-radius: 0 8px 8px 0 !important;
        background: transparent !important;
        min-height: 44px !important;
    }

    /* Hover Effects */
    .rtIn::before {
        content: '';
        position: absolute;
        left: 0;
        top: 0;
        bottom: 0;
        width: 0;
        background: linear-gradient(90deg, rgba(32, 56, 100, 0.06) 0%, transparent 100%);
        transition: width 0.3s ease;
        border-radius: 0 8px 8px 0;
        z-index: 1;
    }

    .rtIn:hover::before {
        width: 100%;
    }

    .rtIn:hover {
        color: #203864 !important;
        border-left-color: #203864 !important;
        transform: translateX(2px) !important;
        background: rgba(32, 56, 100, 0.04) !important;
    }

    /* Selected Node Styling */
    .rtSelected .rtIn {
        color: #203864 !important;
        background: linear-gradient(90deg, rgba(32, 56, 100, 0.08) 0%, transparent 100%) !important;
        border-left-color: #203864 !important;
        font-weight: 600 !important;
    }

    /* Parent Node Styling (Level 0) */
    .rtLI .rtIn.bold {
        font-weight: 600 !important;
        font-size: 16px !important;
        color: #2d3748 !important;
        padding: 14px 16px !important;
    }

    /* Child Node Styling (Level 1+) */
    .rtLI .rtLI .rtIn {
        padding: 10px 16px 10px 45px !important;
        color: #718096 !important;
        font-size: 14px !important;
        font-weight: 400 !important;
        position: relative !important;
    }

    .rtLI .rtLI .rtIn::after {
        content: '•';
        position: absolute;
        left: 28px;
        top: 50%;
        transform: translateY(-50%);
        color: #cbd5e0;
        font-size: 12px;
        transition: all 0.3s ease;
    }

    .rtLI .rtLI .rtIn:hover::after {
        color: #203864;
        transform: translateY(-50%) scale(1.2);
    }

    /* Expand/Collapse Icons */
    .rtPlus, .rtMinus {
        background: none !important;
        border: none !important;
        color: #718096 !important;
        font-size: 12px !important;
        transition: all 0.3s ease !important;
        width: 16px !important;
        height: 16px !important;
        line-height: 16px !important;
        text-align: center !important;
        margin-right: 8px !important;
        position: relative !important;
        z-index: 2;
    }

    .rtPlus::before {
        content: '▶' !important;
        font-size: 10px !important;
    }

    .rtMinus::before {
        content: '▼' !important;
        font-size: 10px !important;
    }

    .rtPlus:hover, .rtMinus:hover {
        color: #203864 !important;
        transform: scale(1.1) !important;
    }

    /* Disabled Items */
    .rtDisabled .rtIn {
        opacity: 0.4 !important;
        cursor: not-allowed !important;
        color: #a0aec0 !important;
    }

    .rtDisabled .rtIn:hover {
        transform: none !important;
        border-left-color: transparent !important;
        background: transparent !important;
    }

    .rtDisabled .rtIn::before {
        display: none !important;
    }

    /* Context Menu Styling */
    .RadMenu {
        background: rgba(255, 255, 255, 0.95) !important;
        backdrop-filter: blur(10px) !important;
        border: 1px solid rgba(32, 56, 100, 0.1) !important;
        border-radius: 8px !important;
        box-shadow: 0 8px 32px rgba(32, 56, 100, 0.15) !important;
    }

    .RadMenu .rmItem .rmText {
        color: #4a5568 !important;
        font-size: 14px !important;
        padding: 8px 12px !important;
    }

    .RadMenu .rmItem:hover .rmText {
        background: rgba(32, 56, 100, 0.08) !important;
        color: #203864 !important;
    }

    /* Smooth Transitions for Expand/Collapse */
    .rtUL {
        transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1) !important;
        overflow: hidden !important;
    }

    /* Loading Panel Styling */
    #<%= pnlLoading.ClientID %> {
        padding: 20px;
        text-align: center;
        background: rgba(255, 255, 255, 0.9);
        border-radius: 12px;
        margin: 10px;
    }

    /* Remove TreeView connecting lines */
    .RadTreeView .rtLines, 
    .RadTreeView .rtLines * {
        background: none !important;
        border: none !important;
    }

    /* Remove all line graphics and backgrounds */
    .rtImg,
    .rtTop .rtLines,
    .rtMid .rtLines,
    .rtBot .rtLines,
    .rtFirst .rtLines,
    .rtLast .rtLines {
        background: none !important;
        background-image: none !important;
        border: none !important;
        width: 0 !important;
    }

    /* Remove connecting line elements */
    .rtLI .rtImg {
        display: none !important;
    }

    /* Remove any remaining line artifacts */
    .rtTop:before,
    .rtMid:before,
    .rtBot:before,
    .rtTop:after,
    .rtMid:after,
    .rtBot:after {
        display: none !important;
    }

    /* Ensure no background images for tree structure */
    .RadTreeView .rtLI {
        background: none !important;
        background-image: none !important;
    }

    /* Remove the small bullet/dot indicator for child nodes */
    .rtLI .rtLI .rtIn::after {
        display: none !important;
    }
</style>

<div class="menu-header-title">Main Menu</div>

<asp:Panel ID="pnlLoading" runat="server" style="text-align:center; display:none;">
    <div class="lds-ellipsis"><div></div><div></div><div></div><div></div></div>
</asp:Panel>

<telerik:RadTreeView RenderMode="Lightweight" ID="rtvMenu" runat="server" Width="280px" Height="550px" 
    ShowLineImages="False"
    DataFieldID="MenuID" DataFieldParentID="ParentMenuID" DataTextField="Title" DataValueField="MenuID" 
    DataSourceID="sqlMenu" DataNavigateUrlField="url" OnContextMenuItemClick="rtvMenu_ContextMenuItemClick" 
    OnClientLoad="TreeviewLoad" OnClientNodeClicked="onClientNodeClickedHandler">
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
        if (!tree) return;
        
        var nodes = tree.get_allNodes();
        for (var i = 0; i < nodes.length; i++) {
            var node = nodes[i];
            
            // Apply existing functionality
            if (node.get_level() == 0) {
                node.set_cssClass("bold");
                node.set_toolTip("Click on the > icon to expand and then select the menu item");
            }
            
            // Add menu icons based on text content
            addMenuIcon(node);
            
            // Preserve existing disabled items logic
            var nodeText = node.get_text();
            if (nodeText == "Archived Articulations" || 
                nodeText == "Veterans Units Awarded" || 
                nodeText == "Current Military Students") {
                node.disable();
            }
        }
        
        // Add entrance animation
        addEntranceAnimation();
    }
    
<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<AUTO GENERATED BY CONFLICT EXTENSION<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<< QA
    function addMenuIcon(node) {
        var text = node.get_text().toLowerCase();
        var icon = '';
        
        // Determine icon based on menu item text
        if (text.includes('home') || text.includes('dashboard')) {
            icon = '🏠 ';
        } else if (text.includes('articulation') && !text.includes('search')) {
            icon = '🔗 ';
        } else if (text.includes('articulations search') || text.includes('articulation search')) {
            icon = '🔍 ';
        } else if (text.includes('map exhibits management') || text.includes('exhibit')) {
            icon = '📝 ';
        } else if (text.includes('student')) {
            icon = '👥 ';
        } else if (text.includes('program')) {
            icon = '📚 ';
        } else if (text.includes('setting') || text.includes('configuration')) {
            icon = '⚙️ ';
        } else if (text.includes('search') && !text.includes('articulation')) {
            icon = '🔍 ';
        } else if (text.includes('report')) {
            icon = '📊 ';
        } else if (text.includes('user')) {
            icon = '👤 ';
        } else if (text.includes('profile')) {
            icon = '👤 ';
        } else if (text.includes('ambassador')) {
            icon = '🎖️ ';
====================================AUTO GENERATED BY CONFLICT EXTENSION====================================
    function addMenuIcon(node) {
        var text = node.get_text().toLowerCase();
        var icon = '';

        // Determine icon based on menu item text
        if (text.includes('home') || text.includes('dashboard')) {
            icon = '<i class="fa fa-home menu-icon"></i>';
        } else if (text.includes('articulation') && !text.includes('search')) {
            icon = '<i class="fa fa-link menu-icon"></i>';
        } else if (text.includes('articulations search') || text.includes('articulation search')) {
            icon = '<i class="fa fa-search menu-icon"></i>';
        } else if (text.includes('map exhibits management') || text.includes('exhibit')) {
            icon = '<i class="fa fa-file-text menu-icon"></i>';
        } else if (text.includes('student')) {
            icon = '<i class="fa fa-users menu-icon"></i>';
        } else if (text.includes('program')) {
            icon = '<i class="fa fa-book menu-icon"></i>';
        } else if (text.includes('setting') || text.includes('configuration')) {
            icon = '<i class="fa fa-cog menu-icon"></i>';
        } else if (text.includes('search') && !text.includes('articulation')) {
            icon = '<i class="fa fa-search menu-icon"></i>';
        } else if (text.includes('report')) {
            icon = '<i class="fa fa-bar-chart menu-icon"></i>';
        } else if (text.includes('user')) {
            icon = '<i class="fa fa-user menu-icon"></i>';
        } else if (text.includes('profile')) {
            icon = '<i class="fa fa-user menu-icon"></i>';
        } else if (text.includes('ambassador')) {
            icon = '<i class="fa fa-star menu-icon"></i>';
>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>AUTO GENERATED BY CONFLICT EXTENSION>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>> Navigation-Bar-Revamp-Requestedby-PedroC
        }
<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<AUTO GENERATED BY CONFLICT EXTENSION<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<< QA
        
        // Apply icon if found
        if (icon && node.get_textElement()) {
            var currentText = node.get_text();
            node.get_textElement().innerHTML = icon + currentText;
====================================AUTO GENERATED BY CONFLICT EXTENSION====================================

        // Apply icon if found
        if (icon && node.get_textElement()) {
            var currentText = node.get_text();
            node.get_textElement().innerHTML = icon + ' ' + currentText;
>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>AUTO GENERATED BY CONFLICT EXTENSION>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>> Navigation-Bar-Revamp-Requestedby-PedroC
        }
    }
    
    function addEntranceAnimation() {
        var container = document.querySelector('.RadTreeView');
        if (container) {
            container.style.opacity = '0';
            container.style.transform = 'translateY(10px)';
        
            setTimeout(function() {
                container.style.transition = 'all 0.3s ease';
                container.style.opacity = '1';
                container.style.transform = 'translateY(0)';
            }, 100);
        }
    }
    
    function onClientNodeClickedHandler(sender, eventArgs) {
        var node = eventArgs.get_node();
        
        // Add click animation
        var nodeElement = node.get_textElement();
        if (nodeElement) {
            nodeElement.style.transform = 'scale(0.98)';
            setTimeout(function() {
                nodeElement.style.transform = '';
            }, 150);
        }
        
        // Preserve existing loading functionality
        if (node.get_nodes().get_count() === 0) {
            var loadingPanel = document.getElementById("<%= pnlLoading.ClientID %>");        
            if (loadingPanel) {
                loadingPanel.style.display = "block";
            }
            window.onload = function () {
                if (loadingPanel) {
                    loadingPanel.style.display = "none";
                }
            };
        }

        // Preserve existing toggle functionality
        node.toggle();
    }
    
    // Preserve existing Sys.Application.add_load functionality
    Sys.Application.add_load(function () {
        var loadingPanel = document.getElementById("<%= pnlLoading.ClientID %>");
        if (loadingPanel) {
            loadingPanel.style.display = "none";
        }
        
        // Re-initialize after postbacks
        setTimeout(function() {
            if (typeof TreeviewLoad === 'function') {
                TreeviewLoad();
            }
        }, 100);
    });
</script>