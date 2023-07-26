using KnowChico.Controls;
using KnowChico.DB.BancoQuestoesAdmin;
using KnowChico.DB.LatexSimbols;
using LatexRender5.Queue;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media.Imaging;

namespace KnowChico.App
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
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

                    string strConfigs = (new System.IO.FileInfo(KnowChico.App.Properties.Settings.Default.AppConfigFile)).FullName;
                    services.AddDbContext<dbAppConfigs>(options => { options.UseSqlite($"DataSource={strConfigs}"); });


                    string strLatexMetadataFile = (new System.IO.FileInfo(KnowChico.App.Properties.Settings.Default.LatexMetadataFile)).FullName;
                    services.AddDbContext<dbLatexMetadata>(options => { options.UseSqlite($"DataSource={strLatexMetadataFile}"); });

                    services.AddSingleton<Channel<LatexJob>>(_ => Channel.CreateUnbounded<LatexJob>());
                    services.AddSingleton<MonitorLoop>();

                    services.AddSingleton<KnowChicoAppWindow>();
                }).Build();

            return host;
        }

        private void OnStartup(object sender, StartupEventArgs e)
        {
            var vCulture = new CultureInfo("pt-BR");

            Thread.CurrentThread.CurrentCulture = vCulture;
            Thread.CurrentThread.CurrentUICulture = vCulture;
            CultureInfo.DefaultThreadCurrentCulture = vCulture;
            CultureInfo.DefaultThreadCurrentUICulture = vCulture;

            FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement), new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));

            dbAppConfigs dbAdminConfigs = GlobalVariables.serviceProvider.GetService<dbAppConfigs>();

            if (false)
            {
                BitmapSource img = Clipboard.GetImage();
                winInsertImages wi = new(null,img);
                wi.ShowDialog();
            }

            var mainWindow = GlobalVariables.serviceProvider.GetService<KnowChicoAppWindow>();
            mainWindow.Show();
        }
    }
}
