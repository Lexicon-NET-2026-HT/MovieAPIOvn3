
using Microsoft.EntityFrameworkCore;
using MovieAPI.Data;
using MovieAPI.Extensions;

namespace MovieAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // Mannuell registrering av DbContext med connection string
            // AddDbContext<T> registrerar DbContext som en service i DI-containern, vilket gör det möjligt att injicera den i andra delar av applikationen.
            // AddDbContext<T> gör contexten scoped automatiskt, vilket innebär att en ny instans av contexten skapas för varje HTTP-förfrågan.
            // Detta är viktigt för att undvika problem med delad state mellan olika förfrågningar.
            builder.Services.AddDbContext<MovieApiContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("MovieApiContext")));

            builder.Services.AddControllers()
              .AddJsonOptions(o =>
                 o.JsonSerializerOptions.ReferenceHandler =
                 System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // Tillåter att Blazor Web-appen får anropa API:t från webbläsaren.
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("BlazorWebAppMovieAPI", policy =>
                {
                    policy.WithOrigins("https://localhost:7229")
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<MovieApiContext>();
                context.Database.Migrate(); //Skapar databasen om den inte finns och applicerar eventuella migrations
                SeedData.Initialize(context); //Seedar databasen med initial data
            }

            app.UseHttpsRedirection();

            app.UseCors("BlazorWebAppMovieAPI"); // Måste ligga före MapControllers/MapRazorComponents.

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
