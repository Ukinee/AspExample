using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Migrations
{
    /// <inheritdoc />
    public partial class jabba : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_announcements",
                table: "announcements");

            migrationBuilder.RenameTable(
                name: "announcements",
                newName: "Announcement");

            migrationBuilder.AddColumn<long>(
                name: "GlobalVersion",
                table: "Announcement",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Announcement",
                table: "Announcement",
                columns: new[] { "UserGuid", "Guid" });

            migrationBuilder.CreateTable(
                name: "__ChangeSequence",
                columns: table => new
                {
                    Tag = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Value = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK___ChangeSequence", x => x.Tag);
                });

            migrationBuilder.InsertData(
                table: "__ChangeSequence",
                columns: new[] { "Tag", "Value" },
                values: new object[] { "ServerTag", 1L });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "__ChangeSequence");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Announcement",
                table: "Announcement");

            migrationBuilder.DropColumn(
                name: "GlobalVersion",
                table: "Announcement");

            migrationBuilder.RenameTable(
                name: "Announcement",
                newName: "announcements");

            migrationBuilder.AddPrimaryKey(
                name: "PK_announcements",
                table: "announcements",
                columns: new[] { "UserGuid", "Guid" });
        }
    }
}
