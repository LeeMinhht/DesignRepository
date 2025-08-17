using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GalleryItems_DocumentGalleries_DocumentGalleryId1",
                table: "GalleryItems");

            migrationBuilder.DropIndex(
                name: "IX_GalleryItems_DocumentGalleryId1",
                table: "GalleryItems");

            migrationBuilder.DropColumn(
                name: "DocumentGalleryId1",
                table: "GalleryItems");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DocumentGalleryId1",
                table: "GalleryItems",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_GalleryItems_DocumentGalleryId1",
                table: "GalleryItems",
                column: "DocumentGalleryId1");

            migrationBuilder.AddForeignKey(
                name: "FK_GalleryItems_DocumentGalleries_DocumentGalleryId1",
                table: "GalleryItems",
                column: "DocumentGalleryId1",
                principalTable: "DocumentGalleries",
                principalColumn: "Id");
        }
    }
}
