using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspExample.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateTable(
                name: "__Tombstones.Announcement",
                columns: table => new
                {
                    Identifier = table.Column<Guid>(type: "uuid", nullable: false),
                    GlobalVersion = table.Column<long>(type: "bigint", nullable: false),
                    Cursor = table.Column<int>(type: "integer", nullable: false),
                    Reason = table.Column<int>(type: "integer", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EntityIdentifier_Guid = table.Column<Guid>(type: "uuid", nullable: false),
                    EntityIdentifier_UserGuid = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK___Tombstones.Announcement", x => x.Identifier);
                });

            migrationBuilder.CreateTable(
                name: "Announcement",
                columns: table => new
                {
                    UserGuid = table.Column<Guid>(type: "uuid", nullable: false),
                    Guid = table.Column<Guid>(type: "uuid", nullable: false),
                    IsAvailableForPublicRead = table.Column<bool>(type: "boolean", nullable: false),
                    GlobalVersion = table.Column<long>(type: "bigint", nullable: false),
                    Contents = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Announcement", x => new { x.UserGuid, x.Guid });
                });

            migrationBuilder.CreateTable(
                name: "__Tombstones.Announcement.Tags",
                columns: table => new
                {
                    TagKey = table.Column<string>(type: "text", nullable: false),
                    Kind = table.Column<byte>(type: "smallint", nullable: false),
                    TombstoneIdentifier = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK___Tombstones.Announcement.Tags", x => new { x.TombstoneIdentifier, x.Kind, x.TagKey });
                    table.ForeignKey(
                        name: "FK___Tombstones.Announcement.Tags___Tombstones.Announcement_To~",
                        column: x => x.TombstoneIdentifier,
                        principalTable: "__Tombstones.Announcement",
                        principalColumn: "Identifier",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "__ChangeSequence",
                columns: new[] { "Tag", "Value" },
                values: new object[] { "ExampleTag", 1L });

            migrationBuilder.CreateIndex(
                name: "IX___Tombstones.Announcement.Tags_TagKey",
                table: "__Tombstones.Announcement.Tags",
                column: "TagKey");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "__ChangeSequence");

            migrationBuilder.DropTable(
                name: "__Tombstones.Announcement.Tags");

            migrationBuilder.DropTable(
                name: "Announcement");

            migrationBuilder.DropTable(
                name: "__Tombstones.Announcement");
        }
    }
}
