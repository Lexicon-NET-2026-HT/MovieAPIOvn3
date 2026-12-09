namespace MovieAPI.DTOs
{
    public class ReviewDto
    {
        public int Id { get; set; }
        public string ReviewerName { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
        public int Rating { get; set; }

        // DTOs/ReviewDto.cs
        // public record ReviewDto(int Id, string ReviewerName, string Comment, int Rating);
    }
}
