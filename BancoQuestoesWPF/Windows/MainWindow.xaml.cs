using Microsoft.EntityFrameworkCore;
using KnowChico.DB.Classes;
using KnowChico.DB.BancoQuestoes;
using KnowChico.DB.Calibre;
using BancoQuestoesWPFControls.Controls.CalibreBooksControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Ribbon;
using System.Windows.Input;
using BancoQuestoesWPFControls;
using Microsoft.Extensions.DependencyInjection;
using KnowChico.Screenshot;
using KnowChico.OCR.Windows;
using KnowChico.OCR.Classes;
using KnowChico.DB.BancoQuestoesAdmin;
using KnowChico.Controls;

namespace BancoQuestoesWPF.Windows
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : RibbonWindow
    {
        private dbBancoQuestoes db = GlobalVariables.serviceProvider?.GetService<dbBancoQuestoes>(); //. //DBModels.CreateBancoQuestoesContext(Properties.Settings.Default.QuestionsDBName, Properties.Settings.Default.QuestionsDBPath);
        private dbAdminConfigs dbAdminConfigs = GlobalVariables.serviceProvider?.GetService<dbAdminConfigs>();

        List<Questao> listaQuestoes;
        public List<String> TagListSource { get; set; }  = new List<string>();

        public MainWindow()
        {
            InitializeComponent();
            //DataContext = this;
            //listaQuestoes = db.Questaos.ToList<Questao>();
            //TesteGrid.ItemsSource = listaQuestoes;
        }

        private void preencheTeste()
        {
        }

        private void TesteGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //CadastroQuestao q = new CadastroQuestao(db,(Questao) TesteGrid.SelectedItem);
            //q.ShowDialog();
        }

        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void Window_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            WindowState = WindowState == WindowState.Normal ? WindowState.Maximized : WindowState.Normal;
        }

        private void Ribbon_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void RibbonButton_Click(object sender, RoutedEventArgs e)
        {
            OCR_Get ocr = new OCR_Get();
            MessageBox.Show(ocr.GetOCRString());
        }
        private void EA_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(GetTextFromCapture.GetText());
        }

        private void RibbonWin_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(ContentPanelMain != null)
            {
                foreach ( UIElement p in ContentPanelMain?.Children)
                {
                    if (p is Control)
                    {
                        Control pc = (p as Control);
                        if (pc.Name.ToUpper().Contains("TAB")) {
                            if (pc.Name.ToUpper() == "TAB" + RibbonWin.SelectedIndex)
                                pc.Visibility = Visibility.Visible;
                            else
                                pc.Visibility = Visibility.Hidden;
                        }
                    }
                }
            }
        }

        private void RibbonWindow_Loaded(object sender, RoutedEventArgs e)
        {
            RibbonWin_SelectionChanged(sender, null);
        }

        private void menuOptions_Click(object sender, RoutedEventArgs e)
        {
            WinOptions wo = new WinOptions();
            wo.ShowDialog();
        }

        private void SelectCalibreBook_Click(object sender, RoutedEventArgs e)
        {
            CalibreBooksWindow cbw = new CalibreBooksWindow();
            books b = cbw.SelecionarBook();
            if (b != null)
            {
                Publication pub = b.GeneratePublication(db);
                BibliotecasCalibre cdb = dbAdminConfigs.BibliotecasCalibres.FirstOrDefault();
                db.SaveChangesAsync().GetAwaiter().GetResult();
            

                PublicationCalibreDB pcdb = new PublicationCalibreDB()
                {
                    idCalibreDB = cdb.idCalibreDB,
                    idPublication = pub.idPublication
                };
                db.Entry(pcdb).State = EntityState.Added;
                db.SaveChangesAsync().GetAwaiter().GetResult();
                Tab1.AddNewPublication(pub);
            }
        }

    }
}
