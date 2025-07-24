<%@ Page Title="Access Denied" Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-6 text-center">
                <h1 class="display-1 text-danger">403</h1>
                <h2>Access Denied</h2>
                <p class="lead">You don't have permission to access this resource.</p>
                <p>Please contact your administrator if you believe this is an error.</p>
                <a href="~/modules/dashboard/Default.aspx" runat="server" class="btn btn-primary">Return to Dashboard</a>
            </div>
        </div>
    </div>
</asp:Content>