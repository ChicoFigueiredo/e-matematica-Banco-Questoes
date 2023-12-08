using System;
using System.Collections.Generic;

namespace z_Temp_DB.Models.BancoQuestoes
{
    public partial class BibliotecasCalibre
    {
        public BibliotecasCalibre()
        {
            PublicationCalibreDB = new HashSet<PublicationCalibreDB>();
        }

        public int idCalibreDB { get; set; }
        public string? CalibeName { get; set; }
        public string? Path { get; set; }
        public string? FullPath { get; set; }
        public bool IsSelected { get; set; }

        public virtual ICollection<PublicationCalibreDB> PublicationCalibreDB { get; set; }
    }
}
