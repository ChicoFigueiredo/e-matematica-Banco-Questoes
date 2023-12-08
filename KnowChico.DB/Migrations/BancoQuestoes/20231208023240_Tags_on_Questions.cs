using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KnowChico.DB.Migrations.BancoQuestoes
{
    public partial class Tags_on_Questions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModified",
                table: "Publication",
                type: "datetime",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime",
                oldDefaultValueSql: "DATE('now')");

            migrationBuilder.CreateTable(
                name: "TagConhecimento",
                columns: table => new
                {
                    IdTagConhecimento = table.Column<int>(type: "INTEGER", nullable: false),
                    TagConhecimento = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TagConhecimento", x => x.IdTagConhecimento);
                });

            migrationBuilder.CreateTable(
                name: "QuestaoTagConhecimento",
                columns: table => new
                {
                    IdQuestaoTagConhecimento = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IdQuestao = table.Column<long>(type: "INTEGER", nullable: false),
                    IdTagConhecimento = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestaoTagConhecimento", x => x.IdQuestaoTagConhecimento);
                    table.ForeignKey(
                        name: "FK_QuestaoTagConhecimento_Questao",
                        column: x => x.IdQuestao,
                        principalTable: "Questao",
                        principalColumn: "IdQuestao");
                    table.ForeignKey(
                        name: "FK_QuestaoTagConhecimento_TagConhecimento",
                        column: x => x.IdTagConhecimento,
                        principalTable: "TagConhecimento",
                        principalColumn: "IdTagConhecimento");
                });

            migrationBuilder.CreateIndex(
                name: "IX_QuestaoTagConhecimento",
                table: "QuestaoTagConhecimento",
                columns: new[] { "IdQuestao", "IdTagConhecimento" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuestaoTagConhecimento_IdTagConhecimento",
                table: "QuestaoTagConhecimento",
                column: "IdTagConhecimento");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QuestaoTagConhecimento");

            migrationBuilder.DropTable(
                name: "TagConhecimento");

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModified",
                table: "Publication",
                type: "datetime",
                nullable: false,
                defaultValueSql: "DATE('now')",
                oldClrType: typeof(DateTime),
                oldType: "datetime");
        }
    }
}
