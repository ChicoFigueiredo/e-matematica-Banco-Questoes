using BancoQuestoesDBModels.Classes;
using BancoQuestoesDBModels.Models.BancoQuestoes;
using BancoQuestoesDBModels.Models.BancoQuestoesAdmin;
using BancoQuestoesDBModels.Models.Calibre;
using BancoQuestoesWPF.Properties;
using BancoQuestoesWPF.Windows;
using BancoQuestoesWPFControls;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;

namespace BancoQuestoesWPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static string ConfigurationFile { get => ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.PerUserRoamingAndLocal).FilePath; }
        public App()
        {
            ServiceCollection services = new ServiceCollection();
            ConfigureServices(services);
            GlobalVariables.serviceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(ServiceCollection services)
        {

            DBModels.InitializeConnections(
                AdminMDFName   : Settings.Default.AdminDBName, 
                AdminMDFPath   : Settings.Default.AdminDBPath, 
                QuestoesMDFName: Settings.Default.QuestionsDBName, 
                QuestoesMDFPath: Settings.Default.QuestionsDBPath,
                PathCalibreFile: $@"{Settings.Default.SqliteCalibrePath}\{Settings.Default.SqliteCalibrePadrao}",
                PathRoot       : Settings.Default.PastaPadraoQuestoes
            );

            _ = services.AddDbContext<dbBancoQuestoes>(options => { options.UseSqlServer(DBModels.connQuestions); });
            _ = services.AddDbContext<dbBancoQuestoesAdmin>(options => { options.UseSqlServer(DBModels.connQuestionsAdmin); });
            _ = services.AddDbContext<dbCalibre>(options => { options.UseSqlite(DBModels.connCalibre); });
            
            services.AddSingleton<MainWindow>();

        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var vCulture = new CultureInfo("pt-BR");

            Thread.CurrentThread.CurrentCulture = vCulture;
            Thread.CurrentThread.CurrentUICulture = vCulture;
            CultureInfo.DefaultThreadCurrentCulture = vCulture;
            CultureInfo.DefaultThreadCurrentUICulture = vCulture;

            FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement), new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));

            var mainWindow = GlobalVariables.serviceProvider.GetService<MainWindow>();
            mainWindow.Show();
        }
    }
}

/*
 #if DEBUG
            Properties.Settings.Default.DBAdmin = @"t:\e-matematica\banco-questoes.windows\_databases\Data\BANCO_QUESTOES_Admin.mdf";
            Properties.Settings.Default.Save();
            Trace.WriteLine(ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.PerUserRoamingAndLocal).FilePath);
#endif
 */