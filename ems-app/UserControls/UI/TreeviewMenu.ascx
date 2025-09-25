<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TreeviewMenu.ascx.cs" Inherits="ems_app.UserControls.UI.TreeviewMenu" %>
<style>    
    /* Menu Title */
    .menu-header-title {
        font-size: 18px;
        font-weight: 600;
        color: #203864;
        margin: 10px 0 16px 0;
        opacity: 0.9;
        justify-content: center;
        letter-spacing: -0.2px;
        text-align: center;
        padding-left: 10px;
    }

    /* Menu Icon Styling - Enhanced for better clickability */
    .menu-icon {
        color: #203864 !important;
        margin-right: 8px;
        font-size: 14px;
        width: 16px;
        text-align: center;
        display: inline-block;
        flex-shrink: 0;
        pointer-events: none;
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

    /* RadTreeView Base Styling - Enhanced for responsiveness */
    .RadTreeView {
        background: transparent !important;
        border: none !important;
        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif !important;
        padding: 0 10px 20px 10px;
        overflow-x: auto;
    }

    /* Tree Structure Elements */
    .rtLI {
        margin: 1px 0 !important; /* Reduced margin to eliminate gaps */
        padding: 0 !important;
        position: relative !important;
    }

    .rtTop, .rtMid, .rtBot {
        background: none !important;
        border: none !important;
        padding: 0 !important;
        margin: 0 !important;
    }

    /* Node Text Styling - Simplified and robust for all zoom levels */
    .rtIn {
        display: block !important; /* Changed from flex to block for more predictable behavior */
        width: 100% !important; /* Ensure full width coverage */
        padding: 14px 16px !important; /* Increased padding for larger click area */
        color: #4a5568 !important;
        text-decoration: none !important;
        font-size: 15px !important;
        font-weight: 500 !important;
        transition: all 0.15s ease !important; /* Faster transition */
        position: relative !important;
        border-left: 3px solid transparent !important;
        cursor: pointer !important;
        border-radius: 0 8px 8px 0 !important;
        background: transparent !important;
        min-height: 50px !important; /* Increased minimum height */
        touch-action: manipulation !important;
        -webkit-tap-highlight-color: rgba(32, 56, 100, 0.1) !important;
        box-sizing: border-box !important; /* Ensure padding is included in dimensions */
        line-height: 1.4 !important; /* Better text spacing */
    }

    /* Simplified hover effect - no pseudo-elements that can cause gaps */
    .rtIn:hover {
    color: #203864 !important;
    border-left-color: #203864 !important;
    background: linear-gradient(90deg, rgba(32, 56, 100, 0.08) 0%, rgba(32, 56, 100, 0.02) 100%) !important;
    transform: translateX(2px) !important; /* Subtle nudge effect restored */
    transition: all 0.2s ease !important; /* Smooth animation */
    }

    /* Enhanced nudge effect for parent nodes */
    .rtLI .rtIn.bold:hover {
        transform: translateX(3px) !important; /* Slightly more pronounced for main items */
    }

    /* Child nodes get a smaller nudge */
    .rtLI .rtLI .rtIn:hover {
        transform: translateX(1px) !important; /* Subtle nudge for child items */
    }

    /* Active state maintains the nudge but adds scale feedback */
    .rtIn:active {
        background: rgba(32, 56, 100, 0.12) !important;
        transform: translateX(2px) scale(0.98) !important; /* Keep nudge, add subtle press effect */
        transition: all 0.1s ease !important; /* Quick feedback */
    }

    /* Specific adjustments for 150% zoom and higher - keep nudge but make it more subtle */
    @media screen and (min-device-pixel-ratio: 1.5) {
        .rtIn:hover {
            transform: translateX(1px) !important; /* Reduced nudge for high zoom stability */
        }
    
        .rtLI .rtIn.bold:hover {
            transform: translateX(1.5px) !important; /* Slightly reduced for main items */
        }
    
        .rtLI .rtLI .rtIn:hover {
            transform: translateX(0.5px) !important; /* Very subtle for child items */
        }
    
        .rtIn:active {
            transform: translateX(1px) scale(0.99) !important; /* More stable at high zoom */
        }
    }

    /* Ensure disabled items don't nudge */
    .rtDisabled .rtIn:hover {
        transform: none !important;
        border-left-color: transparent !important;
        background: transparent !important;
}

    /* Selected Node Styling */
    .rtSelected .rtIn {
        color: #203864 !important;
        background: linear-gradient(90deg, rgba(32, 56, 100, 0.10) 0%, rgba(32, 56, 100, 0.03) 100%) !important;
        border-left-color: #203864 !important;
        font-weight: 600 !important;
    }

    /* Parent Node Styling (Level 0) */
    .rtLI .rtIn.bold {
        font-weight: 600 !important;
        font-size: 16px !important;
        color: #2d3748 !important;
        padding: 16px 16px !important;
        min-height: 54px !important;
    }

    /* Child Node Styling (Level 1+) */
    .rtLI .rtLI .rtIn {
        padding: 12px 16px 12px 45px !important;
        color: #718096 !important;
        font-size: 14px !important;
        font-weight: 400 !important;
        position: relative !important;
        min-height: 46px !important;
    }

    /* Expand/Collapse Icons - Completely redesigned for reliability */
    .rtPlus, .rtMinus {
        background: none !important;
        border: none !important;
        color: #718096 !important;
        font-size: 12px !important;
        transition: all 0.15s ease !important;
        width: 32px !important; /* Larger click area */
        height: 32px !important; /* Larger click area */
        line-height: 32px !important;
        text-align: center !important;
        margin: 0 8px 0 0 !important; /* Simplified margins */
        padding: 0 !important; /* Remove padding that can cause issues */
        position: absolute !important;
        left: 0 !important;
        top: 50% !important;
        transform: translateY(-50%) !important; /* Only center vertically */
        z-index: 3 !important;
        cursor: pointer !important;
        border-radius: 4px !important;
        box-sizing: border-box !important;
        display: flex !important;
        align-items: center !important;
        justify-content: center !important;
    }

    /* Simplified hover for expand/collapse buttons */
    .rtPlus:hover, .rtMinus:hover {
        color: #203864 !important;
        background-color: rgba(32, 56, 100, 0.15) !important;
        transform: translateY(-50%) !important; /* Maintain centering only */
    }

    /* Custom Expand/Collapse Icons - Enhanced to override defaults */
    .custom-expand, .custom-collapse {
        background: none !important;
        border: none !important;
        color: #718096 !important;
        font-size: 12px !important;
        transition: all 0.15s ease !important;
        width: 32px !important;
        height: 32px !important;
        line-height: 32px !important;
        text-align: center !important;
        margin: 0 8px 0 0 !important;
        padding: 0 !important;
        position: absolute !important;
        left: 0 !important;
        top: 50% !important;
        transform: translateY(-50%) !important;
        z-index: 3 !important;
        cursor: pointer !important;
        border-radius: 4px !important;
        box-sizing: border-box !important;
        display: flex !important;
        align-items: center !important;
        justify-content: center !important;
    }

    .custom-expand:hover, .custom-collapse:hover {
        color: #203864 !important;
        background-color: rgba(32, 56, 100, 0.15) !important;
        transform: translateY(-50%) !important;
    }

    .custom-expand::before {
        content: '▶' !important;
        font-size: 11px !important;
        display: block !important;
        line-height: 1 !important;
    }

    .custom-collapse::before {
        content: '▼' !important;
        font-size: 11px !important;
        display: block !important;
        line-height: 1 !important;
    }

    /* Adjust text content to account for absolute positioned expand buttons */
    .rtLI > .rtTop > .rtIn {
        padding-left: 40px !important; /* Make room for expand button */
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

    /* Remove all line graphics, backgrounds, AND default expand/collapse arrows */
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
        display: none !important; /* Add this line */
    }

    /* Remove connecting line elements AND expand/collapse elements */
    .rtLI .rtImg {
        display: none !important;
    }

    /* Hide default Telerik expand/collapse arrows completely */
    .rtLI .rtImg,
    .rtLI > .rtTop > .rtImg,
    .rtLI > .rtMid > .rtImg,
    .rtLI > .rtBot > .rtImg {
        display: none !important;
        visibility: hidden !important;
        width: 0 !important;
        height: 0 !important;
    }

    .RadTreeView .rtPlus,
    .RadTreeView .rtMinus,
    .RadTreeView .rtImg[src*="plus"],
    .RadTreeView .rtImg[src*="minus"],
    .RadTreeView .rtImg[src*="expand"],
    .RadTreeView .rtImg[src*="collapse"] {
        display: none !important;
        visibility: hidden !important;
        opacity: 0 !important;
        width: 0 !important;
        height: 0 !important;
        margin: 0 !important;
        padding: 0 !important;
    }

    /* Override any background images for expand/collapse */
    .rtTop, .rtMid, .rtBot {
        background: none !important;
        background-image: none !important;
    }

    /* Remove default spacing for expand buttons */
    .rtLI .rtTop,
    .rtLI .rtMid,
    .rtLI .rtBot {
        padding-left: 0 !important;
        margin-left: 0 !important;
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

    /* Responsive Design for Different Screen Sizes and Zoom Levels */
    @media screen and (max-width: 768px) {
        .RadTreeView {
            padding: 0 5px 20px 5px;
        }
        
        .rtIn {
            padding: 16px 12px !important;
            min-height: 54px !important;
        }
        
        .rtLI .rtIn.bold {
            padding: 18px 12px !important;
            min-height: 58px !important;
        }
        
        .rtLI .rtLI .rtIn {
            padding: 14px 12px 14px 45px !important;
            min-height: 50px !important;
        }

        .rtPlus, .rtMinus {
            width: 36px !important;
            height: 36px !important;
            line-height: 36px !important;
        }
    }

    /* Enhanced styles for high DPI displays and zoom levels */
    @media (-webkit-min-device-pixel-ratio: 1.5), (min-resolution: 144dpi) {
        .rtPlus, .rtMinus {
            width: 36px !important;
            height: 36px !important;
            line-height: 36px !important;
        }
        
        .rtIn {
            min-height: 54px !important;
            padding: 16px 16px !important;
        }
        
        .menu-icon {
            font-size: 15px !important;
            width: 18px !important;
        }

        .rtLI > .rtTop > .rtIn {
            padding-left: 44px !important;
        }
    }

    /* Specific adjustments for 150% zoom and higher - completely eliminate transforms */
    @media screen and (min-device-pixel-ratio: 1.5) {
        .rtIn {
            transform: none !important;
            will-change: auto !important; /* Remove will-change to prevent layer issues */
        }
        
        .rtIn:hover {
            transform: none !important;
        }
        
        .rtIn:active {
            transform: none !important;
        }
        
        .rtPlus, .rtMinus {
            transform: translateY(-50%) !important; /* Keep only essential centering */
            width: 38px !important;
            height: 38px !important;
            line-height: 38px !important;
        }

        .rtPlus:hover, .rtMinus:hover {
            transform: translateY(-50%) !important;
        }

        /* Ensure full coverage at high zoom */
        .rtLI {
            margin: 0 !important; /* Remove all margins that can create gaps */
        }

        .rtIn {
            border: none !important; /* Remove borders that can cause precision issues */
            border-left: 3px solid transparent !important; /* Keep only the left indicator */
        }
    }

    /* Focus styles for keyboard navigation and accessibility */
    .rtIn:focus {
        outline: 2px solid rgba(32, 56, 100, 0.6) !important;
        outline-offset: 1px !important;
        z-index: 4 !important;
    }

    .rtPlus:focus, .rtMinus:focus {
        outline: 2px solid rgba(32, 56, 100, 0.6) !important;
        outline-offset: 1px !important;
        z-index: 5 !important;
    }

    /* Ensure icons are properly aligned in flex-less layout */
    .rtIn .menu-icon {
        vertical-align: middle !important;
        margin-top: -2px !important; /* Fine-tune icon alignment */
    }
</style>

<div class="menu-header-title">Main Menu</div>

<asp:Panel ID="pnlLoading" runat="server" style="text-align:center; display:none;">
    <div class="lds-ellipsis"><div></div><div></div><div></div><div></div></div>
</asp:Panel>

<telerik:RadTreeView RenderMode="Lightweight" ID="rtvMenu" runat="server" Width="280px" Height="550px" 
    ShowLineImages="False"
    ShowExpandCollapse="False"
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

            var nodeText = node.get_text();
            if (nodeText === "Programs of Study") {
                node.get_element().style.display = "none";
                continue;
            }

            if (node.get_level() == 0) {
                node.set_cssClass("bold");
                node.set_toolTip("Click on the > icon to expand and then select the menu item");
            }

            addMenuIcon(node);

            var nodeText = node.get_text();
            if (nodeText == "Archived Articulations" ||
                nodeText == "Veterans Units Awarded" ||
                nodeText == "Current Military Students") {
                node.disable();
            }
        }

        addEntranceAnimation();
        enhanceClickAreas();
    }

    function addMenuIcon(node) {
        var text = node.get_text().toLowerCase();
        var icon = '';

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
        }

        if (icon && node.get_textElement()) {
            var currentText = node.get_text();
            node.get_textElement().innerHTML = icon + ' ' + currentText;
        }
    }

    function enhanceClickAreas() {
        // Enhanced click area management with better event handling
        var menuItems = document.querySelectorAll('.rtIn');
        menuItems.forEach(function (item) {
            // Remove existing event listeners to prevent duplicates
            item.removeEventListener('touchstart', handleTouchStart);
            item.removeEventListener('touchend', handleTouchEnd);

            // Add touch event handlers
            item.addEventListener('touchstart', handleTouchStart, { passive: true });
            item.addEventListener('touchend', handleTouchEnd, { passive: true });

            // Ensure full area coverage
            item.style.display = 'block';
            item.style.width = '100%';
            item.style.boxSizing = 'border-box';
        });

        // Improved expand/collapse button handling
        var expandButtons = document.querySelectorAll('.rtPlus, .rtMinus');
        expandButtons.forEach(function (button) {
            // Remove existing listeners
            button.removeEventListener('click', handleExpandClick);

            // Enhanced button styling for better interaction
            button.style.position = 'absolute';
            button.style.left = '4px';
            button.style.top = '50%';
            button.style.transform = 'translateY(-50%)';
            button.style.zIndex = '10';
            button.style.cursor = 'pointer';

            // Add click handler
            button.addEventListener('click', handleExpandClick);
        });
    }

    function handleTouchStart(e) {
        this.style.backgroundColor = 'rgba(32, 56, 100, 0.12)';
    }

    function handleTouchEnd(e) {
        var self = this;
        setTimeout(function () {
            self.style.backgroundColor = '';
        }, 100);
    }

    function handleExpandClick(e) {
        e.stopPropagation();
        e.preventDefault();

        // Find the associated tree node and toggle it
        var nodeElement = e.target.closest('.rtLI');
        if (nodeElement) {
            var tree = $find("<%= rtvMenu.ClientID %>");
            if (tree) {
                var allNodes = tree.get_allNodes();
                for (var i = 0; i < allNodes.length; i++) {
                    if (allNodes[i].get_element() === nodeElement) {
                        allNodes[i].toggle();
                        break;
                    }
                }
            }
        }
    }

    function addEntranceAnimation() {
        var container = document.querySelector('.RadTreeView');
        if (container) {
            container.style.opacity = '0';
            container.style.transform = 'translateY(10px)';

            setTimeout(function () {
                container.style.transition = 'all 0.3s ease';
                container.style.opacity = '1';
                container.style.transform = 'translateY(0)';
            }, 100);
        }
    }

    function onClientNodeClickedHandler(sender, eventArgs) {
        var node = eventArgs.get_node();

        // Simplified click animation
        var nodeElement = node.get_textElement();
        if (nodeElement) {
            nodeElement.style.opacity = '0.8';
            setTimeout(function () {
                nodeElement.style.opacity = '';
            }, 80);
        }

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

        node.toggle();
    }

    Sys.Application.add_load(function () {
        var loadingPanel = document.getElementById("<%= pnlLoading.ClientID %>");
        if (loadingPanel) {
            loadingPanel.style.display = "none";
        }

        setTimeout(function () {
            if (typeof TreeviewLoad === 'function') {
                TreeviewLoad();
            }
        }, 50);
    });

    // Enhanced resize handler
    window.addEventListener('resize', function () {
        setTimeout(function () {
            if (typeof enhanceClickAreas === 'function') {
                enhanceClickAreas();
            }
        }, 150);
    });

    // Add zoom detection and re-enhancement
    window.addEventListener('load', function () {
        var currentZoom = window.devicePixelRatio;
        setInterval(function () {
            if (window.devicePixelRatio !== currentZoom) {
                currentZoom = window.devicePixelRatio;
                setTimeout(function () {
                    if (typeof enhanceClickAreas === 'function') {
                        enhanceClickAreas();
                    }
                }, 100);
            }
        }, 500);
    });
</script>