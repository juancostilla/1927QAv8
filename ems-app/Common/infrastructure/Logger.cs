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
        /// ENHANCED: Gets the active role ID for logging purposes based on current context and action type
        /// This ensures the correct role that granted permission is logged in MapApplicationLog
        /// </summary>
        private static int GetActiveRoleIdForLogging()
        {
            try
            {
                var session = HttpContext.Current?.Session;
                if (session == null) return 0;

                var userId = session["UserID"];
                var collegeId = session["CollegeID"];

                if (userId != null && collegeId != null)
                {
                    // ENHANCED: Use RolePermissions to get the contextual active role ID
                    // This ensures we log with the role that actually granted the permission
                    var userRoles = session["UserRoles"] as System.Collections.Generic.List<string>;
                    if (userRoles != null)
                    {
                        var currentPage = HttpContext.Current?.Request.Url.AbsolutePath ?? "";
                        var activeRoleId = Controllers.RolePermissions.GetActiveRoleId(userRoles, Convert.ToInt32(userId), Convert.ToInt32(collegeId));

                        if (activeRoleId > 0)
                        {
                            // Store the active role ID in session for consistency
                            session["CurrentActiveRoleID"] = activeRoleId;
                            return activeRoleId;
                        }
                    }
                }

                // Fallback 1: Get the contextual active role ID from session
                var sessionActiveRoleId = session["ActiveRoleID"] ?? session["CurrentActiveRoleID"];
                if (sessionActiveRoleId != null && int.TryParse(sessionActiveRoleId.ToString(), out int roleId))
                {
                    return roleId;
                }

                // Fallback 2: Use RoleID if ActiveRoleID not set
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

        /// <summary>
        /// ENHANCED: Gets the role ID that granted permission for a specific action type
        /// This method ensures articulation actions are logged with the correct role (e.g., Initiator for creation)
        /// </summary>
        public static int GetRoleIdForActionLogging(string actionType)
        {
            try
            {
                var session = HttpContext.Current?.Session;
                if (session == null) return GetActiveRoleIdForLogging();

                var userId = session["UserID"];
                var collegeId = session["CollegeID"];

                if (userId != null && collegeId != null)
                {
                    // Use RolePermissions to get the correct role ID for the specific action
                    return Controllers.RolePermissions.GetRoleIdForArticulationLogging(
                        Convert.ToInt32(userId),
                        Convert.ToInt32(collegeId),
                        actionType
                    );
                }

                return GetActiveRoleIdForLogging();
            }
            catch
            {
                return GetActiveRoleIdForLogging();
            }
        }

        /// <summary>
        /// ENHANCED: Logs an action with the specific role that granted permission for that action
        /// This method should be used for action-specific logging where role context matters
        /// </summary>
        public static void LogActionWithRole(string actionType, string userMessage, string additionalInfo, ApplicationLogType type, int menuID, int userId, string actionTaken = "", [CallerMemberName] string callerMethod = "")
        {
            // Store the action-specific role ID in session temporarily
            var actionRoleId = GetRoleIdForActionLogging(actionType);
            var session = HttpContext.Current?.Session;
            var originalRoleId = session?["CurrentActiveRoleID"];

            try
            {
                // Temporarily set the action-specific role ID
                if (session != null)
                {
                    session["CurrentActiveRoleID"] = actionRoleId;
                }

                // Log the action with the correct role
                LogTrackingEvent(null, userMessage, additionalInfo, type, menuID, userId, actionTaken, callerMethod);

                // Also log to RolePermissions audit system for comprehensive tracking
                Controllers.RolePermissions.LogActionWithRole(userId, actionType, $"{userMessage}: {additionalInfo}");
            }
            finally
            {
                // Restore the original role ID
                if (session != null && originalRoleId != null)
                {
                    session["CurrentActiveRoleID"] = originalRoleId;
                }
            }
        }

        /// <summary>
        /// ENHANCED: Logs composite role information for comprehensive audit trails
        /// This prepares for future composite role permission logging requirements
        /// </summary>
        public static void LogCompositeRoleAction(string actionType, string userMessage, string additionalInfo, ApplicationLogType type, int menuID, int userId, string actionTaken = "", [CallerMemberName] string callerMethod = "")
        {
            try
            {
                var session = HttpContext.Current?.Session;
                if (session != null)
                {
                    var userRoles = session["UserRoles"] as System.Collections.Generic.List<string>;
                    if (userRoles != null)
                    {
                        // ENHANCED: Always include granting role information for explicit audit trail
                        var grantingRole = Controllers.RolePermissions.GetRoleGrantingPermission(userRoles, actionType);
                        var compositeInfo = $"Granting Role: {grantingRole} | All User Roles: [{string.Join(", ", userRoles)}]";

                        // Add composite role information to the log message
                        additionalInfo = string.IsNullOrEmpty(additionalInfo) ? compositeInfo : $"{additionalInfo} | {compositeInfo}";

                        // Debug output for development
                        System.Diagnostics.Debug.WriteLine($"COMPOSITE_ROLE_LOG: Action '{actionType}' granted by role '{grantingRole}' from composite roles [{string.Join(", ", userRoles)}]");
                    }
                }

                // Log with action-specific role
                LogActionWithRole(actionType, userMessage, additionalInfo, type, menuID, userId, actionTaken, callerMethod);
            }
            catch (Exception ex)
            {
                // Fallback to regular logging if composite logging fails
                System.Diagnostics.Debug.WriteLine($"Error in composite role logging: {ex.Message}");
                LogTrackingEvent(null, userMessage, additionalInfo, type, menuID, userId, actionTaken, callerMethod);
            }
        }
    }
}