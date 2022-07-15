using BancoQuestoesDBModels.Classes;
using BancoQuestoesDBModels.Models.BancoQuestoes;
using BancoQuestoesDBModels.Models.Calibre;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BancoQuestoesDBModels.Model.LatexSimbols;
using System.Xml;
using System.Xml.Serialization;
using System.Text;
using Svg;
using System.Drawing.Imaging;
using System.Windows.Media.Imaging;
using System.Drawing;
using KnowChico.ToolKit.Helpers;

namespace z_Helpers_Consoles_Banco_Questões
{
    class Program
    {
        static void Main(string[] args)
        {
            string folder = @"T:\Dev\_scrap\texstudio\symbols-ng";
            string databaseName = $@"LatexMetadata-{DateTime.Now.ToString("yyyy-MM-dd.HH-mm-ss.ffff")}.db";
            XmlSerializer serializer = new XmlSerializer(typeof(Symbols));
            LatexSimbolGroup g = null;
            int CountSymbolGroupName = 0;
            DbContextOptionsBuilder optionsBuilder = new DbContextOptionsBuilder<dbLatexMetadata>();

            using (var db = new dbLatexMetadata(databaseName))
            {
                db.Database.EnsureCreated();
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
                                    IdSimbolGroup = g.IdSimbolGroup,
                                    LatexCommand = s.LatexCommand,
                                    UnicodeSimbol = s.UnicodeCommand,
                                    MathMode = s.MathMode,
                                    ForcePNG = s.ForcePNG,
                                    Package = s.Package?.Name ?? "",
                                    PictureIndex = pictureIndex,
                                };
                                Console.WriteLine(@$"  >> {simb.LatexCommand} = {simb.UnicodeSimbol}");
                                db.LatexSimbols.Add(simb);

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
                                        Bitmap bitmap = svgDocument.Draw(0,128);
                                        filePNG = @$"t:\temp\testepng\img{pictureIndex.ToString("000")}{g.SimbolGroup}.png";
                                        bitmap.Save(filePNG, ImageFormat.Png);
                                        BitmapSource bmpS = bitmap.ConvertToBitmapSource();
                                        simb.PNGSimbol = File.ReadAllBytes(filePNG);
                                    }
                                }


                            });
                            db.SaveChanges();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.ToString());
                        }
                    }
                }

                return;






            }
        }
    }
}
