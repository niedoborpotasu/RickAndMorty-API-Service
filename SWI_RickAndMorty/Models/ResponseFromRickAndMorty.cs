namespace SWI_RickAndMorty.Models
{
    public class ResponseFromRickAndMorty<T>
    {
        public List<T> Results { get; set; } = new List<T>();
    }
}
