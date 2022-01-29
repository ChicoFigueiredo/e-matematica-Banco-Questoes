using BancoQuestoesDBModels.Classes;
using System;
using System.Collections.Generic;
using BancoQuestoesDBModels.Models.Calibre;
using System.Linq;
using BancoQuestoesDBModels.Models.BancoQuestoes;
using System.Globalization;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class books
    {
        private static dbCalibre db = DBModels.CreatedbCalibreContext();

        private bool _unlockExtensions = false;
        public bool getUnlockExtensions => _unlockExtensions;
        public bool setUnlockExtensions(bool u) => _unlockExtensions = u;

        private string _authors_string_list = null;
        public string authors_string_list
        {
            get
            {
                if (_authors_string_list == null) { 
                    IEnumerable<string> authors = (IEnumerable<string>)(
                        from ab in db.books_authors_link
                        join a in db.authors on ab.author equals a.id
                        where ab.book == this.id
                        select new { a.name }
                    ).Select(s => s.name).ToList<string>();
                    _authors_string_list = authors.Count() > 0 ? authors.Aggregate<string>((acc, next) => acc + ", " + next) : "";
                }

                return _authors_string_list;
            }
        }

        //public List<authors> Authors { get => db.authors.in.Where(a => a. ) }


        private string _tags_string_list = null;
        public string tags_string_list
        {
            get
            {
                if (_tags_string_list == null)
                {
                    IEnumerable<string> tags = (IEnumerable<string>)(
                        from tb in db.books_tags_link
                        join t in db.tags on tb.tag equals t.id
                        where tb.book == this.id
                        select new { t.name }
                    ).Select(s => s.name).ToList<string>();
                    _tags_string_list = tags.Count() > 0 ? tags.Aggregate<string>((acc, next) => acc + ", " + next) : "";
                }

                return _tags_string_list;
            }
        }

        private string _publishers_string_list = null;
        public string publishers_string_list
        {
            get
            {
                if (_publishers_string_list == null)
                {
                    IEnumerable<string> tags = (IEnumerable<string>)(
                        from pb in db.books_tags_link
                        join p in db.publishers on pb.tag equals p.id
                        where pb.book == this.id
                        select new { p.name }
                    ).Select(s => s.name).ToList<string>();
                    _publishers_string_list = tags.Count() > 0 ? tags.Aggregate<string>((acc, next) => acc + ", " + next) : "";
                }

                return _publishers_string_list;
            }
        }

        public string CoverFilePath { get => $@"{db.dbCalibrePath}/{this.path}/cover.jpg"; }

        private static DateTime dataVazia = new DateTime(101, 1, 1);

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

        public List<authors> list_authors
        {
            get
            {
                if (this.getUnlockExtensions)
                {
                    var qauts =
                        from ab in db.books_authors_link
                        join a in db.authors on ab.author equals a.id
                        where ab.book == this.id
                        select new authors() { id = a.id, name = a.name, sort = a.sort };

                    List<authors> aut = qauts.ToList<authors>();

                    return aut;
                }
                return null;
            }
        }

        public List<tags> list_tags
        {
            get
            {
                if (this.getUnlockExtensions)
                {
                    var qtgs =
                         from tb in db.books_tags_link
                         join t in db.tags on tb.tag equals t.id
                         where tb.book == this.id
                         select new tags() { id = t.id, name = t.name };

                    List<tags> tgs = qtgs.ToList<tags>();

                    return tgs;
                }
                return null;
            }
        }

        public List<publishers> list_publishers
        {
            get
            {
                if (this.getUnlockExtensions)
                {
                    var qps =
                        from pb in db.books_publishers_link
                        join p in db.publishers on pb.publisher equals p.id
                        where pb.book == this.id
                        select new publishers { id = p.id, name = p.name, sort = p.sort };

                    List<publishers> ps = qps.ToList<publishers>();

                    return ps;
                }
                return null;
            }
        }


        public List<data> list_data
        {
            get
            {
                if (this.getUnlockExtensions)
                {
                    long id_book = this.id;
                    List<data> pd = db.data.Where(w => w.book == id_book).Select(s => new data { book = s.book, format = s.format, name = s.name, uncompressed_size = s.uncompressed_size }).ToList();
                    return pd;
                }
                return null;
            }
        }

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
                //Notes = this.
                Path = $@"{db.dbCalibrePath}/{this.path}/",
                SortPublicationName = this.sort,
                PublicationName = this.title,
                PublicationDate = this.pubdate_datetime,
                IncludeDate = this.timestamp_datetime,
                LastModified = new DateTime(),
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
