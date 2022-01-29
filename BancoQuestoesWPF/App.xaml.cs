using BancoQuestoesDBModels.Classes;
using BancoQuestoesWPF.Properties;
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
            DBModels.InitializeConnections(
                Settings.Default.AdminDBName, Settings.Default.AdminDBPath,
                Settings.Default.QuestionsDBName, Settings.Default.QuestionsDBPath,
                $@"{Settings.Default.SqliteCalibrePath}\{Settings.Default.SqliteCalibrePadrao}",
                Settings.Default.PastaPadraoQuestoes
            );

        }

        protected override void OnStartup(StartupEventArgs e)
        {
            var vCulture = new CultureInfo("pt-BR");

            Thread.CurrentThread.CurrentCulture = vCulture;
            Thread.CurrentThread.CurrentUICulture = vCulture;
            CultureInfo.DefaultThreadCurrentCulture = vCulture;
            CultureInfo.DefaultThreadCurrentUICulture = vCulture;

            FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement), new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));

            base.OnStartup(e);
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