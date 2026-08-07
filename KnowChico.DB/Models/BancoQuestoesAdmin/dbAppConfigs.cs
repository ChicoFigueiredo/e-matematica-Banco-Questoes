using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace KnowChico.DB.BancoQuestoesAdmin
{
    public partial class dbAppConfigs : DbContext
    {
        public dbAppConfigs(){ this.Database.EnsureCreated(); }
        public dbAppConfigs(DbContextOptions<dbAppConfigs> options) : base(options) { this.Database.EnsureCreated(); }
        public dbAppConfigs(string fileName) : base((new DbContextOptionsBuilder<dbAppConfigs>()).UseSqlite(@$"Data Source={fileName};").Options) { this.Database.EnsureCreated(); }


        public virtual DbSet<Configs> Configs { get; set; }
        public virtual DbSet<BibliotecasCalibre> BibliotecasCalibres { get; set; }
        public virtual DbSet<BibliotecasKnowChico> BibliotecasKnowChicos { get; set; }
        

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlite("Data Source=knowchico_configs.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Configs>(entity => entity.HasData(GetInitialConfigs()));
            modelBuilder.Entity<BibliotecasCalibre>(entity => entity.HasData(GetInitialBibliotecaCalibre()));
            modelBuilder.Entity<BibliotecasKnowChico>(entity => entity.HasData(GetInitialBibliotecaKnowChico()));
            base.OnModelCreating(modelBuilder);
        }


        [NotMapped]
        public List<BibliotecasCalibre> ListaBibliotecasCalibre => BibliotecasCalibres.ToList<BibliotecasCalibre>();

        [NotMapped]
        public ObservableCollection<BibliotecasKnowChico> ListaBibliotecasKnowChico => new(BibliotecasKnowChicos.OrderByDescending(o => o.UltimoAcesso).ToList<BibliotecasKnowChico>());

        private List<Configs> GetInitialConfigs()
        {
            return new List<Configs>{
                new Configs() { IdConfig=1, PastaPadraoQuestoes = @"T:\Questoes", DPIPadraoOCR = 200, SqliteCalibrePadrao= @"metadata.db", AdminDBName="", AdminDBPath="",QuestionsDBName="",QuestionsDBPath="" },
            };
        }

        private List<BibliotecasCalibre> GetInitialBibliotecaCalibre()
        {
            return new List<BibliotecasCalibre>{
                new BibliotecasCalibre() { idCalibreDB = 1, CalibeName = "Biblioteca do Chico", Path = @"T:\Livros", FullPath = @"T:\Livros\metadata.db" },
            };
        }

        private List<BibliotecasKnowChico> GetInitialBibliotecaKnowChico()
        {
            return new List<BibliotecasKnowChico>{
                new BibliotecasKnowChico() { IdBiblio = 1, Name="Livros de Matemática", PathFolder=@"T:\KnowChico\Livros\Matematica", MetadataFile=@"metadata.knowchico" },
                new BibliotecasKnowChico() { IdBiblio = 2, Name="Provas ENEM", PathFolder=@"T:\KnowChico\Provas\ENEM", MetadataFile=@"metadata.knowchico" },
                new BibliotecasKnowChico() { IdBiblio = 3, Name="Ingles", PathFolder=@"T:\KnowChico\Ingles", MetadataFile=@"metadata.knowchico" },
            };
        }
    }
}
