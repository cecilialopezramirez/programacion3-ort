using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogicaDatos.Migrations
{
    /// <inheritdoc />
    public partial class cambiopedido : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Recargo",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "RecargoHistorial",
                table: "Pedidos");

            migrationBuilder.RenameColumn(
                name: "Precio",
                table: "Linea",
                newName: "PrecioArticulo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PrecioArticulo",
                table: "Linea",
                newName: "Precio");

            migrationBuilder.AddColumn<int>(
                name: "Recargo",
                table: "Pedidos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RecargoHistorial",
                table: "Pedidos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
