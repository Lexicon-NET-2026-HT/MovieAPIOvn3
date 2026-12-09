using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieAPI.Data;
using MovieAPI.DTOs;
using MovieAPI.Models;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly MovieApiContext _context;
    public MoviesController(MovieApiContext context)
    {
        _context = context;
    }

    // GET: api/Movie
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovie()
    {
        // Returnerar alla filmer i databasen med DTO: er
        var movies = await _context.Movies
            //.Include(m => m.Genre)
            //.Include(m => m.Details)
            //.Include(m => m.Reviews)
            //.Include(m => m.Actors)
            //.Select(m => new MovieDto
            //{
            //    Id = m.Id,
            //    Title = m.Title,
            //    Year = m.Year,
            //    Duration = m.Duration,
            //    Genre = m.Genre.Name
            //})
            .Select(m => new MovieDto(
                m.Id, 
                m.Title, 
                m.Year, 
                m.Genre.Name, 
                m.Duration
             ))
            .ToListAsync();
        return Ok(movies);
    }

    // GET: api/Movie/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
        var movie = await _context.Movies
            .AsNoTracking()
            .Where(m => m.Id == id)
            .Select(m => new MovieDto
            (
                m.Id,
                m.Title,
                m.Year,
                m.Genre.Name,
                m.Duration
            ))

            //.Select(m => new MovieDto   
            //{
            //    Id = m.Id,
            //    Title = m.Title,
            //    Year = m.Year,
            //    Genre = m.Genre.Name,
            //    Duration = m.Duration
            //})
            .FirstOrDefaultAsync();

        if (movie == null)
        {
            return NotFound();
        }

        return Ok(movie);
    }

    // GET: api/Movie/{id}/details
    [HttpGet("{id:int}/details")]   
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
    {
        var movie = await _context.Movies
            .AsNoTracking()
            .Where(m => m.Id == id)
            .Select(m => new MovieDetailDto
            {
                Id = m.Id,
                Title = m.Title,
                Year = m.Year,
                Duration = m.Duration,
                Genre = m.Genre.Name,
                Synopsis = m.Details != null ? m.Details.Synopsis : string.Empty,
                Language = m.Details != null ? m.Details.Language : string.Empty,
                Budget = m.Details != null ? m.Details.Budget : 0,


                Reviews = m.Reviews.Select(r => new ReviewDto
                {
                    Id = r.Id,
                    ReviewerName = r.ReviewerName,
                    Rating = r.Rating,
                    Comment = r.Comment
                }).ToList(),

                Actors = m.Actors.Select(a => new ActorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    BirthYear = a.BirthYear
                }).ToList() 

            })
            .FirstOrDefaultAsync();

        if (movie == null)
        {
            return NotFound();
        }

        return Ok(movie);
    }   

    // PUT: api/Movie/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int? id, Movie movie)
    {
        if (id != movie.Id)
        {
            return BadRequest();
        }

        _context.Entry(movie).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!MovieExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Movie
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<MovieCreateDto>> PostMovie(MovieCreateDto dto)
    {

        // Kontrollera att genren finns, annars får vi ett FK-fel i databasen
        var genre = await _context.Genres.FindAsync(dto.GenreId);
        if (genre is null)
        {
            return BadRequest($"Genre med id {dto.GenreId} finns inte.");
        }

        // Mappa DTO -> Movie-entitet. Id sätts automatiskt av databasen.
        var movie = new Movie
        {
            Title = dto.Title,
            Year = dto.Year,
            Duration = dto.Duration,
            GenreId = dto.GenreId,
            Details = new MovieDetails
            {
                Synopsis = dto.Synopsis,
                Language = dto.Language,
                Budget = dto.Budget
            }
        };

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();

        //  Mappa entiteten till en DTO som returneras i svaret.
        //  Vi vill inte returnera hela entiteten eftersom den kan innehålla känslig information.
        //var resultDto = new MovieDto
        //{
        //    Id = movie.Id,
        //    Title = movie.Title,
        //    Year = movie.Year,
        //    Genre = genre.Name,
        //    Duration = movie.Duration,
        //};

        var resultDto = new MovieDto
        (
            movie.Id,
            movie.Title,
            movie.Year,
            genre.Name,
            movie.Duration
        );

        // Returnerar 201 Created med en länk till den nya resursen
        return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, resultDto);
    }

    // DELETE: api/Movie/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int? id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool MovieExists(int? id)
    {
        return _context.Movies.Any(e => e.Id == id);
    }
}
