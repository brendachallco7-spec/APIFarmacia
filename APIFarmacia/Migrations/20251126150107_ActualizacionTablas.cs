using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIFarmacia.Migrations
{
    /// <inheritdoc />
    public partial class ActualizacionTablas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Alerta_Medicamento_MedicamentoId",
                table: "Alerta");

            migrationBuilder.DropForeignKey(
                name: "FK_Alerta_Tipo_Alerta_TipoAlertaId",
                table: "Alerta");

            migrationBuilder.DropTable(
                name: "DetallesCompra");

            migrationBuilder.DropTable(
                name: "DetallesVenta");

            migrationBuilder.DropTable(
                name: "Compras");

            migrationBuilder.DropTable(
                name: "Ventas");

            migrationBuilder.DropIndex(
                name: "IX_Alerta_MedicamentoId",
                table: "Alerta");

            migrationBuilder.DropIndex(
                name: "IX_Alerta_TipoAlertaId",
                table: "Alerta");

            migrationBuilder.DropColumn(
                name: "MedicamentoId",
                table: "Alerta");

            migrationBuilder.DropColumn(
                name: "TipoAlertaId",
                table: "Alerta");

            migrationBuilder.CreateTable(
                name: "Compra",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha_Compra = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Numero_Factura = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Proveedor_Id = table.Column<int>(type: "int", nullable: false),
                    Usuario_Id = table.Column<int>(type: "int", nullable: false),
                    Total_Compra = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Compra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Compra_Persona_Usuario_Id",
                        column: x => x.Usuario_Id,
                        principalTable: "Persona",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Compra_Proveedor_Proveedor_Id",
                        column: x => x.Proveedor_Id,
                        principalTable: "Proveedor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Venta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha_Venta = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Usuario_Id = table.Column<int>(type: "int", nullable: false),
                    Cliente_Id = table.Column<int>(type: "int", nullable: true),
                    Metodo_Pago_Id = table.Column<int>(type: "int", nullable: false),
                    Total_Venta = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Venta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Venta_Metodo_Pago_Metodo_Pago_Id",
                        column: x => x.Metodo_Pago_Id,
                        principalTable: "Metodo_Pago",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Venta_Persona_Cliente_Id",
                        column: x => x.Cliente_Id,
                        principalTable: "Persona",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Venta_Persona_Usuario_Id",
                        column: x => x.Usuario_Id,
                        principalTable: "Persona",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Detalle_Compra",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Compra_Id = table.Column<int>(type: "int", nullable: false),
                    Medicamento_Id = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    Costo_Unitario = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Detalle_Compra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Detalle_Compra_Compra_Compra_Id",
                        column: x => x.Compra_Id,
                        principalTable: "Compra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Detalle_Compra_Medicamento_Medicamento_Id",
                        column: x => x.Medicamento_Id,
                        principalTable: "Medicamento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Detalle_Venta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Venta_Id = table.Column<int>(type: "int", nullable: false),
                    Medicamento_Id = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    Precio_Unitario = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Detalle_Venta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Detalle_Venta_Medicamento_Medicamento_Id",
                        column: x => x.Medicamento_Id,
                        principalTable: "Medicamento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Detalle_Venta_Venta_Venta_Id",
                        column: x => x.Venta_Id,
                        principalTable: "Venta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alerta_Medicamento_Id",
                table: "Alerta",
                column: "Medicamento_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Alerta_Tipo_Alerta_Id",
                table: "Alerta",
                column: "Tipo_Alerta_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Compra_Proveedor_Id",
                table: "Compra",
                column: "Proveedor_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Compra_Usuario_Id",
                table: "Compra",
                column: "Usuario_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Detalle_Compra_Compra_Id",
                table: "Detalle_Compra",
                column: "Compra_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Detalle_Compra_Medicamento_Id",
                table: "Detalle_Compra",
                column: "Medicamento_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Detalle_Venta_Medicamento_Id",
                table: "Detalle_Venta",
                column: "Medicamento_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Detalle_Venta_Venta_Id",
                table: "Detalle_Venta",
                column: "Venta_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Venta_Cliente_Id",
                table: "Venta",
                column: "Cliente_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Venta_Metodo_Pago_Id",
                table: "Venta",
                column: "Metodo_Pago_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Venta_Usuario_Id",
                table: "Venta",
                column: "Usuario_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Alerta_Medicamento_Medicamento_Id",
                table: "Alerta",
                column: "Medicamento_Id",
                principalTable: "Medicamento",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Alerta_Tipo_Alerta_Tipo_Alerta_Id",
                table: "Alerta",
                column: "Tipo_Alerta_Id",
                principalTable: "Tipo_Alerta",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Alerta_Medicamento_Medicamento_Id",
                table: "Alerta");

            migrationBuilder.DropForeignKey(
                name: "FK_Alerta_Tipo_Alerta_Tipo_Alerta_Id",
                table: "Alerta");

            migrationBuilder.DropTable(
                name: "Detalle_Compra");

            migrationBuilder.DropTable(
                name: "Detalle_Venta");

            migrationBuilder.DropTable(
                name: "Compra");

            migrationBuilder.DropTable(
                name: "Venta");

            migrationBuilder.DropIndex(
                name: "IX_Alerta_Medicamento_Id",
                table: "Alerta");

            migrationBuilder.DropIndex(
                name: "IX_Alerta_Tipo_Alerta_Id",
                table: "Alerta");

            migrationBuilder.AddColumn<int>(
                name: "MedicamentoId",
                table: "Alerta",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TipoAlertaId",
                table: "Alerta",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Compras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Proveedor_Id = table.Column<int>(type: "int", nullable: false),
                    Usuario_Id = table.Column<int>(type: "int", nullable: false),
                    Fecha_Compra = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Numero_Factura = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Total_Compra = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Compras", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Compras_Persona_Usuario_Id",
                        column: x => x.Usuario_Id,
                        principalTable: "Persona",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Compras_Proveedor_Proveedor_Id",
                        column: x => x.Proveedor_Id,
                        principalTable: "Proveedor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Ventas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cliente_Id = table.Column<int>(type: "int", nullable: true),
                    Metodo_Pago_Id = table.Column<int>(type: "int", nullable: false),
                    Usuario_Id = table.Column<int>(type: "int", nullable: false),
                    Total_Venta = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ventas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ventas_Metodo_Pago_Metodo_Pago_Id",
                        column: x => x.Metodo_Pago_Id,
                        principalTable: "Metodo_Pago",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ventas_Persona_Cliente_Id",
                        column: x => x.Cliente_Id,
                        principalTable: "Persona",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ventas_Persona_Usuario_Id",
                        column: x => x.Usuario_Id,
                        principalTable: "Persona",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetallesCompra",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Compra_Id = table.Column<int>(type: "int", nullable: false),
                    Medicamento_Id = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    Costo_Unitario = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesCompra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetallesCompra_Compras_Compra_Id",
                        column: x => x.Compra_Id,
                        principalTable: "Compras",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetallesCompra_Medicamento_Medicamento_Id",
                        column: x => x.Medicamento_Id,
                        principalTable: "Medicamento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetallesVenta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Medicamento_Id = table.Column<int>(type: "int", nullable: false),
                    Venta_Id = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    Precio_Unitario = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesVenta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetallesVenta_Medicamento_Medicamento_Id",
                        column: x => x.Medicamento_Id,
                        principalTable: "Medicamento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetallesVenta_Ventas_Venta_Id",
                        column: x => x.Venta_Id,
                        principalTable: "Ventas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alerta_MedicamentoId",
                table: "Alerta",
                column: "MedicamentoId");

            migrationBuilder.CreateIndex(
                name: "IX_Alerta_TipoAlertaId",
                table: "Alerta",
                column: "TipoAlertaId");

            migrationBuilder.CreateIndex(
                name: "IX_Compras_Proveedor_Id",
                table: "Compras",
                column: "Proveedor_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Compras_Usuario_Id",
                table: "Compras",
                column: "Usuario_Id");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesCompra_Compra_Id",
                table: "DetallesCompra",
                column: "Compra_Id");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesCompra_Medicamento_Id",
                table: "DetallesCompra",
                column: "Medicamento_Id");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesVenta_Medicamento_Id",
                table: "DetallesVenta",
                column: "Medicamento_Id");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesVenta_Venta_Id",
                table: "DetallesVenta",
                column: "Venta_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_Cliente_Id",
                table: "Ventas",
                column: "Cliente_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_Metodo_Pago_Id",
                table: "Ventas",
                column: "Metodo_Pago_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_Usuario_Id",
                table: "Ventas",
                column: "Usuario_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Alerta_Medicamento_MedicamentoId",
                table: "Alerta",
                column: "MedicamentoId",
                principalTable: "Medicamento",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Alerta_Tipo_Alerta_TipoAlertaId",
                table: "Alerta",
                column: "TipoAlertaId",
                principalTable: "Tipo_Alerta",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
