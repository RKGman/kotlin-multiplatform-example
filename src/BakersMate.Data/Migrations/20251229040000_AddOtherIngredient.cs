using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BakersMate.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOtherIngredient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                INSERT INTO Ingredients (Id, IngredientName, Category, DefaultUnit, IsSystemIngredient, CreatedDate)
                VALUES ('20000000-0000-0000-0000-000000000005', 'Other', 'Other', 'grams', 1, GETUTCDATE())
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE FROM Ingredients WHERE Id = '20000000-0000-0000-0000-000000000005'
            ");
        }
    }
}
