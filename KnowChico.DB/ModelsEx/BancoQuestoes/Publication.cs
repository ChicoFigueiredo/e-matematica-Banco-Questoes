using KnowChico.ToolKit.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Linq;
using System.Text.Json;

#nullable disable

namespace KnowChico.DB.BancoQuestoes
{
    public partial class Publication
    {
        
        private string _AuthorTextList = null;
        public dbBancoQuestoes dbQuestoes = null;

        public Publication(dbBancoQuestoes __db) => dbQuestoes = __db;

        [NotMapped]
        public ObservableCollection<Questao> Questoes_Level_0 => this.Questao != null ? new ObservableCollection<Questao>(this.Questao?.Where(w => w.Nivel == 0).ToList()) : null;

        [NotMapped]
        public string AuthorTextList 
        {  
            get
            {
                if(_AuthorTextList == null)
                {
                    List<string> taglist = this.PublicationAuthor.Select(pa => pa.idAuthorNavigation.AuthorName).OrderBy(o => o).ToList<string>();
                    _AuthorTextList = taglist.Count > 0 ? taglist.Aggregate<string>((acc, next) => acc + ", " + next) : "";
                }
                return _AuthorTextList;
            }

            set
            {
                if (value != AuthorTextList && dbBancoQuestoes.dbQuestionShared != null)
                {
                    List<String> ListOfStringAuthor = value.Split(", ").ToList<string>();
                    List<PublicationAuthor> ListOfDBAuthor = this.PublicationAuthor.ToList();
                    ListOfDBAuthor.ForEach(e =>
                    {
                        if (!ListOfStringAuthor.Contains(e.idAuthorNavigation.AuthorName))
                        {
                            this.PublicationAuthor.Remove(e);
                            dbBancoQuestoes.dbQuestionShared.Entry(e).State = EntityState.Deleted;
                            dbBancoQuestoes.dbQuestionShared.SaveChangesAsync().GetAwaiter().GetResult();
                        }
                    });
                    ListOfStringAuthor.ForEach(aut =>
                    {
                        PublicationAuthor pa = this.PublicationAuthor.Where(w => w.idAuthorNavigation.AuthorName == aut).FirstOrDefault();
                        if(pa == null)
                        {
                            Author a = dbBancoQuestoes.dbQuestionShared.Author.Where(w => w.AuthorName == aut).FirstOrDefault();
                            if (a == null)
                            {
                                a = new Author();
                                a.AuthorName = aut;
                                dbBancoQuestoes.dbQuestionShared.Entry(a).State = EntityState.Added;
                                dbBancoQuestoes.dbQuestionShared.SaveChangesAsync().GetAwaiter().GetResult();
                            }

                            pa = new PublicationAuthor();
                            pa.idAuthor = a.idAuthor;
                            pa.idPublication = this.idPublication;
                            dbBancoQuestoes.dbQuestionShared.Entry(pa).State = EntityState.Added;
                            dbBancoQuestoes.dbQuestionShared.SaveChangesAsync().GetAwaiter().GetResult();
                        }
                    });
                    _AuthorTextList = value;
                }
                else
                {
                    _AuthorTextList = value;
                }
            }
        }

        private string _TagsTextList = null;
        [NotMapped]
        public string TagsTextList
        {
            get
            {
                if (_TagsTextList == null)
                {
                    List<string> taglist = this.PublicationTag.Select(pa => pa.idTagNavigation.TagName).ToList<string>();
                    _TagsTextList = taglist.Count > 0 ? taglist.Aggregate<string>((acc, next) => acc + ", " + next) : "";
                }
                return _TagsTextList;
            }

            set
            {
                if (value != TagsTextList && dbBancoQuestoes.dbQuestionShared != null)
                {
                    List<String> ListOfStringTag = value.Split(", ").ToList<string>();
                    List<PublicationTag> ListOfDBTag = this.PublicationTag.ToList();
                    ListOfDBTag.ForEach(e =>
                    {
                        if (!ListOfStringTag.Contains(e.idTagNavigation.TagName))
                        {
                            this.PublicationTag.Remove(e);
                            dbBancoQuestoes.dbQuestionShared.Entry(e).State = EntityState.Deleted;
                            dbBancoQuestoes.dbQuestionShared.SaveChangesAsync().GetAwaiter().GetResult();
                        }
                    });
                    ListOfStringTag.ForEach(tag =>
                    {
                        PublicationTag pa = this.PublicationTag.Where(w => w.idTagNavigation.TagName == tag).FirstOrDefault();
                        if (pa == null)
                        {
                            Tag t = dbBancoQuestoes.dbQuestionShared.Tag.Where(w => w.TagName == tag).FirstOrDefault();
                            if (t == null)
                            {
                                t = new Tag();
                                t.TagName = tag;
                                dbBancoQuestoes.dbQuestionShared.Entry(t).State = EntityState.Added;
                                dbBancoQuestoes.dbQuestionShared.SaveChangesAsync().GetAwaiter().GetResult();
                            }

                            pa = new PublicationTag();
                            pa.idTag = t.idTag;
                            pa.idPublication = this.idPublication;
                            dbBancoQuestoes.dbQuestionShared.Entry(pa).State = EntityState.Added;
                            dbBancoQuestoes.dbQuestionShared.SaveChangesAsync().GetAwaiter().GetResult();
                        }
                    });
                    _TagsTextList = value;
                }
                else
                {
                    _TagsTextList = value;
                }
            }
        }


