using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BakersMate.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSourdoughYieldDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE Products
                SET YieldDescription = '1 loaf'
                WHERE Id = '10000000-0000-0000-0000-000000000001'
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE Products
                SET YieldDescription = '1 loaf (approximately 800g)'
                WHERE Id = '10000000-0000-0000-0000-000000000001'
            ");
        }
    }
}
