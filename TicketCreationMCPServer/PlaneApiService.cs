using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace TicketCreationMCPServer
{
    public class PlaneApiService
    {
        private readonly IHttpClientFactory _httpclientfactory;
        private readonly string _baseUrl;
        private readonly string _workspace;
        private readonly string _apikey;
        private readonly string _projectId;

        public PlaneApiService(IHttpClientFactory httpclientfactory, string baseUrl, string workspace, string apikey, string projectId)
        {
            _httpclientfactory = httpclientfactory;
            _baseUrl = baseUrl;
            _workspace = workspace;
            _apikey = apikey;
            _projectId = projectId;
        }

        public async Task<string> GetProjectStatesAsync()
        {
            var httpClient = _httpclientfactory.CreateClient();
            httpClient.DefaultRequestHeaders.Add("X-API-Key", _apikey);
            string url = $"{_baseUrl}api/v1/workspaces/{_workspace}/projects/{_projectId}/states/";

            var response = await httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return content;
            }
            else
            {
                throw new Exception($"Failed to get project states. Status code: {response.StatusCode}, Reason: {response.ReasonPhrase}");
            }
        }

        public async Task<string> CreateTicketAsync(string title, string description, string stateId)
        {
            var httpClient = _httpclientfactory.CreateClient();
            httpClient.DefaultRequestHeaders.Add("X-API-Key", _apikey);
            string url = $"{_baseUrl}api/v1/workspaces/{_workspace}/projects/{_projectId}/work-items/";
            var payload = new
            {
                name = title,
                description = description,
                state = stateId
            };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                return responseContent;
            }
            else
            {
                throw new Exception($"Failed to create ticket. Status code: {response.StatusCode}, Reason: {response.ReasonPhrase}");
            }
        }
    }
}
