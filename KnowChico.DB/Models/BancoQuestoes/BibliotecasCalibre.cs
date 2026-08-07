using KnowChico.DB.BancoQuestoes;
using System;
using System.Collections.Generic;

namespace KnowChico.DB.Models.BancoQuestoes
{
    public partial class BibliotecasCalibre
    {
        public BibliotecasCalibre()
        {
            PublicationCalibreDB = new HashSet<PublicationCalibreDB>();
        }

        public long idCalibreDB { get; set; }
        public string? CalibeName { get; set; }
        public string? Path { get; set; }
        public string? FullPath { get; set; }
        public long IsSelected { get; set; }

        public virtual ICollection<PublicationCalibreDB> PublicationCalibreDB { get; set; }
    }
}
