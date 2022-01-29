using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoes
{
    public partial class Publisher
    {
        public Publisher()
        {
            PublicationPublisher = new HashSet<PublicationPublisher>();
        }

        public int idPublisher { get; set; }
        public string PublisherName { get; set; }
        public string PublisherSortName { get; set; }

        public virtual ICollection<PublicationPublisher> PublicationPublisher { get; set; }
    }
}
