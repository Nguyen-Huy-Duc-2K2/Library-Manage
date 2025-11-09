using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library_system.Migrations
{
    /// <inheritdoc />
    public partial class V2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "librarian-account",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b0850f5f-fe24-44d1-96d7-e6d173e0ac9c", "AQAAAAIAAYagAAAAEMugz7MgP6phZHyxZ83hDrsEetIAHjIBcpHzhPrDOqV29ilTlf4C7faUVyQO6mWZoQ==", "adf4ae58-86f0-45ff-bcc2-a2cfc3a82189" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "patron-account",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "644fa4db-97dc-4d89-8f4c-e57f93daf0ba", "AQAAAAIAAYagAAAAEIMYWefAvzJnC7i11MHl1n1FE5Dp7/pJj+12lkV8KHUv1KvkQh7oy8rQxFGKgizijQ==", "0993f617-4eac-4afb-be8b-6210dd0162f3" });

            migrationBuilder.UpdateData(
                table: "Book",
                keyColumn: "BookId",
                keyValue: 1,
                column: "ISBN",
                value: "978-3-16-148410-0");

            migrationBuilder.UpdateData(
                table: "Book",
                keyColumn: "BookId",
                keyValue: 2,
                columns: new[] { "FileLink", "ISBN" },
                values: new object[] { "https://example.com/harry_potter_ebook.pdf", "978-0-7432-7356-5" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "librarian-account",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "872226b3-2540-45b1-8c13-2da44877d9f3", "AQAAAAIAAYagAAAAEE/Sam90YhPZs4D1sXvCFO70NagTA7Vx8pdzHeTx+RzWyQdAlpo7c4pL8Z11FSReKw==", "1aafcfaa-2795-4f04-a288-e7d7da7def48" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "patron-account",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "c836c1fb-87f8-483f-bc41-354a583e5257", "AQAAAAIAAYagAAAAEMS3OS1hh/I3Oba89cL4D0tUOJfNSFnnUBoJR3MAGSBNQQiFu6ZWklHkZxiN3D0x4Q==", "12feda4b-a2b5-4da1-9fe4-9b3fe29c8865" });

            migrationBuilder.UpdateData(
                table: "Book",
                keyColumn: "BookId",
                keyValue: 1,
                column: "ISBN",
                value: "123456789");

            migrationBuilder.UpdateData(
                table: "Book",
                keyColumn: "BookId",
                keyValue: 2,
                columns: new[] { "FileLink", "ISBN" },
                values: new object[] { "harry_potter_ebook.pdf", "987654321" });
        }
    }
}
