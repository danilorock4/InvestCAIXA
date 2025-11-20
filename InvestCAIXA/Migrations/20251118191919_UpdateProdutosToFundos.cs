using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InvestCAIXA.Migrations
{
    /// <inheritdoc />
    public partial class UpdateProdutosToFundos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProdutosInvestimento",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "MontanteMinimo", "Nome", "PrazoMaximoDias", "TaxaAnualPercent" },
                values: new object[] { 500m, "Fundo de Renda Fixa", 1825, 10.5m });

            migrationBuilder.UpdateData(
                table: "ProdutosInvestimento",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Nome", "PrazoMaximoDias", "PrazoMinimoDias", "TaxaAnualPercent" },
                values: new object[] { "Fundo Multimercado Moderado", 3650, 180, 14.0m });

            migrationBuilder.UpdateData(
                table: "ProdutosInvestimento",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Nome", "PrazoMinimoDias", "TaxaAnualPercent" },
                values: new object[] { "Fundo de Ações Agressivo", 365, 18.5m });

            migrationBuilder.InsertData(
                table: "ProdutosInvestimento",
                columns: new[] { "Id", "MontanteMinimo", "Nome", "PrazoMaximoDias", "PrazoMinimoDias", "PreferLiquidez", "TaxaAnualPercent" },
                values: new object[,]
                {
                    { 4, 1000m, "Fundo Imobiliário", 7300, 365, false, 12.0m },
                    { 5, 100m, "Fundo DI Liquidez Diária", 3650, 1, true, 9.0m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ProdutosInvestimento",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ProdutosInvestimento",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.UpdateData(
                table: "ProdutosInvestimento",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "MontanteMinimo", "Nome", "PrazoMaximoDias", "TaxaAnualPercent" },
                values: new object[] { 100m, "Poupança Simples", 3650, 3.0m });

            migrationBuilder.UpdateData(
                table: "ProdutosInvestimento",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Nome", "PrazoMaximoDias", "PrazoMinimoDias", "TaxaAnualPercent" },
                values: new object[] { "CDB Médio Prazo", 1825, 90, 7.5m });

            migrationBuilder.UpdateData(
                table: "ProdutosInvestimento",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Nome", "PrazoMinimoDias", "TaxaAnualPercent" },
                values: new object[] { "Fundo Agressivo", 180, 12.0m });
        }
    }
}
