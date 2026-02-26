namespace SWI_RickAndMorty.Models
{
    public class CharacterRankingDto
    {
        public string Name { get; set; } = string.Empty;
        public List<string> Episode { get; set; } = new List<string>();
        public string Url { get; set; } = string.Empty;

    }
}
