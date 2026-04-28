using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Expense_TrackerAPI.Migrations
{
    /// <inheritdoc />
    public partial class verifyotp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmailId",
                table: "OtpVerify");

            migrationBuilder.RenameColumn(
                name: "IsEmailVerified",
                table: "Users",
                newName: "IsVerified");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsVerified",
                table: "Users",
                newName: "IsEmailVerified");

            migrationBuilder.AddColumn<string>(
                name: "EmailId",
                table: "OtpVerify",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
