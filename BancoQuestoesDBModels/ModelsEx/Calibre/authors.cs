using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using BancoQuestoesDBModels.Models.BancoQuestoes;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class authors
    {

        public Author GenerateAuthor(dbBancoQuestoes dbQuestion = null, bool SaveDatabase = true)
        {
            Author au;
            if (dbQuestion != null)
            {
                au = dbQuestion.Author.Where(w => w.AuthorName == this.name).FirstOrDefault();
                if (au == null)
                {
                    au = new Author() { AuthorName = this.name };
                    dbQuestion.Entry(au).State = EntityState.Added;
                }
            }
            else
            {
                au = new Author() { AuthorName = this.name };
            }

            if (SaveDatabase)
                dbQuestion?.SaveChangesAsync().GetAwaiter().GetResult();

            return au;
        }
    }
}
