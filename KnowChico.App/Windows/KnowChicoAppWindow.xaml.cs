using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Fluent;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using KnowChico.DB.BancoQuestoesAdmin;
using KnowChico.Controls;
using Microsoft.Extensions.DependencyInjection;
using KnowChico.Controls.Calibre;
using KnowChico.DB.Calibre;
using KnowChico.DB.BancoQuestoes;
using Microsoft.EntityFrameworkCore;

namespace KnowChico.App
{
    /// <summary>
    /// Interaction logic for KnowChicoAppWindow.xaml
    /// </summary>
    public partial class KnowChicoAppWindow : RibbonWindow
    {
        private dbAppConfigs dbAdminConfigs = GlobalVariables.serviceProvider.GetService<dbAppConfigs>();
        private dbBancoQuestoes dbQuestoesSelecionada; //= GlobalVariables.serviceProvider.GetService<dbBancoQuestoes>();
        public KnowChicoAppWindow()
        {
            InitializeComponent();
            DataContext = dbAdminConfigs;
        }


        private void KnowChicoAppMainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (SeletorBiblioteca.SelectedIndex < 0)
                SeletorBiblioteca.SelectedIndex = 0;
        }

        private void Copy_CanExecute(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = true;
        private void Cut_CanExecute(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = true;
        private void Paste_CanExecute(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = true;
        private void Quit_CanExecute(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = true;

        private void CalibreImport_CanExecute(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = true;
        private void BibliotecaAdd_CanExecute(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = true;

        private void CalibreImport_Run(object sender, ExecutedRoutedEventArgs e)
        {
            BibliotecasCalibre bc = ((System.Windows.FrameworkElement)e.OriginalSource).DataContext as BibliotecasCalibre;
            if (bc != null)
            {
                //MessageBox.Show($"Calibre Import {bc.FullPath}");

                CalibreBooksWindow cbw = new CalibreBooksWindow(bc);
                books b = cbw.SelecionarBook();
                if (b != null)
                {
                    Publication pub = b.GeneratePublication(dbQuestoesSelecionada);
                    BibliotecasCalibre cdb = dbAdminConfigs.BibliotecasCalibres.FirstOrDefault();
                    dbAdminConfigs.SaveChangesAsync().GetAwaiter().GetResult();


                    PublicationCalibreDB pcdb = new PublicationCalibreDB()
                    {
                        idCalibreDB = cdb.idCalibreDB,
                        idPublication = pub.idPublication
                    };
                    dbQuestoesSelecionada.Entry(pcdb).State = EntityState.Added;
                    dbQuestoesSelecionada.SaveChangesAsync().GetAwaiter().GetResult();
                    ctrlSelecaoPublicacao.RefreshGrid();
                    //Tab1.AddNewPublication(pub);
                }
            }
            else
            {
                MessageBox.Show("Fail");
            }
        }

        private void BibliotecaAdd_Run(object sender, ExecutedRoutedEventArgs e)
        {
            MessageBox.Show("Add Biblio");
        }


        private void Copy_Run(object sender, ExecutedRoutedEventArgs e)
        {
            MessageBox.Show("Coming sun");
        }

        private void Cut_Run(object sender, ExecutedRoutedEventArgs e)
        {
            MessageBox.Show("Coming sun");
        }

        private void Paste_Run(object sender, ExecutedRoutedEventArgs e)
        {
            MessageBox.Show("Coming sun");
        }

        private void SeletorBiblioteca_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count > 0)
            {
                if (e.AddedItems[0] is BibliotecasKnowChico)
                {
                    BibliotecasKnowChico b = e.AddedItems[0] as BibliotecasKnowChico;
                    dbQuestoesSelecionada = new(System.IO.Path.Combine(b.PathFolder, b.MetadataFile));
                    ctrlSelecaoPublicacao.DataContext = dbQuestoesSelecionada;
                }
            }
        }

        private void Quit_Run(object sender, ExecutedRoutedEventArgs e)
        {
            this.Close();
            Application.Current.Shutdown();
        }

    }
}
