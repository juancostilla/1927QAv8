using ems_app.Controllers;
using System;
using System.Net.Http;
using System.Web;

namespace ems_app.Common.infrastructure
{
    public class TamperProofUrl
    {
        public static string CreateTamperProofUrl(string url)
        {
            // TODO: create a script to insert a record into the Setting table with name 'SecureUrlHashKey' that will be the secret key using in the hash. It should be a random string of a good length.
            var secretKey = Setting.GetSetting("TamperProofUrlHashKey");
            if (string.IsNullOrEmpty(secretKey))
            {
                throw new NotImplementedException("Unable to create tamper proof URL - database setting is missing");
            }
            // combine url, secret key, and session id (for added security)
            var valueToHash = $"{string.Concat(url)}-{secretKey}-{HttpContext.Current.Session.SessionID}";
            var digest = GetDigest(valueToHash);
            char separator = url.Contains("?") ? '&' : '?';
            var tamperProofUrl = $"{url}{separator}digest={digest}";
            return tamperProofUrl;
        }

        public static bool UrlIsValid(string url)
        {
            Uri uri;
            try
            {
                uri = new Uri(url);
            }
            catch (Exception)
            {
                // if the url was invalid, fail
                return false;
            }
            
            var queryString = uri.ParseQueryString();
            var inputDigest = queryString["digest"];
            // if the digest is missing, fail
            if (string.IsNullOrEmpty("digest"))
            {
                return false;
            }
            // remove digest and create another url that should match the original
            var digestSeparator = url.Substring(url.IndexOf("digest") - 1, 1);
            var textToRemove = $"{digestSeparator}digest={inputDigest}";
            var urlWithoutDigest = url.Replace(textToRemove, "");
            var compareUrl = CreateTamperProofUrl(urlWithoutDigest);
            // if the urls don't match, fail
            if (url != compareUrl)
            {
                return false;
            }
            return true;
        }

        // TODO: create hash digest of valueToHash, return as base-64 encoded string
        private static string GetDigest(string valueToHash)
        {
            return "TEST";
        }
    }
}