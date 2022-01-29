using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using BancoQuestoesDBModels.Models.BancoQuestoes;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class data
    {
        public PublicationFormats GeneratePublicationFormat(Publication pub, dbBancoQuestoes dbQuestion = null, bool SaveDatabase = true)
        {
            PublicationFormats pf;
            if (dbQuestion != null)
            {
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
