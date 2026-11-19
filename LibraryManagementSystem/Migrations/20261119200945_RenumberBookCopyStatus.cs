using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class RenumberBookCopyStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
        UPDATE BookCopies
        SET Status = CASE Status
                         WHEN 0 THEN 1   -- Available
                         WHEN 1 THEN 2   -- Borrowed
                     END
        WHERE Status IN (0, 1);
        """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
        UPDATE BookCopies
        SET Status = CASE Status
                         WHEN 1 THEN 0
                         WHEN 2 THEN 1
                     END
        WHERE Status IN (1, 2);
        """);
        }
    }
}
