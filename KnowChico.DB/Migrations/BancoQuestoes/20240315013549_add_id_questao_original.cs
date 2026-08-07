using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KnowChico.DB.Migrations.BancoQuestoes
{
    public partial class add_id_questao_original : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "IdQuestao_Original",
                table: "Questao",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Questao_IdQuestao_Original",
                table: "Questao",
                column: "IdQuestao_Original");

            migrationBuilder.AddForeignKey(
                name: "FK_Questao_Questao_Original",
                table: "Questao",
                column: "IdQuestao_Original",
                principalTable: "Questao",
                principalColumn: "IdQuestao");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Questao_Questao_Original",
                table: "Questao");

            migrationBuilder.DropIndex(
                name: "IX_Questao_IdQuestao_Original",
                table: "Questao");

            migrationBuilder.DropColumn(
                name: "IdQuestao_Original",
                table: "Questao");
        }
    }
}
