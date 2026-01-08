using Microsoft.EntityFrameworkCore.Migrations;
using System.Security.Cryptography;
using System.Text;

#nullable disable

namespace BakersMate.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedComprehensiveIngredients : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Read CSV file from SeedData folder
            var csvPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SeedData", "ingredients.csv");

            // Alternative path for migration execution context
            if (!File.Exists(csvPath))
            {
                csvPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "BakersMate.Data", "SeedData", "ingredients.csv");
            }

            if (!File.Exists(csvPath))
            {
                throw new FileNotFoundException($"ingredients.csv not found. Searched: {csvPath}");
            }

            var lines = File.ReadAllLines(csvPath);
            var now = DateTime.UtcNow;

            // Skip header row
            for (int i = 1; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(',');
                if (parts.Length != 4) continue;

                var ingredientName = parts[0].Trim();
                var category = parts[1].Trim();
                var defaultUnit = parts[2].Trim();
                var isSystemIngredient = parts[3].Trim().ToLower() == "true";

                // Generate deterministic GUID based on ingredient name
                var ingredientId = GenerateDeterministicGuid(ingredientName);

                // Insert if not exists (idempotent)
                migrationBuilder.Sql($@"
                    IF NOT EXISTS (SELECT 1 FROM Ingredients WHERE Id = '{ingredientId}')
                    BEGIN
                        INSERT INTO Ingredients (Id, IngredientName, Category, DefaultUnit, IsSystemIngredient, CreatedDate)
                        VALUES ('{ingredientId}', '{ingredientName.Replace("'", "''")}', '{category.Replace("'", "''")}', '{defaultUnit.Replace("'", "''")}', {(isSystemIngredient ? "1" : "0")}, '{now:yyyy-MM-dd HH:mm:ss}')
                    END
                ");
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Read CSV to get ingredient names for deletion
            var csvPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SeedData", "ingredients.csv");

            if (!File.Exists(csvPath))
            {
                csvPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "BakersMate.Data", "SeedData", "ingredients.csv");
            }

            if (!File.Exists(csvPath))
            {
                // If we can't find the CSV, just skip the down migration
                return;
            }

            var lines = File.ReadAllLines(csvPath);

            // Skip header row
            for (int i = 1; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(',');
                if (parts.Length != 4) continue;

                var ingredientName = parts[0].Trim();
                var ingredientId = GenerateDeterministicGuid(ingredientName);

                // Only delete if it's a system ingredient and not used in any products
                migrationBuilder.Sql($@"
                    IF NOT EXISTS (SELECT 1 FROM ProductIngredients WHERE IngredientId = '{ingredientId}')
                    BEGIN
                        DELETE FROM Ingredients WHERE Id = '{ingredientId}' AND IsSystemIngredient = 1
                    END
                ");
            }
        }

        /// <summary>
        /// Generates a deterministic GUID based on a string input using MD5 hash
        /// </summary>
        private static Guid GenerateDeterministicGuid(string input)
        {
            using (var md5 = MD5.Create())
            {
                var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
                return new Guid(hash);
            }
        }
    }
}
