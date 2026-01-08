using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BakersMate.Data.Migrations
{
    /// <inheritdoc />
    public partial class CreateUserCapacityTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserCapacities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkingDays = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    WorkingHoursStart = table.Column<TimeSpan>(type: "time", nullable: false),
                    WorkingHoursEnd = table.Column<TimeSpan>(type: "time", nullable: false),
                    MaxActiveWorkHoursPerDay = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: false),
                    NumberOfOvens = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    OvenCapacity = table.Column<int>(type: "int", nullable: false, defaultValue: 2),
                    NumberOfMixingBowls = table.Column<int>(type: "int", nullable: false, defaultValue: 2),
                    NumberOfProofingBaskets = table.Column<int>(type: "int", nullable: false, defaultValue: 4),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserCapacities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserCapacities_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserCapacities_UserId",
                table: "UserCapacities",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserCapacities");
        }
    }
}
