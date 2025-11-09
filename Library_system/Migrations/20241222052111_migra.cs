using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library_system.Migrations
{
    /// <inheritdoc />
    public partial class migra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "librarian-account",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b3d0c435-b6dc-41fd-89eb-ebef3af3dc9e", "AQAAAAIAAYagAAAAENPcnXbcLO7SOZT/Q1Jh5Xny5PIIcr6CMau9Zbks+KHAbBEq3QKawo8tC07a4IS+8Q==", "43ce1f79-02d8-4ae4-8690-1ccbc591bfe9" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "patron-account",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "aaf82b13-c3e5-4813-ad13-a0d12ebf6bb5", "AQAAAAIAAYagAAAAEJu5qZhRNBOUiEcIR7hGLTWfKsNuG75LFpVSsACesMW7bdpsntKsPTvY/M/NRqoKIQ==", "30c3ff07-63ed-4b37-b877-69b30510dd6d" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
        }
    }
}
