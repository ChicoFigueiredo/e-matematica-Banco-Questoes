using KnowChico.DB.Classes;
using KnowChico.DB.BancoQuestoes;
using KnowChico.DB.BancoQuestoesAdmin;
using KnowChico.OCR.Windows;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Ribbon;
using System.Windows.Input;
using KnowChico.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace BancoQuestoesWPF.Windows
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class WinOptions : RibbonWindow
    {
        //dbAppConfigs dbConf = GlobalVariables.serviceProvider.GetService<dbAppConfigs>(); //new("configs.dbConf"); //DBModels.CreateBancoQuestoesContext();
        dbBancoQuestoes db; //= DBModels.CreateBancoQuestoesContext(Properties.Settings.Default.QuestionsDBName, Properties.Settings.Default.QuestionsDBPath);
        dbAppConfigs dbConf = GlobalVariables.serviceProvider.GetService<dbAppConfigs>(); //new("configs.dbConf"); //DBModels.CreateBancoQuestoesContext(); DBModels.CreateBancoQuestoesAdminContext(Properties.Settings.Default.AdminDBName, Properties.Settings.Default.AdminDBPath);

        List<Questao> listaQuestoes;
        public List<String> TagListSource { get; set; }  = new List<string>();
        public WinOptions()
        {
            InitializeComponent();
            DataContext = this;
            preencheTeste();

        }

        private void preencheTeste()
        {
        }

        private void TagInput_Loaded(object sender, RoutedEventArgs e)
        {
        }

        private void TesteGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //CadastroQuestao q = new CadastroQuestao(dbQuestoes,(Questao) TesteGrid.SelectedItem);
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
                            ContentPanelMain.UpdateLayout();
                        }
                    }
                }
            }
        }

        private void RibbonWindow_Loaded(object sender, RoutedEventArgs e)
        {
            RibbonWin_SelectionChanged(sender, null);
        }

        private void Event_CallClose(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
