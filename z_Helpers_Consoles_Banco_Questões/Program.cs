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

using Microsoft.EntityFrameworkCore.SqlServer;

namespace z_Helpers_Consoles_Banco_Questões
{
    class Program
    {

        static void Main(string[] args)
        {
            int CountSymbolGroupName = 0;

            DbContextOptionsBuilder optionsBuilder = new DbContextOptionsBuilder<dbBancoQuestoes>();

            using (var db = new dbBancoQuestoes(optionsBuilder.UseSqlServer(@"Server=df7436sr671.corp.caixa.gov.br;Database=BancoQuestoes;Trusted_Connection=True;TrustServerCertificate=True;")))
            {
                db.Database.EnsureCreated();
                return;

            }

        }

        static void Main3(string[] args)
        {
        }
    }
}
