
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
                throw;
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


        //public static void SetupRecurringEmailProcessing()
        //{
        //    try
        //    {
        //        int.TryParse(GlobalUtil.ReadSetting("BackgroundEmailProcessorIntervalMinutes"), out int intervalMinutes);

        //        if (intervalMinutes > 0)
        //        {
        //            string cronExpression = $"*/{intervalMinutes} * * * *"; 

        //            RecurringJob.AddOrUpdate(
        //                "email-processor",
        //                () => ProcessPendingEmailsSync(),
        //                cronExpression);

        //            Logger.LogDebug($"BackgroundEmailProcessor: Recurring job setup with {intervalMinutes} minute interval");
        //        }
        //        else
        //        {
        //            Logger.LogDebug("BackgroundEmailProcessor: Interval not configured for recurring job");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogExceptionManual(ex, "Error setting up recurring email processing");
        //    }
        //}

        //[Queue("emails")]
        //public static void ProcessEmailsForCollegeSync(int collegeId)
        //{
        //    try
        //    {
        //        Logger.LogDebug($"BackgroundEmailProcessor: Processing emails for College ID: {collegeId}");

        //        var task = EmailProgram.ProcessEmailsForCollege(collegeId);
        //        var result = task.Wait(TimeSpan.FromMinutes(10)); 

        //        if (!result)
        //        {
        //            Logger.LogDebug($"BackgroundEmailProcessor: TIMEOUT processing College ID: {collegeId}");
        //            throw new TimeoutException($"Email processing timed out for College ID: {collegeId}");
        //        }

        //        Logger.LogDebug($"BackgroundEmailProcessor: Completed processing for College ID: {collegeId}");
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogExceptionManual(ex, $"Error processing emails for College ID: {collegeId}");
        //        throw;
        //    }
        //}


        //public static string ForceEmailProcessing()
        //{
        //    try
        //    {
        //        Logger.LogDebug("BackgroundEmailProcessor: Forcing immediate email processing");

        //        var jobId = BackgroundJob.Enqueue(() => ProcessPendingEmailsSync());

        //        Logger.LogDebug($"BackgroundEmailProcessor: Forced processing job queued with ID: {jobId}");

        //        return jobId;
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogExceptionManual(ex, "Error forcing email processing");
        //        throw;
        //    }
        //}


        //public static void SetupRecurringEmailProcessingAlternative()
        //{
        //    try
        //    {
        //        int.TryParse(GlobalUtil.ReadSetting("BackgroundEmailProcessorIntervalMinutes"), out int intervalMinutes);

        //        if (intervalMinutes > 0)
        //        {
        //            string cronExpression;

        //            switch (intervalMinutes)
        //            {
        //                case 1:
        //                    cronExpression = "* * * * *"; 
        //                    break;
        //                case 2:
        //                    cronExpression = "*/2 * * * *"; 
        //                    break;
        //                case 3:
        //                    cronExpression = "*/3 * * * *"; 
        //                    break;
        //                case 5:
        //                    cronExpression = "*/5 * * * *"; 
        //                    break;
        //                case 10:
        //                    cronExpression = "*/10 * * * *"; 
        //                    break;
        //                case 15:
        //                    cronExpression = "*/15 * * * *"; 
        //                    break;
        //                case 30:
        //                    cronExpression = "*/30 * * * *"; 
        //                    break;
        //                case 60:
        //                    cronExpression = "0 * * * *"; 
        //                    break;
        //                default:
        //                    if (intervalMinutes < 60)
        //                    {
        //                        cronExpression = $"*/{intervalMinutes} * * * *";
        //                    }
        //                    else
        //                    {
        //                        int hours = intervalMinutes / 60;
        //                        cronExpression = $"0 */{hours} * * *";
        //                    }
        //                    break;
        //            }

        //            RecurringJob.AddOrUpdate(
        //                "email-processor",
        //                () => ProcessPendingEmailsSync(),
        //                cronExpression);

        //            Logger.LogDebug($"BackgroundEmailProcessor: Recurring job setup with cron '{cronExpression}' ({intervalMinutes} minute interval)");
        //        }
        //        else
        //        {
        //            Logger.LogDebug("BackgroundEmailProcessor: Interval not configured for recurring job");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogExceptionManual(ex, "Error setting up recurring email processing (alternative)");
        //    }
        //}

        //public static void StopRecurringEmailProcessing()
        //{
        //    try
        //    {
        //        RecurringJob.RemoveIfExists("email-processor");
        //        Logger.LogDebug("BackgroundEmailProcessor: Recurring job stopped");
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogExceptionManual(ex, "Error stopping recurring email processing");
        //    }
        //}


        //public static string GetRecurringJobStatus()
        //{
        //    try
        //    {

        //        int intervalMinutes = 0;
        //        int.TryParse(GlobalUtil.ReadSetting("BackgroundEmailProcessorIntervalMinutes"), out intervalMinutes);

        //        if (intervalMinutes > 0)
        //        {
        //            return $"Recurring job configured for every {intervalMinutes} minutes";
        //        }
        //        else
        //        {
        //            return "Recurring job not configured";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogExceptionManual(ex, "Error getting recurring job status");
        //        return "Error getting status";
        //    }
        //}
    }
}