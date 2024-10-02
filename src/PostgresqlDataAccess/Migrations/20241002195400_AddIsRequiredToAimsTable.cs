using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PostgresqlDataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddIsRequiredToAimsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_required",
                table: "Aims",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_required",
                table: "Aims");
        }
    }
}
