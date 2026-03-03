using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace jf_assigment_1.Migrations
{
    /// <inheritdoc />
    public partial class ChangeTableName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BorrowRecord_Books_BookISBN",
                table: "BorrowRecord");

            migrationBuilder.DropForeignKey(
                name: "FK_BorrowRecord_Users_UserId",
                table: "BorrowRecord");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BorrowRecord",
                table: "BorrowRecord");

            migrationBuilder.RenameTable(
                name: "BorrowRecord",
                newName: "BorrowRecords");

            migrationBuilder.RenameIndex(
                name: "IX_BorrowRecord_UserId",
                table: "BorrowRecords",
                newName: "IX_BorrowRecords_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_BorrowRecord_BookISBN",
                table: "BorrowRecords",
                newName: "IX_BorrowRecords_BookISBN");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BorrowRecords",
                table: "BorrowRecords",
                column: "BorrowRecordId");

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowRecords_Books_BookISBN",
                table: "BorrowRecords",
                column: "BookISBN",
                principalTable: "Books",
                principalColumn: "ISBN",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowRecords_Users_UserId",
                table: "BorrowRecords",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BorrowRecords_Books_BookISBN",
                table: "BorrowRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_BorrowRecords_Users_UserId",
                table: "BorrowRecords");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BorrowRecords",
                table: "BorrowRecords");

            migrationBuilder.RenameTable(
                name: "BorrowRecords",
                newName: "BorrowRecord");

            migrationBuilder.RenameIndex(
                name: "IX_BorrowRecords_UserId",
                table: "BorrowRecord",
                newName: "IX_BorrowRecord_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_BorrowRecords_BookISBN",
                table: "BorrowRecord",
                newName: "IX_BorrowRecord_BookISBN");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BorrowRecord",
                table: "BorrowRecord",
                column: "BorrowRecordId");

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowRecord_Books_BookISBN",
                table: "BorrowRecord",
                column: "BookISBN",
                principalTable: "Books",
                principalColumn: "ISBN",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowRecord_Users_UserId",
                table: "BorrowRecord",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
