<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ChangeAmbassadorRole.ascx.cs" Inherits="ems_app.UserControls.ChangeAmbassadorRole" %>
<div class="row">
    <div class="col text-center m-4">
        <h4> <label id="lblMessage" runat="server"/> </h4>
    </div>
</div>
<div class="container d-flex justify-content-center gap-2" style="display:flex; justify-content:center; gap:10px; margin-top:20px;">
    <telerik:RadButton ID="btnConfirm" runat="server"  Primary="true" OnClick="btnConfirm_Click" Text="Yes" ToolTip=""></telerik:RadButton>
    <telerik:RadButton ID="btnCancel" runat="server" Text="Cancel" OnClientClicked="CancelChangeRole" AutoPostBack="false"></telerik:RadButton>
</div>
<script>
    function CancelChangeRole(sender, args) {
        var window = GetRadWindow();
        window.close();
        Sys.Application.remove_load(f);
    }
    function CloseAndRefreshParent() {
        var window = GetRadWindow();
        window.close();
        setTimeout(function () {
            document.location.href = document.location.href;
        }, 100);
    }
</script>
