namespace MovieAPI.DTOs
{
    //public class MovieDto
    //{
    //    public int Id { get; set; }
    //    public string Title { get; set; } = string.Empty;
    //    public int Year { get; set; }
    //    public string Genre { get; set; } = string.Empty;
    //    public int Duration { get; set; }
    //}

    // Ändrar från Class till record för att göra MovieDto immutabel.
    // Detta innebär att dess egenskaper inte kan ändras efter att objektet har skapats,
    // vilket kan bidra till att undvika oavsiktliga ändringar och förbättra kodens säkerhet och förutsägbarhet.
    public record MovieDto(int Id, string Title, int Year, string Genre, int Duration);
}
