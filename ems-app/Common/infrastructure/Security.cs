using ems_app.Controllers;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace ems_app.Common.infrastructure
{
    public class Security
    {
        public enum SameSiteMode
        {
            Strict,
            Lax,
            None
        }

        // Generates a cryptographically secure token that can be used for various purposes.
        // NOTE: the token is base64 encoded and may contain the characters '+', '/', and '=' which are not URL-safe.
        // UrlEncode the token if it will be used in a URL or cookie, or HttpEncode the token if it will be used in a web page.
        // The stored token should not be encoded. When the token is retrieved from the client, it should be automatically decoded.
        public static string GenerateSecureToken(int length = 32)
        {
            // Adjust the length as desired (32 bytes = 256 bits)
            byte[] tokenData = new byte[length];

            // Fill the byte array with cryptographically secure random bytes
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(tokenData);
            }

            // Convert the byte array to a base64 string to make it URL-safe
            string token = Convert.ToBase64String(tokenData);

            return token;
        }

        // Generates a cryptographically random number of the specified length
        public static string GenerateRandomNumber(int length = 6)
        {
            // Adjust the length as desired
            byte[] numberData = new byte[length];

            // Fill the byte array with cryptographically secure random bytes
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(numberData);
            }

            // Convert the byte array to a string of digits
            string number = string.Concat(numberData.Select(b => b % 10));

            return number;
        }

        public static string Encrypt(string clearText, string encryptionKey)
        {
            if (string.IsNullOrEmpty(clearText))
                return clearText;

            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            string encodedCipherText;
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(encryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    encodedCipherText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return encodedCipherText;
        }

        public static string Decrypt(string cipherText, string encryptionKey)
        {
            if (string.IsNullOrEmpty(cipherText))
            {
                Logger.LogException(null, "Decrypt: cipherText not provided", "", 2, 0, 0, null);
                return null;
            }

            if (string.IsNullOrEmpty(encryptionKey))
            {
                Logger.LogException(null, "Decrypt: encryptionKey key not provided", "", 2, 0, 0, null);
                return null;
            }

            // is this necessary?
            //cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes;

            try
            {
                cipherBytes = Convert.FromBase64String(cipherText);
            }
            catch (FormatException ex)
            {
                Logger.LogException(ex, "Decrypt: Invalid Base64 string", cipherText, 2, 0, 0, null);
                return null;
            }

            try
            {
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(encryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    encryptor.Padding = PaddingMode.PKCS7;

                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                            cs.FlushFinalBlock();
                        }
                        return Encoding.Unicode.GetString(ms.ToArray());
                    }
                }
            }
            catch (CryptographicException ex)
            {
                Logger.LogException(ex, "Decryption failed", $"CipherText: {cipherText}, Key Length: {encryptionKey.Length}", 2, 0, 0, null);
                return null;
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Unexpected error in Decrypt", $"CipherText: {cipherText}, Key Length: {encryptionKey.Length}", 2, 0, 0, null);
                return null;
            }
        }

        #region Http Client Helper Classes
        public static class IPAddressHelper
        {
            /// <summary>
            /// Gets the client IP address using various methods available in .NET Framework 4.7.2
            /// </summary>
            /// <param name="request">The current HttpRequest</param>
            /// <param name="checkProxyHeaders">Whether to check proxy headers (default: true)</param>
            /// <returns>Client IP address or "Unknown" if not found</returns>
            public static string GetClientIPAddress(bool checkProxyHeaders = true)
            {
                HttpRequest request = HttpContext.Current.Request;
                string ip = null;

                try
                {
                    // First check if we should look for proxy headers
                    if (checkProxyHeaders)
                    {
                        // Check for X-Forwarded-For header
                        ip = request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                        if (!string.IsNullOrWhiteSpace(ip))
                        {
                            // Get the first IP if multiple are present
                            ip = ip.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                  .FirstOrDefault()
                                  ?.Trim();

                            if (IsValidIPAddress(ip))
                                return ip;
                        }

                        // Check for X-Real-IP header
                        ip = request.ServerVariables["HTTP_X_REAL_IP"];
                        if (!string.IsNullOrWhiteSpace(ip) && IsValidIPAddress(ip))
                            return ip;
                    }

                    // Try REMOTE_ADDR server variable
                    ip = request.ServerVariables["REMOTE_ADDR"];
                    if (!string.IsNullOrWhiteSpace(ip) && IsValidIPAddress(ip))
                        return ip;

                    // Fallback to UserHostAddress
                    ip = request.UserHostAddress;
                    if (!string.IsNullOrWhiteSpace(ip) && IsValidIPAddress(ip))
                        return ip;

                    return "Unknown";
                }
                catch (Exception ex)
                {
                    // Log the exception if you have a logging framework
                    System.Diagnostics.Debug.WriteLine($"Error getting IP address: {ex.Message}");
                    return "Unknown";
                }
            }

            /// <summary>
            /// Validates if the provided string is a valid IP address
            /// </summary>
            private static bool IsValidIPAddress(string ipAddress)
            {
                if (string.IsNullOrWhiteSpace(ipAddress))
                    return false;

                // Remove IPv6 scope ID if present
                int scopeIndex = ipAddress.IndexOf('%');
                if (scopeIndex >= 0)
                {
                    ipAddress = ipAddress.Substring(0, scopeIndex);
                }

                // Try parsing as IP address
                return IPAddress.TryParse(ipAddress, out _);
            }
        }

        public static class UserAgentHelper
        {
            /// <summary>
            /// Gets the user agent string and provides helper methods to parse common information
            /// </summary>
            public class UserAgentInfo
            {
                private readonly string _userAgent;

                public UserAgentInfo(string userAgent)
                {
                    _userAgent = userAgent ?? string.Empty;
                }

                /// <summary>
                /// Gets the complete user agent string
                /// </summary>
                public string RawValue => _userAgent;

                /// <summary>
                /// Checks if the request is from a mobile device
                /// </summary>
                public bool IsMobile()
                {
                    string[] mobileKeywords = {
                "Mobile", "Android", "iPhone", "iPad", "Windows Phone",
                "webOS", "BlackBerry", "Opera Mini", "Opera Mobi"
            };

                    return mobileKeywords.Any(keyword =>
                        _userAgent.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                }

                /// <summary>
                /// Attempts to extract the browser name
                /// </summary>
                public string GetBrowser()
                {
                    if (string.IsNullOrEmpty(_userAgent))
                        return "Unknown";

                    if (_userAgent.Contains("Edge"))
                        return "Microsoft Edge (Legacy)";
                    if (_userAgent.Contains("Edg"))
                        return "Microsoft Edge (Chromium)";
                    if (_userAgent.Contains("Chrome"))
                        return "Google Chrome";
                    if (_userAgent.Contains("Firefox"))
                        return "Mozilla Firefox";
                    if (_userAgent.Contains("Safari") && !_userAgent.Contains("Chrome"))
                        return "Safari";
                    if (_userAgent.Contains("MSIE") || _userAgent.Contains("Trident"))
                        return "Internet Explorer";
                    if (_userAgent.Contains("Opera") || _userAgent.Contains("OPR"))
                        return "Opera";

                    return "Unknown";
                }

                /// <summary>
                /// Attempts to extract the operating system
                /// </summary>
                public string GetOS()
                {
                    if (string.IsNullOrEmpty(_userAgent))
                        return "Unknown";

                    if (_userAgent.Contains("Windows NT 10.0"))
                        return "Windows 10";
                    if (_userAgent.Contains("Windows NT 6.3"))
                        return "Windows 8.1";
                    if (_userAgent.Contains("Windows NT 6.2"))
                        return "Windows 8";
                    if (_userAgent.Contains("Windows NT 6.1"))
                        return "Windows 7";
                    if (_userAgent.Contains("Mac OS X"))
                        return "macOS";
                    if (_userAgent.Contains("Android"))
                        return "Android";
                    if (_userAgent.Contains("iPhone") || _userAgent.Contains("iPad"))
                        return "iOS";
                    if (_userAgent.Contains("Linux"))
                        return "Linux";

                    return "Unknown";
                }

                /// <summary>
                /// Attempts to extract the device type
                /// </summary>
                public string GetDeviceType()
                {
                    if (string.IsNullOrEmpty(_userAgent))
                        return "Unknown";

                    if (_userAgent.Contains("iPad"))
                        return "Tablet";
                    if (_userAgent.Contains("iPhone"))
                        return "Mobile";
                    if (_userAgent.Contains("Android"))
                    {
                        return _userAgent.Contains("Mobile") ? "Mobile" : "Tablet";
                    }
                    if (IsMobile())
                        return "Mobile";

                    return "Desktop";
                }
            }

            /// <summary>
            /// Gets the UserAgentInfo for the current request
            /// </summary>
            public static UserAgentInfo GetUserAgent()
            {
                HttpRequest request = HttpContext.Current.Request;
                try
                {
                    string userAgent = request.UserAgent ?? request.Headers["User-Agent"];
                    return new UserAgentInfo(userAgent);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error getting user agent: {ex.Message}");
                    return new UserAgentInfo(null);
                }
            }
        }

        public static class CookieHelper
        {
            /// <summary>
            /// Creates or updates a cookie with the specified settings
            /// </summary>
            public static void SetCookie(
                string name,
                string value,
                DateTime? expires = null,
                bool httpOnly = true,
                bool secure = true,
                string domain = null,
                string path = "/",
                SameSiteMode sameSite = SameSiteMode.Lax)
            {
                try
                {
                    var cookie = new HttpCookie(name, value)
                    {
                        HttpOnly = httpOnly,     // Prevents JavaScript access to cookie
                        Secure = secure,         // Requires HTTPS
                        Path = path             // Cookie path
                    };

                    // Set expiration if provided
                    if (expires.HasValue)
                    {
                        cookie.Expires = expires.Value;
                    }

                    // Set domain if provided (e.g., ".example.com" for sharing with subdomains)
                    if (!string.IsNullOrEmpty(domain))
                    {
                        cookie.Domain = domain;
                    }

                    // Set SameSite attribute
                    switch (sameSite)
                    {
                        case SameSiteMode.Strict:
                            cookie.Path += "; SameSite=Strict";
                            break;
                        case SameSiteMode.Lax:
                            cookie.Path += "; SameSite=Lax";
                            break;
                        case SameSiteMode.None:
                            cookie.Path += "; SameSite=None";
                            break;
                    }

                    HttpContext.Current.Response.Cookies.Add(cookie);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error setting cookie: {ex.Message}");
                    throw;
                }
            }

            /// <summary>
            /// Gets the value of a cookie by name
            /// </summary>
            public static HttpCookie GetCookie(string name)
            {
                try
                {
                    HttpCookie cookie = HttpContext.Current.Request.Cookies[name];
                    return cookie;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error getting cookie: {ex.Message}");
                    return null;
                }
            }

            /// <summary>
            /// Deletes a cookie by name
            /// </summary>
            public static void DeleteCookie(string name, string domain = null, string path = "/")
            {
                try
                {
                    var cookie = new HttpCookie(name)
                    {
                        Expires = DateTime.Now.AddDays(-1),
                        Path = path
                    };

                    if (!string.IsNullOrEmpty(domain))
                    {
                        cookie.Domain = domain;
                    }

                    HttpContext.Current.Response.Cookies.Add(cookie);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error deleting cookie: {ex.Message}");
                    throw;
                }
            }

            /// <summary>
            /// Checks if a cookie exists
            /// </summary>
            public static bool CookieExists(string name)
            {
                return HttpContext.Current.Request.Cookies[name] != null;
            }

            public enum SameSiteMode
            {
                Strict,
                Lax,
                None
            }
        }
    }
    #endregion
}
