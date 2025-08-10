using System;
using System.Net.Http;

namespace ems_app.Common.infrastructure
{
    public class MapApi
    {
        private const string _httpClientKey = "MapApi";

        public static string Get(string endpoint)
        {
            using (var client = HttpClientFactoryProvider.GetHttpClientFactory().CreateClient(_httpClientKey))
            {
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
            using (var client = HttpClientFactoryProvider.GetHttpClientFactory().CreateClient(_httpClientKey))
            {
                var response = client.PostAsync(endpoint, GetBodyContent(jsonBody)).Result;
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
            using (var client = HttpClientFactoryProvider.GetHttpClientFactory().CreateClient(_httpClientKey))
            {
                var response = client.PutAsync(endpoint, GetBodyContent(jsonBody)).Result;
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
            using (var client = HttpClientFactoryProvider.GetHttpClientFactory().CreateClient(_httpClientKey))
            {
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

        private static HttpContent GetBodyContent(string jsonBody)
        {
            return new StringContent(
                 jsonBody,
                 System.Text.Encoding.UTF8,
                 "application/json"
             );
        }
    }
}