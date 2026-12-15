using MVC02.Contexts;
using MVC02.Entities;
using System.Text.Json;

namespace MVC02.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext, string seedPath, CancellationToken ct = default)
            {
            // Load Data From Json File --> Table DB
            // Load Data From Json 

            // If Table 'Plans' Empty
            if (!dbContext.Plans.Any())
            {


                try
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", seedPath);
                    dbContext.AddRange(plans);
                    await dbContext.SaveChangesAsync(ct);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
           
        }
        public static IEnumerable<T> LoadDataFromJsonFile<T>(string fileName, string folderPath)
        {
            // C:\Users\M.A.S tech\source\repos\MVC02\wwwroot\Files\plans.json
            var filePath = Path.Combine(folderPath, fileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Seeding Failed");
            }
            // Read File 
            var jsonData = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            // Convert From Json to Collection

            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData) ?? [];
        }
    }
}
