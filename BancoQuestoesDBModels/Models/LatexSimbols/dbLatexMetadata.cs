using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoQuestoesDBModels.Model.LatexSimbols
{
    public class dbLatexMetadata : DbContext
    {
        public DbSet<LatexSimbolGroup> LatexSimbolGroups { get; set; }
        public DbSet<LatexSimbol> LatexSimbols { get; set; }

        public dbLatexMetadata(DbContextOptions opt) : base(opt) { }
        public dbLatexMetadata() : base() { }
        public dbLatexMetadata(string fileName) : base((new DbContextOptionsBuilder<dbLatexMetadata>()).UseSqlite(@$"DataSource={fileName};").Options) { }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlite(@"DataSource=LatexMetadata.db;");
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
