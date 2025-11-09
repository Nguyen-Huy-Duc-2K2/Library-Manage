using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Library_system.Migrations
{
    /// <inheritdoc />
    public partial class V6 : Migration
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
                    { "librarian-account", 0, "d5cf21de-30cb-4a23-966f-eab20bce2bee", "librarian@gmail.com", true, false, null, "LIBRARIAN@GMAIL.COM", "LIBRARIAN@GMAIL.COM", "AQAAAAIAAYagAAAAEIxw9wtl1x7AC1r+6Q9f/0p2dQBP9t1iVYpoxCg7B5tRghan+EAp4lHKS4J07QGr6g==", null, false, "919a1507-cb90-4b16-b1f6-468ee0c6cd4e", false, "librarian@gmail.com" },
                    { "patron-account", 0, "7b836751-3513-43a8-ba53-f7a820f7d46e", "patron@gmail.com", true, false, null, "PATRON@GMAIL.COM", "PATRON@GMAIL.COM", "AQAAAAIAAYagAAAAELWLhnxDbvZtS8IhGin1bjTw3vy0oYH2zFcAZXTdhtYTHkmXJwErrdVczsiazwkCSA==", null, false, "28dffa8d-4e5d-4722-b560-3e37924d3654", false, "patron@gmail.com" }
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
