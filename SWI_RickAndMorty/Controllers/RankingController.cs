using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SWI_RickAndMorty.Models;

namespace SWI_RickAndMorty.Controllers
{
    [Route("top-pairs")]
    [ApiController]
    public class RankingController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public RankingController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        [HttpGet]
        public async Task<IActionResult> GetRanking(int? min, int? max, int? limit)
        {
            string url = "https://rickandmortyapi.com/api/character";

            var response = await _httpClient.GetFromJsonAsync<ResponseFromRickAndMorty<CharacterRankingDto>>(url);

            if(response?.Results == null || response.Results.Count < 2)
            {
                return Ok(new List<CharacterRankingDto>());
            }

            var characters = response.Results;
            var ranking = new List<CharacterPairRank>();

            for(int i = 0; i < characters.Count; i++)
            {
                for(int j = i + 1; j < characters.Count; j++)
                {
                    var c1 = characters[i];
                    var c2 = characters[j];

                    int commonEpisodes = 0;

                    foreach (var epC1 in c1.Episode)
                    {
                        if (c2.Episode.Contains(epC1))
                        {
                            commonEpisodes++;
                        }
                    }

                    if (commonEpisodes > 0)
                    {
                        var rank = new CharacterPairRank
                        {
                            Character1 = new CharacterInfo 
                            { 
                                Name = c1.Name, 
                                Url = c1.Url
                            },
                            Character2 = new CharacterInfo
                            {
                                Name = c2.Name,
                                Url = c2.Url
                            },
                            Episodes = commonEpisodes
                        };
                        ranking.Add(rank);
                    }
                }
            }

            ranking = ranking.OrderByDescending(x => x.Episodes).ToList();

            if(min != null)
            {
                ranking = ranking.Where(x => x.Episodes >= min.Value).ToList();
            }

            if(max != null)
            {
                ranking = ranking.Where(x => x.Episodes <= max.Value).ToList();
            }

            int finalLimit = limit ?? 20;
            ranking = ranking.Take(finalLimit).ToList();

            return Ok(ranking);
        }

    }
}
