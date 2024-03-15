using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KnowChico.DB.LatexSimbols
{
    public class dbLatexMetadata : DbContext
    {
        public DbSet<LatexSimbolGroup> LatexSimbolGroups { get; set; }
        public DbSet<LatexSimbol> LatexSimbols { get; set; }
        public DbSet<LatexAutoComplete> LatexAutoCompletes { get; set; }
        public DbSet<LatexIconMenu_Group> LatexIconMenu_Groups { get; set; }
        public DbSet<LatexIconMenu_SubGroup> LatexIconMenu_SubGroups { get; set; }
        public DbSet<LatexIconMenu> LatexIconMenus { get; set; }


        public dbLatexMetadata(DbContextOptions opt) : base(opt) { this.Database.EnsureCreated(); }
        public dbLatexMetadata() : base() { this.Database.EnsureCreated(); }
        public dbLatexMetadata(string fileName) : base((new DbContextOptionsBuilder<dbLatexMetadata>()).UseSqlite(@$"DataSource={fileName};").Options) { this.Database.EnsureCreated(); }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlite(@"DataSource=./assets/latex/LatexMetadata.db;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LatexSimbol>(entity =>
            {
                entity.HasOne(d => d.SimbolGroup)
                      .WithMany(p => p.Simbols)
                      .HasForeignKey(d => d.SimbolGroupId)
                      .HasConstraintName("FK_Simbol_Group");
            });

            modelBuilder.Entity<LatexSimbolGroup>(entity =>
            {
                
            });

        }
    }
}
