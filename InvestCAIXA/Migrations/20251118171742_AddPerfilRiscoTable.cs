using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InvestCAIXA.Migrations
{
    /// <inheritdoc />
    public partial class AddPerfilRiscoTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PerfisRisco",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PontuacaoMin = table.Column<int>(type: "int", nullable: false),
                    PontuacaoMax = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerfisRisco", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "PerfisRisco",
                columns: new[] { "Id", "Descricao", "Nome", "PontuacaoMax", "PontuacaoMin" },
                values: new object[,]
                {
                    { 1, "Prioriza segurança e liquidez.", "Conservador", 9, 5 },
                    { 2, "Busca equilíbrio entre risco e retorno.", "Moderado", 17, 10 },
                    { 3, "Aceita alta volatilidade para buscar maiores ganhos.", "Arrojado", 25, 18 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PerfisRisco");
        }
    }
}
