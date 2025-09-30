<%@ Page Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="ExhibitFrame.aspx.cs" Inherits="ems_app.modules.cpl.ExhibitFrame" Async="true" %>
<asp:Content ID="cntStyles" ContentPlaceHolderID="cphStyles" runat="server">
</asp:Content>

<asp:Content ID="cntMain" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <telerik:RadWindowManager ID="RadWindowManager1" runat="server"></telerik:RadWindowManager>

    <telerik:RadWindow ID="InformativeDialog" runat="server" Title="Session Expired"
        Modal="true" Width="400" Height="200" Behaviors="Close" VisibleOnPageLoad="false">
        <ContentTemplate>
            <p>Unable to access Exhibits. Please try reloading the page. If the problem persists, try logging out and back in.</p>
        </ContentTemplate>
    </telerik:RadWindow>
    <asp:Panel ID="pnlContent" runat="server" CssClass="w-100 full-width full-screen">
        <iframe id="ifrmContent" src="<%=Map3Url%>/exhibits?session=<%=SessionId%>" class="w-100 full-width full-screen"></iframe>
    </asp:Panel>
    <telerik:RadWindow RenderMode="Lightweight" ID="ArticulationPopup" runat="server" Title="Articulate" Width="1500px" Height="1000px" Modal="true" VisibleStatusbar="false" NavigateUrl="~/modules/popups/CreditRecommendations.aspx" CenterIfModal="true" KeepInScreenBounds="true">
    </telerik:RadWindow>
</asp:Content>

<asp:Content ID="cntScripts" ContentPlaceHolderID="cphScripts" runat="server">
    <script type="text/javascript">
        var _exhibitId;

        window.addEventListener("message", function (event) {
            if (event.data && event.data.error === 401) {
                //alert("Sesión expirada o no autorizada en el iframe.");
                var informativeDialog = $find("<%= InformativeDialog.ClientID %>");

                if (informativeDialog) {
                    informativeDialog.show();
                } else {
                    console.error("Could not find the RadWindow with ID 'InformativeDialog'. Unable to access exhibits.");
                }
            }

            // New handling for the ‘articulate’ action
            if (event.data && event.data.action === 'exhibit_articulate') {
                // Validate origin in production
                //if (event.origin !== 'http://localhost:3000') {
                //    return;
                //}

                var data = event.data.data;
                if (data.title && data.outlineId) {
                    // Use exhibitId of the message or the global
                    var exhibitId = data.exhibitId || _exhibitId;
                    articulate(data.title, data.outlineId, exhibitId);
                }
            }
        });

        // TEST
        //window.onload = function () {
        //    articulate('1 hour in electronics laboratory', '9835', 54718);
        //};

        function articulate(title, outlineId, exhibitId) {
            _exhibitId = exhibitId;
            var url = '../popups/CreditRecommendations.aspx?SourceID=8&title=' + encodeURIComponent(title) + '&selectedCourse=' + encodeURIComponent(outlineId) + '&callback=articulateCallback';
            var articulationPopup = $find("<%=ArticulationPopup.ClientID%>");
            articulationPopup.setUrl(url);
            articulationPopup.show();
        }

        function articulateCallback() {
            var iframe = document.getElementById('ifrmContent');
            if (iframe) {
                // go directly to articulation section of exhibit
                //iframe.src = '<%=Map3Url%>/exhibit-sections/' + _exhibitId + '/articulations?session=<%=SessionId%>';
                iframe.src = '<%=Map3Url%>/create-exhibits?session=<%=SessionId%>&exhibitId=' + _exhibitId;
            }
        }
    </script>
</asp:Content>