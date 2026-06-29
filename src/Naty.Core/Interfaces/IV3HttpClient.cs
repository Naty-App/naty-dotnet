using Naty.Core.Models.V3;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Interfaces
{
    public interface IV3HttpClient
    {
        Task<T> GetAsync<T>(string path, Dictionary<string, string> queryParams) where T : class;
        Task<PaginatedResult<T>> GetPagedAsync<T>(string path, Dictionary<string, string> queryParams) where T : class;
        Task<T> PostAsync<TBody, T>(string path, TBody body) where T : class;
        Task PostAsync<TBody>(string path, TBody body);
        Task<T> PutAsync<TBody, T>(string path, TBody body) where T : class;
        Task<T> PatchAsync<TBody, T>(string path, TBody body) where T : class;
        Task PatchAsync<TBody>(string path, TBody body);
        Task DeleteAsync(string path);
        Task<T> UploadAsync<T>(string path, IEnumerable<MediaUploadItem> items) where T : class;
    }
}
