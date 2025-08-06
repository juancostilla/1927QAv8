using ems_app.Common.infrastructure;
using Hangfire;
using Hangfire.SqlServer;
using Hangfire.Logging;
using System;
using System.IO;
using System.Web;
using System.Web.Routing;
using System.Configuration;

namespace ems_app
{
    public class Global : System.Web.HttpApplication
    {
        private static BackgroundJobServer _hangfireServer;

        protected void Application_Start(object sender, EventArgs e)
        {
            Telerik.Reporting.Services.WebApi.ReportsControllerConfiguration.RegisterRoutes(System.Web.Http.GlobalConfiguration.Configuration);
            
            var configFile = new FileInfo(HttpContext.Current.Server.MapPath("~/log4net.config"));
            log4net.Config.XmlConfigurator.Configure(configFile);

            RegisterRoutes(RouteTable.Routes);

            //// configure hangfire for background email processing - will only run if the interval is set in the web.config
            //int.TryParse(GlobalUtil.ReadSetting("BackgroundEmailProcessorIntervalMinutes"), out int intervalMinutes);

            //if (intervalMinutes > 0)
            //{
            //    GlobalConfiguration.Configuration.UseInMemoryStorage();
            //    var server = new BackgroundJobServer();
            //    BackgroundJob.Enqueue(() => BackgroundEmailProcessor.ProcessPendingEmails());
            //}

            ConfigureHangfire();
        }
        private void ConfigureHangfire()
        {
            try
            {
                GlobalConfiguration.Configuration.UseLogProvider(new SilentLogProvider());

                string hangfireConnectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;

                if (string.IsNullOrEmpty(hangfireConnectionString))
                {
                    Logger.LogDebug("ERROR: No se encontró connection string para Hangfire");
                    return;
                }

                GlobalConfiguration.Configuration
                    .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                    .UseSimpleAssemblyNameTypeSerializer()
                    .UseRecommendedSerializerSettings()
                    .UseSqlServerStorage(hangfireConnectionString, new SqlServerStorageOptions
                    {
                        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                        QueuePollInterval = TimeSpan.Zero,
                        UseRecommendedIsolationLevel = true,
                        DisableGlobalLocks = true,

                        PrepareSchemaIfNecessary = true,    
                        EnableHeavyMigrations = true,       
                        SchemaName = "HangFire",

                        //JobExpirationCheckInterval = TimeSpan.FromHours(1),
                        //CountersAggregateInterval = TimeSpan.FromMinutes(5),
                        //DashboardJobListLimit = 1000
                        JobExpirationCheckInterval = TimeSpan.FromHours(6),        
                        CountersAggregateInterval = TimeSpan.FromMinutes(30),      
                        DeleteExpiredBatchSize = 100,                              
                    });

                try
                {
                    using (var connection = JobStorage.Current.GetConnection())
                    {
                        Logger.LogDebug("Hangfire storage initialized successfully");
                    }
                }
                catch (Exception storageEx)
                {
                    Logger.LogExceptionManual(storageEx, "Error starting Hangfire storage - tables might not exist.");
                    throw;
                }


                int.TryParse(GlobalUtil.ReadSetting("BackgroundEmailProcessorIntervalMinutes"), out int intervalMinutes);


                bool enableServer = true; 
                string enableServerSetting = GlobalUtil.ReadSetting("EnableHangfireServer");
                if (!string.IsNullOrEmpty(enableServerSetting))
                {
                    bool.TryParse(enableServerSetting, out enableServer);
                }

                if (enableServer)
                {
                    var options = new BackgroundJobServerOptions
                    {
                        Queues = new[] { "emails", "notifications", "default" },
                        WorkerCount = Math.Max(Environment.ProcessorCount, 2),
                        StopTimeout = TimeSpan.FromMinutes(1),
                        ShutdownTimeout = TimeSpan.FromMinutes(2),
                        
                        HeartbeatInterval = TimeSpan.FromMinutes(1),               
                        ServerCheckInterval = TimeSpan.FromMinutes(10),            
                        SchedulePollingInterval = TimeSpan.FromSeconds(30)         
                    };

                    _hangfireServer = new BackgroundJobServer(options);
                    RecurringJob.RemoveIfExists("email-processor");


                    if (intervalMinutes > 0)
                    {
                        BackgroundEmailProcessor.SetupRecurringEmailProcessing();
                        Logger.LogDebug($"Hangfire server started with {intervalMinutes} minute email processing interval");
                    }
                    else
                    {
                        BackgroundJob.Enqueue(() => BackgroundEmailProcessor.ProcessPendingEmailsSync());
                        Logger.LogDebug("Hangfire server started with one-time email processing job");
                    }
                }
                else
                {
                    Logger.LogDebug("Hangfire server disabled in configuration");
                }
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, "Error configuring Hangfire");
            }
        }

        //private void ConfigureHangfire()
        //{
        //    try
        //    {
        //        string hangfireConnectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;

        //        GlobalConfiguration.Configuration
        //            .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
        //            .UseSimpleAssemblyNameTypeSerializer()
        //            .UseRecommendedSerializerSettings()
        //            .UseSqlServerStorage(hangfireConnectionString, new SqlServerStorageOptions
        //            {
        //                CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
        //                SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
        //                QueuePollInterval = TimeSpan.Zero,
        //                UseRecommendedIsolationLevel = true,
        //                DisableGlobalLocks = true,
        //                PrepareSchemaIfNecessary = true 
        //            });

