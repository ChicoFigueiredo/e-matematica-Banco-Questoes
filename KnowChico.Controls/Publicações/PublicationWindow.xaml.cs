using KnowChico.DB.Classes;
using KnowChico.DB.BancoQuestoes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using KnowChico.Controls;
using KnowChico.Controls.Publicações;

namespace KnowChico.Controls.Publicações
{
    /// <summary>
    /// Lógica interna para PublicationWindow.xaml
    /// </summary>
    public partial class PublicationWindow : Window
    {
        public dbBancoQuestoes dbQuestion { get; set; } = GlobalVariables.serviceProvider.GetService<dbBancoQuestoes>();


        public PublicationWindow()
        {
            InitializeComponent();
            FormEdit.db = dbQuestion;
        }

        public PublicationWindow(dbBancoQuestoes dbBancoQuestoesConn, PublicationSelect _LinkedPublicationsControl = null)
        {
            this.dbQuestion = dbBancoQuestoesConn;
            InitializeComponent();
            FormEdit.db = dbBancoQuestoesConn;
            FormEdit.LinkedPublicationsControl= _LinkedPublicationsControl;
            FormEdit.LinkedDataGrid = _LinkedPublicationsControl.gridPublication;
            Publication pub = _LinkedPublicationsControl.gridPublication.SelectedItem as Publication;

            pub = pub.dbQuestoes.Publication.Where(p => p.idPublication == pub.idPublication)
                        .Include(p => p.Questao).ThenInclude(q => q.Questao_Itens)
                        .Include(p => p.Questao).ThenInclude(q => q.Questao_Imagens)
                        .FirstOrDefault();

            FormEdit.DataContext = pub;
            FormEdit.LinkedDataGrid.SelectionChanged += FormEdit.FormEditListenerGrid_SelectionChanged;

            // redundante, mas só consegui forcar o 'tracking' da publicação fazendo reload
            //pub = dbConf.Publication.Find(pub.idPublication);
            pub = dbBancoQuestoesConn.Publication.Where(p => p.idPublication == pub.idPublication)
                        .Include(p => p.Questao).ThenInclude(q => q.Questao_Itens)
                        .Include(p => p.Questao).ThenInclude(q => q.Questao_Imagens)
                        .FirstOrDefault();
            //dbConf.Entry(pub).Collection(p => p.Questao).Load();
            //dbConf.Entry(pub).Collection(p => p.Questao).Load();
            //FormEdit.ListaQuestoes.ListaQuestoes = new ObservableCollection<Questao>(pub.Questao.ToList());
                                                       /*dbConf
                                                            .Questao
                                                            .Where(w => w.idPublication == pub.idPublication)
                                                            .ToList();      */
            Update_Title(null,null);
        }


        
        private void Image_MouseEnter(object sender, MouseEventArgs e)
        {

        }

        private void Image_MouseLeave(object sender, MouseEventArgs e)
        {

        }

        private void Window_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
        }

        private void _this_Initialized(object sender, EventArgs e)
        {

        }

        private void Update_Title(object sender, EventArgs e)
        {
            this.Title = "Publicação " + ((FormEdit.DataContext as Publication)?.PublicationName ?? "");
        }

        private void FormEdit_Loaded(object sender, RoutedEventArgs e)
        {

        }
    }
}
