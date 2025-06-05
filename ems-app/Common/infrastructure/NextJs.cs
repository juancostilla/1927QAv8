using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;

namespace ems_app.Common.infrastructure
{
    /// <summary>
    /// Class to handle interactions between MAP 2.0 and MAP 3.0 Next.js pages.
    /// </summary>
    public class NextJs
    {
        /// <summary>
        /// Use Playwright browser library to add custom headers and load the Next.js page. 
        /// Next.js pages include several requests that are handled by the the browser, so a browser is needed to load the page properly
        /// as opposed to a web request. The headers can only be added server-side.
        /// </summary>
        /// <param name="url"></param>
        /// <returns>web page html string</returns>
        public static async Task<string> GetPage(string url)
        {
            using (var playwright = await Playwright.CreateAsync())
            {
                var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
                
                var page = await browser.NewPageAsync();

                page.Request += (_, request) => Console.WriteLine($"Request: {request.Url}");
                page.Response += (_, response) => Console.WriteLine($"Response: {response.Url} {response.Status}");

                // add custom headers used for authentication
                await page.SetExtraHTTPHeadersAsync(GetHeaders());

                await page.GotoAsync(url, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });

                var content = await page.ContentAsync();

                await browser.DisposeAsync();

                return content;
            }
        }

        private static List<KeyValuePair<string, string>> GetHeaders()
        {
            var headers = new List<KeyValuePair<string, string>>();

            var header = new KeyValuePair<string, string>("X-2.0-Session-Id", Security.CookieHelper.GetCookie("ASP.NET_SessionId").Value);
            headers.Add(header);
            
            header = new KeyValuePair<string, string>("X-2.0-Username", HttpContext.Current.Session["UserName"].ToString());
            headers.Add(header);

            return headers;
        }
    }
}