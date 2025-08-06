using ems_app.Controllers;
using log4net;
using System;
using System.Net.PeerToPeer;
using System.Runtime.CompilerServices;
using System.Web;
using Telerik.Web.UI;
using static ems_app.Controllers.User;

namespace ems_app.Common.infrastructure
{
    public static class Logger
    {
        public enum ApplicationLogType
        {
            // this value does not exist in database, may want to add a new value to the table for miscellaneous and remove this.
            None = 0,
            // These values must match the values in the database table MAPApplicationLogType
            Error = 1,
            Login = 2,
            UploadedDocument = 3,
            AccessToModule = 4,
            EmailSent = 5,
            UpdateOrDeleteStudent = 6,
            UpdateUserPassword = 7,
            ViewDetailsArticulation = 8,
            PrintArticulation = 9,
            DeleteArticulation = 10,
            ApproveArticulation = 11,
            DenyArticulation = 12,
            UploadMultipleStudents = 13,
            InsertManuallyStudent = 14
        }

        private static readonly log4net.ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public static void LogException_Page(Exception exception, string process, string additionalInfo, HttpResponse response, ApplicationLogType type, int menuID, int userId, [CallerMemberName] string callerMethod = "")
        {
            string userMessage = "An error has occurred when " + process + ".";
            LogException(exception, userMessage, additionalInfo, type, menuID, userId, process, callerMethod);
            response.Redirect("~/modules/messages/Error.aspx?message=" + userMessage + "&support=" + additionalInfo);
        }

        // deprecated - use overload with enum ApplicationLogType
        public static void LogException_Page(Exception exception, string process, string additionalInfo, HttpResponse response, int type, int menuID, int userId, [CallerMemberName] string callerMethod = "")
        {
            LogException_Page(exception, process, additionalInfo, response, (ApplicationLogType)type, menuID, userId, callerMethod);
        }

        public static void LogException_Popup(Exception exception, string process, string additionalInfo, RadWindowManager radWindowManager, ApplicationLogType type, int menuID, int userId, [CallerMemberName] string callerMethod = "")
        {
            string userMessage = "An error has ocurred while working on " + process + ".";
            LogException(exception, userMessage, additionalInfo, type, menuID, userId, process, callerMethod);
            ShowErrorMessagePopup(userMessage, additionalInfo, radWindowManager);
        }

        // deprecated - use overload with enum ApplicationLogType
        public static void LogException_Popup(Exception exception, string process, string additionalInfo, RadWindowManager radWindowManager, int type, int menuID, int userId, [CallerMemberName] string callerMethod = "")
        {
            LogException_Popup(exception, process, additionalInfo, radWindowManager, (ApplicationLogType)type, menuID, userId, callerMethod);
        }

        public static void LogException(Exception exception, string userMessage, string additionalInfo, ApplicationLogType type, int menuID, int userId, string actionTaken = "", [CallerMemberName] string callerMethod = "")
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
                userData = Controllers.User.GetUserDataById(userId);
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

