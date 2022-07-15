using BancoQuestoesDBModels.Classes;
using BancoQuestoesDBModels.Models.BancoQuestoes;
using BancoQuestoesDBModels.Models.Calibre;
using System;
using System.Collections.Generic;
using System.Linq;

namespace z_Helpers_Consoles_Banco_Questões
{
    class Program2
    {
        static void Main2(string[] args)
        {
            dbBancoQuestoes dbQ = DBModels.CreateBancoQuestoesContext();
            CalibreDB calibre = dbQ.CalibreDB.FirstOrDefault();
            dbCalibre db = DBModels.CreatedbCalibreContext(@$"{ calibre.Path }\metadata.db");
            //db.books.OrderBy(o => o.title).ToList().ForEach(e => Console.WriteLine(e.title));
            //var test = from ab in db.books_authors_link
            //           join b in db.books on ab.book equals b.id
            //           join a in db.authors on ab.author equals a.id
            //           select new { a.name, b.title };
            //test.ToList().ForEach(e => Console.WriteLine(e.name + " => " + e.title));
            List<books> b = db.books.ToList();
            b.ForEach(l => Console.WriteLine("> " + l.tags_string_list));
        }
    }
}
