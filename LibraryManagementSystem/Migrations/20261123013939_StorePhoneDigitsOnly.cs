using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class StorePhoneDigitsOnly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE Members
                SET Phone = REPLACE(REPLACE(REPLACE(REPLACE(Phone, '(', ''), ')', ''), ' ', ''), '-', '');
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Members",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Members",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.Sql("""
            UPDATE Members
            SET Phone = '(' + LEFT(Phone, 3) + ') ' + SUBSTRING(Phone, 4, 3) + '-' + RIGHT(Phone, 4)
            WHERE LEN(Phone) = 10;
            """);
        }
    }
}
