using KnowChico.DB.Classes;
using KnowChico.DB.BancoQuestoes;
using KnowChico.DB.Calibre;
using KnowChico.DB.BancoQuestoesAdmin;
using KnowChico.DB.LatexSimbols;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;
using System.Text;
using Svg;
using System.Drawing.Imaging;
using System.Windows.Media.Imaging;
using System.Drawing;
using KnowChico.ToolKit.Helpers;
using iText.Kernel.Pdf;
using iText.Signatures;

namespace z_Helpers_Consoles_Banco_Questões
{
    class Program3
    {
        private static string tempFolder   = @"T:\temp\latex"; 
        private static string folder       = @"T:\Dev\_scrap\texstudio\symbols-ng";
        private static string databaseName = $@"{tempFolder}\LatexMetadata-{DateTime.Now:yyyy-MM-dd.HH-mm-ss.ffff}.db";

        static void Main4(string[] args)
        {
            PdfReader pdfR = new PdfReader(@"T:\Livros\Gelson Iezzi\Fundamentos de Matematica Elementar (18)\Fundamentos de Matematica Eleme - Gelson Iezzi.pdf");
            PdfDocument doc = new PdfDocument(pdfR);
            Console.WriteLine($@"Titulo = {doc.GetDocumentInfo().GetTitle()}");
            Console.WriteLine($@"Autor = {doc.GetDocumentInfo().GetAuthor()}");
            Console.WriteLine($@"Tags = {doc.GetDocumentInfo().GetKeywords()}");
            
        }

        static void Main3(string[] args)
        {
            int CountSymbolGroupName = 0;

            DbContextOptionsBuilder optionsBuilder = new DbContextOptionsBuilder<dbLatexMetadata>();
            using (var db = new dbLatexMetadata(databaseName))
            {
                db.Database.EnsureCreated();
                // Evitar usar por aciende
                //CaptureFromTexEditorImages(db);
                //CaptureAutocomplete(db);
                //CaptureIcons(db);
                return;

            }
        }


        //private static void CaptureIcons(dbLatexMetadata db)
        //{
        //    dbAppConfigs ori = new dbAppConfigs(@"Server=(LocalDB)\MSSQLLocalDB;Database=BQAdmin;Integrated Security=true;");
        //    ori.LatexIconMenu_Group.ToList().ForEach(g =>
        //    {
        //        var lg = new KnowChico.DB.LatexSimbols.LatexIconMenu_Group()
        //        {
        //            idLatexIconMenu_Group = g.idLatexIconMenu_Group,
        //            iOrdem = g.iOrdem,
        //            vGrupo = g.vGrupo,
        //        };
        //        db.LatexIconMenu_Groups.Add(lg);
        //        Console.WriteLine(@$" Group >> {lg.vGrupo}");
        //    });

        //    ori.LatexIconMenu_SubGroup.ToList().ForEach(sg =>
        //    {
        //        var lsg = new KnowChico.DB.LatexSimbols.LatexIconMenu_SubGroup()
        //        {
        //            idLatexIconMenu_SubGroup = sg.idLatexIconMenu_SubGroup,
        //            idLatexIconMenu_Group = sg.idLatexIconMenu_Group,
        //            vSubGrupo = sg.vSubGrupo,
        //            iOrdem = sg.iOrdem
        //        };
        //        db.LatexIconMenu_SubGroups.Add(lsg);
        //        Console.WriteLine(@$" SubGroup >> {lsg.vSubGrupo}");
        //    });

        //    ori.LatexIconMenu.ToList().ForEach(i =>
        //    {
        //        var li = new KnowChico.DB.LatexSimbols.LatexIconMenu()
        //        {
        //            idLatexIcon_Menu = i.idLatexIcon_Menu,
        //            idLatexIconMenu_SubGroup = i.idLatexIconMenu_SubGroup,
        //            vNome = i.vNome,
        //            iOrdem = i.iOrdem,
        //            vImagemBase64 = i.vImagemBase64,
        //            vKeyShortcut = i.vKeyShortcut,
        //            vTemplateLatex = i.vTemplateLatex
        //        };
        //        db.LatexIconMenus.Add(li);
        //        Console.WriteLine(@$" Icon >> {li.vNome}");
        //    });


