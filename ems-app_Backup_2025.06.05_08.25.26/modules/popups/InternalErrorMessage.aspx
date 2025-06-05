<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="InternalErrorMessage.aspx.cs" Inherits="ems_app.modules.popups.InternalErrorMessage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>MAP Error Handler Notification</title>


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
    </style>
</head>
<script type="text/javascript">

</script>
<body>
    <div class="row">
        <div class="container" style="margin-top: 10px;">
            <div class="center-img">
                <div class="form-group row">
                    <img src="../../Common/images/support.jpg" />
                </div>
            </div>
            <div class="card" style="margin-top: 30px;">
                <div class="card-header">TECHNICAL SUPPORT ALERT</div>
                <div class="card-body">
                    <div class="form-group row">
                        <p class="h2" runat="server" id="lblMessage" style="color: red"></p>
                        <p class="h2" runat="server" id="lblSupport"></p>
                    </div>
                </div>
            </div>
        </div>
    </div>
    
</body>
</html>
