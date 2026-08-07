using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Xobject;
using KnowChico.ToolKit.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text.Json;
using GhostscriptSharp;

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
                if(_AuthorTextList == null && this.PublicationAuthor?.Count > 0)
                {
                    List<string> taglist = this.PublicationAuthor.Select(pa => pa.idAuthorNavigation.AuthorName).OrderBy(o => o).ToList<string>();
                    _AuthorTextList = taglist.Count > 0 ? taglist.Aggregate<string>((acc, next) => acc + ", " + next) : "";
                }
                return _AuthorTextList;
            }

            set
            {
                if (value != AuthorTextList && dbQuestoes != null)
                {
                    List<String> ListOfStringAuthor = value.Split(", ").ToList<string>();
                    List<PublicationAuthor> ListOfDBAuthor = this.PublicationAuthor?.ToList();
                    ListOfDBAuthor?.ForEach(e =>
                    {
                        if (!ListOfStringAuthor.Contains(e.idAuthorNavigation.AuthorName))
                        {
                            this.PublicationAuthor.Remove(e);
                            dbQuestoes.Entry(e).State = EntityState.Deleted;
                            dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();
                        }
                    });
                    ListOfStringAuthor.ForEach(aut =>
                    {
                        PublicationAuthor pa = this.PublicationAuthor?.Where(w => w.idAuthorNavigation.AuthorName == aut).FirstOrDefault();
                        if(pa == null)
                        {
                            Author a = dbQuestoes.Author.Where(w => w.AuthorName == aut).FirstOrDefault();
                            if (a == null)
                            {
                                a = new Author();
                                a.AuthorName = aut;
                                dbQuestoes.Entry(a).State = EntityState.Added;
                                dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();
                            }

                            if (this.idPublication > 0)
                            {
                                pa = new PublicationAuthor();
                                pa.idAuthor = a.idAuthor;
                                pa.idPublication = this.idPublication;
                                dbQuestoes.Entry(pa).State = EntityState.Added;
                                dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();
                            }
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
                if (_TagsTextList == null && this.PublicationTag?.Count > 0)
                {
                    List<string> taglist = this.PublicationTag.Select(pa => pa.idTagNavigation.TagName).ToList<string>();
                    _TagsTextList = taglist.Count > 0 ? taglist.Aggregate<string>((acc, next) => acc + ", " + next) : "";
                }
                return _TagsTextList;
            }

            set
            {
                if (value != TagsTextList && dbQuestoes != null)
                {
                    List<String> ListOfStringTag = value.Split(", ").ToList<string>();
                    List<PublicationTag> ListOfDBTag = this.PublicationTag?.ToList();
                    ListOfDBTag?.ForEach(e =>
                    {
                        if (!ListOfStringTag.Contains(e.idTagNavigation.TagName))
                        {
                            this.PublicationTag.Remove(e);
                            dbQuestoes.Entry(e).State = EntityState.Deleted;
                            dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();
                        }
                    });
                    ListOfStringTag.ForEach(tag =>
                    {
                        PublicationTag pa = this.PublicationTag?.Where(w => w.idTagNavigation.TagName == tag).FirstOrDefault();
                        if (pa == null)
                        {
                            Tag t = dbQuestoes.Tag.Where(w => w.TagName == tag).FirstOrDefault();
                            if (t == null)
                            {
                                t = new Tag();
                                t.TagName = tag;
                                dbQuestoes.Entry(t).State = EntityState.Added;
                                dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();
                            }

                            pa = new PublicationTag();
                            pa.idTag = t.idTag;
                            pa.idPublication = this.idPublication;
                            dbQuestoes.Entry(pa).State = EntityState.Added;
                            dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();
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
                if (_PublisherTextList == null && this.PublicationPublisher?.Count > 0)
                {
                    List<string> taglist = this.PublicationPublisher?.Select(pa => pa.idPublisherNavigation.PublisherName).ToList<string>();
                    _PublisherTextList = taglist.Count > 0 ? taglist.Aggregate<string>((acc, next) => acc + ", " + next) : "";
                }
                return _PublisherTextList;
            }

            set
            {
                if (value != PublisherTextList && dbQuestoes != null)
                {
                    List<String> ListOfStringPublisher = value.Split(", ").ToList<string>();
                    List<PublicationPublisher> ListOfDBPublisher = this.PublicationPublisher?.ToList();
                    ListOfDBPublisher?.ForEach(e =>
                    {
                        if (!ListOfStringPublisher.Contains(e.idPublisherNavigation.PublisherName))
                        {
                            this.PublicationPublisher.Remove(e);
                            dbQuestoes.Entry(e).State = EntityState.Deleted;
                            dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();
                        }
                    });
                    ListOfStringPublisher?.ForEach(publ =>
                    {
                        PublicationPublisher pp = this.PublicationPublisher?.Where(w => w.idPublisherNavigation.PublisherName == publ).FirstOrDefault();
                        if (pp == null)
                        {
                            Publisher p = dbQuestoes.Publisher.Where(w => w.PublisherName == publ).FirstOrDefault();
                            if (p == null)
                            {
                                p = new Publisher();
                                p.PublisherName = publ;
                                dbQuestoes.Entry(p).State = EntityState.Added;
                                dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();
                            }

                            pp = new PublicationPublisher();
                            pp.idPublisher = p.idPublisher;
                            pp.idPublication = this.idPublication;
                            dbQuestoes.Entry(pp).State = EntityState.Added;
                            dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();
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
            {
                try
                {
                    File.CreateSymbolicLink(coverLink,this.CoverPath);
                } 
                catch
                {
                    try
                    {
                        File.Copy(this.CoverPath, coverLink);
                    }
                    catch
                    {

                    }
                }
            }
                
            string detail_json = System.IO.Path.Combine(PublicationPath, $"{this.PublicationName.ForPath()}.detail.json");
            fi = new(detail_json);
            if (!fi.Exists)
                File.WriteAllText(fi.FullName, "");

            return true;
        }

        [NotMapped]
        public string PDFPath { 
            get => this.PublicationFormats?.Where(w => w.Format.ToLower() == "pdf").FirstOrDefault()?.FullPathDocument.Replace("//","/"); 
        }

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

        public static Publication CreateFromPDF(string filename, dbBancoQuestoes db = null)
        {
            Publication np = new(db);
            FileInfo fi = new FileInfo(filename);
            using (PdfReader pdfR = new PdfReader(filename))
            {
                using (PdfDocument doc = new PdfDocument(pdfR))
                {
                    string nome = doc.GetDocumentInfo().GetTitle();
                    if ((nome ?? "") != "")
                        np.PublicationName = nome;
                    else
                        np.PublicationName = fi.Name.Replace($".{fi.Extension}", "");

                    string authors = doc.GetDocumentInfo().GetAuthor();
                    if ((authors ?? "") != "")
                        np.AuthorTextList = authors;
                    else
                        np.AuthorTextList = "Sem Nome";

                    db.Publication.Add(np);
                    db.SaveChanges();

                    DirectoryEx.CreateDirectoryRecursively(np.PublicationPath);
                    np.Path = np.PublicationPath;
                    np.CoverPath = System.IO.Path.Combine(np.Path, "cover.png");
                    db.SaveChanges();

                    if (np.NomalizeFolderPath())
                    {
                        string filePub = System.IO.Path.Combine(np.Path, $"pub{np.idPublication.ToString("0000000000")}-{np.PublicationName}.pdf");
                        File.Copy(filename, filePub, true);
                        PublicationFormats pf = new() { idPublication = np.idPublication, Format = "pdf", FullPathDocument = filePub, SizeInBytes = (new FileInfo(filePub)).Length };
                        db.PublicationFormats.Add(pf);
                        np.PublicationFormats = new List<PublicationFormats>();
                        np.PublicationFormats.Add(pf);
                        db.SaveChanges();

                        float w = doc.GetFirstPage().GetPageSizeWithRotation().GetWidth();
                        float h = doc.GetFirstPage().GetPageSizeWithRotation().GetHeight();
                        if (File.Exists(np.CoverPath))
                            File.Delete(np.CoverPath);
                        
                        GhostscriptWrapper.GeneratePageThumb(filePub, np.CoverPath, 1, 600, 600, (int) w , (int)h);
                        np.NomalizeFolderPath();
                    }

                }
            }




            return np;
        }

    }
}
