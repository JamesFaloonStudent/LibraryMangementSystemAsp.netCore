using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace jf_assigment_1.Migrations
{
    /// <inheritdoc />
    public partial class ForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BorrowRecords_Books_BookISBN",
                table: "BorrowRecords");

            migrationBuilder.RenameColumn(
                name: "BookISBN",
                table: "BorrowRecords",
                newName: "ISBN");

            migrationBuilder.RenameIndex(
                name: "IX_BorrowRecords_BookISBN",
                table: "BorrowRecords",
                newName: "IX_BorrowRecords_ISBN");

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowRecords_Books_ISBN",
                table: "BorrowRecords",
                column: "ISBN",
                principalTable: "Books",
                principalColumn: "ISBN",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BorrowRecords_Books_ISBN",
                table: "BorrowRecords");

            migrationBuilder.RenameColumn(
                name: "ISBN",
                table: "BorrowRecords",
                newName: "BookISBN");

            migrationBuilder.RenameIndex(
                name: "IX_BorrowRecords_ISBN",
                table: "BorrowRecords",
                newName: "IX_BorrowRecords_BookISBN");

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowRecords_Books_BookISBN",
                table: "BorrowRecords",
                column: "BookISBN",
                principalTable: "Books",
                principalColumn: "ISBN",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
