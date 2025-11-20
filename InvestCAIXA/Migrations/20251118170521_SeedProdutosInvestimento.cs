using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InvestCAIXA.Migrations
{
    /// <inheritdoc />
    public partial class SeedProdutosInvestimento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ProdutosInvestimento",
                columns: new[] { "Id", "MontanteMinimo", "Nome", "PrazoMaximoDias", "PrazoMinimoDias", "PreferLiquidez", "TaxaAnualPercent" },
                values: new object[,]
                {
                    { 1, 100m, "Poupança Simples", 3650, 30, true, 3.0m },
                    { 2, 1000m, "CDB Médio Prazo", 1825, 90, false, 7.5m },
                    { 3, 5000m, "Fundo Agressivo", 3650, 180, false, 12.0m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ProdutosInvestimento",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ProdutosInvestimento",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ProdutosInvestimento",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
