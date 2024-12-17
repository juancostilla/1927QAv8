<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdateUserWithArticulationOfficer.aspx.cs" Inherits="UpdateUserWithArticulationOfficer" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <telerik:RadStyleSheetManager id="RadStyleSheetManager1" runat="server" />
    <style>
        .attention-box {
            border-left: 5px solid #E4B100;
            padding: 10px;
            background-color: #FCF9C2;
            margin-bottom: 1rem;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
        <Scripts>
        </Scripts>
    </telerik:RadScriptManager>
    <div style="padding:1rem;">
        <div id="attentionBox" runat="server" class="attention-box">
            <telerik:RadLabel ID="rlAutoAssignArticulationOfficerPrompt" runat="server" Text="The following role will be automatically assigned to the selected user:" ForeColor="#9B6205" Font-Bold="True"></telerik:RadLabel>
            <br />
            <telerik:RadLabel ID="rlAutoAssignArticulationOfficer" runat="server" Text="" ForeColor="#B18430"></telerik:RadLabel>
        </div>
    </div>
    </form>
</body>
</html>
