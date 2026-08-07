using KnowChico.DB.Classes;
using System;
using System.Collections.Generic;
using KnowChico.DB.Calibre;
using System.Linq;
using KnowChico.DB.BancoQuestoes;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using KnowChico.ToolKit.Helpers;
using System.Data.Entity.Core.Objects.DataClasses;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using Microsoft.EntityFrameworkCore.Proxies.Internal;
using System.IO;

#nullable disable

namespace KnowChico.DB.Calibre
{
    public partial class books
    {
        //private static dbCalibre db = DBModels.CreatedbCalibreContext();

        private dbCalibre db;
        private bool _unlockExtensions = false;
        public bool getUnlockExtensions => _unlockExtensions;
        public bool setUnlockExtensions(bool u) => _unlockExtensions = u;


        public books(dbCalibre _db)
        {
            db = _db;
            this.Authors = new List<authors>();
            this.Tags = new List<tags>();
            this.Publishers = new List<publishers>();
        }

        [NotMapped]
        public virtual ICollection<authors> Authors { get; set; }
        [NotMapped]
        public virtual ICollection<tags> Tags { get; set; }
        [NotMapped]
        public virtual ICollection<publishers> Publishers { get; set; }
        [NotMapped]
        public virtual ICollection<data> Datas { get; set; }


        [NotMapped]
        public virtual ICollection<books_authors_link> BookAuthors { get; set; }
        [NotMapped]
        public virtual ICollection<books_tags_link> BookTags { get; set; }
        [NotMapped]
        public virtual ICollection<books_publishers_link> BookPublishers { get; set; }

        [NotMapped]
        public string authors_string_list { get => this.Authors?.Count > 0 ? (new List<authors>(this.Authors)).Select(s => s.name).Aggregate<string>((acc, next) => acc + ", " + next) : ""; }
        
        [NotMapped]
        public string tags_string_list { get =>  this.Tags?.Count > 0 ? (new List<tags>(this.Tags)).Select(s => s.name).Aggregate<string>((acc, next) => acc + ", " + next) : ""; }

        [NotMapped]
        public string publishers_string_list { get => this.Publishers?.Count > 0 ? (new List<publishers>(this.Publishers)).Select(s => s.name).Aggregate<string>((acc, next) => acc + ", " + next) : ""; }

        [NotMapped]
        public string CoverFilePath => 
            Path.Combine(
                (db?.dbCalibrePath ?? "").Replace(@"\", Path.DirectorySeparatorChar.ToString()).Replace(@"/", Path.DirectorySeparatorChar.ToString()).Replace("//", Path.DirectorySeparatorChar.ToString()),
                $@"{this.path}/cover.jpg".Replace(@"\", Path.DirectorySeparatorChar.ToString()).Replace(@"/", Path.DirectorySeparatorChar.ToString()).Replace("//", Path.DirectorySeparatorChar.ToString())
            ); 

        private static DateTime dataVazia = new DateTime(101, 1, 1);

        [NotMapped]
        public DateTime? pubdate_datetime
        {
            get
            {
                //long longDir = BitConverter.ToInt64(this.pubdate, 0);
                //DateTime dateVar = new DateTime(1980, 1, 1).AddMilliseconds(longDir);
                string strDate = System.Text.Encoding.Default.GetString(this.pubdate);
                if (strDate == "0101-01-01 00:00:00+00:00")
                    return null;
                DateTime dateVar = dataVazia;
                DateTime.TryParse(strDate, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out dateVar);
                return dateVar.CompareTo(dataVazia) == 0 ? null : dateVar;
            }
        }

        [NotMapped]
        public DateTime? timestamp_datetime
        {
            get
            {
                //long longDir = BitConverter.ToInt64(this.pubdate, 0);
                //DateTime dateVar = new DateTime(1980, 1, 1).AddMilliseconds(longDir);
                string strDate = System.Text.Encoding.Default.GetString(this.timestamp);
                if (strDate == "0101-01-01 00:00:00+00:00")
                    return null;
                DateTime dateVar = dataVazia;
                DateTime.TryParse(strDate, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out dateVar);
                return dateVar.CompareTo(dataVazia) == 0 ? null : dateVar;
            }
        }

        [NotMapped]
        public List<authors> list_authors => this.Authors.ToList();

        [NotMapped]
        public List<tags> list_tags => this.Tags.ToList();

        [NotMapped]
        public List<publishers> list_publishers => this.Publishers.ToList();

        [NotMapped]
        public List<data> list_data => this.Datas.ToList();


        public Publication GeneratePublication(dbBancoQuestoes dbQuestion = null, bool SaveDatabase = true)
        {
            this.setUnlockExtensions(true);

            Publication pub = new Publication()
            {
                AuthorSort = this.author_sort,
                CoverPath = this.CoverFilePath,
                HasCover = System.Text.Encoding.Default.GetString(this.has_cover).ToLower().Contains("true"),
                ICCN = this.lccn,
                ISBN = this.isbn,
                Path = $@"{db.dbCalibrePath}/{this.path}/",
                SortPublicationName = this.sort,
                PublicationName = this.title,
                PublicationDate = this.pubdate_datetime,
                IncludeDate = this.timestamp_datetime,
                LastModified = new DateTime(),
                dbQuestoes = dbQuestion,
            };
            
            if (dbQuestion != null)
                dbQuestion.Entry(pub).State = EntityState.Added;

            if (SaveDatabase)
                dbQuestion?.SaveChangesAsync().GetAwaiter().GetResult();

            this.list_authors.ForEach(a => {
                Author au = a.GenerateAuthor(dbQuestion, SaveDatabase);
                PublicationAuthor pa = new PublicationAuthor()
                {
                    idAuthor = au.idAuthor,
                    idPublication = pub.idPublication
                };
                pub.PublicationAuthor.Add(pa);
                dbQuestion.Entry(pa).State = EntityState.Added;

                if (SaveDatabase)
                    dbQuestion?.SaveChangesAsync().GetAwaiter().GetResult();
            });

            this.list_tags.ForEach(t => {
                Tag tg = t.GenerateTag(dbQuestion, SaveDatabase);
                PublicationTag pt = new PublicationTag()
                {
                    idTag = tg.idTag,
                    idPublication = pub.idPublication
                };
                pub.PublicationTag.Add(pt);
                dbQuestion.Entry(pt).State = EntityState.Added;

                if (SaveDatabase)
                    dbQuestion?.SaveChangesAsync().GetAwaiter().GetResult();
            });

            this.list_publishers.ForEach(p => {
                Publisher pu = p.GeneratePublisher(dbQuestion);
                PublicationPublisher pp = new PublicationPublisher()
                {
                    idPublisher = pu.idPublisher,
                    idPublication = pub.idPublication
                };
                pub.PublicationPublisher.Add(pp);
                dbQuestion.Entry(pp).State = EntityState.Added;

                if (SaveDatabase)
                    dbQuestion?.SaveChangesAsync().GetAwaiter().GetResult();
            });

            this.list_data.ForEach(d => {
                PublicationFormats pf = d.GeneratePublicationFormat(pub,dbQuestion,SaveDatabase);
                
                if (SaveDatabase)
                    dbQuestion?.SaveChangesAsync().GetAwaiter().GetResult();
            });

            this.setUnlockExtensions(false);
            dbQuestion.Entry(pub).Collection(p => p.Questao).Load();
            return pub;
        }
    }
}
