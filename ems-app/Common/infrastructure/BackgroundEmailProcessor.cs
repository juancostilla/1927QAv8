
using Hangfire;
using System;
using System.Threading.Tasks;

namespace ems_app.Common.infrastructure
{
    public class BackgroundEmailProcessor
    {

        public static void ProcessPendingEmailsSync()
        {
            try
            {
                Logger.LogDebug("BackgroundEmailProcessor: Starting synchronous email processing...");

                var task = ProcessPendingEmailsAsync();
                task.Wait();

                Logger.LogDebug("BackgroundEmailProcessor: Synchronous email processing completed");
            }
            catch (AggregateException aggEx)
            {
                foreach (var innerEx in aggEx.InnerExceptions)
                {
                    Logger.LogExceptionManual(innerEx, "Error in synchronous email processing (aggregate)");
                }
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, "Error in synchronous email processing");
            }
            finally
            {
                // schedule the next run based on the configured interval
                int.TryParse(GlobalUtil.ReadSetting("BackgroundEmailProcessorIntervalMinutes"), out int intervalMinutes);
                if (intervalMinutes > 0)
                {
                    BackgroundJob.Schedule(() => ProcessPendingEmailsSync(), TimeSpan.FromMinutes(intervalMinutes));
                }
            }
        }

        public static async Task ProcessPendingEmailsAsync()
        {
            try
            {
                Logger.LogDebug("BackgroundEmailProcessor: Starting async email processing...");


                int emailsProcessed = await EmailProgram.ProcessPendingEmailsBackground();
                //int emailsProcessed = 0;

                if (emailsProcessed > 0)
                {
                    Logger.LogDebug($"BackgroundEmailProcessor: Successfully processed {emailsProcessed} emails");
                }
                else if (emailsProcessed == 0)
                {
                    Logger.LogDebug("BackgroundEmailProcessor: No pending emails found to process");
                }
                else
                {
                    Logger.LogDebug("BackgroundEmailProcessor: Error occurred during email processing");
                }
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, "An exception occurred while processing pending emails (async)");
                throw;
            }
            finally
            {

            }
        }

        public static async Task ProcessPendingEmails()
        {
            await ProcessPendingEmailsAsync();
        }
    }
}