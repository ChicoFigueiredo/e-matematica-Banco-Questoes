using KnowChico.DB.BancoQuestoes;
using KnowChico.DB.BancoQuestoesAdmin;
using KnowChico.DB.Calibre;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Proxies;
using System;
using System.IO;

namespace KnowChico.DB.Classes
{
    
    public static class DBModels
    {
        //public static string FolderLocationDBSQLServer = @"T:\Dados\Banco_Questoes";
        //public static string FolderLocationDBCalibre = @"T:\Livros";

        //public static string connQuestions      = @$"Server=(LocalDB)\MSSQLLocalDB;Trusted_Connection=True;Database=BQData; AttachDbFilename={FolderLocationDBSQLServer}\BQData.mdf";
        //public static string connQuestionsAdmin = @$"Server=(LocalDB)\MSSQLLocalDB;Trusted_Connection=True;Database=BQAdmin;AttachDbFilename={FolderLocationDBSQLServer}\BQAdmin.mdf";
        //public static string connCalibre        = @$"{FolderLocationDBCalibre}\metadata.db";

        //public static void InitializeConnections(string AdminMDFName, string AdminMDFPath, string QuestoesMDFName, string QuestoesMDFPath, string PathCalibreFile, String PathRoot)
        //{
        //    connQuestions      = @$"Server=(LocalDB)\MSSQLLocalDB;Trusted_Connection=Yes;Database={QuestoesMDFName};AttachDbFilename={QuestoesMDFPath}";
        //    connQuestionsAdmin = @$"Server=(LocalDB)\MSSQLLocalDB;Trusted_Connection=Yes;Database={AdminMDFName};AttachDbFilename={AdminMDFPath}";
        //    connCalibre        = @$"{PathCalibreFile}";
        //    dbBancoQuestoes.PathRoot = PathRoot;
        //}

        //public static dbBancoQuestoes CreateBancoQuestoesContext(string QuestoesMDFName="", string QuestoesMDFPath="")
        //{
        //    var optionsBuilder = new DbContextOptionsBuilder<dbBancoQuestoes>();

        //    if (QuestoesMDFName.Trim() != "" && QuestoesMDFPath.Trim() != "")
        //        optionsBuilder.UseSqlServer(@$"Server=(LocalDB)\MSSQLLocalDB;Trusted_Connection=Yes;Database={QuestoesMDFName};AttachDbFilename={QuestoesMDFPath}");
        //    else
        //        optionsBuilder.UseSqlServer(connQuestions);

        //    return new dbBancoQuestoes(optionsBuilder.Options);
        //}

        //public static dbAppConfigs CreateBancoQuestoesAdminContext(string AdminMDFName="", string AdminMDFPath="")
        //{
        //    var optionsBuilder = new DbContextOptionsBuilder<dbAppConfigs>();
        
        //    if (AdminMDFName.Trim() != "" && AdminMDFPath.Trim() != "")
        //        optionsBuilder.UseSqlServer(@$"Server=(LocalDB)\MSSQLLocalDB;Trusted_Connection=Yes;Database={AdminMDFName};AttachDbFilename={AdminMDFPath}");
        //    else
        //        optionsBuilder.UseSqlServer(connQuestionsAdmin);

        //    return new dbAppConfigs(optionsBuilder.Options);

        //}


        //public static dbCalibre CreatedbCalibreContext(string PathCalibreFile="") {
        //    dbCalibre dbC;
        //    var optionsBuilder = new DbContextOptionsBuilder<dbCalibre>();
        //    optionsBuilder.UseLazyLoadingProxies();
        //    if (PathCalibreFile.Trim() != "")
        //    {
        //        if (File.Exists(PathCalibreFile))
        //        {
        //            optionsBuilder.UseSqlite(@$"DataSource={PathCalibreFile}");
        //            dbC = new dbCalibre(optionsBuilder.Options);
        //            dbC.dbCalibrePath = (new FileInfo(PathCalibreFile)).DirectoryName;
        //        }
        //        else
        //        {
        //            optionsBuilder.UseSqlite(@$"DataSource={connCalibre}");
        //            dbC = new dbCalibre(optionsBuilder.Options);
        //            dbC.dbCalibrePath = (new FileInfo(PathCalibreFile)).DirectoryName;
        //        }
        //    }
        //    else
        //    {
        //        optionsBuilder.UseSqlite(@$"DataSource={connCalibre}");
        //        dbC = new dbCalibre(optionsBuilder.Options);
        //        dbC.dbCalibrePath = (new FileInfo(connCalibre)).DirectoryName;
        //    }
        //    return dbC;
        //}

        //static DBModels()
        //{
        //}
    }
}
