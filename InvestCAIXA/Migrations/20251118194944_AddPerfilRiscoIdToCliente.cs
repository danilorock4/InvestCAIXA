using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InvestCAIXA.Migrations
{
    /// <inheritdoc />
    public partial class AddPerfilRiscoIdToCliente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PerfilRiscoId",
                table: "Clientes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_PerfilRiscoId",
                table: "Clientes",
                column: "PerfilRiscoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Clientes_PerfisRisco_PerfilRiscoId",
                table: "Clientes",
                column: "PerfilRiscoId",
                principalTable: "PerfisRisco",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clientes_PerfisRisco_PerfilRiscoId",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_PerfilRiscoId",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "PerfilRiscoId",
                table: "Clientes");
        }
    }
}
