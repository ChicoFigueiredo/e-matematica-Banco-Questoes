using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using KnowChico.DB.Models.BancoQuestoes;


#nullable disable

namespace KnowChico.DB.Models.Calibre
{
    public partial class publishers
    {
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
