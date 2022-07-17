using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace KnowChico.DB.BancoQuestoes
{
    public partial class Publication
    {
        public Publication()
        {
            PublicationAuthor = new HashSet<PublicationAuthor>();
            PublicationCalibreDB = new HashSet<PublicationCalibreDB>();
            PublicationFormats = new HashSet<PublicationFormats>();
            PublicationPublisher = new HashSet<PublicationPublisher>();
            PublicationTag = new HashSet<PublicationTag>();
            Questao = new HashSet<Questao>();
        }

        public long idPublication { get; set; }
        public string PublicationName { get; set; }
        public string SortPublicationName { get; set; }
        public DateTime? PublicationDate { get; set; }
        public short? PublicationSeries { get; set; }
        public string AuthorSort { get; set; }
        public string ISBN { get; set; }
        public string ICCN { get; set; }
        public string Path { get; set; }
        public long? Flags { get; set; }
        
        public Guid UUID { get; set; } = Guid.NewGuid();

        public bool? HasCover { get; set; }
        public DateTime LastModified { get; set; }
        public string Notes { get; set; }
        public string PublicationNick { get; set; }
        public string CoverPath { get; set; }
        public DateTime? IncludeDate { get; set; }

        public virtual ICollection<PublicationAuthor> PublicationAuthor { get; set; }
        public virtual ICollection<PublicationCalibreDB> PublicationCalibreDB { get; set; }
        public virtual ICollection<PublicationFormats> PublicationFormats { get; set; }
        public virtual ICollection<PublicationPublisher> PublicationPublisher { get; set; }
        public virtual ICollection<PublicationTag> PublicationTag { get; set; }
        public virtual ICollection<Questao> Questao { get; set; }
    }
}
