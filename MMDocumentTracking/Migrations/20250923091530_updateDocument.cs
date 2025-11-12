using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MMDocumentTracking.Migrations
{
    /// <inheritdoc />
    public partial class updateDocument : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_Comments_Documents_DocumentId1",
            //    table: "Comments");

            //migrationBuilder.DropIndex(
            //    name: "IX_Comments_DocumentId1",
            //    table: "Comments");

            //migrationBuilder.DropColumn(
            //    name: "DocumentId1",
            //    table: "Comments");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DocumentId1",
                table: "Comments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Comments_DocumentId1",
                table: "Comments",
                column: "DocumentId1",
                unique: true,
                filter: "[DocumentId1] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Documents_DocumentId1",
                table: "Comments",
                column: "DocumentId1",
                principalTable: "Documents",
                principalColumn: "Id");
        }
    }
}
