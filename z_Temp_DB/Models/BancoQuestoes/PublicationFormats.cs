using System;
using System.Collections.Generic;

namespace z_Temp_DB.Models.BancoQuestoes
{
    public partial class PublicationFormats
    {
        public long idPublicationFormats { get; set; }
        public long idPublication { get; set; }
        public string Format { get; set; } = null!;
        public string? FullPathDocument { get; set; }
        public long? SizeInBytes { get; set; }

        public virtual Format FormatNavigation { get; set; } = null!;
        public virtual Publication idPublicationNavigation { get; set; } = null!;
    }
}
