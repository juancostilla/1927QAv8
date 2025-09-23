using ems_app.Controllers;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Net.Http;
using System.Web;

namespace ems_app.Common.infrastructure
{
    public class HttpClientFactoryProvider
    {
        private static IHttpClientFactory _httpClientFactory;
        private static string _mapApiUrl = null;

        public static IHttpClientFactory GetHttpClientFactory()
        {
            if (_httpClientFactory != null)
            {
                return _httpClientFactory;
            }

            var services = new ServiceCollection();
            ConfigureServices(services);

            var serviceProvider = services.BuildServiceProvider();
            _httpClientFactory = serviceProvider.GetService<IHttpClientFactory>();
            return _httpClientFactory;
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            if (_mapApiUrl == null)
            {
                _mapApiUrl = Setting.GetMapApiUrl();
            }

            // Register the HttpClientFactory
            services.AddHttpClient("MapApi", client =>
            {
                client.BaseAddress = new Uri(_mapApiUrl);
                client.Timeout = TimeSpan.FromSeconds(900);
                if (HttpContext.Current.Session != null)
                {
                    if (HttpContext.Current.Session["UserID"] != null)
                    {
                        client.DefaultRequestHeaders.Add("X-User-Id", HttpContext.Current.Session["UserID"].ToString());
                    }
                    if (HttpContext.Current.Session["CollegeID"] != null)
                    {
                        client.DefaultRequestHeaders.Add("X-College-Id", HttpContext.Current.Session["CollegeID"].ToString());
                    }
                }
            });
        }
    }
}