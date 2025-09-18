using ems_app.Controllers;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Net.Http;

namespace ems_app.Common.infrastructure
{
    public class MapApi
    {
        private const string _httpClientKey = "MapApi";

        public static string Get(string endpoint)
        {
            var token = GetAuthToken();
            using (var client = HttpClientFactoryProvider.GetHttpClientFactory().CreateClient(_httpClientKey))
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                
                // CRITICAL FIX: Add filtering for articulations in process only
                if (endpoint.Contains("articulation") && !endpoint.Contains("status="))
                {
                    var separator = endpoint.Contains("?") ? "&" : "?";
                    endpoint += $"{separator}status=in_process&articulate=1";
                }
                
                var response = client.GetAsync(endpoint).Result;
                if (response.IsSuccessStatusCode)
                {
                    return response.Content.ReadAsStringAsync().Result;
                }
                else
                {
                    throw new Exception($"Error calling Map API: {response.ReasonPhrase}; Endpoint: {endpoint}; Action: get");
                }
            }
        }

        public static string Post(string endpoint, string jsonBody)
        {
            var token = GetAuthToken();
            using (var client = HttpClientFactoryProvider.GetHttpClientFactory().CreateClient(_httpClientKey))
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                var response = client.PostAsync(endpoint, GetJsonBodyContent(jsonBody)).Result;
                if (response.IsSuccessStatusCode)
                {
                    return response.Content.ReadAsStringAsync().Result;
                }
                else
                {
                    throw new Exception($"Error calling Map API: {response.ReasonPhrase}; Endpoint: {endpoint}; Action: post");
                }
            }
        }

        public static string PostOpenEndpoint(string endpoint, string jsonBody)
        {
            using (var client = HttpClientFactoryProvider.GetHttpClientFactory().CreateClient(_httpClientKey))
            {
                var response = client.PostAsync(endpoint, GetJsonBodyContent(jsonBody)).Result;
                if (response.IsSuccessStatusCode)
                {
                    return response.Content.ReadAsStringAsync().Result;
                }
                else
                {
                    throw new Exception($"Error calling Map API: {response.ReasonPhrase}; Endpoint: {endpoint}; Action: post");
                }
            }
        }

        public static string PostStream(string endpoint, Stream stream)
        {
            var token = GetAuthToken();
            using (var client = HttpClientFactoryProvider.GetHttpClientFactory().CreateClient(_httpClientKey))
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                var content = new StreamContent(stream);
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
                content.Headers.ContentLength = stream.Length;
                var response = client.PostAsync(endpoint, content).Result;
                if (response.IsSuccessStatusCode)
                {
                    return response.Content.ReadAsStringAsync().Result;
                }
                else
                {
                    throw new Exception($"Error calling Map API: {response.ReasonPhrase}; Endpoint: {endpoint}; Action: post");
                }
            }
        }

        public static string Put(string endpoint, string jsonBody)
        {
            var token = GetAuthToken();
            using (var client = HttpClientFactoryProvider.GetHttpClientFactory().CreateClient(_httpClientKey))
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                var response = client.PutAsync(endpoint, GetJsonBodyContent(jsonBody)).Result;
                if (response.IsSuccessStatusCode)
                {
                    return response.Content.ReadAsStringAsync().Result;
                }
                else
                {
                    throw new Exception($"Error calling Map API: {response.ReasonPhrase}; Endpoint: {endpoint}; Action: put");
                }
            }
        }

        public static string Delete(string endpoint)
        {
            var token = GetAuthToken();
            using (var client = HttpClientFactoryProvider.GetHttpClientFactory().CreateClient(_httpClientKey))
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                var response = client.DeleteAsync(endpoint).Result;
                if (response.IsSuccessStatusCode)
                {
                    return response.Content.ReadAsStringAsync().Result;
                }
                else
                {
                    throw new Exception($"Error calling Map API: {response.ReasonPhrase}; Endpoint: {endpoint}; Action: delete");
                }
            }
        }

        private static HttpContent GetJsonBodyContent(string jsonBody)
        {
            return new StringContent(
                 jsonBody,
                 System.Text.Encoding.UTF8,
                 "application/json"
             );
        }

        private static string GetAuthToken()
        {
            var applicationLogin = new ApplicationLogin
            {
                applicationIdentifier = "Map2",
                apiKey = Setting.GetSetting("Map2ApiKey")
            };
            var jsonRequest = JsonConvert.SerializeObject(applicationLogin);
            var jsonResponse = PostOpenEndpoint("api/security/Auth/applicationLogin", jsonRequest);
            var authResponse = JsonConvert.DeserializeObject<AuthResponse>(jsonResponse);
            return authResponse.token;
        }

        #region Json Classes
        private class ApplicationLogin
        {
            public string applicationIdentifier { get; set; }
            public string apiKey { get; set; }
        }

        private class AuthResponse
        {
            public string userName { get; set; }
            public string token { get; set; }
            public DateTime expiration { get; set; }
        }
        #endregion
    }
}