using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL_Login.Migrations
{
    /// <inheritdoc />
    public partial class service : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "logtime",
                table: "logins",
                newName: "logTime");

            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "logins",
                newName: "userName");

            migrationBuilder.RenameColumn(
                name: "Password",
                table: "logins",
                newName: "password");

            migrationBuilder.AddColumn<string>(
                name: "log",
                table: "logins",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "log",
                table: "logins");

            migrationBuilder.RenameColumn(
                name: "userName",
                table: "logins",
                newName: "UserName");

            migrationBuilder.RenameColumn(
                name: "password",
                table: "logins",
                newName: "Password");

            migrationBuilder.RenameColumn(
                name: "logTime",
                table: "logins",
                newName: "logtime");
        }
    }
}
