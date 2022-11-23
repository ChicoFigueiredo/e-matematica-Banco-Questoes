using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KnowChico.DB.Migrations.BancoQuestoes
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Author",
                columns: table => new
                {
                    idAuthor = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AuthorName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    SortAuthorName = table.Column<string>(type: "TEXT", maxLength: 220, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Autores", x => x.idAuthor);
                });

            migrationBuilder.CreateTable(
                name: "BibliotecasCalibre",
                columns: table => new
                {
                    idCalibreDB = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CalibeName = table.Column<string>(type: "TEXT", nullable: true),
                    Path = table.Column<string>(type: "TEXT", nullable: true),
                    FullPath = table.Column<string>(type: "TEXT", nullable: true),
                    IsSelected = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BibliotecasCalibre", x => x.idCalibreDB);
                });

            migrationBuilder.CreateTable(
                name: "Editor",
                columns: table => new
                {
                    Editora = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Editores", x => x.Editora);
                });

            migrationBuilder.CreateTable(
                name: "Format",
                columns: table => new
                {
                    Format = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    FormatName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Format", x => x.Format);
                });

            migrationBuilder.CreateTable(
                name: "Publication",
                columns: table => new
                {
                    idPublication = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PublicationName = table.Column<string>(type: "TEXT", nullable: true),
                    SortPublicationName = table.Column<string>(type: "TEXT", nullable: true),
                    PublicationDate = table.Column<DateTime>(type: "date", nullable: true),
                    PublicationSeries = table.Column<short>(type: "INTEGER", nullable: true),
                    AuthorSort = table.Column<string>(type: "TEXT", nullable: true),
                    ISBN = table.Column<string>(type: "TEXT", nullable: true),
                    ICCN = table.Column<string>(type: "TEXT", nullable: true),
                    Path = table.Column<string>(type: "TEXT", nullable: true),
                    Flags = table.Column<long>(type: "INTEGER", nullable: true),
                    UUID = table.Column<Guid>(type: "TEXT", nullable: false),
                    HasCover = table.Column<bool>(type: "INTEGER", nullable: true, defaultValueSql: "((0))"),
                    LastModified = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "DATE('now')"),
                    Notes = table.Column<string>(type: "TEXT", nullable: true),
                    PublicationNick = table.Column<string>(type: "TEXT", maxLength: 40, nullable: true),
                    CoverPath = table.Column<string>(type: "TEXT", nullable: true),
                    IncludeDate = table.Column<DateTime>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Publicacao", x => x.idPublication);
                });

            migrationBuilder.CreateTable(
                name: "Publisher",
                columns: table => new
                {
                    idPublisher = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PublisherName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    PublisherSortName = table.Column<string>(type: "TEXT", maxLength: 220, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Publisher", x => x.idPublisher);
                });

            migrationBuilder.CreateTable(
                name: "Questao_Dificuldade",
                columns: table => new
                {
                    Dificuldade = table.Column<byte>(type: "INTEGER", nullable: false),
                    Nome_Dificuldade = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Apelido_Dificuldade = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questao_Dificuldade", x => x.Dificuldade);
                });

            migrationBuilder.CreateTable(
                name: "Questao_Tipo",
                columns: table => new
                {
                    TipoQuestao = table.Column<short>(type: "INTEGER", nullable: false),
                    Nome_TipoQuestao = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Apelido_TipoQuestao = table.Column<string>(type: "TEXT", fixedLength: true, maxLength: 12, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questao_Tipo", x => x.TipoQuestao);
                });

            migrationBuilder.CreateTable(
                name: "Questoes_Numeracao",
                columns: table => new
                {
                    Numeracao = table.Column<byte>(type: "INTEGER", nullable: false),
                    Nome_Numeracao = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Apelido_Numeracao = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questoes_Numeracao", x => x.Numeracao);
                });

            migrationBuilder.CreateTable(
                name: "Tag",
                columns: table => new
                {
                    idTag = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TagName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tag", x => x.idTag);
                });

            migrationBuilder.CreateTable(
                name: "PublicationAuthor",
                columns: table => new
                {
                    idPublicationAutor = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    idPublication = table.Column<long>(type: "INTEGER", nullable: false),
                    idAuthor = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicacaoAutor", x => x.idPublicationAutor);
                    table.ForeignKey(
                        name: "FK_PublicacaoAutor_Autores",
                        column: x => x.idAuthor,
                        principalTable: "Author",
                        principalColumn: "idAuthor");
                    table.ForeignKey(
                        name: "FK_PublicacaoAutor_Publicacao",
                        column: x => x.idPublication,
                        principalTable: "Publication",
                        principalColumn: "idPublication",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PublicationCalibreDB",
                columns: table => new
                {
                    idPublicationCalibreDB = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    idPublication = table.Column<long>(type: "INTEGER", nullable: false),
                    idCalibreDB = table.Column<int>(type: "INTEGER", nullable: false),
                    idCalibreDBNavigationidCalibreDB = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicacaoCalibreDB", x => x.idPublicationCalibreDB);
                    table.ForeignKey(
                        name: "FK_PublicacaoCalibreDB_Publicacao",
                        column: x => x.idPublication,
                        principalTable: "Publication",
                        principalColumn: "idPublication",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PublicationCalibreDB_BibliotecasCalibre_idCalibreDBNavigationidCalibreDB",
                        column: x => x.idCalibreDBNavigationidCalibreDB,
                        principalTable: "BibliotecasCalibre",
                        principalColumn: "idCalibreDB");
                });

            migrationBuilder.CreateTable(
                name: "PublicationFormats",
                columns: table => new
                {
                    idPublicationFormats = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    idPublication = table.Column<long>(type: "INTEGER", nullable: false),
                    Format = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    FullPathDocument = table.Column<string>(type: "TEXT", nullable: true),
                    SizeInBytes = table.Column<long>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicationFormats", x => x.idPublicationFormats);
                    table.ForeignKey(
                        name: "FK_PublicationFormats_Format",
                        column: x => x.Format,
                        principalTable: "Format",
                        principalColumn: "Format");
                    table.ForeignKey(
                        name: "FK_PublicationFormats_Publication",
                        column: x => x.idPublication,
                        principalTable: "Publication",
                        principalColumn: "idPublication",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PublicationPublisher",
                columns: table => new
                {
                    idPublicationPublisher = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    idPublication = table.Column<long>(type: "INTEGER", nullable: false),
                    idPublisher = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicationPublisher", x => x.idPublicationPublisher);
                    table.ForeignKey(
                        name: "FK_PublicationPublisher_Publication",
                        column: x => x.idPublication,
                        principalTable: "Publication",
                        principalColumn: "idPublication",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PublicationPublisher_Publisher",
                        column: x => x.idPublisher,
                        principalTable: "Publisher",
                        principalColumn: "idPublisher");
                });

            migrationBuilder.CreateTable(
                name: "Questao",
                columns: table => new
                {
                    IdQuestao = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IdQuestao_Pai = table.Column<long>(type: "INTEGER", nullable: true),
                    Nivel = table.Column<byte>(type: "INTEGER", nullable: false),
                    idPublication = table.Column<long>(type: "INTEGER", nullable: true),
                    Ordem = table.Column<int>(type: "INTEGER", nullable: false),
                    Apelido = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Ano = table.Column<short>(type: "INTEGER", nullable: true),
                    Publicacao = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Editora = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Correta = table.Column<bool>(type: "INTEGER", nullable: false),
                    TipoQuestao = table.Column<short>(type: "INTEGER", nullable: false, defaultValueSql: "((1))"),
                    latexOrigin = table.Column<string>(type: "TEXT", nullable: true),
                    latexQuestao = table.Column<string>(type: "TEXT", nullable: true),
                    latexResposta = table.Column<string>(type: "TEXT", nullable: true),
                    Path = table.Column<string>(type: "TEXT", nullable: true),
                    imgGerada = table.Column<byte[]>(type: "BLOB", nullable: true),
                    imgOriginal = table.Column<byte[]>(type: "BLOB", nullable: true),
                    Deleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    Dificuldade = table.Column<byte>(type: "INTEGER", nullable: false, defaultValueSql: "((5))"),
                    Numeracao_Original = table.Column<string>(type: "TEXT", maxLength: 10, nullable: true),
                    IsExpanded = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsSelected = table.Column<bool>(type: "INTEGER", nullable: false),
                    Numeracao = table.Column<byte>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questoes", x => x.IdQuestao);
                    table.ForeignKey(
                        name: "FK_Questao_Editor",
                        column: x => x.Editora,
                        principalTable: "Editor",
                        principalColumn: "Editora");
                    table.ForeignKey(
                        name: "FK_Questao_Publication",
                        column: x => x.idPublication,
                        principalTable: "Publication",
                        principalColumn: "idPublication");
                    table.ForeignKey(
                        name: "FK_Questao_Questao",
                        column: x => x.IdQuestao_Pai,
                        principalTable: "Questao",
                        principalColumn: "IdQuestao");
                    table.ForeignKey(
                        name: "FK_Questao_Questao_Dificuldade",
                        column: x => x.Dificuldade,
                        principalTable: "Questao_Dificuldade",
                        principalColumn: "Dificuldade");
                    table.ForeignKey(
                        name: "FK_Questao_Questao_Tipo",
                        column: x => x.TipoQuestao,
                        principalTable: "Questao_Tipo",
                        principalColumn: "TipoQuestao");
                    table.ForeignKey(
                        name: "FK_Questao_Questoes_Numeracao",
                        column: x => x.Numeracao,
                        principalTable: "Questoes_Numeracao",
                        principalColumn: "Numeracao");
                });

            migrationBuilder.CreateTable(
                name: "PublicationTag",
                columns: table => new
                {
                    idPublicationTag = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    idPublication = table.Column<long>(type: "INTEGER", nullable: false),
                    idTag = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicationTag", x => x.idPublicationTag);
                    table.ForeignKey(
                        name: "FK_PublicationTag_Publication",
                        column: x => x.idPublication,
                        principalTable: "Publication",
                        principalColumn: "idPublication",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PublicationTag_Tag",
                        column: x => x.idTag,
                        principalTable: "Tag",
                        principalColumn: "idTag");
                });

            migrationBuilder.CreateTable(
                name: "Questao_Imagens",
                columns: table => new
                {
                    IdQuestao_Imagem = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IdQuestao = table.Column<long>(type: "INTEGER", nullable: false),
                    HashTagLabel = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Path = table.Column<string>(type: "TEXT", nullable: true),
                    ImageContent = table.Column<byte[]>(type: "BLOB", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questao_Imagens", x => x.IdQuestao_Imagem);
                    table.ForeignKey(
                        name: "FK_Questao_Imagens_Questao",
                        column: x => x.IdQuestao,
                        principalTable: "Questao",
                        principalColumn: "IdQuestao");
                });

            migrationBuilder.CreateTable(
                name: "Questao_Itens",
                columns: table => new
                {
                    IdQuestao_Itens = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IdQuestao = table.Column<long>(type: "INTEGER", nullable: false),
                    Ordem = table.Column<short>(type: "INTEGER", nullable: false),
                    Marcacao = table.Column<string>(type: "TEXT", maxLength: 5, nullable: false, defaultValueSql: "('')"),
                    Correta = table.Column<bool>(type: "INTEGER", nullable: false),
                    latexOrigin = table.Column<string>(type: "TEXT", nullable: true, defaultValueSql: "('')"),
                    latexItem = table.Column<string>(type: "TEXT", nullable: true, defaultValueSql: "('')"),
                    latexResposta = table.Column<string>(type: "TEXT", nullable: true, defaultValueSql: "('')")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questoes_Itens", x => x.IdQuestao_Itens);
                    table.ForeignKey(
                        name: "FK_Questoes_Itens_Questoes",
                        column: x => x.IdQuestao,
                        principalTable: "Questao",
                        principalColumn: "IdQuestao",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Format",
                columns: new[] { "Format", "FormatName" },
                values: new object[] { "azw3", "Kindle AZW3" });

            migrationBuilder.InsertData(
                table: "Format",
                columns: new[] { "Format", "FormatName" },
                values: new object[] { "azw4", "Kindle AZW4" });

            migrationBuilder.InsertData(
                table: "Format",
                columns: new[] { "Format", "FormatName" },
                values: new object[] { "cbr", "Gibi CBR" });

            migrationBuilder.InsertData(
                table: "Format",
                columns: new[] { "Format", "FormatName" },
                values: new object[] { "chm", "Help CHM" });

            migrationBuilder.InsertData(
                table: "Format",
                columns: new[] { "Format", "FormatName" },
                values: new object[] { "epub", "E-Pub" });

            migrationBuilder.InsertData(
                table: "Format",
                columns: new[] { "Format", "FormatName" },
                values: new object[] { "kfx", "Kindle FX" });

            migrationBuilder.InsertData(
                table: "Format",
                columns: new[] { "Format", "FormatName" },
                values: new object[] { "mobi", "Kindle Mobi" });

            migrationBuilder.InsertData(
                table: "Format",
                columns: new[] { "Format", "FormatName" },
                values: new object[] { "pdf", "PDF" });

            migrationBuilder.InsertData(
                table: "Questao_Dificuldade",
                columns: new[] { "Dificuldade", "Apelido_Dificuldade", "Nome_Dificuldade" },
                values: new object[] { (byte)0, "Muito Fácil", "Muito Fácil" });

            migrationBuilder.InsertData(
                table: "Questao_Dificuldade",
                columns: new[] { "Dificuldade", "Apelido_Dificuldade", "Nome_Dificuldade" },
                values: new object[] { (byte)2, "Fácil", "Fácil" });

            migrationBuilder.InsertData(
                table: "Questao_Dificuldade",
                columns: new[] { "Dificuldade", "Apelido_Dificuldade", "Nome_Dificuldade" },
                values: new object[] { (byte)5, "Médio", "Médio" });

            migrationBuilder.InsertData(
                table: "Questao_Dificuldade",
                columns: new[] { "Dificuldade", "Apelido_Dificuldade", "Nome_Dificuldade" },
                values: new object[] { (byte)7, "Difícil", "Difícil" });

            migrationBuilder.InsertData(
                table: "Questao_Dificuldade",
                columns: new[] { "Dificuldade", "Apelido_Dificuldade", "Nome_Dificuldade" },
                values: new object[] { (byte)10, "Muito Difícil", "Muito Difícil" });

            migrationBuilder.InsertData(
                table: "Questao_Tipo",
                columns: new[] { "TipoQuestao", "Apelido_TipoQuestao", "Nome_TipoQuestao" },
                values: new object[] { (short)-10, "Capítulo   ", "Capitulo" });

            migrationBuilder.InsertData(
                table: "Questao_Tipo",
                columns: new[] { "TipoQuestao", "Apelido_TipoQuestao", "Nome_TipoQuestao" },
                values: new object[] { (short)-9, "Seção      ", "Seção" });

            migrationBuilder.InsertData(
                table: "Questao_Tipo",
                columns: new[] { "TipoQuestao", "Apelido_TipoQuestao", "Nome_TipoQuestao" },
                values: new object[] { (short)-8, "SubSeção   ", "SubSeção" });

            migrationBuilder.InsertData(
                table: "Questao_Tipo",
                columns: new[] { "TipoQuestao", "Apelido_TipoQuestao", "Nome_TipoQuestao" },
                values: new object[] { (short)-7, "SubSubSeçã0", "SubSubSeção" });

            migrationBuilder.InsertData(
                table: "Questao_Tipo",
                columns: new[] { "TipoQuestao", "Apelido_TipoQuestao", "Nome_TipoQuestao" },
                values: new object[] { (short)-1, "Grupo      ", "Grupo de Questões" });

            migrationBuilder.InsertData(
                table: "Questao_Tipo",
                columns: new[] { "TipoQuestao", "Apelido_TipoQuestao", "Nome_TipoQuestao" },
                values: new object[] { (short)1, "Discursiva ", "Discursiva" });

            migrationBuilder.InsertData(
                table: "Questao_Tipo",
                columns: new[] { "TipoQuestao", "Apelido_TipoQuestao", "Nome_TipoQuestao" },
                values: new object[] { (short)2, "5 itens    ", "5 Alternativas" });

            migrationBuilder.InsertData(
                table: "Questao_Tipo",
                columns: new[] { "TipoQuestao", "Apelido_TipoQuestao", "Nome_TipoQuestao" },
                values: new object[] { (short)3, "V/F        ", "Classifique em Verdadeiro/Falso" });

            migrationBuilder.InsertData(
                table: "Questao_Tipo",
                columns: new[] { "TipoQuestao", "Apelido_TipoQuestao", "Nome_TipoQuestao" },
                values: new object[] { (short)4, "Resolva    ", "Resolva os itens" });

            migrationBuilder.InsertData(
                table: "Questao_Tipo",
                columns: new[] { "TipoQuestao", "Apelido_TipoQuestao", "Nome_TipoQuestao" },
                values: new object[] { (short)5, "CESPE      ", "Padrão CESPE" });

            migrationBuilder.InsertData(
                table: "Questao_Tipo",
                columns: new[] { "TipoQuestao", "Apelido_TipoQuestao", "Nome_TipoQuestao" },
                values: new object[] { (short)6, "Múltipla   ", "Múltiplas Questões Certas" });

            migrationBuilder.InsertData(
                table: "Questao_Tipo",
                columns: new[] { "TipoQuestao", "Apelido_TipoQuestao", "Nome_TipoQuestao" },
                values: new object[] { (short)7, "Somatório  ", "Somatório de Itens Certos" });

            migrationBuilder.InsertData(
                table: "Questoes_Numeracao",
                columns: new[] { "Numeracao", "Apelido_Numeracao", "Nome_Numeracao" },
                values: new object[] { (byte)0, "Normal", "Numeração Indo Arábica" });

            migrationBuilder.InsertData(
                table: "Questoes_Numeracao",
                columns: new[] { "Numeracao", "Apelido_Numeracao", "Nome_Numeracao" },
                values: new object[] { (byte)13, "Romano", "Numeração Romana" });

            migrationBuilder.InsertData(
                table: "Questoes_Numeracao",
                columns: new[] { "Numeracao", "Apelido_Numeracao", "Nome_Numeracao" },
                values: new object[] { (byte)27, "Letras", "Letras" });

            migrationBuilder.CreateIndex(
                name: "IX_Author",
                table: "Author",
                column: "AuthorName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PublicacaoAutor",
                table: "PublicationAuthor",
                columns: new[] { "idAuthor", "idPublication" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PublicationAuthor_idPublication",
                table: "PublicationAuthor",
                column: "idPublication");

            migrationBuilder.CreateIndex(
                name: "IX_PublicacaoCalibreDB",
                table: "PublicationCalibreDB",
                columns: new[] { "idCalibreDB", "idPublication" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PublicationCalibreDB_idCalibreDBNavigationidCalibreDB",
                table: "PublicationCalibreDB",
                column: "idCalibreDBNavigationidCalibreDB");

            migrationBuilder.CreateIndex(
                name: "IX_PublicationCalibreDB_idPublication",
                table: "PublicationCalibreDB",
                column: "idPublication");

            migrationBuilder.CreateIndex(
                name: "IX_PublicationFormats",
                table: "PublicationFormats",
                columns: new[] { "idPublication", "Format" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PublicationFormats_Format",
                table: "PublicationFormats",
                column: "Format");

            migrationBuilder.CreateIndex(
                name: "IX_PublicationPublisher",
                table: "PublicationPublisher",
                columns: new[] { "idPublication", "idPublisher" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PublicationPublisher_idPublisher",
                table: "PublicationPublisher",
                column: "idPublisher");

            migrationBuilder.CreateIndex(
                name: "IX_PublicationTag",
                table: "PublicationTag",
                columns: new[] { "idPublication", "idTag" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PublicationTag_idTag",
                table: "PublicationTag",
                column: "idTag");

            migrationBuilder.CreateIndex(
                name: "IX_Questao_Dificuldade",
                table: "Questao",
                column: "Dificuldade");

            migrationBuilder.CreateIndex(
                name: "IX_Questao_Editora",
                table: "Questao",
                column: "Editora");

            migrationBuilder.CreateIndex(
                name: "IX_Questao_idPublication",
                table: "Questao",
                column: "idPublication");

            migrationBuilder.CreateIndex(
                name: "IX_Questao_IdQuestao_Pai",
                table: "Questao",
                column: "IdQuestao_Pai");

            migrationBuilder.CreateIndex(
                name: "IX_Questao_Numeracao",
                table: "Questao",
                column: "Numeracao");

            migrationBuilder.CreateIndex(
                name: "IX_Questao_TipoQuestao",
                table: "Questao",
                column: "TipoQuestao");

            migrationBuilder.CreateIndex(
                name: "IX_Questao_Imagens_IdQuestao",
                table: "Questao_Imagens",
                column: "IdQuestao");

            migrationBuilder.CreateIndex(
                name: "IX_Questao_Itens_IdQuestao",
                table: "Questao_Itens",
                column: "IdQuestao");

            migrationBuilder.CreateIndex(
                name: "IX_Tag",
                table: "Tag",
                column: "idTag",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PublicationAuthor");

            migrationBuilder.DropTable(
                name: "PublicationCalibreDB");

            migrationBuilder.DropTable(
                name: "PublicationFormats");

            migrationBuilder.DropTable(
                name: "PublicationPublisher");

            migrationBuilder.DropTable(
                name: "PublicationTag");

            migrationBuilder.DropTable(
                name: "Questao_Imagens");

            migrationBuilder.DropTable(
                name: "Questao_Itens");

            migrationBuilder.DropTable(
                name: "Author");

            migrationBuilder.DropTable(
                name: "BibliotecasCalibre");

            migrationBuilder.DropTable(
                name: "Format");

            migrationBuilder.DropTable(
                name: "Publisher");

            migrationBuilder.DropTable(
                name: "Tag");

            migrationBuilder.DropTable(
                name: "Questao");

            migrationBuilder.DropTable(
                name: "Editor");

            migrationBuilder.DropTable(
                name: "Publication");

            migrationBuilder.DropTable(
                name: "Questao_Dificuldade");

            migrationBuilder.DropTable(
                name: "Questao_Tipo");

            migrationBuilder.DropTable(
                name: "Questoes_Numeracao");
        }
    }
}
