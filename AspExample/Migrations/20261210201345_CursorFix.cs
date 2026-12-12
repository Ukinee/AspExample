using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspExample.Migrations
{
    /// <inheritdoc />
    public partial class CursorFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Cursor",
                table: "Announcement",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cursor",
                table: "Announcement");
        }
    }
}
