<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ConfirmCreateArticulation.ascx.cs" Inherits="ems_app.UserControls.ConfirmCreateArticulation" %>
<asp:HiddenField ID="hfCreateArticulation" runat="server" Value="" />
<div class="row">
    <div class="col text-center m-4">
        <h4>Are you sure you would like to create this articulation?</h4>
    </div>
</div>
<div class="container d-flex justify-content-center gap-2" style="display:flex; justify-content:center; gap:10px; margin-top:20px;">
    <telerik:RadButton ID="btnConfirm" runat="server"  Primary="true" Text="Yes" AutoPostBack="false" OnClientClicked="btnConfirm_ClientClicked"></telerik:RadButton>
    <telerik:RadButton ID="btnCancel" runat="server" Text="Cancel" AutoPostBack="false" OnClientClicked="btnCancel_ClientClicked"></telerik:RadButton>
</div>
<div class="row">
    <div class="col text-center m-4">
        <asp:Label ID="lblNote" runat="server" Text="Note: You will be able to add notes, documents, and notify the next person in the workflow once this articulation is created."></asp:Label>
    </div>
</div>
<script>
    function btnConfirm_ClientClicked(sender, args) {
        confirmCreateArticulationResult(true);
    }

    function btnCancel_ClientClicked(sender, args) {
        confirmCreateArticulationResult(false);
    }
</script>
