using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace task11.Migrations
{
    /// <inheritdoc />
    public partial class addDoctor4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "Id", "Img", "Name", "SpecializationId" },
                values: new object[] { 4, "/images/doc4.jpg", "Dr. Emily Davis", 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
