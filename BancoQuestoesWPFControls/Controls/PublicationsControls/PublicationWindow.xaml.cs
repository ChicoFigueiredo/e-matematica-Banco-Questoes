using BancoQuestoesDBModels.Classes;
using BancoQuestoesDBModels.Models.BancoQuestoes;
using Microsoft.EntityFrameworkCore;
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

namespace BancoQuestoesWPFControls.Controls.PublicationsControls
{
    /// <summary>
    /// Lógica interna para PublicationWindow.xaml
    /// </summary>
    public partial class PublicationWindow : Window
    {
        public PublicationWindow()
        {
            InitializeComponent();
            FormEdit.dbBancoQuestoesConn = dbBancoQuestoesConn;
        }

        public PublicationWindow(dbBancoQuestoes dbBancoQuestoesConn, PublicationSelect _LinkedPublicationsControl = null)
        {
            this.dbBancoQuestoesConn = dbBancoQuestoesConn;
            InitializeComponent();
            FormEdit.dbBancoQuestoesConn = dbBancoQuestoesConn;
            FormEdit.LinkedPublicationsControl= _LinkedPublicationsControl;
            FormEdit.LinkedDataGrid = _LinkedPublicationsControl.gridPublication;
            Publication pub = _LinkedPublicationsControl.gridPublication.SelectedItem as Publication;
            FormEdit.DataContext = pub;
            FormEdit.LinkedDataGrid.SelectionChanged += FormEdit.FormEditListenerGrid_SelectionChanged;

            // redundante, mas só consegui forcar o 'tracking' da publicação fazendo reload
            //pub = dbBancoQuestoesConn.Publication.Find(pub.idPublication);
            pub = dbBancoQuestoesConn.Publication.Where(p => p.idPublication == pub.idPublication)
                        .Include(p => p.Questao).ThenInclude(q => q.Questao_Itens)
                        .Include(p => p.Questao).ThenInclude(q => q.Questao_Imagens)
                        .FirstOrDefault();
            //dbBancoQuestoesConn.Entry(pub).Collection(p => p.Questao).Load();
            //dbBancoQuestoesConn.Entry(pub).Collection(p => p.Questao).Load();
            //FormEdit.ListaQuestoes.ListaQuestoes = new ObservableCollection<Questao>(pub.Questao.ToList());
                                                       /*dbBancoQuestoesConn
                                                            .Questao
                                                            .Where(w => w.idPublication == pub.idPublication)
                                                            .ToList();      */
            Update_Title(null,null);
        }

        public dbBancoQuestoes dbBancoQuestoesConn { get; set; } = DBModels.CreateBancoQuestoesContext();
        public static DependencyProperty dbBancoQuestoesConnProperty =
            DependencyProperty.Register("dbBancoQuestoesConn", typeof(dbBancoQuestoes), typeof(PublicationWindow),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                PublicationSelect target = (PublicationSelect)obj;
                target.dbBancoQuestoesConn = (dbBancoQuestoes)args.NewValue;
            })
        );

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
