using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoes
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

        public virtual DbSet<Author> Author { get; set; }
        public virtual DbSet<CalibreDB> CalibreDB { get; set; }
        public virtual DbSet<Editor> Editor { get; set; }
        public virtual DbSet<Format> Format { get; set; }
        public virtual DbSet<Publication> Publication { get; set; }
        public virtual DbSet<PublicationAuthor> PublicationAuthor { get; set; }
        public virtual DbSet<PublicationCalibreDB> PublicationCalibreDB { get; set; }
        public virtual DbSet<PublicationFormats> PublicationFormats { get; set; }
        public virtual DbSet<PublicationPublisher> PublicationPublisher { get; set; }
        public virtual DbSet<PublicationTag> PublicationTag { get; set; }
        public virtual DbSet<Publisher> Publisher { get; set; }
        public virtual DbSet<Questao> Questao { get; set; }
        public virtual DbSet<Questao_Dificuldade> Questao_Dificuldade { get; set; }
        public virtual DbSet<Questao_Imagens> Questao_Imagens { get; set; }
        public virtual DbSet<Questao_Itens> Questao_Itens { get; set; }
        public virtual DbSet<Questao_Tipo> Questao_Tipo { get; set; }
        public virtual DbSet<Questoes_Numeracao> Questoes_Numeracao { get; set; }
        public virtual DbSet<Tag> Tag { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=(LocalDB)\\MSSQLLocalDB;Database=BQData;Trusted_Connection=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "SQL_Latin1_General_CP1_CI_AS");

            modelBuilder.Entity<Author>(entity =>
            {
                entity.HasKey(e => e.idAuthor)
                    .HasName("PK_Autores");

                entity.HasIndex(e => e.AuthorName, "IX_Author")
                    .IsUnique();

                entity.Property(e => e.AuthorName)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.SortAuthorName)
                    .HasMaxLength(220)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CalibreDB>(entity =>
            {
                entity.HasKey(e => e.idCalibreDB);

                entity.Property(e => e.idCalibreDB).ValueGeneratedNever();

                entity.Property(e => e.CalibeName).IsUnicode(false);

                entity.Property(e => e.FullPath).IsUnicode(false);

                entity.Property(e => e.Path).IsUnicode(false);
            });

            modelBuilder.Entity<Editor>(entity =>
            {
                entity.HasKey(e => e.Editora)
                    .HasName("PK_Editores");

                entity.Property(e => e.Editora)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Nome)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Format>(entity =>
            {
                entity.HasKey(e => e.Format1);

                entity.Property(e => e.Format1)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("Format");

                entity.Property(e => e.FormatName)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Publication>(entity =>
            {
                entity.HasKey(e => e.idPublication)
                    .HasName("PK_Publicacao");

                entity.Property(e => e.AuthorSort).IsUnicode(false);

                entity.Property(e => e.CoverPath).IsUnicode(false);

                entity.Property(e => e.HasCover).HasDefaultValueSql("((0))");

                entity.Property(e => e.ICCN).IsUnicode(false);

                entity.Property(e => e.ISBN).IsUnicode(false);

                entity.Property(e => e.IncludeDate).HasColumnType("date");

                entity.Property(e => e.LastModified)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Notes).IsUnicode(false);

                entity.Property(e => e.Path).IsUnicode(false);

                entity.Property(e => e.PublicationDate).HasColumnType("date");

                entity.Property(e => e.PublicationName).IsUnicode(false);

                entity.Property(e => e.PublicationNick)
                    .HasMaxLength(40)
                    .IsUnicode(false);

                entity.Property(e => e.SortPublicationName).IsUnicode(false);

                entity.Property(e => e.UUID).HasDefaultValueSql("(newid())");
            });

            modelBuilder.Entity<PublicationAuthor>(entity =>
            {
                entity.HasKey(e => e.idPublicationAutor)
                    .HasName("PK_PublicacaoAutor");

                entity.HasIndex(e => new { e.idAuthor, e.idPublication }, "IX_PublicacaoAutor")
                    .IsUnique();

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

                entity.HasOne(d => d.idCalibreDBNavigation)
                    .WithMany(p => p.PublicationCalibreDB)
                    .HasForeignKey(d => d.idCalibreDB)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PublicacaoCalibreDB_CalibreDB");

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

                entity.Property(e => e.Format)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.FullPathDocument).IsUnicode(false);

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

                entity.Property(e => e.PublisherName)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.PublisherSortName)
                    .HasMaxLength(220)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Questao>(entity =>
            {
                entity.HasKey(e => e.IdQuestao)
                    .HasName("PK_Questoes");

                entity.Property(e => e.Apelido)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Dificuldade).HasDefaultValueSql("((5))");

                entity.Property(e => e.Editora)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Numeracao_Original)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Path).IsUnicode(false);

                entity.Property(e => e.Publicacao)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.TipoQuestao).HasDefaultValueSql("((1))");

                entity.Property(e => e.latexOrigin).IsUnicode(false);

                entity.Property(e => e.latexQuestao).IsUnicode(false);

                entity.Property(e => e.latexResposta).IsUnicode(false);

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

            modelBuilder.Entity<Questao_Dificuldade>(entity =>
            {
                entity.HasKey(e => e.Dificuldade);

                entity.Property(e => e.Apelido_Dificuldade)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Nome_Dificuldade)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Questao_Imagens>(entity =>
            {
                entity.HasKey(e => e.IdQuestao_Imagem);

                entity.Property(e => e.HashTagLabel)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Path).IsUnicode(false);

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

                entity.Property(e => e.Marcacao)
                    .IsRequired()
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.latexItem)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.latexOrigin)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.latexResposta)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");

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
                    .HasMaxLength(10)
                    .IsFixedLength(true);

                entity.Property(e => e.Nome_TipoQuestao)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Questoes_Numeracao>(entity =>
            {
                entity.HasKey(e => e.Numeracao);

                entity.Property(e => e.Apelido_Numeracao)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Nome_Numeracao)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Tag>(entity =>
            {
                entity.HasKey(e => e.idTag);

                entity.HasIndex(e => e.idTag, "IX_Tag")
                    .IsUnique();

                entity.Property(e => e.TagName)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
