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
            string userMessage = "An error has occurred when loading " + process + ".";
            LogException(exception, userMessage, additionalInfo, Type, MenuID, UserId, callerMethod);
            response.Redirect("~/modules/messages/Error.aspx?message=" + userMessage + "&support=" + additionalInfo);
        }

        public static void LogException_Popup(Exception exception, string process, string additionalInfo, RadWindowManager radWindowManager, int Type, int MenuID, int UserId, [CallerMemberName] string callerMethod = "")
        {
            string userMessage = "An error has ocurred while working on " + process + ".";
            LogException(exception, userMessage, additionalInfo, Type, MenuID, UserId, callerMethod);
            ShowErrorMessagePopup(userMessage, additionalInfo, radWindowManager);
        }

        public static void LogException(Exception exception, string userMessage, string additionalInfo, int Type, int MenuID, int UserId, [CallerMemberName] string callerMethod = "")
        {
            string userName = "";
            string userEmail = "";
            bool isTestCollege = false;
            bool isTestCollegeUpload = false;
            int collegeID = 0;
            string collegeName = "";

            // comment out until 2FA is implemented
            //var userData = HttpContext.Current.Session["TempUserData"] as UserData;
            //if (userData != null)
            //{
            //    userName = userData.UserName;
            //    userEmail = userData.Email;
            //    isTestCollege = userData.IsTestCollege;
            //}

            collegeID = Convert.ToInt32(HttpContext.Current.Session["CollegeID"]);

            if (Type == 3)
            {
                isTestCollegeUpload = Int32.Parse(additionalInfo)==0?false:Controllers.College.GetIsTestCollegeByCollegeID(Int32.Parse(additionalInfo));

                if (isTestCollegeUpload || isTestCollege)
                {
                    return;
                }

                if (HttpContext.Current.Session["College"] is null == false)
                {
                    collegeName = HttpContext.Current.Session["College"].ToString();
                }
            }
            log4net.LogicalThreadContext.Properties["Type"] = Type;
            log4net.LogicalThreadContext.Properties["MenuID"] = MenuID;
            log4net.LogicalThreadContext.Properties["UserID"] = UserId;
            log4net.LogicalThreadContext.Properties["UserName"] = userName;
            log4net.LogicalThreadContext.Properties["UserEmail"] = userEmail;
            log4net.LogicalThreadContext.Properties["CollegeID"] = Type == 3 ? Int32.Parse(additionalInfo) == 0 ? collegeID : Int32.Parse(additionalInfo) : collegeID;
            string callerUrl = HttpContext.Current.Request.Url.PathAndQuery;
            string message = string.Format("Page: {0}; Method: {1}; User Message: {2}; Additional Info: {3}", callerUrl, callerMethod, userMessage + (Type == 3 & additionalInfo.Trim() == "0" ? " TranscriptCollegeName not found." : ""), (Type == 3 ? "College loaded in MAP: " + collegeName : additionalInfo));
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

        // comment out until 2FA is implemented
        //public static void Log2FAActivity(string userName, string activity, string details)
        //{
        //    try
        //    {
        //        using (NORCODataContext db = new NORCODataContext())
        //        {
        //            Controllers.User.Insert2FAActivityLog(userName, activity, details, DateTime.Now);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle any logging errors
        //        LogException(ex, "Error logging 2FA activity", "2FA Activity Logging Error", 1, 0, 0, null);
        //    }
        //}

    }
}