using log4net;
using System;
using System.Runtime.CompilerServices;
using System.Web;

namespace ems_app.Common.infrastructure
{
    public static class Logger
    {
        private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public static void LogException(Exception exception, string userMessage, string additionalInfo, [CallerMemberName] string callerMethod = "")
        {
            string callerUrl = HttpContext.Current.Request.Url.PathAndQuery;
            string message = string.Format("Page: {0}; Method: {1}; User Message: {2}; Additional Info: {3}", callerUrl, callerMethod, userMessage, additionalInfo);
            _log.Error(message, exception);
        }

        public static void LogException(Exception exception, [CallerMemberName] string callerMethod = "")
        {
            string callerUrl = HttpContext.Current.Request.Url.PathAndQuery;
            string message = string.Format("Page: {0}; Method: {1}", callerUrl, callerMethod);
            _log.Error(message, exception);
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
            var message = "To ask our support team about this error, please provide the following tracking ID: " + trackingId.ToString();
            return message;
        }
    }
}