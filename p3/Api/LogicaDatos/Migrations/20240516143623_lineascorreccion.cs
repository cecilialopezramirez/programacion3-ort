using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogicaDatos.Migrations
{
    /// <inheritdoc />
    public partial class lineascorreccion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Linea_Articulos_ArticuloId",
                table: "Linea");

            migrationBuilder.DropForeignKey(
                name: "FK_Linea_Pedidos_PedidoId",
                table: "Linea");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Linea",
                table: "Linea");

            migrationBuilder.RenameTable(
                name: "Linea",
                newName: "Lineas");

            migrationBuilder.RenameIndex(
                name: "IX_Linea_PedidoId",
                table: "Lineas",
                newName: "IX_Lineas_PedidoId");

            migrationBuilder.RenameIndex(
                name: "IX_Linea_ArticuloId",
                table: "Lineas",
                newName: "IX_Lineas_ArticuloId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Lineas",
                table: "Lineas",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Lineas_Articulos_ArticuloId",
                table: "Lineas",
                column: "ArticuloId",
                principalTable: "Articulos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Lineas_Pedidos_PedidoId",
                table: "Lineas",
                column: "PedidoId",
                principalTable: "Pedidos",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lineas_Articulos_ArticuloId",
                table: "Lineas");

            migrationBuilder.DropForeignKey(
                name: "FK_Lineas_Pedidos_PedidoId",
                table: "Lineas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Lineas",
                table: "Lineas");

            migrationBuilder.RenameTable(
                name: "Lineas",
                newName: "Linea");

            migrationBuilder.RenameIndex(
                name: "IX_Lineas_PedidoId",
                table: "Linea",
                newName: "IX_Linea_PedidoId");

            migrationBuilder.RenameIndex(
                name: "IX_Lineas_ArticuloId",
                table: "Linea",
                newName: "IX_Linea_ArticuloId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Linea",
                table: "Linea",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Linea_Articulos_ArticuloId",
                table: "Linea",
                column: "ArticuloId",
                principalTable: "Articulos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Linea_Pedidos_PedidoId",
                table: "Linea",
                column: "PedidoId",
                principalTable: "Pedidos",
                principalColumn: "Id");
        }
    }
}
