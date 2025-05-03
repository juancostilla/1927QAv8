using log4net;
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Web;
using Telerik.Web.UI;
using static ems_app.Controllers.User;

namespace ems_app.Common.infrastructure
{
    public static class Logger
    {
        private static readonly log4net.ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public static void LogException_Page(Exception exception, string process, string additionalInfo, HttpResponse response, int Type, int MenuID, int UserId, [CallerMemberName] string callerMethod = "")
        {
            string userMessage = "An error has occurred when " + process + ".";
            LogException(exception, userMessage, additionalInfo, Type, MenuID, UserId, process, callerMethod);
            response.Redirect("~/modules/messages/Error.aspx?message=" + userMessage + "&support=" + additionalInfo);
        }

        public static void LogException_Popup(Exception exception, string process, string additionalInfo, RadWindowManager radWindowManager, int Type, int MenuID, int UserId, [CallerMemberName] string callerMethod = "")
        {
            string userMessage = "An error has ocurred while working on " + process + ".";
            LogException(exception, userMessage, additionalInfo, Type, MenuID, UserId, process, callerMethod);
            ShowErrorMessagePopup(userMessage, additionalInfo, radWindowManager);
        }

        public static void LogException(Exception exception, string userMessage, string additionalInfo, int Type, int MenuID, int UserId, string actionTaken = "",[CallerMemberName] string callerMethod = "")
        {
            string userName = "";
            string userEmail = "";
            bool isTestCollege = false;
            bool isTestCollegeUpload = false;
            int collegeID = 0;
            string collegeName = "";
            additionalInfo = additionalInfo ?? "";

            UserData userData = HttpContext.Current.Session["TempUserData"] as UserData;
            if(userData == null) { 
                userData = Controllers.User.GetUserDataById(UserId);
                isTestCollege = HttpContext.Current.Session["IsTestCollege"]==null?false:bool.Parse(HttpContext.Current.Session["IsTestCollege"].ToString());
            }
            else
            {
                isTestCollege = userData.IsTestCollege;
            }

            if (userData != null)
            {
                userName = userData.UserName;
                userEmail = userData.Email;
            }
         
            collegeID = Convert.ToInt32(HttpContext.Current.Session["CollegeID"]);

            if (Type == 3)
            {
                additionalInfo = additionalInfo.Trim() == "" ? "0" : additionalInfo.Trim();
                isTestCollegeUpload = Int32.Parse(additionalInfo)==0?false:Controllers.College.GetIsTestCollegeByCollegeID(Int32.Parse(additionalInfo));

                if (isTestCollegeUpload || isTestCollege)
                {
                    return;
                }

                if (HttpContext.Current.Session["College"] is null == false)
                {
                    collegeName = HttpContext.Current.Session["College"].ToString();
                }

                if (additionalInfo.Trim() != collegeID.ToString().Trim())
                {
                    Type = 1;
                }
            }
          

            log4net.LogicalThreadContext.Properties["Type"] = Type;
            log4net.LogicalThreadContext.Properties["MenuID"] = MenuID;
            log4net.LogicalThreadContext.Properties["UserID"] = UserId;
            log4net.LogicalThreadContext.Properties["UserName"] = userName;
            log4net.LogicalThreadContext.Properties["UserEmail"] = userEmail;
            log4net.LogicalThreadContext.Properties["CollegeID"] = collegeID;
            log4net.LogicalThreadContext.Properties["ActionTaken"] = actionTaken is null?"": actionTaken;
            string callerUrl = HttpContext.Current.Request.Url.PathAndQuery;
            string message = string.Format("Page: {0}; Method: {1}; User Message: {2}; Additional Info: {3}", callerUrl, callerMethod, userMessage, (Type == 3 ? "College loaded in MAP: " + collegeName : additionalInfo));
            _log.Error(message, exception);
        }

        public static void ShowErrorMessagePopup(string userMessage, string additionalInfo, RadWindowManager radWindowManager)
        {
            var url = String.Format("../popups/InternalErrorMessage.aspx?message={0}&support={1}", userMessage, additionalInfo);
            radWindowManager.Windows.Add(GlobalUtil.CreateRadWindow(url, true, true, false, 500, 500));
        }


        public static void LogExceptionManual(Exception exception, string message)
        {
            _log.Error(message, exception);
        }

        public static void LogInfo(string messsage)
        {
            _log.Info(messsage);
        }

        public static void LogDebug(string messsage)
        {
            _log.Debug(messsage);
        }
        public static string GetStandardErrorMessageEnding()
        {
            var trackingId = Guid.NewGuid();
            var message = "Please contact MAP Customer Support for assistance and provide the following tracking ID: " + trackingId.ToString();
            return message;
        }

        public static void LogTrackingEvent(Exception exception, string userMessage, string additionalInfo, int Type, int MenuID, int UserId, string actionTaken = "", [CallerMemberName] string callerMethod = "")
        {
            string userName = "";
            string userEmail = "";
            bool isTestCollege = false;
            bool isTestCollegeUpload = false;
            int collegeID = 0;
            string collegeName = "";
            additionalInfo = additionalInfo ?? "";

            UserData userData = HttpContext.Current.Session["TempUserData"] as UserData;
            if (userData == null)
            {
                userData = Controllers.User.GetUserDataById(UserId);
                isTestCollege = HttpContext.Current.Session["IsTestCollege"] == null ? false : bool.Parse(HttpContext.Current.Session["IsTestCollege"].ToString());
            }
            else
            {
                isTestCollege = userData.IsTestCollege;
            }

            if (userData != null)
            {
                userName = userData.UserName;
                userEmail = userData.Email;
            }

            collegeID = Convert.ToInt32(HttpContext.Current.Session["CollegeID"]);

            if (Type == 3)
            {
                additionalInfo = additionalInfo.Trim() == "" ? "0" : additionalInfo.Trim();
                isTestCollegeUpload = Int32.Parse(additionalInfo) == 0 ? false : Controllers.College.GetIsTestCollegeByCollegeID(Int32.Parse(additionalInfo));

                if (isTestCollegeUpload || isTestCollege)
                {
                    return;
                }

                if (HttpContext.Current.Session["College"] is null == false)
                {
                    collegeName = HttpContext.Current.Session["College"].ToString();
                }

                if (additionalInfo.Trim() != collegeID.ToString().Trim())
                {
                    Type = 1;
                }
            }


            log4net.LogicalThreadContext.Properties["Type"] = Type;
            log4net.LogicalThreadContext.Properties["MenuID"] = MenuID;
            log4net.LogicalThreadContext.Properties["UserID"] = UserId;
            log4net.LogicalThreadContext.Properties["UserName"] = userName;
            log4net.LogicalThreadContext.Properties["UserEmail"] = userEmail;
            log4net.LogicalThreadContext.Properties["CollegeID"] = collegeID;
            log4net.LogicalThreadContext.Properties["ActionTaken"] = actionTaken;
            string callerUrl = HttpContext.Current.Request.Url.PathAndQuery;
            string message = string.Format("Page: {0}; Method: {1}; User Message: {2}; Additional Info: {3}", callerUrl, callerMethod, userMessage, (Type == 3 ? "College loaded in MAP: " + collegeName : additionalInfo));
            _log.Info(message, exception);
        }
    }
}