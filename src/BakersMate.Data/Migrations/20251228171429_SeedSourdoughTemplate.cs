using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BakersMate.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedSourdoughTemplate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var systemUserId = new Guid("00000000-0000-0000-0000-000000000001");
            var sourdoughProductId = new Guid("10000000-0000-0000-0000-000000000001");
            var now = DateTime.UtcNow;

            // Seed System User (for system templates)
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Email", "PasswordHash", "CreatedDate", "UpdatedDate", "IsActive", "IsEmailConfirmed", "FailedLoginAttempts", "LockoutEnd", "BakeryName", "FermentationSpeed", "MaxLoavesPerDay", "EmailConfirmationToken", "PasswordResetToken", "PasswordResetTokenExpiry" },
                values: new object[] { systemUserId, "system@bakersmate.app", "$2a$11$dummyHashForSystemUser123456789012345678901234567890123", now, now, true, true, 0, null, "System Templates", null, null, null, null, null });

            // Seed Ingredients
            var breadFlourId = new Guid("20000000-0000-0000-0000-000000000001");
            var waterId = new Guid("20000000-0000-0000-0000-000000000002");
            var saltId = new Guid("20000000-0000-0000-0000-000000000003");
            var activeStarterId = new Guid("20000000-0000-0000-0000-000000000004");

            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "Id", "IngredientName", "Category", "DefaultUnit", "IsSystemIngredient", "CreatedDate" },
                values: new object[,]
                {
                    { breadFlourId, "Bread Flour", "Flour", "grams", true, now },
                    { waterId, "Water", "Liquid", "grams", true, now },
                    { saltId, "Salt", "Salt", "grams", true, now },
                    { activeStarterId, "Active Sourdough Starter", "Leavening", "grams", true, now }
                });

            // Seed Product
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "UserId", "ProductName", "Description", "Category", "YieldDescription", "DefaultBatchCapacity", "IsSystemTemplate", "IsActive", "CreatedDate", "UpdatedDate" },
                values: new object[] { sourdoughProductId, systemUserId, "Classic Sourdough Loaf", "Traditional sourdough bread with a perfect crust and tender crumb. Requires active starter and patience.", "Bread", "1 loaf (approximately 800g)", 4, true, true, now, now });

            // Seed Product Steps
            var step1Id = new Guid("30000000-0000-0000-0000-000000000001");
            var step2Id = new Guid("30000000-0000-0000-0000-000000000002");
            var step3Id = new Guid("30000000-0000-0000-0000-000000000003");
            var step4Id = new Guid("30000000-0000-0000-0000-000000000004");
            var step5Id = new Guid("30000000-0000-0000-0000-000000000005");
            var step6Id = new Guid("30000000-0000-0000-0000-000000000006");
            var step7Id = new Guid("30000000-0000-0000-0000-000000000007");
            var step8Id = new Guid("30000000-0000-0000-0000-000000000008");
            var step9Id = new Guid("30000000-0000-0000-0000-000000000009");
            var step10Id = new Guid("30000000-0000-0000-0000-000000000010");

            migrationBuilder.InsertData(
                table: "ProductSteps",
                columns: new[] { "Id", "ProductId", "StepOrder", "StepName", "DurationHours", "DurationMinutes", "IsActiveWork", "TemperatureMin", "TemperatureMax", "EquipmentNeeded", "EquipmentCapacity", "Instructions", "DependsOnStepId", "CreatedDate", "UpdatedDate" },
                values: new object[,]
                {
                    { step1Id, sourdoughProductId, 1, "Feed Starter", 0, 30, true, 70m, 75m, null, null, "Feed your sourdough starter with equal parts flour and water. Wait until it's bubbly and doubled in size (about 4-8 hours depending on temperature).", null, now, now },
                    { step2Id, sourdoughProductId, 2, "Autolyse", 1, 0, false, null, null, "Mixing bowl", null, "Mix flour and water (reserve salt and starter). Let rest to allow flour to fully hydrate.", null, now, now },
                    { step3Id, sourdoughProductId, 3, "Mix & Knead", 0, 30, true, null, null, null, null, "Add starter and salt to the autolyse mixture. Mix thoroughly and perform stretch and folds.", null, now, now },
                    { step4Id, sourdoughProductId, 4, "Bulk Fermentation", 5, 0, false, 70m, 75m, "Covered bowl", null, "Let dough rise until roughly doubled. Perform stretch and folds every 30 minutes for first 2 hours. Time varies with temperature (4-6 hours).", null, now, now },
                    { step5Id, sourdoughProductId, 5, "Pre-shape", 0, 15, true, null, null, "Work surface", null, "Turn dough onto lightly floured surface and shape into a round. Let it relax.", null, now, now },
                    { step6Id, sourdoughProductId, 6, "Bench Rest", 0, 30, false, null, null, null, null, "Let the pre-shaped dough rest uncovered to develop a light skin.", null, now, now },
                    { step7Id, sourdoughProductId, 7, "Final Shape", 0, 15, true, null, null, "Banneton basket", null, "Shape the dough into its final form and place in a floured banneton basket.", null, now, now },
                    { step8Id, sourdoughProductId, 8, "Final Proof", 3, 0, false, 70m, 75m, "Banneton basket", null, "Let dough proof until it passes the poke test. Can be done in refrigerator overnight for enhanced flavor (8-12 hours cold).", null, now, now },
                    { step9Id, sourdoughProductId, 9, "Score & Bake", 0, 45, true, 450m, 450m, "Dutch oven", 2, "Preheat Dutch oven at 450°F for 30 min. Score the dough. Bake covered 20 min, then uncovered 25 min until deep golden brown.", null, now, now },
                    { step10Id, sourdoughProductId, 10, "Cool", 1, 0, false, null, null, "Cooling rack", null, "Let bread cool completely on a wire rack before slicing (at least 1 hour). This allows the crumb to set properly.", null, now, now }
                });

            // Seed Product Ingredients
            migrationBuilder.InsertData(
                table: "ProductIngredients",
                columns: new[] { "Id", "ProductId", "IngredientId", "QuantityPerYield", "Unit", "BakersPercentage", "Category", "SortOrder", "IsKeyIngredient", "Notes", "CreatedDate", "UpdatedDate" },
                values: new object[,]
                {
                    { new Guid("40000000-0000-0000-0000-000000000001"), sourdoughProductId, breadFlourId, 500m, "grams", 100m, "Flour", 1, true, "Use high-quality bread flour for best results", now, now },
                    { new Guid("40000000-0000-0000-0000-000000000002"), sourdoughProductId, waterId, 375m, "grams", 75m, "Liquid", 2, true, "Use filtered or bottled water if tap water is heavily chlorinated", now, now },
                    { new Guid("40000000-0000-0000-0000-000000000003"), sourdoughProductId, saltId, 10m, "grams", 2m, "Salt", 3, false, "Fine sea salt preferred", now, now },
                    { new Guid("40000000-0000-0000-0000-000000000004"), sourdoughProductId, activeStarterId, 100m, "grams", 20m, "Leavening", 4, true, "Starter should be active and bubbly, fed 4-8 hours before use", now, now }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            var systemUserId = new Guid("00000000-0000-0000-0000-000000000001");
            var sourdoughProductId = new Guid("10000000-0000-0000-0000-000000000001");

            // Delete in reverse order of dependencies
            migrationBuilder.DeleteData(
                table: "ProductIngredients",
                keyColumn: "ProductId",
                keyValue: sourdoughProductId);

            migrationBuilder.DeleteData(
                table: "ProductSteps",
                keyColumn: "ProductId",
                keyValue: sourdoughProductId);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: sourdoughProductId);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValues: new object[]
                {
                    new Guid("20000000-0000-0000-0000-000000000001"),
                    new Guid("20000000-0000-0000-0000-000000000002"),
                    new Guid("20000000-0000-0000-0000-000000000003"),
                    new Guid("20000000-0000-0000-0000-000000000004")
                });

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: systemUserId);
        }
    }
}
