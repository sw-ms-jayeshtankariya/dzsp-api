using component.common.model;

using System.Collections.Generic;
using System.Threading.Tasks;

namespace component.helper.Interface
{
    public interface IHttpClientHelper
    {
        T Get<T>(string url);
        T Get<T>(string url, ref TokenResponseModel tokenResponse);
        Task<T> GetAsync<T>(string url, Dictionary<string, string> requestHeaderKeyValue = null);
        Task<T> PostAsync<TU, T>(string url, TU model);
        T Post<TU, T>(string url, TU model, ref TokenResponseModel tokenResponse);
        Task<T> PutAsync<TU, T>(string url, TU model);
        T Put<TU, T>(string url, TU model, ref TokenResponseModel tokenResponse);
    }
}
