<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ConfirmCreateArticulation.ascx.cs" Inherits="ems_app.UserControls.ConfirmCreateArticulation" %>
<asp:HiddenField ID="hfCreateArticulation" runat="server" Value="" />
<div class="row">
    <div class="col text-center m-4">
        <h4>Are you sure you would like to create this articulation?</h4>
    </div>
</div>
<div class="container d-flex justify-content-center gap-2" style="display: flex; justify-content: center; gap: 10px; margin-top: 20px;">
    <telerik:RadButton ID="btnConfirm" runat="server" Primary="true" Text="Yes" OnClick="btnConfirm_Click" OnClientClicked="disableButtonsConfirm"></telerik:RadButton>
    <telerik:RadButton ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click"></telerik:RadButton>
</div>
<div class="row">
    <div class="col text-center m-4">
        <asp:Label ID="lblNote" runat="server" Text="Note: You will be able to add notes, documents, and notify the next person in the workflow once this articulation is created."></asp:Label>
    </div>
</div>
<script type="text/javascript">
    function disableButtonsConfirm() {
        var confirmBtn = $find("<%= btnConfirm.ClientID %>");
        var cancelBtn = $find("<%= btnCancel.ClientID %>");
        if (confirmBtn) {
            confirmBtn.disabled = true;
            confirmBtn.set_enabled(false);
        }
        if (cancelBtn) {
            cancelBtn.disabled = true;
            cancelBtn.set_enabled(false);
        }
        console.log(confirmBtn)
        __doPostBack('<%= btnConfirm.UniqueID %>', '');
    }
</script>
