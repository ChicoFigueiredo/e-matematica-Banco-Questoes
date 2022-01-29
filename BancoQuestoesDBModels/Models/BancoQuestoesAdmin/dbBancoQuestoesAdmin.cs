using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoesAdmin
{
    public partial class dbBancoQuestoesAdmin : DbContext
    {
        public dbBancoQuestoesAdmin()
        {
        }

        public dbBancoQuestoesAdmin(DbContextOptions<dbBancoQuestoesAdmin> options)
            : base(options)
        {
        }

        public virtual DbSet<Configs> Configs { get; set; }
        public virtual DbSet<LatexAutoComplete> LatexAutoComplete { get; set; }
        public virtual DbSet<LatexIconMenu> LatexIconMenu { get; set; }
        public virtual DbSet<LatexIconMenu_Group> LatexIconMenu_Group { get; set; }
        public virtual DbSet<LatexIconMenu_SubGroup> LatexIconMenu_SubGroup { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=(LocalDB)\\MSSQLLocalDB;Trusted_Connection=True;Database=BQAdmin;AttachDbFilename=t:\\e-matematica\\banco-questoes.windows\\Questoes\\.data\\BQAdmin.mdf");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "SQL_Latin1_General_CP1_CI_AS");

            modelBuilder.Entity<Configs>(entity =>
            {
                entity.HasKey(e => e.idConfigs);

                entity.ToTable("Configs", "config");

                entity.Property(e => e.idConfigs).ValueGeneratedOnAdd();

                entity.Property(e => e.AdminDBName)
                    .IsRequired()
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.AdminDBPath)
                    .IsRequired()
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.PastaPadraoQuestoes)
                    .IsRequired()
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.QuestionsDBName)
                    .IsRequired()
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.QuestionsDBPath)
                    .IsRequired()
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SqliteCalibrePadrao)
                    .IsRequired()
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<LatexAutoComplete>(entity =>
            {
                entity.HasKey(e => e.idLatexAutoComplete);

                entity.ToTable("LatexAutoComplete", "config");

                entity.Property(e => e.AutoComplete).IsUnicode(false);

                entity.Property(e => e.Content).IsUnicode(false);

                entity.Property(e => e.Description).IsUnicode(false);

                entity.Property(e => e.Text).IsUnicode(false);
            });

            modelBuilder.Entity<LatexIconMenu>(entity =>
            {
                entity.HasKey(e => e.idLatexIcon_Menu);

                entity.ToTable("LatexIconMenu", "config");

                entity.Property(e => e.idLatexIconMenu_SubGroup).HasDefaultValueSql("((1))");

                entity.Property(e => e.vImagemBase64).IsUnicode(false);

                entity.Property(e => e.vKeyShortcut)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.vNome)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.vTemplateLatex).IsUnicode(false);

                entity.HasOne(d => d.idLatexIconMenu_SubGroupNavigation)
                    .WithMany(p => p.LatexIconMenu)
                    .HasForeignKey(d => d.idLatexIconMenu_SubGroup)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_LatexIconMenu_LatexIconMenu_SubGroup");
            });

            modelBuilder.Entity<LatexIconMenu_Group>(entity =>
            {
                entity.HasKey(e => e.idLatexIconMenu_Group);

                entity.ToTable("LatexIconMenu_Group", "config");

                entity.Property(e => e.iOrdem).HasDefaultValueSql("((999999))");

                entity.Property(e => e.vGrupo)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<LatexIconMenu_SubGroup>(entity =>
            {
                entity.HasKey(e => e.idLatexIconMenu_SubGroup);

                entity.ToTable("LatexIconMenu_SubGroup", "config");

                entity.Property(e => e.iOrdem).HasDefaultValueSql("((9999999))");

                entity.Property(e => e.vSubGrupo)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.idLatexIconMenu_GroupNavigation)
                    .WithMany(p => p.LatexIconMenu_SubGroup)
                    .HasForeignKey(d => d.idLatexIconMenu_Group)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_LatexIconMenu_SubGroup_LatexIconMenu_Group");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
