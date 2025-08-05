using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CapaEF.Migrations
{
    /// <inheritdoc />
    public partial class actualizacion_4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Gastos",
                newName: "GastoId");

            migrationBuilder.AddColumn<int>(
                name: "TipoGastoId",
                table: "Gastos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "tipoGastos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tipoGastos", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Gastos_TipoGastoId",
                table: "Gastos",
                column: "TipoGastoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Gastos_tipoGastos_TipoGastoId",
                table: "Gastos",
                column: "TipoGastoId",
                principalTable: "tipoGastos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gastos_tipoGastos_TipoGastoId",
                table: "Gastos");

            migrationBuilder.DropTable(
                name: "tipoGastos");

            migrationBuilder.DropIndex(
                name: "IX_Gastos_TipoGastoId",
                table: "Gastos");

            migrationBuilder.DropColumn(
                name: "TipoGastoId",
                table: "Gastos");

            migrationBuilder.RenameColumn(
                name: "GastoId",
                table: "Gastos",
                newName: "Id");
        }
    }
}
