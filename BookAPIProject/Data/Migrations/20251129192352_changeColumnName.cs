using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookAPIProject.Data.Migrations
{
    /// <inheritdoc />
    public partial class changeColumnName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookAuthors_Publishers_PublishersId",
                table: "BookAuthors");

            migrationBuilder.DropColumn(
                name: "AuthorId",
                table: "BookAuthors");

            migrationBuilder.RenameColumn(
                name: "PublishersId",
                table: "BookAuthors",
                newName: "PublisherId");

            migrationBuilder.RenameIndex(
                name: "IX_BookAuthors_PublishersId",
                table: "BookAuthors",
                newName: "IX_BookAuthors_PublisherId");

            migrationBuilder.AddForeignKey(
                name: "FK_BookAuthors_Publishers_PublisherId",
                table: "BookAuthors",
                column: "PublisherId",
                principalTable: "Publishers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookAuthors_Publishers_PublisherId",
                table: "BookAuthors");

            migrationBuilder.RenameColumn(
                name: "PublisherId",
                table: "BookAuthors",
                newName: "PublishersId");

            migrationBuilder.RenameIndex(
                name: "IX_BookAuthors_PublisherId",
                table: "BookAuthors",
                newName: "IX_BookAuthors_PublishersId");

            migrationBuilder.AddColumn<int>(
                name: "AuthorId",
                table: "BookAuthors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_BookAuthors_Publishers_PublishersId",
                table: "BookAuthors",
                column: "PublishersId",
                principalTable: "Publishers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
