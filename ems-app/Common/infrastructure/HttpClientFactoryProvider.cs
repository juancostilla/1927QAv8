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
            // Register the HttpClientFactory
            services.AddHttpClient("MapApi", client =>
            {
                client.BaseAddress = new Uri(Setting.GetMapApiUrl());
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