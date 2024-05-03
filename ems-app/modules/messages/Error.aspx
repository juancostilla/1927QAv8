<%@ Page Title="" Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="Error.aspx.cs" Inherits="ems_app.modules.messages.Error" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
    <style type="text/css">
        .card {
            width: 50%;
            margin: 0 auto;
        }

        .card-header {
            background-color: #203864;
            color: white;
            font-size: 18px;
        }

        .center-img {
            width: 40%;
            height:40%;
            margin: 0 auto;
            margin-top:40px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="h2" runat="server">Error Handler Notification</p>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="container" style="margin-top: 10px;">
            <div class="center-img">
                <div class="form-group row">
                    <img src="../../Common/images/support_woman.jpg"  />
                </div>
            </div>
            <div class="card">
                <div class="card-header">TECHNICAL SUPPORT ALERT</div>
                <div class="card-body">
                    <div class="form-group row">
                        <p class="h2" runat="server" id="lblMessage" style="color: red"></p>
                        <br>
                        <br>
                        <p class="h2" runat="server" id="lblSupport"></p>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>

</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>



