using component.common.model;
using component.helper.Interface;
using component.logger;

using Newtonsoft.Json;

using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace component.helper
{
    public class HttpClientHelper : IHttpClientHelper
    {
        private readonly string _mediaType = "application/json";

        private readonly ILogger _logger;
        private readonly IHttpClientFactory _clientFactory;
        private readonly AuthenticationDelegatingHandler _authenticationDelegatingHandler;
        public HttpClientHelper(ILogger logger, IHttpClientFactory clientFactory, AuthenticationDelegatingHandler authenticationDelegatingHandler)
        {
            _logger = logger;
            _clientFactory = clientFactory;
            _authenticationDelegatingHandler = authenticationDelegatingHandler;
        }
        public T Get<T>(string url)
        {
            using (var httpClient = _clientFactory.CreateClient("Common.HttpClient"))
            {
                using (var response = httpClient.GetAsync(url).Result)
                {
                    if ((int)response.StatusCode == (int)HttpStatusCode.OK)
                    {
                        if (typeof(T) == typeof(string))
                            return (T)(object)response.Content.ReadAsStringAsync().Result;
                        return JsonConvert.DeserializeObject<T>(response.Content.ReadAsStringAsync().Result);
                    }
                    _logger.LogError($"Http client request failed with status code : {response.StatusCode.ToString()} for url : {url}");
                }
            }
            return default;
        }
        public T Get<T>(string url, ref TokenResponseModel tokenResponse)
        {
            _authenticationDelegatingHandler.Token = tokenResponse;
            using (var httpClient = new HttpClient(_authenticationDelegatingHandler, false))
            {
                using (var response = httpClient.GetAsync(url).Result)
                {
                    if ((int)response.StatusCode == (int)HttpStatusCode.OK)
                    {
                        tokenResponse = _authenticationDelegatingHandler.Token;
                        if (typeof(T) == typeof(string))
                            return (T)(object)response.Content.ReadAsStringAsync().Result;
                        return JsonConvert.DeserializeObject<T>(response.Content.ReadAsStringAsync().Result);
                    }
                    _logger.LogError($"Http client request failed with status code : {response.StatusCode.ToString()} for url : {url}");
                }
            }
            return default;
        }
        public async Task<T> GetAsync<T>(string url, Dictionary<string, string> requestHeaderKeyValue = null)
        {
            using (var httpClient = _clientFactory.CreateClient("Common.HttpClient"))
            {
                if (requestHeaderKeyValue != null && requestHeaderKeyValue.Count > 0)
                {
                    foreach (var item in requestHeaderKeyValue)
                    {
                        httpClient.DefaultRequestHeaders.Add(item.Key, item.Value);
                    }
                }

                using (var response = httpClient.GetAsync(url).Result)
                {
                    if ((int)response.StatusCode == (int)HttpStatusCode.OK)
                    {
                        if (typeof(T) == typeof(string))
                            return (T)(object)response.Content.ReadAsStringAsync().Result;
                        return JsonConvert.DeserializeObject<T>(response.Content.ReadAsStringAsync().Result);
                    }
                    await _logger.LogError($"Http client request failed with status code : {response.StatusCode.ToString()} for url : {url}");
                }
            }
            return default;
        }
        public async Task<T> PostAsync<TU, T>(string url, TU model)
        {
            using (var httpClient = _clientFactory.CreateClient("Common.HttpClient"))
            {
                var serializedContent = JsonConvert.SerializeObject(model);
                var httpContent = new StringContent(serializedContent, Encoding.UTF8, _mediaType);
                using (var response = await httpClient.PostAsync(url, httpContent))
                {
                    if ((int)response.StatusCode == (int)HttpStatusCode.OK)
                    {
                        if (typeof(T) == typeof(string))
                            return (T)(object)response.Content.ReadAsStringAsync().Result;
                        return JsonConvert.DeserializeObject<T>(response.Content.ReadAsStringAsync().Result);
                    }
                    await _logger.LogError($"Http client request failed with status code : {response.StatusCode} for url : {url} with content : {httpContent}");
                }
            }
            return default;
        }
        public T Post<TU, T>(string url, TU model, ref TokenResponseModel tokenResponse)
        {
            _authenticationDelegatingHandler.Token = tokenResponse;
            using (var httpClient = new HttpClient(_authenticationDelegatingHandler, false))
            {
                var serializedContent = JsonConvert.SerializeObject(model);
                var httpContent = new StringContent(serializedContent, Encoding.UTF8, _mediaType);
                using (var response = Task.Run(async () => await httpClient.PostAsync(url, httpContent)).Result)
                {
                    if ((int)response.StatusCode == (int)HttpStatusCode.OK)
                    {
                        tokenResponse = _authenticationDelegatingHandler.Token;
                        if (typeof(T) == typeof(string))
                            return (T)(object)response.Content.ReadAsStringAsync().Result;
                        return JsonConvert.DeserializeObject<T>(response.Content.ReadAsStringAsync().Result);
                    }
                    _logger.LogError($"Http client request failed with status code : {response.StatusCode} for url : {url} with content : {httpContent}");
                }
            }
            return default;
        }
        public async Task<T> PutAsync<TU, T>(string url, TU model)
        {
            using (var httpClient = _clientFactory.CreateClient("Common.HttpClient"))
            {
                var serializedContent = JsonConvert.SerializeObject(model);
                var httpContent = new StringContent(serializedContent, Encoding.UTF8, _mediaType);
                using (var response = await httpClient.PutAsync(url, httpContent))
                {
                    if ((int)response.StatusCode == (int)HttpStatusCode.OK)
                    {
                        if (typeof(T) == typeof(string))
                            return (T)(object)response.Content.ReadAsStringAsync().Result;
                        return JsonConvert.DeserializeObject<T>(response.Content.ReadAsStringAsync().Result);
                    }
                    await _logger.LogError($"Http client request failed with status code : {response.StatusCode} for url : {url} with content : {httpContent}");
                }
            }
            return default;
        }
        public T Put<TU, T>(string url, TU model, ref TokenResponseModel tokenResponse)
        {
            _authenticationDelegatingHandler.Token = tokenResponse;
            using (var httpClient = new HttpClient(_authenticationDelegatingHandler, false))
            {
                var serializedContent = JsonConvert.SerializeObject(model);
                var httpContent = new StringContent(serializedContent, Encoding.UTF8, _mediaType);
                using (var response = Task.Run(async () => await httpClient.PutAsync(url, httpContent)).Result)
                {
                    if ((int)response.StatusCode == (int)HttpStatusCode.OK)
                    {
                        tokenResponse = _authenticationDelegatingHandler.Token;
                        if (typeof(T) == typeof(string))
                            return (T)(object)response.Content.ReadAsStringAsync().Result;
                        return JsonConvert.DeserializeObject<T>(response.Content.ReadAsStringAsync().Result);
                    }
                    _logger.LogError($"Http client request failed with status code : {response.StatusCode} for url : {url} with content : {httpContent}");
                }
            }
            return default;
        }
    }
}
