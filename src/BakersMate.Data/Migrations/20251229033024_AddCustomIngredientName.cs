using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BakersMate.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomIngredientName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CustomIngredientName",
                table: "ProductIngredients",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CustomIngredientName",
                table: "ProductIngredients");
        }
    }
}
