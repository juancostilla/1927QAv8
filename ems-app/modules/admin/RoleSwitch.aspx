<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RoleSwitch.aspx.cs" Inherits="ems_app.modules.admin.RoleSwitch" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Manual Role Switch - Admin</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Manual Role Switch (Superuser Only)</h2>
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
            <asp:TextBox ID="txtUserID" runat="server" Placeholder="Enter User ID" />
            <asp:DropDownList ID="ddlRoles" runat="server" />
            <asp:Button ID="btnSwitchRole" runat="server" Text="Switch Role" OnClick="btnSwitchRole_Click" />
        </div>
    </form>
</body>
</html>
