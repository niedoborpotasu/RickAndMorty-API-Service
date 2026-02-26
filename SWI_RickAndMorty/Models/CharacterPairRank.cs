namespace SWI_RickAndMorty.Models
{
    public class CharacterPairRank
    {
        public CharacterInfo Character1 { get; set; } = new CharacterInfo();
        public CharacterInfo Character2 { get; set; } = new CharacterInfo();

        public int Episodes { get; set; }    

    }
}
