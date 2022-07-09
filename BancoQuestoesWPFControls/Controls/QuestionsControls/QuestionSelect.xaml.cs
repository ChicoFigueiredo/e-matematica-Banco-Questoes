using BancoQuestoesDBModels.Models.BancoQuestoes;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
    /// Interação lógica para QuestionSelect.xam
    /// </summary>
    public partial class QuestionSelect : UserControl
    {


        //        public dbBancoQuestoes db { get => dbBancoQuestoes.dbQuestionShared; set { dbBancoQuestoes.dbQuestionShared = value; /*QuestaoDetailControl_Initialized(null, null);*/ } }
        public dbBancoQuestoes db { get; set; } = GlobalVariables.serviceProvider?.GetService<dbBancoQuestoes>();


        public void QuestaoDetailControl_Initialized(object sender, EventArgs e)
        {
            QuestaoSelecionada.db = db;
        }

        public QuestionSelect()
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

        //private void gridPublication_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    QuestaoSelecionada.DataContext = treeQuestions.SelectedItem;
        //}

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
            q.Tipo_Questao = TiposQuestoes.Com_5_Alternativas; //q.TipoQuestao = 1;
            EntityEntry<Questao> eq = db.Questao.Add(q);
            pub.Questao.Add(q);
            db.SaveChangesAsync().GetAwaiter().GetResult();
            QuestaoSelecionada.DataContext = q;
            //ListaQuestoes.Add(q);
            //treeQuestions.SelectedItem = q;
        }

        private void btnSalve_Click(object sender, RoutedEventArgs e)
        {
            db.SaveChangesAsync().GetAwaiter().GetResult();    
        }

        private void btnPrevious_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnNext_Click(object sender, RoutedEventArgs e)
        {

        }

        private void treeQuestions_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            QuestaoSelecionada.DataContext = treeQuestions.SelectedItem;
        }
    }
}
