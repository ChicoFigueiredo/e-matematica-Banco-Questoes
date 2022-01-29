using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoes
{
    public partial class PublicationFormats
    {
        public long idPublicationFormats { get; set; }
        public long idPublication { get; set; }
        public string Format { get; set; }
        public string FullPathDocument { get; set; }
        public long? SizeInBytes { get; set; }

        public virtual Format FormatNavigation { get; set; }
        public virtual Publication idPublicationNavigation { get; set; }
    }
}
