using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KnowChico.DB.Migrations.BancoQuestoes
{
    public partial class AddCreationDate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "QuestionImageDate",
                table: "Questao_Imagens",
                type: "TEXT",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QuestionImageDate",
                table: "Questao_Imagens");
        }
    }
}
