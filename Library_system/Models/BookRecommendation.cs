namespace Library_system.Models
{
    public class BookRecommendation
    {
        public int RecommendationId { get; set; }
        public int PatronId { get; set; }
        public int BookId { get; set; }
        public string? RecommendationReason { get; set; }
    }
}
