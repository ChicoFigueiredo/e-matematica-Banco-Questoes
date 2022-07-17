using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using KnowChico.DB.BancoQuestoes;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace KnowChico.DB.Calibre
{
    public partial class authors
    {

        public authors()
        {
            this.Books = new List<books>();
        }

        [NotMapped]
        public virtual ICollection<books> Books { get; set; }

        public virtual ICollection<books_authors_link> BookAuthors { get; set; }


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
