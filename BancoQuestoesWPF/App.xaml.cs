using KnowChico.DB.Classes;
using KnowChico.DB.BancoQuestoes;
using KnowChico.DB.BancoQuestoesAdmin;
using KnowChico.DB.Calibre;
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
using KnowChico.DB.LatexSimbols;
using KnowChico.Controls;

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
            IHost host = Host.CreateDefaultBuilder(null)
                .ConfigureServices((context, services) => {
                    services.AddHostedService<Worker>();

                    string strConfigs = (new System.IO.FileInfo("./config_knowchico.dbQuestoes")).FullName;
                    services.AddDbContext<dbAppConfigs>(options => { options.UseSqlite($"DataSource={strConfigs}"); });

                    //services.AddDbContext<dbBancoQuestoes>(options => { options.UseSqlServer(DBModels.connQuestions); });
                    //services.AddDbContext<dbCalibre>(options => { options.UseSqlite(DBModels.connCalibre); });
                    
                    services.AddDbContext<dbBancoQuestoes>(options => { options.UseSqlite("DataSource=default.knowchico"); });

                    //string strLatexMetadataFile = (new System.IO.FileInfo("./assets/latex/LatexMetadata.dbQuestoes")).FullName;
                    string strLatexMetadataFile = (new System.IO.FileInfo("./assets/latex/LatexMetadata.dbAdminConfigs")).FullName;
                    services.AddDbContext<dbLatexMetadata>(options => { options.UseSqlite($"DataSource={strLatexMetadataFile}"); });

                    services.AddSingleton<Channel<LatexJob>>(_ => Channel.CreateUnbounded<LatexJob>());
                    services.AddSingleton<MonitorLoop>();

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

            dbAppConfigs dbAdminConfigs = GlobalVariables.serviceProvider.GetService<dbAppConfigs>();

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