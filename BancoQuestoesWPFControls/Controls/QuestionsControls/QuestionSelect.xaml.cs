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

        private void btnAddNewChild_Click(object sender, RoutedEventArgs e)
        {
            AdicionarItem(true);
        }

        private void btnAddNewBrother_Click(object sender, RoutedEventArgs e)
        {
            AdicionarItem(false);
        }

        private void AdicionarItem(bool eFilho = false)
        {
            Publication pub = this.DataContext as Publication;
            Questao questaoSelecionada = treeQuestions.SelectedItem as Questao;

            Questao q = new Questao();
            q.idPublication = pub.idPublication;

            if (questaoSelecionada != null)
            {                
                if (eFilho)
                {
                    q.IdQuestao_Pai = questaoSelecionada.IdQuestao;
                    q.Nivel = (byte)(questaoSelecionada.Nivel + 1);
                    questaoSelecionada.Filhos.Add(q);

                    if (questaoSelecionada.Tipo_Questao == TiposQuestoes.Capitulo)
                        q.Tipo_Questao = TiposQuestoes.Seção;
                    else
                        q.Tipo_Questao = TiposQuestoes.Com_5_Alternativas;
                }
                else
                {
                    q.IdQuestao_Pai = questaoSelecionada.IdQuestao_Pai;
                    q.Nivel = questaoSelecionada.Nivel;
                    questaoSelecionada.Pai.Filhos.Add(q);

                    if (questaoSelecionada.Tipo_Questao == TiposQuestoes.Capitulo)
                        q.Tipo_Questao = TiposQuestoes.Capitulo;
                    else if (questaoSelecionada.Tipo_Questao == TiposQuestoes.Seção)
                        q.Tipo_Questao = TiposQuestoes.Seção;
                    else
                        q.TipoQuestao = questaoSelecionada.TipoQuestao;
                }

            }
            else
            {
                q.Tipo_Questao = TiposQuestoes.Com_5_Alternativas;
            }

            questaoSelecionada.IsExpanded = true;
            questaoSelecionada.IsSelected = false;
            q.IsExpanded = true;
            q.IsSelected = true;

            //EntityEntry<Questao> eq = db.Questao.Add(q);
            pub.Questao.Add(q);

            if (q.Nivel == 0)
            {
                pub.Questao.Add(q);
                pub.Questoes_Level_0.Add(q);
                treeQuestions.ItemsSource = pub.Questoes_Level_0;
            }
            db.SaveChangesAsync().GetAwaiter().GetResult();

            treeQuestions.Items.Refresh();
            treeQuestions.UpdateLayout();

            QuestaoSelecionada.DataContext = q;
        }


        public void RemoverItem(Questao questaoSelecionada, bool removeFilhos = false)
        {
            Publication pub = this.DataContext as Publication;
            Questao eapPai = questaoSelecionada.Pai;

            int posicao = -1;
            Questao eapASerSelecionada = null;
                
            if (questaoSelecionada.Nivel > 0)
            {
                List<Questao> l = questaoSelecionada.Pai.Filhos.ToList();
                if (l.Count == 1)
                    eapASerSelecionada = eapPai;
                else if (l.Count > 1)
                {
                    posicao = l.IndexOf(questaoSelecionada);
                    eapASerSelecionada = l[posicao == l.Count -1 ? l.Count - 2 : posicao+1];
                }
                eapASerSelecionada.IsSelected = true;
            }
            else
            {
                posicao = treeQuestions.Items.IndexOf(questaoSelecionada);

            }


            if (removeFilhos)
                questaoSelecionada.AllFilhos().ForEach(e => db.Questao.Remove(e));
            else
                questaoSelecionada.Filhos.ToList<Questao>().ForEach(e => e.IdQuestao_Pai = eapPai.IdQuestao);

            //if (eapPai != null)
            //{
            //    eapPai.IsExpanded = true;
            //    eapPai.IsSelected = true;
            //}

            if (questaoSelecionada.Nivel == 0)
            {
                pub.Questao.Remove(questaoSelecionada);
                pub.Questoes_Level_0.Remove(questaoSelecionada);
                treeQuestions.ItemsSource = pub.Questoes_Level_0;
            }

            db.SaveChangesAsync().GetAwaiter().GetResult();

            treeQuestions.Items.Refresh();
            //if (posicao>0 && posicao > treeQuestions.Items.Count)
            //    (treeQuestions.Items[treeQuestions.Items.Count - 1] as Questao).IsSelected = true;
            //else
            //    (treeQuestions.Items[posicao] as Questao).IsSelected = true; 

            treeQuestions.UpdateLayout();

            QuestaoSelecionada.DataContext = eapPai;

        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            Publication pub = this.DataContext as Publication;
            Questao questaoSelecionada = treeQuestions.SelectedItem as Questao;

            if (Keyboard.Modifiers == ModifierKeys.Shift)
            {
                RemoverItem(questaoSelecionada, true);
            }
            else if (MessageBox.Show($"Deseja realmente deletar essa {questaoSelecionada.TipoQuestaoNavigation.Nome_TipoQuestao} / {questaoSelecionada.Apelido} / {questaoSelecionada.IdQuestao} ? \n\nEssa operação é irreversível","Atenção",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No) == MessageBoxResult.Yes)
            {
                if (questaoSelecionada.Filhos.Count > 0)
                {
                    MessageBoxResult res = MessageBox.Show($"Essa questão tem filhos atrelados, o que deseja fazer?? \n\n[Sim] Move as questões filho para a questão Pai da questão deletada\n[Não] Apaga todos os filhos\n[Cancelar] Cancela a operação", "Atenção", MessageBoxButton.YesNoCancel, MessageBoxImage.Warning, MessageBoxResult.Yes);
                    if (res == MessageBoxResult.Yes)
                    {
                        RemoverItem(questaoSelecionada, false);
                    }
                    else if (res == MessageBoxResult.No)
                    {
                        RemoverItem(questaoSelecionada, true);
                    }
                    else
                    {
                        //faz patavina nenhuma
                    }
                }
                else
                    RemoverItem(questaoSelecionada, true);
            }
        }
    }
}
