using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using KnowChico.DB.BancoQuestoes;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace KnowChico.DB.Calibre
{
    public partial class data
    {
        [NotMapped]
        public virtual books Book { get; set; }

        public PublicationFormats GeneratePublicationFormat(Publication pub, dbBancoQuestoes dbQuestion = null, bool SaveDatabase = true)
        {
            PublicationFormats pf;
            if (dbQuestion != null)
            {
                //pf = dbQuestion.PublicationFormats.Where()

                pf = new PublicationFormats() { 
                    idPublication = pub.idPublication, 
                    Format = this.format.Trim().ToLower(),   
                    SizeInBytes = this.uncompressed_size,
                    FullPathDocument = $@"{pub.Path}/{this.name}.{this.format.Trim().ToLower()}",
                };
                dbQuestion.Entry(pf).State = EntityState.Added;

                if (SaveDatabase)
                    dbQuestion?.SaveChangesAsync().GetAwaiter().GetResult();

                return pf;
            }
            
            return null;
            
        }
        
    }
}
