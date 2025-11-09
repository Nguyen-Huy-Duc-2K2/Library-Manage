using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Library_system.Migrations
{
    /// <inheritdoc />
    public partial class V4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "librarian-role", "librarian-account" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "patron-role", "patron-account" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "librarian-role");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "patron-role");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "librarian-account");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "patron-account");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "librarian-role", null, "Librarian", "LIBRARIAN" },
                    { "patron-role", null, "Patron", "PATRON" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "librarian-account", 0, "b3d0c435-b6dc-41fd-89eb-ebef3af3dc9e", "librarian@gmail.com", true, false, null, "LIBRARIAN@GMAIL.COM", "LIBRARIAN@GMAIL.COM", "AQAAAAIAAYagAAAAENPcnXbcLO7SOZT/Q1Jh5Xny5PIIcr6CMau9Zbks+KHAbBEq3QKawo8tC07a4IS+8Q==", null, false, "43ce1f79-02d8-4ae4-8690-1ccbc591bfe9", false, "librarian@gmail.com" },
                    { "patron-account", 0, "aaf82b13-c3e5-4813-ad13-a0d12ebf6bb5", "patron@gmail.com", true, false, null, "PATRON@GMAIL.COM", "PATRON@GMAIL.COM", "AQAAAAIAAYagAAAAEJu5qZhRNBOUiEcIR7hGLTWfKsNuG75LFpVSsACesMW7bdpsntKsPTvY/M/NRqoKIQ==", null, false, "30c3ff07-63ed-4b37-b877-69b30510dd6d", false, "patron@gmail.com" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "librarian-role", "librarian-account" },
                    { "patron-role", "patron-account" }
                });
        }
    }
}
