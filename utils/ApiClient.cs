namespace FrontMVC.Utils
{
    public class ApiClient : IApiClient
    {
        private readonly HttpClient _httpClient;

        public ApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<TResponse> GetAsync<TResponse>(string url)
        {
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<TResponse>();
            if (result == null)
            {
                throw new InvalidOperationException("hay problema en getasync");
            }
            return result;
        }

        public async Task<TResponse> PostAsync<TRequest, TResponse>(string url, TRequest data)
        {
            var response = await _httpClient.PostAsJsonAsync(url, data);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<TResponse>();
            if (result == null)
            {
                throw new InvalidOperationException("hay problema en postasync");
            }
            return result;
        }

        public async Task<TResponse> PutAsync<TRequest, TResponse>(string url, TRequest data)
        {
            var response = await _httpClient.PutAsJsonAsync(url, data);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<TResponse>();
            if (result == null)
            {
                throw new InvalidOperationException("hay problema en putasync");
            }
            return result;
        }

        public async Task<TResponse> DeleteAsync<TResponse>(string url)
        {
            var response = await _httpClient.DeleteAsync(url);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<TResponse>();
            if (result == null)
            {
                throw new InvalidOperationException("hay problema en deleteasync");
            }
            return result;
        }
    }
}