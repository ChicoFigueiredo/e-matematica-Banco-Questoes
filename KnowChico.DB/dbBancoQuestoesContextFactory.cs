using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KnowChico.DB.BancoQuestoes;

namespace KnowChico.DB
{
    public class dbBancoQuestoesContextFactory : IDesignTimeDbContextFactory<dbBancoQuestoes>
    {
        public dbBancoQuestoes CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<dbBancoQuestoes>();
            optionsBuilder.UseSqlite("Data Source=db/dbBancoQuestoes-model.db");

            return new dbBancoQuestoes(optionsBuilder.Options);
        }
    }
}
