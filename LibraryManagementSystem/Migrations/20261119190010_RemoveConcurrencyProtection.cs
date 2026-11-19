using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class RemoveConcurrencyProtection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_BorrowRecords_ActiveBookCopy",
                table: "BorrowRecords");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "BookCopies");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowRecords_BookCopyId",
                table: "BorrowRecords",
                column: "BookCopyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BorrowRecords_BookCopyId",
                table: "BorrowRecords");

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "BookCopies",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "UX_BorrowRecords_ActiveBookCopy",
                table: "BorrowRecords",
                column: "BookCopyId",
                unique: true,
                filter: "[Status] = 1");
        }
    }
}
