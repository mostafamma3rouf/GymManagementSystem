using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using System.Text.Json;

namespace GymManagementSystem.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymManagementDbContext dbContext, string seedPath, CancellationToken ct = default)
        {
            if (!dbContext.Plans.Any())
            {
                try
                {
                    var plans = LoadDataFromFileJson<Plan>("plans.json", seedPath);
                    dbContext.AddRange(plans);
                    await dbContext.SaveChangesAsync(ct);

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        public static IEnumerable<T> LoadDataFromFileJson<T>(string fileName, string folderPath)
        {
            // G:\Route\GymManagementSystem\wwwroot\Files\plans.json
            // Get the file path
            var filePath = Path.Combine(folderPath, fileName);
            // Check if the file does not exist
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Seeding Failed");
            }

            // Read file
            var jsonData = File.ReadAllText(filePath);

            // Configurations
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            // Convert from Json => Collection
            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData) ?? [];
        }
    }
}
