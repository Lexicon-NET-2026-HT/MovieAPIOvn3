namespace MovieAPI.DTOs
{
    public class ActorDto
    {
       public int Id { get; set; }
       public string Name { get; set; } = string.Empty;
       public int BirthYear { get; set; }

       // DTOs/ActorDto.cs
       // public record ActorDto(int Id, string Name, int BirthYear);
    }
}

