using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PruebaAPI.Migrations
{
    /// <inheritdoc />
    public partial class m4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Cantidad",
                table: "Tabla1",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "Tabla1",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Tabla1",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Cantidad", "Descripcion" },
                values: new object[] { 5, "Descripción 1" });

            migrationBuilder.UpdateData(
                table: "Tabla1",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Cantidad", "Descripcion" },
                values: new object[] { 10, "Descripción 2" });

            migrationBuilder.UpdateData(
                table: "Tabla1",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Cantidad", "Descripcion" },
                values: new object[] { 15, "Descripción 3" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cantidad",
                table: "Tabla1");

            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "Tabla1");
        }
    }
}
