using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AboriginalArtGalleryAPI.Migrations
{
    /// <inheritdoc />
    public partial class RelationshipsUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Artists",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateIndex(
                name: "IX_Artifacts_ArtistId",
                table: "Artifacts",
                column: "ArtistId");

            migrationBuilder.AddForeignKey(
                name: "FK_Artifacts_Artists_ArtistId",
                table: "Artifacts",
                column: "ArtistId",
                principalTable: "Artists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Artifacts_Artists_ArtistId",
                table: "Artifacts");

            migrationBuilder.DropIndex(
                name: "IX_Artifacts_ArtistId",
                table: "Artifacts");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Artists",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);
        }
    }
}
