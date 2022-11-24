using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KnowChico.DB.Migrations.BancoQuestoes
{
    public partial class Questao_Imagens_Completa : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Altura",
                table: "Questao_Imagens",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "AlturaMetrica",
                table: "Questao_Imagens",
                type: "TEXT",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CentrarHorizontal",
                table: "Questao_Imagens",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "DuasColunas",
                table: "Questao_Imagens",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<double>(
                name: "Largura",
                table: "Questao_Imagens",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "LarguraMetrica",
                table: "Questao_Imagens",
                type: "TEXT",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LegendaCurta",
                table: "Questao_Imagens",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LegendaLonga",
                table: "Questao_Imagens",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LegendaPosicao",
                table: "Questao_Imagens",
                type: "TEXT",
                maxLength: 7,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Posicao",
                table: "Questao_Imagens",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PosicaoFigura",
                table: "Questao_Imagens",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Rótulo",
                table: "Questao_Imagens",
                type: "TEXT",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Altura",
                table: "Questao_Imagens");

            migrationBuilder.DropColumn(
                name: "AlturaMetrica",
                table: "Questao_Imagens");

            migrationBuilder.DropColumn(
                name: "CentrarHorizontal",
                table: "Questao_Imagens");

            migrationBuilder.DropColumn(
                name: "DuasColunas",
                table: "Questao_Imagens");

            migrationBuilder.DropColumn(
                name: "Largura",
                table: "Questao_Imagens");

            migrationBuilder.DropColumn(
                name: "LarguraMetrica",
                table: "Questao_Imagens");

            migrationBuilder.DropColumn(
                name: "LegendaCurta",
                table: "Questao_Imagens");

            migrationBuilder.DropColumn(
                name: "LegendaLonga",
                table: "Questao_Imagens");

            migrationBuilder.DropColumn(
                name: "LegendaPosicao",
                table: "Questao_Imagens");

            migrationBuilder.DropColumn(
                name: "Posicao",
                table: "Questao_Imagens");

            migrationBuilder.DropColumn(
                name: "PosicaoFigura",
                table: "Questao_Imagens");

            migrationBuilder.DropColumn(
                name: "Rótulo",
                table: "Questao_Imagens");
        }
    }
}
