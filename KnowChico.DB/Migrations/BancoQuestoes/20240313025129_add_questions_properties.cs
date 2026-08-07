using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KnowChico.DB.Migrations.BancoQuestoes
{
    public partial class add_questions_properties : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Banca",
                table: "Questao",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Cargo",
                table: "Questao",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Instituição",
                table: "Questao",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Nivel_Cargo",
                table: "Questao",
                type: "TEXT",
                maxLength: 50,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Banca",
                table: "Questao");

            migrationBuilder.DropColumn(
                name: "Cargo",
                table: "Questao");

            migrationBuilder.DropColumn(
                name: "Instituição",
                table: "Questao");

            migrationBuilder.DropColumn(
                name: "Nivel_Cargo",
                table: "Questao");
        }
    }
}
