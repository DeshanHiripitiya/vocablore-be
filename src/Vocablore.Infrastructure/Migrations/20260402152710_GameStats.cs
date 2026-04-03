using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vocablore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class GameStats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TotalGamesPlayed",
                table: "Users",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalGamesPlayed",
                table: "Users");
        }
    }
}
