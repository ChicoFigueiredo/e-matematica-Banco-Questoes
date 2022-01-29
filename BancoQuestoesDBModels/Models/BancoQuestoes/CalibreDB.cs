using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoes
{
    public partial class CalibreDB
    {
        public CalibreDB()
        {
            PublicationCalibreDB = new HashSet<PublicationCalibreDB>();
        }

        public int idCalibreDB { get; set; }
        public string CalibeName { get; set; }
        public string Path { get; set; }
        public string FullPath { get; set; }

        public virtual ICollection<PublicationCalibreDB> PublicationCalibreDB { get; set; }
    }
}
