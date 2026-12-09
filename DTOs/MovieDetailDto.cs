using System.ComponentModel.DataAnnotations;

namespace MovieAPI.DTOs
{
    public class MovieDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Genre { get; set; } = string.Empty;
        public int Duration { get; set; }

        // MovieDetails
        public string Synopsis { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public decimal Budget { get; set; }

        // Relationer
        public List<ReviewDto> Reviews { get; set; } = new();
        public List<ActorDto> Actors { get; set; } = new();

        // DTOs/MovieDetailDto.cs - detaljerad vy
        //public record MovieDetailDto(
        //    int Id,
        //    string Title,
        //    int Year,
        //    int Duration,
        //    string Genre,
        //    string? Synopsis,
        //    string? Language,
        //    decimal? Budget,
        //    List<ReviewDto> Reviews,
        //    List<ActorDto> Actors
    }
}
