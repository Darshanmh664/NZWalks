using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedDatatoDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("0768d95a-b2b1-411b-89c4-087b97ba7ef2"), "Easy" },
                    { new Guid("3068fd0f-f9f6-4ff9-9590-4e3460280c00"), "Medium" },
                    { new Guid("e2ecd5bb-64b1-466e-b5a5-bb7575f10b82"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("9bb9a25b-ee10-463a-a98d-8b40f587bdab"), "WSH", "WashigTon", "washing.png" },
                    { new Guid("9db2118b-c3e5-4634-a1a6-d37bc779260b"), "CH", "Chinnaswamy", "chin.png" },
                    { new Guid("ed494979-9a2e-47ac-a260-125ed5850a45"), "PMM", "Modi", "modi.png" },
                    { new Guid("ffa04ecd-6e87-46ed-a97d-553dec96e8bc"), "ACK", "AckLand", "ack.jpg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("0768d95a-b2b1-411b-89c4-087b97ba7ef2"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("3068fd0f-f9f6-4ff9-9590-4e3460280c00"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("e2ecd5bb-64b1-466e-b5a5-bb7575f10b82"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("9bb9a25b-ee10-463a-a98d-8b40f587bdab"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("9db2118b-c3e5-4634-a1a6-d37bc779260b"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("ed494979-9a2e-47ac-a260-125ed5850a45"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("ffa04ecd-6e87-46ed-a97d-553dec96e8bc"));
        }
    }
}
