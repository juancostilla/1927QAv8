using Hangfire;
using System;

namespace ems_app.Common.infrastructure
{
    public class BackgroundEmailProcessor
    {
        public static void ProcessPendingEmails()
        {
            try
            {
                // TODO:
                // get messages to process
                // loop through each message and send the email

                // TEST - remove once implementation is complete
                Logger.LogDebug("BackgroundEmailProcessor: Processing pending emails...");

                // TODO: determine the interval that this needs to run and change in web.config.  It can probably be set to run once an hour or so.
            }
            catch (Exception ex)
            {
                // must use this method to log exception since session context is not available for background processes
                Logger.LogExceptionManual(ex, "An exception occurred while processing pending emails (background process)");
                throw;
            }
            finally
            {
                // schedule the next run based on the configured interval
                int.TryParse(GlobalUtil.ReadSetting("BackgroundEmailProcessorIntervalMinutes"), out int intervalMinutes);
                if (intervalMinutes > 0)
                {
                    BackgroundJob.Schedule(() => ProcessPendingEmails(), TimeSpan.FromMinutes(intervalMinutes));
                }
            }
        }
    }
}