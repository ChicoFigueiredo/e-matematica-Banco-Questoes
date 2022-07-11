using BancoQuestoesDBModels.Classes;
using BancoQuestoesDBModels.Models.BancoQuestoes;
using BancoQuestoesDBModels.Models.BancoQuestoesAdmin;
using BancoQuestoesDBModels.Models.Calibre;
using BancoQuestoesWPF.Properties;
using BancoQuestoesWPF.Windows;
using BancoQuestoesWPFControls;
using Chico.Latex;
using LatexRender5.Queue;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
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
            IHost host = ConfigureServices(services);

            GlobalVariables.serviceProvider = (ServiceProvider)host.Services; //services.BuildServiceProvider();

            MonitorLoop monitorLoop = host.Services.GetRequiredService<MonitorLoop>()!;
            monitorLoop.StartMonitorLoop();

            host.RunAsync();
        }

        private IHost ConfigureServices(ServiceCollection services)
        {

            DBModels.InitializeConnections(
                AdminMDFName   : Settings.Default.AdminDBName, 
                AdminMDFPath   : Settings.Default.AdminDBPath, 
                QuestoesMDFName: Settings.Default.QuestionsDBName, 
                QuestoesMDFPath: Settings.Default.QuestionsDBPath,
                PathCalibreFile: $@"{Settings.Default.SqliteCalibrePath}\{Settings.Default.SqliteCalibrePadrao}",
                PathRoot       : Settings.Default.PastaPadraoQuestoes
            );

            IHost host = Host.CreateDefaultBuilder(null)
                .ConfigureServices((context, services) => {
                    services.AddHostedService<Worker>();
                    services.AddSingleton<Channel<LatexJob>>(_ => Channel.CreateUnbounded<LatexJob>());
                    services.AddSingleton<MonitorLoop>();
                    services.AddDbContext<dbBancoQuestoes>(options => { options.UseSqlServer(DBModels.connQuestions); });
                    services.AddDbContext<dbBancoQuestoesAdmin>(options => { options.UseSqlServer(DBModels.connQuestionsAdmin); });
                    services.AddDbContext<dbCalibre>(options => { options.UseSqlite(DBModels.connCalibre); });
                    //services.AddSingleton<LatexRender>();
                    services.AddSingleton<MainWindow>();
                }).Build();

            return host;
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