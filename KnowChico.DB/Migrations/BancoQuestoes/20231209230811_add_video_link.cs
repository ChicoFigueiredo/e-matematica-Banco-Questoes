using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KnowChico.DB.Migrations.BancoQuestoes
{
    public partial class add_video_link : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VideoLink",
                table: "Questao",
                type: "TEXT",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VideoLink",
                table: "Questao");
        }
    }
}
