<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ArticulationConfirmation.aspx.cs" Inherits="ems_app.modules.popups.ArticulationConfirmation" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>MAP Confirmation</title>


    <style type="text/css">
        .card {
            width: 90%;
            margin: 0 auto;
        }

        .card-header {
            background-color: #203864;
            color: white;
            font-size: 18px;
            height: 30px;
            display: flex;
            justify-content: center;
            align-items: center;
        }

        .center-img {
            text-align: center;
        }

        .div-label {
            text-align: center;
            color: #203864;
            background-color: #d9d9d9;
            font-size: 14px;
            padding-top: 1em;
            padding-bottom: 1em;
            border-style: solid;
            border-color: #203864;
            width: 80%;
            border-width: 1px;
            margin-left: auto;
            margin-right: auto;
        }

        .center-label {
            text-align: center;
            color: #203864;
            background-color: #d9d9d9;
            font-size: 18px;
        }

        .button_nv_secundary {
            background-color: #203864;
            color: white;
            font-weight: bold;
            border: none;
            font-size: 14px;
            width: 200px;
            height: 30px;
        }
    </style>
</head>
<script type="text/javascript">

</script>
<body>

    <div class="row" style="margin-top: 20px;">
        <div class="center-img">
            <div class="form-group row">
                <img src="../../Common/images/logo.png" width="30%" height="30%" />
            </div>
            <div class="form-group row">
                <img src="../../Common/images/approve.png" style="width:10%; height:10%;" id="imgApprove" runat="server" />
            </div>
            <div class="form-group row">
               <img src="../../Common/images/deny.png" style="width:20%; height:20%;" id="imgDeny" runat="server" />
            </div>
        </div>
    </div>
    <div class="row" style="margin-top: 20px;">
        <div class="div-label">
            <label class="center-label" runat="server" id="lblPrincipal"></label>
        </div>
    </div>
<%--    <div class="row" style="margin-top: 20px;">
        <div class="center-img">
            <button type="button" class="button_nv_secundary"  onclick="window.open('', '_self', ''); window.close();"">View Articulation Package</button>
        </div>
    </div>--%>
<%--    <div class="row" style="margin-top: 20px;">
        <div class="center-img">
            <p runat="server" id="lblMessage1" style="color: #203864; font-size: 18px"></p>
            <p runat="server" id="lblMessage2" style="color: #203864; font-size: 18px"></p>
        </div>
    </div>--%>




</body>
</html>
