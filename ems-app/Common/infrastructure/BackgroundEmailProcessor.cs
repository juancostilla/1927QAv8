
using Hangfire;
using System;
using System.Threading.Tasks;

namespace ems_app.Common.infrastructure
{
    public class BackgroundEmailProcessor
    {
        /// <summary>
        /// *** MÉTODO SINCRÓNICO PARA HANGFIRE ***
        /// Hangfire requiere métodos síncronos, no async void
        /// </summary>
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
                throw;
            }
        }

        /// <summary>
        /// *** MÉTODO ASYNC INTERNO ***
        /// La lógica real se mantiene async
        /// </summary>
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
                // *** NO PROGRAMAR EL SIGUIENTE AQUÍ ***
                // El trabajo recurrente ya está configurado
            }
        }

        /// <summary>
        /// *** MÉTODO LEGACY MANTENIDO PARA COMPATIBILIDAD ***
        /// </summary>
        public static async Task ProcessPendingEmails()
        {
            await ProcessPendingEmailsAsync();
        }

        /// <summary>
        /// *** CONFIGURAR TRABAJO RECURRENTE - CORREGIDO ***
        /// </summary>
        public static void SetupRecurringEmailProcessing()
        {
            try
            {
                int.TryParse(GlobalUtil.ReadSetting("BackgroundEmailProcessorIntervalMinutes"), out int intervalMinutes);

                if (intervalMinutes > 0)
                {
                    string cronExpression = $"*/{intervalMinutes} * * * *"; 

                    RecurringJob.AddOrUpdate(
                        "email-processor",
                        () => ProcessPendingEmailsSync(),
                        cronExpression);

                    Logger.LogDebug($"BackgroundEmailProcessor: Recurring job setup with {intervalMinutes} minute interval");
                }
                else
                {
                    Logger.LogDebug("BackgroundEmailProcessor: Interval not configured for recurring job");
                }
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, "Error setting up recurring email processing");
            }
        }

        /// <summary>
        /// Procesa emails para un college específico (para Hangfire)
        /// </summary>
        [Queue("emails")]
        public static void ProcessEmailsForCollegeSync(int collegeId)
        {
            try
            {
                Logger.LogDebug($"BackgroundEmailProcessor: Processing emails for College ID: {collegeId}");

                var task = EmailProgram.ProcessEmailsForCollege(collegeId);
                var result = task.Wait(TimeSpan.FromMinutes(10)); 

                if (!result)
                {
                    Logger.LogDebug($"BackgroundEmailProcessor: TIMEOUT processing College ID: {collegeId}");
                    throw new TimeoutException($"Email processing timed out for College ID: {collegeId}");
                }

                Logger.LogDebug($"BackgroundEmailProcessor: Completed processing for College ID: {collegeId}");
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, $"Error processing emails for College ID: {collegeId}");
                throw;
            }
        }

        /// <summary>
        /// Fuerza el procesamiento inmediato de emails pendientes
        /// </summary>
        public static string ForceEmailProcessing()
        {
            try
            {
                Logger.LogDebug("BackgroundEmailProcessor: Forcing immediate email processing");

                // *** USAR MÉTODO SINCRÓNICO ***
                var jobId = BackgroundJob.Enqueue(() => ProcessPendingEmailsSync());

                Logger.LogDebug($"BackgroundEmailProcessor: Forced processing job queued with ID: {jobId}");

                return jobId;
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, "Error forcing email processing");
                throw;
            }
        }

        /// <summary>
        /// Configurar trabajo recurrente para el procesamiento de emails
        /// *** VERSIÓN ALTERNATIVA CON DIFERENTES INTERVALOS ***
        /// </summary>
        public static void SetupRecurringEmailProcessingAlternative()
        {
            try
            {
                int.TryParse(GlobalUtil.ReadSetting("BackgroundEmailProcessorIntervalMinutes"), out int intervalMinutes);

                if (intervalMinutes > 0)
                {
                    string cronExpression;

                    // *** CREAR EXPRESIÓN CRON BASADA EN EL INTERVALO ***
                    switch (intervalMinutes)
                    {
                        case 1:
                            cronExpression = "* * * * *"; // Cada minuto
                            break;
                        case 2:
                            cronExpression = "*/2 * * * *"; // Cada 2 minutos
                            break;
                        case 3:
                            cronExpression = "*/3 * * * *"; // Cada 3 minutos
                            break;
                        case 5:
                            cronExpression = "*/5 * * * *"; // Cada 5 minutos
                            break;
                        case 10:
                            cronExpression = "*/10 * * * *"; // Cada 10 minutos
                            break;
                        case 15:
                            cronExpression = "*/15 * * * *"; // Cada 15 minutos
                            break;
                        case 30:
                            cronExpression = "*/30 * * * *"; // Cada 30 minutos
                            break;
                        case 60:
                            cronExpression = "0 * * * *"; // Cada hora en punto
                            break;
                        default:
                            // Para intervalos no estándar, usar la fórmula general
                            if (intervalMinutes < 60)
                            {
                                cronExpression = $"*/{intervalMinutes} * * * *";
                            }
                            else
                            {
                                // Para intervalos mayores a 60 minutos, convertir a horas
                                int hours = intervalMinutes / 60;
                                cronExpression = $"0 */{hours} * * *";
                            }
                            break;
                    }

                    RecurringJob.AddOrUpdate(
                        "email-processor",
                        () => ProcessPendingEmailsSync(),
                        cronExpression);

                    Logger.LogDebug($"BackgroundEmailProcessor: Recurring job setup with cron '{cronExpression}' ({intervalMinutes} minute interval)");
                }
                else
                {
                    Logger.LogDebug("BackgroundEmailProcessor: Interval not configured for recurring job");
                }
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, "Error setting up recurring email processing (alternative)");
            }
        }

        /// <summary>
        /// Detiene el trabajo recurrente de procesamiento de emails
        /// </summary>
        public static void StopRecurringEmailProcessing()
        {
            try
            {
                RecurringJob.RemoveIfExists("email-processor");
                Logger.LogDebug("BackgroundEmailProcessor: Recurring job stopped");
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, "Error stopping recurring email processing");
            }
        }

        /// <summary>
        /// Verifica el estado del trabajo recurrente
        /// </summary>
        public static string GetRecurringJobStatus()
        {
            try
            {
                // Esta funcionalidad requiere acceso a Hangfire storage
                // Por simplicidad, retornamos estado básico
                int intervalMinutes = 0;
                int.TryParse(GlobalUtil.ReadSetting("BackgroundEmailProcessorIntervalMinutes"), out intervalMinutes);

                if (intervalMinutes > 0)
                {
                    return $"Recurring job configured for every {intervalMinutes} minutes";
                }
                else
                {
                    return "Recurring job not configured";
                }
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, "Error getting recurring job status");
                return "Error getting status";
            }
        }
    }
}