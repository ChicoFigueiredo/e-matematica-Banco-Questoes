using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace KnowChico.DB.BancoQuestoesAdmin
{
    public partial class dbAdminConfigs : DbContext
    {
        public dbAdminConfigs(){ this.Database.EnsureCreated(); }
        public dbAdminConfigs(DbContextOptions<dbAdminConfigs> options) : base(options) { this.Database.EnsureCreated(); }
        public dbAdminConfigs(string fileName) : base((new DbContextOptionsBuilder<dbAdminConfigs>()).UseSqlite(@$"Data Source={fileName};").Options) { this.Database.EnsureCreated(); }


        public virtual DbSet<Configs> Configs { get; set; }
        public virtual DbSet<BibliotecasCalibre> BibliotecasCalibres { get; set; }
        

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlite("Data Source=configs.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Configs>(entity =>
            {
                entity.HasData(GetInitialConfigs());
            });

            modelBuilder.Entity<BibliotecasCalibre>(entity =>
            {
                entity.HasData(GetInitialBiblioteca());
            });


            base.OnModelCreating(modelBuilder);
        }

        private List<Configs> GetInitialConfigs()
        {
            return new List<Configs>{
                new Configs() { IdConfig=1, PastaPadraoQuestoes = @"T:\Questoes", DPIPadraoOCR = 200, SqliteCalibrePadrao= @"metadata.db", AdminDBName="", AdminDBPath="",QuestionsDBName="",QuestionsDBPath="" },
            };
        }


        private List<BibliotecasCalibre> GetInitialBiblioteca()
        {
            return new List<BibliotecasCalibre>{
                new BibliotecasCalibre() { idCalibreDB = 1, CalibeName = "Biblioteca do Chico", Path = @"T:\Livros", FullPath = @"T:\Livros\metadata.db" },
            };
        }
    }
}
