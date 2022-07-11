using BancoQuestoesDBModels.Models.BancoQuestoes;
using BancoQuestoesWPFControls.Helpers;
using LatexRender5.Queue;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Channels;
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
        public class tpQuestoes
        {
            public string apelido;
            public TiposQuestoes nextTipo;
            public TiposNumeracao numeracao;
        }

        public static Dictionary<TiposQuestoes, tpQuestoes> nomeTipo = new()
            {
                { TiposQuestoes.Capitulo, new tpQuestoes { apelido = "Capítulo", nextTipo = TiposQuestoes.Seção, numeracao = TiposNumeracao.Romana } },
                { TiposQuestoes.Seção, new tpQuestoes { apelido = "Seção", nextTipo = TiposQuestoes.SubSeção, numeracao = TiposNumeracao.Romana } },
                { TiposQuestoes.SubSeção, new tpQuestoes { apelido = "SubSeção", nextTipo = TiposQuestoes.SubSubSeção, numeracao = TiposNumeracao.Romana } },
                { TiposQuestoes.SubSubSeção, new tpQuestoes { apelido = "SubSubSeção", nextTipo = TiposQuestoes.Com_5_Alternativas, numeracao = TiposNumeracao.Normal } }
            };

        
        public dbBancoQuestoes db { get; set; } = GlobalVariables.serviceProvider?.GetService<dbBancoQuestoes>();
        public Channel<LatexJob> _channelQueue { get; set; } = GlobalVariables.serviceProvider?.GetService<Channel<LatexJob>>();
        FileSystemWatcher watcher = new FileSystemWatcher();

        public void QuestaoDetailControl_Initialized(object sender, EventArgs e)
        {
            QuestaoSelecionada.db = db;
        }

        public QuestionSelect()
        {
            InitializeComponent();
            watcher.NotifyFilter = NotifyFilters.Attributes
                                 | NotifyFilters.CreationTime
                                 | NotifyFilters.DirectoryName
                                 | NotifyFilters.FileName
                                 | NotifyFilters.LastAccess
                                 | NotifyFilters.LastWrite
                                 | NotifyFilters.Security
                                 | NotifyFilters.Size;

            watcher.Changed += OnWatchFile;
            watcher.Created += OnWatchFile;
            
        }

        private static void OnWatchFile(object sender, FileSystemEventArgs e)
        {
            if (e.ChangeType != WatcherChangeTypes.Changed)
            {
                return;
            }
            Console.WriteLine($"Changed: {e.FullPath}");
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

        private async void btnSalve_Click(object sender, RoutedEventArgs e)
        {
            Questao questaoSelecionada = treeQuestions.SelectedItem as Questao;

            db.SaveChangesAsync().GetAwaiter().GetResult();

            LatexJob lj = new() { Questao_a_Renderizar = questaoSelecionada };
            await _channelQueue.Writer.WriteAsync(lj);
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

                    if (nomeTipo.ContainsKey(questaoSelecionada.Tipo_Questao))
                    {
                        tpQuestoes nv = nomeTipo[questaoSelecionada.Tipo_Questao];
                        q.Tipo_Questao = questaoSelecionada.Filhos.Count == 0 ? nv.nextTipo : questaoSelecionada.Filhos?.Last().Tipo_Questao ?? nv.nextTipo;
                        q.Tipo_Numeracao = questaoSelecionada.Filhos.Count == 0 ? nv.numeracao : questaoSelecionada.Filhos?.Last().Tipo_Numeracao ?? nv.numeracao;
                        q.Numeracao_Original = questaoSelecionada.Filhos.Count > 0 ? questaoSelecionada.Filhos?.Last().Numeracao_Next : (nv.numeracao == TiposNumeracao.Romana ? "I" : nv.numeracao == TiposNumeracao.Letras ? "a" : "1");
                        string apel = questaoSelecionada.Filhos.Count > 0 ? questaoSelecionada.Filhos?.Last().Apelido : nomeTipo[nv.nextTipo].apelido;
                        string num = questaoSelecionada.Filhos.Count > 0 ? questaoSelecionada.Filhos?.Last().Numeracao_Original : (nv.numeracao == TiposNumeracao.Romana ? "I" : nv.numeracao == TiposNumeracao.Letras ? "a" : "1");
                        apel = apel.Replace(num, "").Trim();
                        q.Apelido = $"{apel} {(questaoSelecionada.Filhos.Count == 0 ? num : q.Numeracao_Original)}";
                    }
                    else
                    {
                        q.Tipo_Questao = questaoSelecionada.Filhos.Count > 0 ? questaoSelecionada.Filhos?.Last().Tipo_Questao ?? TiposQuestoes.Com_5_Alternativas : questaoSelecionada.Tipo_Questao;
                        q.Tipo_Numeracao = questaoSelecionada.Filhos.Count > 0 ? questaoSelecionada.Filhos?.Last().Tipo_Numeracao ?? TiposNumeracao.Normal : questaoSelecionada.Tipo_Numeracao;
                        q.Numeracao_Original = questaoSelecionada.Filhos.Count > 0 ? questaoSelecionada.Filhos?.Last().Numeracao_Next : "1";
                        string apel = questaoSelecionada.Filhos.Count > 0 ? questaoSelecionada.Filhos?.Last().Apelido : "Seção ";
                        string num = questaoSelecionada.Filhos.Count > 0 ? questaoSelecionada.Filhos?.Last().Numeracao_Original : (questaoSelecionada.Tipo_Numeracao == TiposNumeracao.Romana ? "I" : questaoSelecionada.Tipo_Numeracao == TiposNumeracao.Letras ? "a" : "1");
                        apel = apel.Replace(num, "").Trim();
                        q.Apelido = $"{apel} {q.Numeracao_Original}";
                    }
                    questaoSelecionada.Filhos?.Add(q);
                }
                else
                {
                    q.IdQuestao_Pai = questaoSelecionada.IdQuestao_Pai;
                    q.Nivel = questaoSelecionada.Nivel;
                    Questao questaoPai = questaoSelecionada.Nivel == 0 ? pub.Questoes_Level_0.Last() : questaoSelecionada.Pai;

                    if (nomeTipo.ContainsKey(questaoSelecionada.Tipo_Questao))
                    {
                        tpQuestoes nv = nomeTipo[questaoSelecionada.Tipo_Questao];
                        q.Tipo_Questao = questaoPai.Nivel == 0 ? questaoPai.Tipo_Questao : questaoPai.Filhos.Count == 0 ? nv.nextTipo : questaoPai.Filhos?.Last().Tipo_Questao ?? questaoSelecionada.Tipo_Questao;
                        q.Tipo_Numeracao = questaoPai.Nivel == 0 ? questaoPai.Tipo_Numeracao : questaoPai.Filhos.Count == 0 ? nv.numeracao : questaoPai.Filhos?.Last().Tipo_Numeracao ?? questaoSelecionada.Tipo_Numeracao;
                        q.Numeracao_Original = questaoPai.Nivel == 0 ? questaoPai.Numeracao_Next : questaoPai.Filhos.Count > 0 ? questaoPai.Filhos?.Last().Numeracao_Next : (questaoSelecionada.Tipo_Numeracao == TiposNumeracao.Romana ? "I" : questaoSelecionada.Tipo_Numeracao == TiposNumeracao.Letras ? "a" : "1");
                        string apel = questaoPai.Nivel == 0 ? questaoPai.Apelido : (questaoPai.Filhos.Count > 0 ? questaoPai.Filhos?.Last().Apelido : questaoSelecionada.Apelido);
                        string num = questaoPai.Nivel == 0 ? questaoPai.Numeracao_Original : ( questaoPai.Filhos.Count > 0 ? questaoPai.Filhos?.Last().Numeracao_Original : (questaoPai.Tipo_Numeracao == TiposNumeracao.Romana ? "I" : questaoSelecionada.Tipo_Numeracao == TiposNumeracao.Letras ? "a" : "1"));
                        apel = apel.Replace(num, "").Trim();
                        q.Apelido = $"{apel} {q.Numeracao_Original}";
                    }
                    else
                    {
                        q.Tipo_Questao = questaoSelecionada.Tipo_Questao;
                        q.Tipo_Numeracao = questaoPai.Filhos?.Last().Tipo_Numeracao ?? TiposNumeracao.Normal;
                        q.Numeracao_Original = questaoPai.Filhos?.Count > 0 ? questaoPai.Filhos.Last().Numeracao_Next : (questaoSelecionada.Tipo_Numeracao == TiposNumeracao.Romana ? "I" : questaoSelecionada.Tipo_Numeracao == TiposNumeracao.Letras ? "a" : "1");
                        string apel = questaoPai.Nivel == 0 ? questaoPai.Apelido : questaoPai.Filhos?.Count > 0 ? questaoPai.Filhos?.Last().Apelido : questaoSelecionada.Apelido;
                        string num = questaoPai.Nivel == 0 ? questaoPai.Numeracao_Original : questaoPai.Filhos?.Count > 0 ? questaoPai.Filhos?.Last().Numeracao_Original : "";
                        apel = apel.Replace(num, "").Trim();
                        q.Apelido = $"{apel} {q.Numeracao_Original}";
                    }
                    questaoSelecionada.Pai?.Filhos.Add(q);
                }

            }
            else
                q.Tipo_Questao = TiposQuestoes.Com_5_Alternativas;


            if (q.Nivel == 0)
            {
                pub.Questao.Add(q);
                pub.Questoes_Level_0.Add(q);
                treeQuestions.ItemsSource = pub.Questoes_Level_0;
            }

            db.SaveChangesAsync().GetAwaiter().GetResult();

            questaoSelecionada.IsExpanded = true;
            q.IsExpanded = true;

            treeQuestions.Items.Refresh();
            treeQuestions.UpdateLayout();

            var tvi = treeQuestions.ItemContainerGenerator.ContainerFromItemRecursive(q) as TreeViewItem;
            if (tvi != null)
                tvi.IsSelected = true;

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
            }
            else
            {
                posicao = treeQuestions.Items.IndexOf(questaoSelecionada);
                eapASerSelecionada = treeQuestions.Items[posicao == treeQuestions.Items.Count - 1 ? treeQuestions.Items.Count - 2 : posicao + 1] as Questao;
            }


            if (removeFilhos)
                questaoSelecionada.AllFilhos().ForEach(e => db.Questao.Remove(e));
            else
                questaoSelecionada.Filhos.ToList<Questao>().ForEach(e => e.IdQuestao_Pai = eapPai.IdQuestao);

            if (questaoSelecionada.Nivel == 0)
            {
                pub.Questao.Remove(questaoSelecionada);
                pub.Questoes_Level_0.Remove(questaoSelecionada);
                treeQuestions.ItemsSource = pub.Questoes_Level_0;
            }

            db.SaveChangesAsync().GetAwaiter().GetResult();

            treeQuestions.Items.Refresh();
            treeQuestions.UpdateLayout();

            var tvi = treeQuestions.ItemContainerGenerator.ContainerFromItemRecursive(eapASerSelecionada) as TreeViewItem;
            if (tvi != null)
                tvi.IsSelected = true;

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

        private void QuestionSelectControl_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.S && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                btnSalve_Click(sender, e);
            }
        }
    }
}
