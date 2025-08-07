using ems_app.Common.infrastructure;
using Hangfire;
using System;
using System.IO;
using System.Web;
using System.Web.Routing;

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

            // configure hangfire for background email processing - will only run if the interval is set in the web.config
            int.TryParse(GlobalUtil.ReadSetting("BackgroundEmailProcessorIntervalMinutes"), out int intervalMinutes);

            if (intervalMinutes > 0)
            {
                GlobalConfiguration.Configuration.UseInMemoryStorage();
                var server = new BackgroundJobServer();
                BackgroundJob.Enqueue(() => BackgroundEmailProcessor.ProcessPendingEmailsSync());
            }

        }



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

 
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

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
                Application["EmailTimer"] = null; // Clear the timer reference to allow it to be garbage collected     
        }
    }
}