        private string _PublisherTextList = null;
        [NotMapped]
        public string PublisherTextList
        {
            get
            {
                if (_PublisherTextList == null)
                {
                    List<string> taglist = this.PublicationPublisher.Select(pa => pa.idPublisherNavigation.PublisherName).ToList<string>();
                    _PublisherTextList = taglist.Count > 0 ? taglist.Aggregate<string>((acc, next) => acc + ", " + next) : "";
                }
                return _PublisherTextList;
            }

            set
            {
                if (value != PublisherTextList && dbBancoQuestoes.dbQuestionShared != null)
                {
                    List<String> ListOfStringPublisher = value.Split(", ").ToList<string>();
                    List<PublicationPublisher> ListOfDBPublisher = this.PublicationPublisher.ToList();
                    ListOfDBPublisher.ForEach(e =>
                    {
                        if (!ListOfStringPublisher.Contains(e.idPublisherNavigation.PublisherName))
                        {
                            this.PublicationPublisher.Remove(e);
                            dbBancoQuestoes.dbQuestionShared.Entry(e).State = EntityState.Deleted;
                            dbBancoQuestoes.dbQuestionShared.SaveChangesAsync().GetAwaiter().GetResult();
                        }
                    });
                    ListOfStringPublisher.ForEach(publ =>
                    {
                        PublicationPublisher pp = this.PublicationPublisher.Where(w => w.idPublisherNavigation.PublisherName == publ).FirstOrDefault();
                        if (pp == null)
                        {
                            Publisher p = dbBancoQuestoes.dbQuestionShared.Publisher.Where(w => w.PublisherName == publ).FirstOrDefault();
                            if (p == null)
                            {
                                p = new Publisher();
                                p.PublisherName = publ;
                                dbBancoQuestoes.dbQuestionShared.Entry(p).State = EntityState.Added;
                                dbBancoQuestoes.dbQuestionShared.SaveChangesAsync().GetAwaiter().GetResult();
                            }

                            pp = new PublicationPublisher();
                            pp.idPublisher = p.idPublisher;
                            pp.idPublication = this.idPublication;
                            dbBancoQuestoes.dbQuestionShared.Entry(pp).State = EntityState.Added;
                            dbBancoQuestoes.dbQuestionShared.SaveChangesAsync().GetAwaiter().GetResult();
                        }
                    });
                    _PublisherTextList = value;
                }
                else
                {
                    _PublisherTextList = value;
                }
            }
        }

        [NotMapped]
        public string PublicationPath { get {
                if (dbBancoQuestoes.PathRoot == null)
                    throw new DirectoryNotFoundException("Path Root não setada");
                //string nameFolder = dbBancoQuestoes.PathRoot + '/' + this.PublicationName.ForPath(50) + '-' + this.UUID.ToString();
                string nameFolder = System.IO.Path.Combine( 
                        dbBancoQuestoes.PathRoot ,
                        "pub"+this.idPublication.ToString("0000000000")
                );
                return nameFolder;
            } 
        }

        private bool NomalizeFolderPath()
        {
            if (dbBancoQuestoes.PathRoot == null)
                throw new DirectoryNotFoundException("Path Root não setada");

            if (!Directory.Exists(PublicationPath))
                DirectoryEx.CreateDirectoryRecursively(PublicationPath);
                                
            FileInfo fi = new(this.CoverPath);
            string coverLink = System.IO.Path.Combine(PublicationPath, fi.Name);
            if (!File.Exists(coverLink))
                File.CreateSymbolicLink(coverLink,this.CoverPath );
                
            string detail_json = System.IO.Path.Combine(PublicationPath, $"{this.PublicationName.ForPath()}.detail.json");
            fi = new(detail_json);
            if (!fi.Exists)
                File.WriteAllText(fi.FullName, "");

            return true;
        }

        [NotMapped]
        public string PDFPath { get => this.PublicationFormats?.Where(w => w.Format.ToLower() == "pdf").FirstOrDefault()?.FullPathDocument.Replace("//","/"); }

        private string _FolderPath = null;
        [NotMapped]
        public string FolderPath
        {
            get
            {
                if(_FolderPath != null)
                {
                    if (Directory.Exists(_FolderPath))
                    {
                        return _FolderPath;
                    }
                    else
                    {
                        if (NomalizeFolderPath())
                        {
                            _FolderPath = this.PublicationPath;
                            return _FolderPath;
                        }

                    }
                }
                else
                {
                    if (NomalizeFolderPath())
                    {
                        _FolderPath = this.PublicationPath;
                        return _FolderPath;
                    }
                    else
                    {
                        throw new DirectoryNotFoundException("Path Root não setada");
                        return null;
                    }
                        
                }
                return null;
            }
        }

    }
}
