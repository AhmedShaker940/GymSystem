using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.DataSeeding;

namespace MVC02
{
    public static class ProgramExtension
    {
        public static async Task<WebApplication> MigrateAndSeed(this WebApplication app) 
        {
            //After Build -> Container Created 
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            if((await dbContext.Database.GetAppliedMigrationsAsync()).Any())
            {
                await dbContext.Database.MigrateAsync(); // Update-DataBase
            }

            //C:\Users\M.A.S tech\source\repos\MVC02\wwwroot\Files\plans.json

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");

            await GymDataSeeding.SeedAsync(dbContext, folderPath);

            return app;

        }
    }
}