        //    db.SaveChangesAsync().GetAwaiter().GetResult();
        //}



        //private static void CaptureAutocomplete(dbLatexMetadata db)
        //{
        //    dbAppConfigs ori = new dbAppConfigs(@"Server=(LocalDB)\MSSQLLocalDB;Database=BQAdmin;Integrated Security=true;");
        //    ori.LatexAutoComplete.ToList().ForEach(a =>
        //    {
        //        var ac = new KnowChico.DB.LatexSimbols.LatexAutoComplete()
        //        {
        //            //idLatexAutoComplete = a.idLatexAutoComplete,
        //            AutoComplete = a.AutoComplete,
        //            Content = a.Content,
        //            Description = a.Description,
        //            PrimaryPriority = (double) (a.PrimaryPriority ?? 0),
        //            Text = a.Text,
        //            UseCount = 0
        //        };
        //        db.LatexAutoCompletes.Add(ac);
        //        Console.WriteLine(@$" AutoComplete >> {ac.AutoComplete} = {ac.Content.Replace('\n', ' ').Replace('\r', ' ')}");
        //    });
        //    db.SaveChangesAsync().GetAwaiter().GetResult();
        //}




        private static void CaptureFromTexEditorImages(dbLatexMetadata db)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(Symbols));
            LatexSimbolGroup g = null;
            foreach (string f in Directory.GetFiles(folder, "*.xml"))
            {
                Console.WriteLine(@$"{f}");
                using (StreamReader sr = new StreamReader(f))
                {
                    try
                    {
                        Symbols xml = (Symbols)serializer.Deserialize(sr);
                        int pictureIndex = 0;
                        g = new LatexSimbolGroup() { SimbolGroup = xml.SymbolGroupName.ToList().Where(w => w != "user").First() };
                        db.LatexSimbolGroups.Add(g);
                        db.SaveChanges();

                        xml.CommandDefinition.ForEach(s =>
                        {
                            pictureIndex++;
                            LatexSimbol simb = new LatexSimbol()
                            {
                                SimbolGroupId = g.IdSimbolGroup,
                                LatexCommand = s.LatexCommand,
                                UnicodeSimbol = s.UnicodeCommand,
                                MathMode = s.MathMode,
                                ForcePNG = s.ForcePNG,  
                                Package = s.Package?.Name ?? "",
                                PictureIndex = pictureIndex,
                            };
                            Console.WriteLine(@$" Simbol >> {simb.LatexCommand} = {simb.UnicodeSimbol}");

                            string fileSVG = Path.Combine(folder, g.SimbolGroup, $"img{pictureIndex.ToString("000")}{g.SimbolGroup}.svg");
                            string filePNG = Path.Combine(folder, g.SimbolGroup, $"img{pictureIndex.ToString("000")}{g.SimbolGroup}.png");

                            if (File.Exists(fileSVG))
                                simb.SVGSimbolOriginal = File.ReadAllText(fileSVG);

                            if (File.Exists(filePNG))
                            {
                                simb.PNGSimbol = File.ReadAllBytes(filePNG);

                            }
                            else
                            {
                                if (File.Exists(fileSVG))
                                {
                                    var svgDocument = SvgDocument.Open(fileSVG);
                                    Bitmap bitmap = svgDocument.Draw(0, 24);
                                    filePNG = @$"{tempFolder}\testepng\img{pictureIndex.ToString("000")}{g.SimbolGroup}.png";
                                    bitmap.Save(filePNG, ImageFormat.Png);
                                    BitmapSource bmpS = bitmap.ConvertToBitmapSource();
                                    simb.PNGSimbol = File.ReadAllBytes(filePNG);
                                }
                            }


                            db.LatexSimbols.Add(simb);
                            //db.SaveChanges();
                        });
                        db.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                    }
                }
            }
        }
    }
}
