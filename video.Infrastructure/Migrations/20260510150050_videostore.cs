using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace video.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class videostore : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VideoStores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Video_URL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Thumbnail_url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Duration = table.Column<double>(type: "float", nullable: false),
                    Created_By = table.Column<int>(type: "int", nullable: false),
                    Created_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modify_By = table.Column<int>(type: "int", nullable: true),
                    Modify_AT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Deleted_By = table.Column<int>(type: "int", nullable: true),
                    Deleted_AT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VideoStores", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VideoStores");
        }
    }
}
