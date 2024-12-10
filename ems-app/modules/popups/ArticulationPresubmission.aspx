<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ArticulationPresubmission.aspx.cs" Inherits="ArticulationPresubmission" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <telerik:RadStyleSheetManager id="RadStyleSheetManager1" runat="server" />
</head>
<body>
    <form id="form1" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
        <Scripts>
        </Scripts>
    </telerik:RadScriptManager>
    <div>
        <telerik:RadLabel ID="rlPresubmissionValidation" runat="server" Text="Pre-submission Validation"></telerik:RadLabel>
        <telerik:RadButton ID="rbAddFacultyUser" runat="server" Text="Add Faculty User"></telerik:RadButton>
        <telerik:RadButton ID="rbAssignExistingUser" runat="server" Text="Assign Existing User"></telerik:RadButton>
        <telerik:RadButton ID="rbSubmit" runat="server" Text="Submit"></telerik:RadButton>
    </div>
    </form>
</body>
</html>
