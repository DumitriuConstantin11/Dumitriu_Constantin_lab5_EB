using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Dumitriu_Constantin_EB_lab5.Models;
namespace Dumitriu_Constantin_EB_lab5.Services
{
    public class RiskPredictionService : IRiskPredictionService
    {
        private readonly HttpClient _httpClient;
        public RiskPredictionService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<string> PredictRiskAsync(RiskInput input)
        {
            //POST catre /predict 
            var response = await _httpClient.PostAsJsonAsync("/predict", input);
            response.EnsureSuccessStatusCode();
            //Structura exacta depinde de API 
            // de obicei, model builder genereaza json
            var result = await response.Content.ReadFromJsonAsync<RiskApiResponse>();
            return result?.PredictedLabel;
        }
        private class RiskApiResponse
        {
            public string PredictedLabel { get; set; }
        }
    }
}
