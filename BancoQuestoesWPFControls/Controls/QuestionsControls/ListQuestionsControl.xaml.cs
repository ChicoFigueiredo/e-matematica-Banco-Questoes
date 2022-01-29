using BancoQuestoesDBModels.Models.BancoQuestoes;
using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BancoQuestoesWPFControls.Controls.QuestionsControls
{
    /// <summary>
    /// Interação lógica para ListQuestionsControl.xam
    /// </summary>
    public partial class ListQuestionsControl : UserControl
    {


        public dbBancoQuestoes dbBancoQuestoesConn { get => dbBancoQuestoes.dbQuestionShared; set { dbBancoQuestoes.dbQuestionShared = value; _this_Initialized(null, null); } }
        public static DependencyProperty dbBancoQuestoesConnProperty =
            DependencyProperty.Register("dbBancoQuestoesConn", typeof(dbBancoQuestoes), typeof(ListQuestionsControl),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                ListQuestionsControl target = (ListQuestionsControl)obj;
                target.dbBancoQuestoesConn = (dbBancoQuestoes)args.NewValue;
            })
        );

        public List<Questao> ListaQuestoes
        {
            get => (List<Questao>)GetValue(ListaQuestoesProperty);
            set {
                SetValue(ListaQuestoesProperty, value);
                gridQuestions.ItemsSource = value;
            }
        }
        
        public static readonly DependencyProperty ListaQuestoesProperty =
            DependencyProperty.Register(
                nameof(ListaQuestoes), typeof(List<Questao>), typeof(ListQuestionsControl),
                new FrameworkPropertyMetadata(
                    null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        private void _this_Initialized(object sender, EventArgs e)
        {
            //MessageBox.Show("0");
            QuestaoSelecionada.dbBancoQuestoesConn = dbBancoQuestoesConn;
        }

        public ListQuestionsControl()
        {
            InitializeComponent();
        }

        private void SearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (SearchBox.Text != "")
                ClearSearchBox.Visibility = Visibility.Visible;
            else
                ClearSearchBox.Visibility = Visibility.Collapsed;
        }


        private void ClearSearchBox_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            ClearSearchBox.Visibility = Visibility.Collapsed;
            SearchBox_OnWriteEvent(sender, e);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            SearchBox_OnWriteEvent(sender, e);
        }

        private async void SearchBox_OnWriteEvent(object sender, EventArgs e)
        {
            string query = SearchBox.Text.Trim().ToUpper(); /*
            Publication currentItem = (Publication)gridPublication.SelectedItem;
            if (query != "")
            {
                ObservableCollection<Publication> filteredList;
                if (CalibreFromDetail.IsFindOnTags)
                {
                    filteredList =
                        new ObservableCollection<Publication>(ListFull.Where(w =>
                               w.AuthorSort.ToUpper().Contains(query)
                            || w.PublicationName.ToUpper().Contains(query)
                            || w.AuthorSort.ToUpper().Contains(query)
                            )
                        );
                }
                else
                {
                    filteredList =
                        new ObservableCollection<Publication>(ListFull.Where(w =>
                               w.AuthorSort.ToUpper().Contains(query)
                            || w.PublicationName.ToUpper().Contains(query)
                            )
                        );
                }
                gridPublication.ItemsSource = filteredList;
                if (filteredList.Contains(currentItem))
                    gridPublication.ScrollIntoView(currentItem);
            }
            else
            {
                gridPublication.ItemsSource = ListFull;
                gridPublication.ScrollIntoView(currentItem);
            }*/
        }

        private void gridPublication_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            QuestaoSelecionada.DataContext = gridQuestions.SelectedItem;
        }

        private void gridPublication_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            //throw new NotImplementedException();
        }

        private void gridPublication_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //throw new NotImplementedException();
        }

        private void gridPublication_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            //throw new NotImplementedException();
        }

        private void btnAddNew_Click(object sender, RoutedEventArgs e)
        {
            Publication pub = this.DataContext as Publication;
            Questao q = new Questao();
            q.idPublication = pub.idPublication;
            q.TipoQuestao = 1;
            dbBancoQuestoesConn.Questao.Add(q);
            QuestaoSelecionada.DataContext = q;
        }

        private void btnSalve_Click(object sender, RoutedEventArgs e)
        {
            dbBancoQuestoesConn.SaveChangesAsync().GetAwaiter().GetResult();    
        }

        private void btnPrevious_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnNext_Click(object sender, RoutedEventArgs e)
        {

        }

    }
}
