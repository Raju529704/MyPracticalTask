using MyPracticalTask.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text.RegularExpressions;

namespace MyPracticalTask.Service
{
    public class BetBuilderService
    {
        private readonly HttpClient _client;
        private readonly IConfiguration _configuration;

        public BetBuilderService(HttpClient client, IConfiguration configuration)
        {
            _client = client;
            _configuration = configuration;
        }

        public async Task<List<MatchModel>> GetFixturesAsync()
        {
            var response = await _client.GetStringAsync(_configuration["BetBuilderAPI:FixturesApi"]);
            return JsonConvert.DeserializeObject<List<MatchModel>>(response);
        }

        public async Task<BetModel> GetBetBuilderBetsAsync(int matchId, int marketId, int legId)
        {
            var url = $"{_configuration["BetBuilderAPI:BetBuilderBetsApi"]}&matchId={matchId}&marketId={marketId}&legs={legId}&language=en";

            var response = await _client.GetStringAsync(url);

            var betModel = JsonConvert.DeserializeObject<BetModel>(response);

            return betModel;
        }

        public async Task<List<MarketModel>> GetMarketsAsync()
        {
            var response = await _client.GetStringAsync(_configuration["BetBuilderAPI:MarketsApi"]);
            return JsonConvert.DeserializeObject<List<MarketModel>>(response);
        }

        public async Task<List<LegModel>> GetSelectionsAsync()
        {
            var response = await _client.GetStringAsync(_configuration["BetBuilderAPI:SelectionsApi"]);
            return JsonConvert.DeserializeObject<List<LegModel>>(response);
        }

        public async Task<MatchModel> GetMatchDetailsAsync(int matchId)
        {
            var url = $"{_configuration["BetBuilderAPI:FixturesApi"]}&matchId={matchId}";
            var response = await _client.GetStringAsync(url);
            return JsonConvert.DeserializeObject<MatchModel>(response);
        }
    }
}
