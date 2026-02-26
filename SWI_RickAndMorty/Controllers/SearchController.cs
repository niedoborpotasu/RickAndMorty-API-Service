using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using SWI_RickAndMorty.Models;

namespace SWI_RickAndMorty.Controllers
{
    [Route("search")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public SearchController(HttpClient httpClient) {  _httpClient = httpClient;   }

        [HttpGet]
        public async Task<IActionResult> GetSearch(string term, int? limit)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return BadRequest("No phrase was given");
            }

            if (limit != null && limit.Value <= 0)
            {
                return BadRequest("Limit should be a positive number");
            }

           
            var allResults = new List<SearchResult>(); 

            string urlC = $"https://rickandmortyapi.com/api/character/?name={term}";
            string urlL = $"https://rickandmortyapi.com/api/location/?name={term}";
            string urlE = $"https://rickandmortyapi.com/api/episode/?name={term}";

            try
            {
                // Looking for characters     
                
                var charResponse = await _httpClient.GetFromJsonAsync<ResponseFromRickAndMorty<CharacterDto>>(urlC);

                if (charResponse?.Results != null)
                {
                    foreach (var c in charResponse.Results)
                    {
                        var s = new SearchResult();
                        s.Name = c.Name;
                        s.Type = "Character";
                        s.Url = c.Url;

                        allResults.Add(s);
                    }
                }

            } catch {  /*skip */ }

            try
            {
                // Looking for locations

                var charResponse = await _httpClient.GetFromJsonAsync<ResponseFromRickAndMorty<LocationDto>>(urlL);

                if (charResponse?.Results != null)
                {
                    foreach (var l in charResponse.Results)
                    {
                        var s = new SearchResult();
                        s.Name = l.Name;
                        s.Type = "Location";
                        s.Url = l.Url;

                        allResults.Add(s);
                    }
                }

            } catch { /*skip */ }

            try
            {
                // Looking for eposiodes

                var charResponse = await _httpClient.GetFromJsonAsync<ResponseFromRickAndMorty<EpisodeDto>>(urlE);

                if (charResponse?.Results != null)
                {
                    foreach (var e in charResponse.Results)
                    {
                        var s = new SearchResult();
                        s.Name = e.Name;
                        s.Type = "Episode";
                        s.Url = e.Url;

                        allResults.Add(s);
                    }
                }

            }
            catch { /*skip */ }

            if (limit != null && allResults.Count > limit.Value)
            {
                allResults = allResults.GetRange(0, limit.Value);
            }


            return Ok(allResults);

        }
    }
}
