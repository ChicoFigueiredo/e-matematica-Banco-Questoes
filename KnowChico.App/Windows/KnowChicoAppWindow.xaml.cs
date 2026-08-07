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
using System.Windows.Forms;
using MessageBox = System.Windows.MessageBox;
using Application = System.Windows.Application;
using Clipboard = System.Windows.Clipboard;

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

        private void GeraBibliografiaLaTex_CanExecute(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = true;
        private void CopiarBibliografiaLaTex_CanExecute(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = true;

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
                    BibliotecasCalibre cdb = dbAdminConfigs.BibliotecasCalibres.FirstOrDefault();
                    dbAdminConfigs.SaveChangesAsync().GetAwaiter().GetResult();

                    var autores = b.authors_string_list;
                    var titulo = b.title;

                    //Publication pub = dbQuestoesSelecionada.Publication.Where(w => w.PublicationAuthor.Contains(autores) && w.PublicationName == titulo).FirstOrDefault();
                    
                    Publication pub = null;

                    if (pub == null)
                        pub = b.GeneratePublication(dbQuestoesSelecionada);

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

        private async void GeraBibliografiaLaTex_Run(object sender, ExecutedRoutedEventArgs e)
        {
            string biblitex = "";
            List<string> listaLivros = new List<string>();
            await dbQuestoesSelecionada.Publication.OrderBy(o => o.PublicationAuthor.First()).ForEachAsync(p => { 
                string mark = p.PublicationAuthor.FirstOrDefault().idAuthorNavigation.AuthorName.Replace(" ","_") + (p.PublicationDate ?? DateTime.Now).Year.ToString();
                string mark_final = mark;
                char inicial = 'a';
                while (listaLivros.Contains(mark_final))
                {
                    inicial++;
                    mark_final = mark + inicial;
                }
                listaLivros.Add(mark_final);
                biblitex += $@"

@Book{{{mark_final},
  author  = {{{p.AuthorTextList.ToString().Replace(",",";")}}},
  date    = {{{(p.PublicationDate??DateTime.Now).ToString("yyyy-MM-dd")}}},
  title   = {{{p.PublicationName}}},
  file    = {{:{p.PDFPath.Replace("\\","/")}:PDF}}
}}
                
    ";
            });

            Clipboard.Clear();

            Clipboard.SetText(biblitex);

            
            using (SaveFileDialog fd = new())
            {
                fd.CheckPathExists = true;
                if (true)
                {

                }
            }

            biblitex = "";
        }

        private async void CopiarBibliografiaLaTex_Run(object sender, ExecutedRoutedEventArgs e)
        {

            string biblitex = "";


            
            List<string> listaLivros = new List<string>();
            await dbQuestoesSelecionada.Publication.OrderBy(o => o.PublicationAuthor.First()).ForEachAsync(p => {
                string mark = p.PublicationAuthor.FirstOrDefault().idAuthorNavigation.AuthorName.Replace(" ", "_") + (p.PublicationDate ?? DateTime.Now).Year.ToString();
                string mark_final = mark;
                char inicial = 'a';
                while (listaLivros.Contains(mark_final))
                {
                    inicial++;
                    mark_final = mark + inicial;
                }
                listaLivros.Add(mark_final);
                biblitex += $@"

@Book{{{mark_final},
  author  = {{{p.AuthorTextList.ToString().Replace(",", ";")}}},
  date    = {{{(p.PublicationDate ?? DateTime.Now).ToString("yyyy-MM-dd")}}},
  title   = {{{p.PublicationName}}},
  file    = {{:{p.PDFPath.Replace("\\", "/")}:PDF}}
}}
                
    ";
            });

            Clipboard.Clear();

            Clipboard.SetText(biblitex);


            using (SaveFileDialog fd = new())
            {
                fd.CheckPathExists = true;
                if (true)
                {

                }
            }

            biblitex = "";
        }
    }
}
