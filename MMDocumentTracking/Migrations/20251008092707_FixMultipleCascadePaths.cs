using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MMDocumentTracking.Migrations
{
    /// <inheritdoc />
    public partial class FixMultipleCascadePaths : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Documents_DocumentId",
                table: "Comments");

            migrationBuilder.AddColumn<int>(
                name: "DocumentMinistryId",
                table: "Comments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DocumentMinistries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentId = table.Column<int>(type: "int", nullable: false),
                    MinistryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PersonFromMinistry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransferDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReplyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EntityNotes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentMinistries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentMinistries_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_DocumentMinistryId",
                table: "Comments",
                column: "DocumentMinistryId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentMinistries_DocumentId",
                table: "DocumentMinistries",
                column: "DocumentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_DocumentMinistries_DocumentMinistryId",
                table: "Comments",
                column: "DocumentMinistryId",
                principalTable: "DocumentMinistries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Documents_DocumentId",
                table: "Comments",
                column: "DocumentId",
                principalTable: "Documents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_DocumentMinistries_DocumentMinistryId",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Documents_DocumentId",
                table: "Comments");

            migrationBuilder.DropTable(
                name: "DocumentMinistries");

            migrationBuilder.DropIndex(
                name: "IX_Comments_DocumentMinistryId",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "DocumentMinistryId",
                table: "Comments");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Documents_DocumentId",
                table: "Comments",
                column: "DocumentId",
                principalTable: "Documents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
