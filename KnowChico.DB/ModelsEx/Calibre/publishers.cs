using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using KnowChico.DB.BancoQuestoes;
using System.ComponentModel.DataAnnotations.Schema;


#nullable disable

namespace KnowChico.DB.Calibre
{
    public partial class publishers
    {

        public publishers()
        {
            this.Books = new List<books>();
        }

        [NotMapped]
        public virtual ICollection<books> Books { get; set; }

        [NotMapped]
        public virtual ICollection<books_publishers_link> BookPublishers { get; set; }

        public Publisher GeneratePublisher(dbBancoQuestoes dbQuestion = null, bool SaveDatabase = true)
        {
            Publisher pu;
            if (dbQuestion != null)
            {
                pu = dbQuestion.Publisher.Where(w => w.PublisherName == this.name).FirstOrDefault();
                if (pu == null)
                {
                    pu = new Publisher() { PublisherName = this.name };
                    dbQuestion.Entry(pu).State = EntityState.Added;
                }
            }
            else
            {
                pu = new Publisher() { PublisherName = this.name };
            }

            if (SaveDatabase)
                dbQuestion?.SaveChangesAsync().GetAwaiter().GetResult();

            return pu;
        }
    }
}
