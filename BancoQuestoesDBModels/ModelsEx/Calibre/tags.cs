using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using KnowChico.DB.Models.BancoQuestoes;

#nullable disable

namespace KnowChico.DB.Models.Calibre
{
    public partial class tags
    {
        public Tag GenerateTag(dbBancoQuestoes dbQuestion = null, bool SaveDatabase = true)
        {
            Tag tg;
            if (dbQuestion != null)
            {
                tg = dbQuestion.Tag.Where(w => w.TagName == this.name).FirstOrDefault();
                if (tg == null)
                {
                    tg = new Tag() { TagName = this.name };
                    dbQuestion.Entry(tg).State = EntityState.Added;
                }
            }
            else
            {
                tg = new Tag() { TagName = this.name };
            }

            if (SaveDatabase)
                dbQuestion?.SaveChangesAsync().GetAwaiter().GetResult();

            return tg;
        }
    }
}
