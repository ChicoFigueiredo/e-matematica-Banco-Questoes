using System;
using Microsoft.EntityFrameworkCore;
using System.IO;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace KnowChico.DB.BancoQuestoes
{
    public partial class dbBancoQuestoes : DbContext
    {
        public static dbBancoQuestoes dbQuestionShared = null;
        public static string PathRoot { get; set; } = null;
        
        public dbBancoQuestoes(DbContextOptionsBuilder dbContextOptionsBuilder) { this.Database.EnsureCreated(); }

        public dbBancoQuestoes(string fileName) : base((new DbContextOptionsBuilder<dbBancoQuestoes>()).UseSqlite(@$"Data Source={fileName};").Options)
        {
            if (!File.Exists(fileName))
            {
                string diretorio = Path.GetDirectoryName(fileName);
                Directory.CreateDirectory(diretorio);
                //this.Database.EnsureCreated(); 
            } 
            this.Database.MigrateAsync().GetAwaiter().GetResult();
            FileInfo fi = new(fileName);
            dbPathRoot = fi.DirectoryName;
            dbPath = fi.FullName;
            PathRoot = dbPathRoot;
        }

        public dbBancoQuestoes(DbContextOptions<dbBancoQuestoes> options) : base(options)
        {
            string fileName = this.Database.GetDbConnection().ConnectionString.Replace("DataSource=", "", StringComparison.InvariantCultureIgnoreCase).Replace("Data Source=", "", StringComparison.InvariantCultureIgnoreCase).Trim();
            if (!File.Exists(fileName))
            {
                string diretorio = Path.GetDirectoryName(fileName);
                Directory.CreateDirectory(diretorio);
                //this.Database.EnsureCreated();
            }
            this.Database.MigrateAsync().GetAwaiter().GetResult();
            FileInfo fi = new(fileName);
            dbPathRoot = fi.DirectoryName;
            dbPath = fi.FullName;
            PathRoot = dbPathRoot;
        }
    }
}
