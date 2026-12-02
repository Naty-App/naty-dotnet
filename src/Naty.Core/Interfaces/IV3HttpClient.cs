using Naty.Core.Models.V3;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Interfaces
{
    public interface IV3HttpClient
    {
        Task<T> GetAsync<T>(string path, Dictionary<string, string> queryParams) where T : class;
        Task<TEnvelope> GetEnvelopeAsync<TEnvelope>(string path, Dictionary<string, string> queryParams) where TEnvelope : class;
        Task<PaginatedResult<T>> GetPagedAsync<T>(string path, Dictionary<string, string> queryParams) where T : class;
        Task<T> PostAsync<TBody, T>(string path, TBody body) where T : class;
        Task<T> PostAsync<TBody, T>(string path, TBody body, Dictionary<string, string> headers) where T : class;
        Task PostAsync<TBody>(string path, TBody body);
        Task<T> PutAsync<TBody, T>(string path, TBody body) where T : class;
        Task<T> PatchAsync<TBody, T>(string path, TBody body) where T : class;
        Task PatchAsync<TBody>(string path, TBody body);
        Task DeleteAsync(string path);
        Task<T> DeleteAsync<T>(string path) where T : class;
        Task<T> UploadAsync<T>(string path, IEnumerable<MediaUploadItem> items) where T : class;
        Task<T> UploadAsync<T>(string path, string fieldName, IEnumerable<MediaUploadItem> items) where T : class;

        // Endpoints that return the payload directly, without the standard { data } envelope.
        Task<T> GetRawAsync<T>(string path, Dictionary<string, string> queryParams) where T : class;
        Task<T> PostRawAsync<TBody, T>(string path, TBody body) where T : class;
        Task<T> PutRawAsync<TBody, T>(string path, TBody body) where T : class;
        Task<T> PatchRawAsync<TBody, T>(string path, TBody body) where T : class;
    }
}
