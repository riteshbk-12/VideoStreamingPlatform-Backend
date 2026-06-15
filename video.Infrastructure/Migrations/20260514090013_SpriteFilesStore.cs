using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace video.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SpriteFilesStore : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PreviewVTTPath",
                table: "VideoStores",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "SpriteFilesStores",
                columns: table => new
                {
                    SpriteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SpriteFilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SequenceNumber = table.Column<int>(type: "int", nullable: false),
                    VideoId = table.Column<int>(type: "int", nullable: false),
                    Created_By = table.Column<int>(type: "int", nullable: false),
                    Created_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modify_By = table.Column<int>(type: "int", nullable: true),
                    Modify_AT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Deleted_By = table.Column<int>(type: "int", nullable: true),
                    Deleted_AT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpriteFilesStores", x => x.SpriteId);
                    table.ForeignKey(
                        name: "FK_SpriteFilesStores_VideoStores_VideoId",
                        column: x => x.VideoId,
                        principalTable: "VideoStores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SpriteFilesStores_VideoId",
                table: "SpriteFilesStores",
                column: "VideoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SpriteFilesStores");

            migrationBuilder.DropColumn(
                name: "PreviewVTTPath",
                table: "VideoStores");
        }
    }
}
