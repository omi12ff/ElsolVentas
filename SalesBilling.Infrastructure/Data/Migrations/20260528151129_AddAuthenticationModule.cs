using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesBilling.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAuthenticationModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "PBKDF2$100000$U2FsZXNCaWxsaW5nLkFkbWluLlNlZWQuMjAyNg==$/bQB47URvHCvl501+it4ss6XInm4xR4xvXNYqi7MUPY=");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "PBKDF2$100000$U2FsZXNCaWxsaW5nLlZlbmRlZG9yLlNlZWQuMjAyNg==$Px33r4m/NkBAsIv9ygqG2WMjfAn/q+Xwr53eIUcjTII=");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "CHANGE_ME_HASH");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "CHANGE_ME_HASH");
        }
    }
}
