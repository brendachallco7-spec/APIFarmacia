using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIFarmacia.Migrations
{
    /// <inheritdoc />
    public partial class CambiosAuthYValidaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Pais_Origen",
                table: "Laboratorio");

            migrationBuilder.AlterColumn<int>(
                name: "Prioridad",
                table: "Tipo_Alerta",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Rol",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Nit",
                table: "Proveedor",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Correo",
                table: "Persona",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Ci",
                table: "Persona",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Codigo_Barras",
                table: "Medicamento",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Rol_Nombre",
                table: "Rol",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Proveedor_Nit",
                table: "Proveedor",
                column: "Nit",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Persona_Ci",
                table: "Persona",
                column: "Ci",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Persona_Correo",
                table: "Persona",
                column: "Correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Medicamento_Codigo_Barras",
                table: "Medicamento",
                column: "Codigo_Barras",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Rol_Nombre",
                table: "Rol");

            migrationBuilder.DropIndex(
                name: "IX_Proveedor_Nit",
                table: "Proveedor");

            migrationBuilder.DropIndex(
                name: "IX_Persona_Ci",
                table: "Persona");

            migrationBuilder.DropIndex(
                name: "IX_Persona_Correo",
                table: "Persona");

            migrationBuilder.DropIndex(
                name: "IX_Medicamento_Codigo_Barras",
                table: "Medicamento");

            migrationBuilder.AlterColumn<string>(
                name: "Prioridad",
                table: "Tipo_Alerta",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Rol",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Nit",
                table: "Proveedor",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Correo",
                table: "Persona",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Ci",
                table: "Persona",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Codigo_Barras",
                table: "Medicamento",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "Pais_Origen",
                table: "Laboratorio",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
