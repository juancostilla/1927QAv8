using ems_app.Controllers;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System;
using System.Net.Http;

public class TamperProofUrl
{

    public static string CreateTamperProofUrl(string url)
    {
        var secretKey = Setting.GetSetting("TamperProofUrlHashKey");
        if (string.IsNullOrEmpty(secretKey))
        {
            throw new NotImplementedException("Unable to create tamper proof URL - database setting is missing");
        }
        // combine url, secret key, and session id (for added security)
        var valueToHash = $"{string.Concat(url)}-{secretKey}-{HttpContext.Current.Session.SessionID}";
        var digest = GetDigest(valueToHash);
        char separator = url.Contains("?") ? '&' : '?';
        // url encode the digest
        var tamperProofUrl = $"{url}{separator}digest={HttpUtility.UrlEncode(digest)}";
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

        var queryString = HttpUtility.ParseQueryString(uri.Query);
        var inputDigest = queryString["digest"];
        // if the digest is missing, fail
        if (string.IsNullOrEmpty(inputDigest))
        {
            return false;
        }
        // remove digest and create another url that should match the original
        var digestSeparator = url.Substring(url.IndexOf("digest") - 1, 1);
        var textToRemove = $"{digestSeparator}digest={HttpUtility.UrlEncode(inputDigest)}";
        var urlWithoutDigest = url.Replace(textToRemove, "");
        var compareUrl = CreateTamperProofUrl(urlWithoutDigest);
        // if the urls don't match, fail
        if (url != compareUrl)
        {
            return false;
        }
        return true;
    }

    public static string GetBaseUrl()
    {
        // get the current url without the page name
        var request = HttpContext.Current.Request;
        var baseUrl = $"{request.Url.Scheme}://{request.Url.Authority}{request.Url.AbsolutePath.Substring(0, request.Url.AbsolutePath.LastIndexOf('/') + 1)}";
        return baseUrl;
    }

    private static string GetDigest(string valueToHash)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = Encoding.UTF8.GetBytes(valueToHash);
            byte[] hash = sha256.ComputeHash(bytes);
            string digest = Convert.ToBase64String(hash);
            return digest;
        }
    }
}