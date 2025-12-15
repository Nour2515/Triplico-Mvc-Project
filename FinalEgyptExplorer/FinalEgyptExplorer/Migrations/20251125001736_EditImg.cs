using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalEgyptExplorer.Migrations
{
    /// <inheritdoc />
    public partial class EditImg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 2,
                column: "Image",
                value: "~/Images/Destinations/pyramid-giza.jpg");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 3,
                column: "Image",
                value: "~/Images/Destinations/AlexandriaCity.jpeg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 2,
                column: "Image",
                value: "~/Images/Destinations/CairoCity.jpeg");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 3,
                column: "Image",
                value: "~/Images/Destinations/pyramid-giza.jpg");
        }
    }
}