        //        int.TryParse(GlobalUtil.ReadSetting("BackgroundEmailProcessorIntervalMinutes"), out int intervalMinutes);
        //        //bool enableHangfireServer = bool.Parse(GlobalUtil.ReadSetting("EnableHangfireServer") ?? "true");
        //        bool enableHangfireServer = bool.TryParse(GlobalUtil.ReadSetting("EnableHangfireServer"), out bool result_) ? result_ : true;

        //        if (enableHangfireServer)
        //        {

        //            var options = new BackgroundJobServerOptions
        //            {
        //                Queues = new[] { "emails", "notifications", "default" },
        //                WorkerCount = Environment.ProcessorCount * 2,
        //                StopTimeout = TimeSpan.FromMinutes(1),
        //                ShutdownTimeout = TimeSpan.FromMinutes(2)
        //            };

        //            //var server = new BackgroundJobServer(options);
        //            _hangfireServer = new BackgroundJobServer(options);


        //            if (intervalMinutes > 0)
        //            {
        //                BackgroundEmailProcessor.SetupRecurringEmailProcessing();
        //                Logger.LogDebug($"Hangfire server started with {intervalMinutes} minute email processing interval");
        //            }
        //            else
        //            {
        //                BackgroundJob.Enqueue(() => BackgroundEmailProcessor.ProcessPendingEmails());
        //                Logger.LogDebug("Hangfire server started with one-time email processing job");
        //            }
        //        }
        //        else
        //        {
        //            Logger.LogDebug("Hangfire server disabled in configuration");
        //        }

        //        bool enableDashboard = bool.TryParse(GlobalUtil.ReadSetting("EnableHangfireDashboard"), out bool result) ? result : false;

        //        if (enableDashboard)
        //        {
        //            Logger.LogDebug("Hangfire dashboard enabled at /hangfire");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogExceptionManual(ex, "Error configuring Hangfire");
        //    }
        //}

        protected void Session_Start(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                string currentUrlAbsPath = HttpContext.Current.Request.Url.AbsolutePath;
                string currentUrlAbsUri = HttpContext.Current.Request.Url.AbsoluteUri;

                if (currentUrlAbsPath.EndsWith("EmailAccess_o.aspx", StringComparison.OrdinalIgnoreCase))
                {
                    Response.Redirect(currentUrlAbsUri);
                }
                else
                {
                    Response.Redirect("/modules/security/Login.aspx");
                }


                //Redirect to Login Page if Session is null & Expires     
                //Response.Redirect("/modules/security/Login.aspx");
                //Response.Redirect("/Down.htm");  //04 / 24 / 23
            }

        }

        private void RegisterRoutes(RouteCollection routes)
        {
            routes.MapPageRoute(
                "activate",                                
                "activate/{token}",            
                "~/modules/security/TokenVerify.aspx"
            );

            bool enableDashboard = bool.TryParse(GlobalUtil.ReadSetting("EnableHangfireDashboard"), out bool result) ? result : false;

            if (enableDashboard)
            {
                routes.MapPageRoute(
                    "hangfire-dashboard",
                    "hangfire/{*catchall}",
                    "~/hangfire/hangfire.axd"
                );
            }
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            string path = HttpContext.Current.Request.Path.ToLower();
            if (path.StartsWith("/hangfire"))
            {
                bool enableDashboard = bool.Parse(GlobalUtil.ReadSetting("EnableHangfireDashboard") ?? "false");
                if (!enableDashboard)
                {
                    HttpContext.Current.Response.StatusCode = 404;
                    HttpContext.Current.Response.End();
                }
            }
        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {
            Exception ex = Server.GetLastError();
            if (ex is HttpUnhandledException)
            {
                Logger.LogException_Page(ex, "the MAP application.", Logger.GetStandardErrorMessageEnding(), Response, 1, 0, Convert.ToInt32(Session["UserID"]), null);
            }

        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {
            try
            {
                if (_hangfireServer != null)
                {
                    Logger.LogDebug("Disposing Hangfire server...");
                    _hangfireServer.Dispose();
                    _hangfireServer = null;
                }

                Application["EmailTimer"] = null; // Clear the timer reference to allow it to be garbage collected

                Logger.LogDebug("Application ended - Hangfire resources cleaned up");
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, "Error during application shutdown");
            }
            
        }

        public class SilentLogProvider : ILogProvider
        {
            public ILog GetLogger(string name)
            {
                return new SilentLog();
            }

            public IDisposable OpenNestedContext(string message)
            {
                return new EmptyDisposable();
            }

            public IDisposable OpenMappedContext(string key, object value, bool destructure = false)
            {
                return new EmptyDisposable();
            }
        }

        public class SilentLog : ILog
        {
            public bool Log(LogLevel logLevel, Func<string> messageFunc, Exception exception = null)
            {
                return false;
            }

            public bool Log<TState>(LogLevel logLevel, TState state, Exception exception, Func<TState, Exception, string> formatter)
            {
                return false;
            }
        }

        public class EmptyDisposable : IDisposable
        {
            public void Dispose()
            {
                // no action
            }
        }
    }
}