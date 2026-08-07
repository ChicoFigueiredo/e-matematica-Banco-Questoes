using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace z_Temp_DB.Models.BancoQuestoes
{
    public partial class dbBancoQuestoes : DbContext
    {
        public dbBancoQuestoes()
        {
        }

        public dbBancoQuestoes(DbContextOptions<dbBancoQuestoes> options)
            : base(options)
        {
        }

        public virtual DbSet<Author> Author { get; set; } = null!;
        public virtual DbSet<BibliotecasCalibre> BibliotecasCalibre { get; set; } = null!;
        public virtual DbSet<Editor> Editor { get; set; } = null!;
        public virtual DbSet<Format> Format { get; set; } = null!;
        public virtual DbSet<Publication> Publication { get; set; } = null!;
        public virtual DbSet<PublicationAuthor> PublicationAuthor { get; set; } = null!;
        public virtual DbSet<PublicationCalibreDB> PublicationCalibreDB { get; set; } = null!;
        public virtual DbSet<PublicationFormats> PublicationFormats { get; set; } = null!;
        public virtual DbSet<PublicationPublisher> PublicationPublisher { get; set; } = null!;
        public virtual DbSet<PublicationTag> PublicationTag { get; set; } = null!;
        public virtual DbSet<Publisher> Publisher { get; set; } = null!;
        public virtual DbSet<Questao> Questao { get; set; } = null!;
        public virtual DbSet<QuestaoTagConhecimento> QuestaoTagConhecimento { get; set; } = null!;
        public virtual DbSet<Questao_Dificuldade> Questao_Dificuldade { get; set; } = null!;
        public virtual DbSet<Questao_Imagens> Questao_Imagens { get; set; } = null!;
        public virtual DbSet<Questao_Itens> Questao_Itens { get; set; } = null!;
        public virtual DbSet<Questao_Tipo> Questao_Tipo { get; set; } = null!;
        public virtual DbSet<Questoes_Numeracao> Questoes_Numeracao { get; set; } = null!;
        public virtual DbSet<Tag> Tag { get; set; } = null!;
        public virtual DbSet<TagConhecimento> TagConhecimento { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=(LocalDB)\\MSSQLLocalDB;Database=BancoQuestoes;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Author>(entity =>
            {
                entity.HasKey(e => e.idAuthor)
                    .HasName("PK_Autores");

                entity.HasIndex(e => e.AuthorName, "IX_Author")
                    .IsUnique()
                    .HasFilter("([AuthorName] IS NOT NULL)");

                entity.Property(e => e.AuthorName).HasMaxLength(200);

                entity.Property(e => e.SortAuthorName).HasMaxLength(220);
            });

            modelBuilder.Entity<BibliotecasCalibre>(entity =>
            {
                entity.HasKey(e => e.idCalibreDB);
            });

            modelBuilder.Entity<Editor>(entity =>
            {
                entity.HasKey(e => e.Editora)
                    .HasName("PK_Editores");

                entity.Property(e => e.Editora).HasMaxLength(20);

                entity.Property(e => e.Nome).HasMaxLength(100);
            });

            modelBuilder.Entity<Format>(entity =>
            {
                entity.HasKey(e => e.Format1);

                entity.Property(e => e.Format1)
                    .HasMaxLength(10)
                    .HasColumnName("Format");

                entity.Property(e => e.FormatName).HasMaxLength(100);
            });

            modelBuilder.Entity<Publication>(entity =>
            {
                entity.HasKey(e => e.idPublication)
                    .HasName("PK_Publicacao");

                entity.Property(e => e.HasCover).HasDefaultValueSql("((0))");

                entity.Property(e => e.IncludeDate).HasColumnType("date");

                entity.Property(e => e.LastModified).HasColumnType("datetime");

                entity.Property(e => e.PublicationDate).HasColumnType("date");

                entity.Property(e => e.PublicationNick).HasMaxLength(40);
            });

            modelBuilder.Entity<PublicationAuthor>(entity =>
            {
                entity.HasKey(e => e.idPublicationAutor)
                    .HasName("PK_PublicacaoAutor");

                entity.HasIndex(e => new { e.idAuthor, e.idPublication }, "IX_PublicacaoAutor")
                    .IsUnique();

                entity.HasIndex(e => e.idPublication, "IX_PublicationAuthor_idPublication");

                entity.HasOne(d => d.idAuthorNavigation)
                    .WithMany(p => p.PublicationAuthor)
                    .HasForeignKey(d => d.idAuthor)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PublicacaoAutor_Autores");

                entity.HasOne(d => d.idPublicationNavigation)
                    .WithMany(p => p.PublicationAuthor)
                    .HasForeignKey(d => d.idPublication)
                    .HasConstraintName("FK_PublicacaoAutor_Publicacao");
            });

            modelBuilder.Entity<PublicationCalibreDB>(entity =>
            {
                entity.HasKey(e => e.idPublicationCalibreDB)
                    .HasName("PK_PublicacaoCalibreDB");

                entity.HasIndex(e => new { e.idCalibreDB, e.idPublication }, "IX_PublicacaoCalibreDB")
                    .IsUnique();

                entity.HasIndex(e => e.idCalibreDBNavigationidCalibreDB, "IX_PublicationCalibreDB_idCalibreDBNavigationidCalibreDB");

                entity.HasIndex(e => e.idPublication, "IX_PublicationCalibreDB_idPublication");

                entity.HasOne(d => d.idCalibreDBNavigationidCalibreDBNavigation)
                    .WithMany(p => p.PublicationCalibreDB)
                    .HasForeignKey(d => d.idCalibreDBNavigationidCalibreDB);

                entity.HasOne(d => d.idPublicationNavigation)
                    .WithMany(p => p.PublicationCalibreDB)
                    .HasForeignKey(d => d.idPublication)
                    .HasConstraintName("FK_PublicacaoCalibreDB_Publicacao");
            });

            modelBuilder.Entity<PublicationFormats>(entity =>
            {
                entity.HasKey(e => e.idPublicationFormats);

                entity.HasIndex(e => new { e.idPublication, e.Format }, "IX_PublicationFormats")
                    .IsUnique();

                entity.HasIndex(e => e.Format, "IX_PublicationFormats_Format");

                entity.Property(e => e.Format).HasMaxLength(10);

                entity.HasOne(d => d.FormatNavigation)
                    .WithMany(p => p.PublicationFormats)
                    .HasForeignKey(d => d.Format)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PublicationFormats_Format");

                entity.HasOne(d => d.idPublicationNavigation)
                    .WithMany(p => p.PublicationFormats)
                    .HasForeignKey(d => d.idPublication)
                    .HasConstraintName("FK_PublicationFormats_Publication");
            });

            modelBuilder.Entity<PublicationPublisher>(entity =>
            {
                entity.HasKey(e => e.idPublicationPublisher);

                entity.HasIndex(e => new { e.idPublication, e.idPublisher }, "IX_PublicationPublisher")
                    .IsUnique();

                entity.HasIndex(e => e.idPublisher, "IX_PublicationPublisher_idPublisher");

                entity.HasOne(d => d.idPublicationNavigation)
                    .WithMany(p => p.PublicationPublisher)
                    .HasForeignKey(d => d.idPublication)
                    .HasConstraintName("FK_PublicationPublisher_Publication");

                entity.HasOne(d => d.idPublisherNavigation)
                    .WithMany(p => p.PublicationPublisher)
                    .HasForeignKey(d => d.idPublisher)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PublicationPublisher_Publisher");
            });

            modelBuilder.Entity<PublicationTag>(entity =>
            {
                entity.HasKey(e => e.idPublicationTag);

                entity.HasIndex(e => new { e.idPublication, e.idTag }, "IX_PublicationTag")
                    .IsUnique();

                entity.HasIndex(e => e.idTag, "IX_PublicationTag_idTag");

                entity.HasOne(d => d.idPublicationNavigation)
                    .WithMany(p => p.PublicationTag)
                    .HasForeignKey(d => d.idPublication)
                    .HasConstraintName("FK_PublicationTag_Publication");

                entity.HasOne(d => d.idTagNavigation)
                    .WithMany(p => p.PublicationTag)
                    .HasForeignKey(d => d.idTag)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PublicationTag_Tag");
            });

            modelBuilder.Entity<Publisher>(entity =>
            {
                entity.HasKey(e => e.idPublisher);

                entity.Property(e => e.PublisherName).HasMaxLength(200);

                entity.Property(e => e.PublisherSortName).HasMaxLength(220);
            });

            modelBuilder.Entity<Questao>(entity =>
            {
                entity.HasKey(e => e.IdQuestao)
                    .HasName("PK_Questoes");

                entity.HasIndex(e => e.Dificuldade, "IX_Questao_Dificuldade");

                entity.HasIndex(e => e.Editora, "IX_Questao_Editora");

                entity.HasIndex(e => e.IdQuestao_Pai, "IX_Questao_IdQuestao_Pai");

                entity.HasIndex(e => e.Numeracao, "IX_Questao_Numeracao");

                entity.HasIndex(e => e.TipoQuestao, "IX_Questao_TipoQuestao");

                entity.HasIndex(e => e.idPublication, "IX_Questao_idPublication");

                entity.Property(e => e.Apelido).HasMaxLength(50);

                entity.Property(e => e.Dificuldade).HasDefaultValueSql("((5))");

                entity.Property(e => e.Editora).HasMaxLength(20);

                entity.Property(e => e.Numeracao_Original).HasMaxLength(10);

                entity.Property(e => e.Publicacao).HasMaxLength(20);

                entity.Property(e => e.TipoQuestao).HasDefaultValueSql("((1))");

                entity.HasOne(d => d.DificuldadeNavigation)
                    .WithMany(p => p.Questao)
                    .HasForeignKey(d => d.Dificuldade)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Questao_Questao_Dificuldade");

                entity.HasOne(d => d.EditoraNavigation)
                    .WithMany(p => p.Questao)
                    .HasForeignKey(d => d.Editora)
                    .HasConstraintName("FK_Questao_Editor");

                entity.HasOne(d => d.IdQuestao_PaiNavigation)
                    .WithMany(p => p.InverseIdQuestao_PaiNavigation)
                    .HasForeignKey(d => d.IdQuestao_Pai)
                    .HasConstraintName("FK_Questao_Questao");

                entity.HasOne(d => d.NumeracaoNavigation)
                    .WithMany(p => p.Questao)
                    .HasForeignKey(d => d.Numeracao)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Questao_Questoes_Numeracao");

                entity.HasOne(d => d.TipoQuestaoNavigation)
                    .WithMany(p => p.Questao)
                    .HasForeignKey(d => d.TipoQuestao)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Questao_Questao_Tipo");

                entity.HasOne(d => d.idPublicationNavigation)
                    .WithMany(p => p.Questao)
                    .HasForeignKey(d => d.idPublication)
                    .HasConstraintName("FK_Questao_Publication");
            });

            modelBuilder.Entity<QuestaoTagConhecimento>(entity =>
            {
                entity.HasKey(e => e.IdQuestaoTagConhecimento);

                entity.HasIndex(e => new { e.IdQuestao, e.IdTagConhecimento }, "IX_QuestaoTagConhecimento")
                    .IsUnique();

                entity.HasOne(d => d.IdQuestaoNavigation)
                    .WithMany(p => p.QuestaoTagConhecimento)
                    .HasForeignKey(d => d.IdQuestao)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_QuestaoTagConhecimento_Questao");

                entity.HasOne(d => d.IdTagConhecimentoNavigation)
                    .WithMany(p => p.QuestaoTagConhecimento)
                    .HasForeignKey(d => d.IdTagConhecimento)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_QuestaoTagConhecimento_TagConhecimento");
            });

            modelBuilder.Entity<Questao_Dificuldade>(entity =>
            {
                entity.HasKey(e => e.Dificuldade);

                entity.Property(e => e.Apelido_Dificuldade).HasMaxLength(20);

                entity.Property(e => e.Nome_Dificuldade).HasMaxLength(50);
            });

            modelBuilder.Entity<Questao_Imagens>(entity =>
            {
                entity.HasKey(e => e.IdQuestao_Imagem);

                entity.HasIndex(e => e.IdQuestao, "IX_Questao_Imagens_IdQuestao");

                entity.Property(e => e.AlturaMetrica).HasMaxLength(20);

                entity.Property(e => e.HashTagLabel).HasMaxLength(50);

                entity.Property(e => e.LarguraMetrica).HasMaxLength(20);

                entity.Property(e => e.LegendaPosicao).HasMaxLength(7);

                entity.HasOne(d => d.IdQuestaoNavigation)
                    .WithMany(p => p.Questao_Imagens)
                    .HasForeignKey(d => d.IdQuestao)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Questao_Imagens_Questao");
            });

            modelBuilder.Entity<Questao_Itens>(entity =>
            {
                entity.HasKey(e => e.IdQuestao_Itens)
                    .HasName("PK_Questoes_Itens");

                entity.HasIndex(e => e.IdQuestao, "IX_Questao_Itens_IdQuestao");

                entity.Property(e => e.Marcacao)
                    .HasMaxLength(5)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.latexItem).HasDefaultValueSql("('')");

                entity.Property(e => e.latexOrigin).HasDefaultValueSql("('')");

                entity.Property(e => e.latexResposta).HasDefaultValueSql("('')");

                entity.HasOne(d => d.IdQuestaoNavigation)
                    .WithMany(p => p.Questao_Itens)
                    .HasForeignKey(d => d.IdQuestao)
                    .HasConstraintName("FK_Questoes_Itens_Questoes");
            });

            modelBuilder.Entity<Questao_Tipo>(entity =>
            {
                entity.HasKey(e => e.TipoQuestao);

                entity.Property(e => e.TipoQuestao).ValueGeneratedNever();

                entity.Property(e => e.Apelido_TipoQuestao)
                    .HasMaxLength(12)
                    .IsFixedLength();

                entity.Property(e => e.Nome_TipoQuestao).HasMaxLength(50);
            });

            modelBuilder.Entity<Questoes_Numeracao>(entity =>
            {
                entity.HasKey(e => e.Numeracao);

                entity.Property(e => e.Apelido_Numeracao).HasMaxLength(20);

                entity.Property(e => e.Nome_Numeracao).HasMaxLength(50);
            });

            modelBuilder.Entity<Tag>(entity =>
            {
                entity.HasKey(e => e.idTag);

                entity.HasIndex(e => e.idTag, "IX_Tag")
                    .IsUnique();

                entity.Property(e => e.TagName).HasMaxLength(200);
            });

            modelBuilder.Entity<TagConhecimento>(entity =>
            {
                entity.HasKey(e => e.IdTagConhecimento);

                entity.Property(e => e.IdTagConhecimento).ValueGeneratedNever();

                entity.Property(e => e.TagConhecimento1)
                    .HasMaxLength(200)
                    .HasColumnName("TagConhecimento");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
