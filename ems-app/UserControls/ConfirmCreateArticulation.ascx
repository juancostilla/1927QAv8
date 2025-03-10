<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ConfirmCreateArticulation.ascx.cs" Inherits="ems_app.UserControls.ConfirmCreateArticulation" %>

<asp:HiddenField ID="hfCreateArticulation" runat="server" Value="" />

<div class="row">
    <div class="col text-center m-4">
        <h4>Are you sure you would like to create this articulation?</h4>
    </div>
</div>

<div class="container d-flex justify-content-center gap-2" style="margin-top: 20px;">

    <telerik:RadButton ID="btnConfirm" runat="server" Primary="true" Text="Yes" OnClick="btnConfirm_Click" OnClientClicked="disableButtonsConfirm"></telerik:RadButton>
    

    <telerik:RadButton ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click"></telerik:RadButton>
</div>

<!-- Loading gif container (initially hidden) -->
<div class="row justify-content-center mt-3">
    <div id="loadingGif" class="text-center" style="display: none;">
        <img src="<%= ResolveUrl("~/Common/build/images/loading.gif") %>" alt="Loading..." width="50" height="50" />
        <p>Processing... Please wait.</p>
    </div>
</div>

<div class="row">
    <div class="col text-center m-4">
        <asp:Label ID="lblNote" runat="server" Text="Note: You will be able to add notes, documents, and notify the next person in the workflow once this articulation is created."></asp:Label>
    </div>
</div>

<!-- Script para deshabilitar botones y mostrar GIF antes del postback -->
<script type="text/javascript">
    function disableButtonsConfirm() {
        var confirmBtn = $find("<%= btnConfirm.ClientID %>");
        var cancelBtn = $find("<%= btnCancel.ClientID %>");
        var loadingGif = document.getElementById("loadingGif");

        // Disable buttons
        if (confirmBtn) confirmBtn.set_enabled(false);
        if (cancelBtn) cancelBtn.set_enabled(false);

        // show loading gif icon
        if (loadingGif) loadingGif.style.display = "block";

        //force postback
        __doPostBack('<%= btnConfirm.UniqueID %>', '');
    }
</script>
