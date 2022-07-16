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
