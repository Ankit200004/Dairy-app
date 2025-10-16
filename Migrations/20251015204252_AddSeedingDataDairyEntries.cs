using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DairyApp.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedingDataDairyEntries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "DairyEntries",
                columns: new[] { "Id", "Content", "Created", "Title" },
                values: new object[,]
                {
                    { 1, "Went hiking with friends in the hills. It was tiring but fun!", new DateTime(2025, 10, 16, 2, 12, 52, 456, DateTimeKind.Local).AddTicks(8714), "Went Hiking" },
                    { 2, "Studied for 3 hours today — focused on JavaScript and React.", new DateTime(2025, 10, 16, 2, 12, 52, 456, DateTimeKind.Local).AddTicks(8717), "Study Session" },
                    { 3, "Had dinner with family. Mom made paneer masala and it was delicious!", new DateTime(2025, 10, 16, 2, 12, 52, 456, DateTimeKind.Local).AddTicks(8719), "Family Dinner" },
                    { 4, "Watched 'Interstellar' again. The ending still blows my mind.", new DateTime(2025, 10, 16, 2, 12, 52, 456, DateTimeKind.Local).AddTicks(8722), "Watched a Movie" },
                    { 5, "Did upper body workout today. Feeling sore but good.", new DateTime(2025, 10, 16, 2, 12, 52, 456, DateTimeKind.Local).AddTicks(8724), "Gym Day" },
                    { 6, "It rained heavily today. Enjoyed tea and pakoras while listening to music.", new DateTime(2025, 10, 16, 2, 12, 52, 456, DateTimeKind.Local).AddTicks(8726), "Rainy Evening" },
                    { 7, "Built a small CRUD app using ASP.NET Core and EF. Learned a lot!", new DateTime(2025, 10, 16, 2, 12, 52, 456, DateTimeKind.Local).AddTicks(8728), "Coding Practice" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DairyEntries",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DairyEntries",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DairyEntries",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "DairyEntries",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "DairyEntries",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "DairyEntries",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "DairyEntries",
                keyColumn: "Id",
                keyValue: 7);
        }
    }
}
