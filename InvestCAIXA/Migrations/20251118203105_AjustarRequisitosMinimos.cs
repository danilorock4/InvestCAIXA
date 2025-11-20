using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InvestCAIXA.Migrations
{
    /// <inheritdoc />
    public partial class AjustarRequisitosMinimos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProdutosInvestimento",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "MontanteMinimo", "PrazoMinimoDias" },
                values: new object[] { 500m, 30 });

            migrationBuilder.UpdateData(
                table: "ProdutosInvestimento",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "MontanteMinimo", "PrazoMinimoDias" },
                values: new object[] { 1000m, 90 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProdutosInvestimento",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "MontanteMinimo", "PrazoMinimoDias" },
                values: new object[] { 1000m, 180 });

            migrationBuilder.UpdateData(
                table: "ProdutosInvestimento",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "MontanteMinimo", "PrazoMinimoDias" },
                values: new object[] { 5000m, 365 });
        }
    }
}
