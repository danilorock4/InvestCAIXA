using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InvestCAIXA.Migrations
{
    /// <inheritdoc />
    public partial class AddProdutoInvestimentoTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProdutosInvestimento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaxaAnualPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MontanteMinimo = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PrazoMinimoDias = table.Column<int>(type: "int", nullable: false),
                    PrazoMaximoDias = table.Column<int>(type: "int", nullable: false),
                    PreferLiquidez = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProdutosInvestimento", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProdutosInvestimento");
        }
    }
}
