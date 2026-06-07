using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibraryManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BookCategories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.InsertData(
                table: "AuthorContacts",
                columns: new[] { "Id", "AuthorId", "Email", "Phone", "Website" },
                values: new object[,]
                {
                    { 1, 1, "elcin@mail.com", "+994501234567", "https://elcin.az" },
                    { 2, 2, "anar@mail.com", "+994509876543", "" }
                });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                column: "Phone",
                value: "+994120000000");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AuthorContacts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AuthorContacts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.InsertData(
                table: "BookCategories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[] { 3, "Tarixi əsərlər", "Tarix" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                column: "Phone",
                value: "+994 12 000 0000");

            migrationBuilder.InsertData(
                table: "Publishers",
                columns: new[] { "Id", "Address", "Name", "Phone" },
                values: new object[] { 2, "Bakı", "Qanun", "+994 12 111 1111" });
        }
    }
}