            if (type == ApplicationLogType.UploadedDocument)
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
                    type = ApplicationLogType.Error;
                }
            }

            string callerUrl = HttpContext.Current.Request.Url.PathAndQuery;

            type = callerUrl.Contains("Page: /modules/Notifications/EmailAccess_o.asp") ? ApplicationLogType.ApproveArticulation : type;

            log4net.LogicalThreadContext.Properties["Type"] = (int)type;
            log4net.LogicalThreadContext.Properties["MenuID"] = menuID;
            log4net.LogicalThreadContext.Properties["UserID"] = userId;
            log4net.LogicalThreadContext.Properties["UserName"] = userName;
            log4net.LogicalThreadContext.Properties["UserEmail"] = userEmail;
            log4net.LogicalThreadContext.Properties["CollegeID"] = collegeID;
            log4net.LogicalThreadContext.Properties["ActionTaken"] = actionTaken is null ? "" : actionTaken;
            log4net.LogicalThreadContext.Properties["RoleID"] = GetActiveRoleIdForLogging();
      


            string message = string.Format("Page: {0}; Method: {1}; User Message: {2}; Additional Info: {3}", callerUrl, callerMethod, userMessage, (type == ApplicationLogType.UploadedDocument ? "College loaded in MAP: " + collegeName : additionalInfo));
            _log.Error(message, exception);
        }

        // deprecated - use overload with enum ApplicationLogType
        public static void LogException(Exception exception, string userMessage, string additionalInfo, int type, int menuID, int userId, string actionTaken = "", [CallerMemberName] string callerMethod = "")
        {
            LogException(exception, userMessage, additionalInfo, (ApplicationLogType)type, menuID, userId, actionTaken, callerMethod);
        }

        public static void ShowErrorMessagePopup(string userMessage, string additionalInfo, RadWindowManager radWindowManager)
        {
            var url = String.Format("../popups/InternalErrorMessage.aspx?message={0}&support={1}", userMessage, additionalInfo);
            radWindowManager.Windows.Add(GlobalUtil.CreateRadWindow(url, true, true, false, 500, 500));
        }

        public static void LogExceptionManual(Exception exception, string message)
        {
            SetLogPropertiesToDefaultValues(ApplicationLogType.Error);
            _log.Error(message, exception);
        }

        public static void LogInfo(string messsage)
        {
            // TODO: should we create a new database entry for miscellaneous log types?
            SetLogPropertiesToDefaultValues(ApplicationLogType.None);
            _log.Info(messsage);
        }

        public static void LogDebug(string messsage)
        {
            // TODO: should we create a new database entry for miscellaneous log types?
            SetLogPropertiesToDefaultValues(ApplicationLogType.None);
            _log.Debug(messsage);
        }

        public static string GetStandardErrorMessageEnding()
        {
            var trackingId = Guid.NewGuid();
            var message = "Please contact MAP Customer Support for assistance and provide the following tracking ID: " + trackingId.ToString();
            return message;
        }

        public static void LogTrackingEvent(Exception exception, string userMessage, string additionalInfo, ApplicationLogType type, int menuID, int userId, string actionTaken = "", [CallerMemberName] string callerMethod = "")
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
                userData = Controllers.User.GetUserDataById(userId);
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

            if (type == ApplicationLogType.UploadedDocument)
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
                    type = ApplicationLogType.Error;
                }
            }


            log4net.LogicalThreadContext.Properties["Type"] = (int)type;
            log4net.LogicalThreadContext.Properties["MenuID"] = menuID;
            log4net.LogicalThreadContext.Properties["UserID"] = userId;
            log4net.LogicalThreadContext.Properties["UserName"] = userName;
            log4net.LogicalThreadContext.Properties["UserEmail"] = userEmail;
            log4net.LogicalThreadContext.Properties["CollegeID"] = collegeID;
            log4net.LogicalThreadContext.Properties["ActionTaken"] = actionTaken;
            log4net.LogicalThreadContext.Properties["RoleID"] = GetActiveRoleIdForLogging();
            string callerUrl = HttpContext.Current.Request.Url.PathAndQuery;
            string message = string.Format("Page: {0}; Method: {1}; User Message: {2}; Additional Info: {3}", callerUrl, callerMethod, userMessage, (type == ApplicationLogType.UploadedDocument ? "College loaded in MAP: " + collegeName : additionalInfo));
            _log.Info(message, exception);
        }

        private static void SetLogPropertiesToDefaultValues(ApplicationLogType type)
        {
            log4net.LogicalThreadContext.Properties["Type"] = (int)type;
            log4net.LogicalThreadContext.Properties["MenuID"] = 0;
            log4net.LogicalThreadContext.Properties["UserID"] = 0;
            log4net.LogicalThreadContext.Properties["UserName"] = "";
            log4net.LogicalThreadContext.Properties["UserEmail"] = "";
            log4net.LogicalThreadContext.Properties["CollegeID"] = 0;
            log4net.LogicalThreadContext.Properties["ActionTaken"] = "";
            log4net.LogicalThreadContext.Properties["RoleID"] = 0;
        }
        
        /// <summary>
        /// Gets the active role ID for logging purposes based on current context
        /// </summary>
        private static int GetActiveRoleIdForLogging()
        {
            try
            {
                var session = HttpContext.Current?.Session;
                if (session == null) return 0;
                
                // Get the contextual active role ID from session
                var activeRoleId = session["ActiveRoleID"];
                if (activeRoleId != null && int.TryParse(activeRoleId.ToString(), out int roleId))
                {
                    return roleId;
                }
                
                // Fallback to RoleID if ActiveRoleID not set
                var fallbackRoleId = session["RoleID"];
                if (fallbackRoleId != null && int.TryParse(fallbackRoleId.ToString(), out int fallbackId))
                {
                    return fallbackId;
                }
                
                return 0;
            }
            catch
            {
                return 0;
            }
        }
    }
}