using ems_app.Common.infrastructure;
using ems_app.Controllers;
using System;
using System.Net;
using System.Net.Http;
using System.Web.Security;
using static ems_app.Controllers.User;

namespace ems_app.modules.security
{
    public partial class SessionLogin : System.Web.UI.Page
    {
        private const int _applicationId = 1;

        protected void Page_Load(object sender, EventArgs e)
        {
            string userNameForLogging = "";
            int userIdForLogging = 0;
            try
            {
                var sessionId = Request.QueryString["session"];
                var redirectUrl = Request.QueryString["redirect"];
                if (string.IsNullOrEmpty(sessionId) || string.IsNullOrEmpty(redirectUrl))
                {
                    ReturnError(HttpStatusCode.BadRequest, "Session ID and redirect URL are required.");
                }

                var apiKey = Setting.GetMap2ApiKey();
                var request = new SessionValidationRequest()
                {
                    SessionId = sessionId,
                    ApplicationIdentifier = "Map2",
                    ApiKey = apiKey
                };

                var content = new StringContent(
                    Newtonsoft.Json.JsonConvert.SerializeObject(request),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var responseText = MapApi.Post("api/security/Auth/oneTimeSessionLogin", Newtonsoft.Json.JsonConvert.SerializeObject(request));
                var response = Newtonsoft.Json.JsonConvert.DeserializeObject<SessionValidationResponse>(responseText);

                userNameForLogging = response.userName;

                var userData = Controllers.User.GetUserDataByUserName(response.userName, _applicationId);
                if (userData == null)
                {
                    ReturnError(HttpStatusCode.Forbidden, "User not found.");
                }

                userIdForLogging = userData.UserID;

                CompleteLogin(userData, redirectUrl);
            }
            catch (Exception ex)
            {
                var userMessage = "An error occurred during authentication. " + Logger.GetStandardErrorMessageEnding();
                Logger.LogException(ex,
                    userMessage,
                    $"UserName: {userNameForLogging}",
                    Logger.ApplicationLogType.Error,
                    0,
                    userIdForLogging,
                    "Authentication Request");
                 ReturnError(HttpStatusCode.InternalServerError, userMessage);
            }
        }

        private void CompleteLogin(UserData userData, string redirectUrl)
        {
            // 1698 - if site is down, and user does not have system maintenance access, redirect to maintenance page
            if (Setting.GetSiteDown())
            {
                if (!userData.SystemMaintenanceAccess)
                {
                    Response.Redirect("~/under-maintenance.html");
                }
            }
            
            SessionManager.InitializeUserSession(userData);
            FormsAuthentication.SetAuthCookie(userData.UserName, false);

            Logger.LogException(null,
                $"The User {userData.UserName} has been logged into the System successfully.",
                "Login successfully. " + Logger.GetStandardErrorMessageEnding().ToString(),
                Logger.ApplicationLogType.Login,
                0,
                userData.UserID,
                null);
            
            Response.Redirect($"~/{redirectUrl}", false);
        }

        private void ReturnError(HttpStatusCode statusCode, string message)
        {
            Response.StatusCode = (int)statusCode;
            var error = new WebError
            {
                Message = message
            };
            Response.ContentType = "application/json";
            Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(error));
            Response.End();
        }

        #region PrivateClasses
        private class WebError
        {
            public string Message { get; set; }
        }

        private class SessionValidationRequest
        {
            public string SessionId { get; set; } = string.Empty;
            public string ApplicationIdentifier { get; set; } = string.Empty;
            public string ApiKey { get; set; } = string.Empty;
        }

        private class SessionValidationResponse
        {
            public string token { get; set; } = string.Empty;
            public string userName { get; set; } = string.Empty;
        }
        #endregion
    }
}