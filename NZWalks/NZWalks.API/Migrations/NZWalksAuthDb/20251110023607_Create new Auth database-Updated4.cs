using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations.NZWalksAuthDb
{
    /// <inheritdoc />
    public partial class CreatenewAuthdatabaseUpdated4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "0dd94a0b-1d82-47df-bf24-c4b57e25b6ec");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "e7fc022c-b4f1-42d1-8557-9df137ea8d1c");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "ab78ca49-c7ba-478e-9b0a-acc573011521", "ab78ca49-c7ba-478e-9b0a-acc573011521", "Reader", "READER" },
                    { "bcdbde1c-2401-4221-985f-e93aff0cf9b5", "bcdbde1c-2401-4221-985f-e93aff0cf9b5", "Writer", "WRITER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ab78ca49-c7ba-478e-9b0a-acc573011521");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "bcdbde1c-2401-4221-985f-e93aff0cf9b5");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "0dd94a0b-1d82-47df-bf24-c4b57e25b6ec", "0dd94a0b-1d82-47df-bf24-c4b57e25b6ec", "Reader", "READER" },
                    { "e7fc022c-b4f1-42d1-8557-9df137ea8d1c", "e7fc022c-b4f1-42d1-8557-9df137ea8d1c", "Writer", "WRITER" }
                });
        }
    }
}
