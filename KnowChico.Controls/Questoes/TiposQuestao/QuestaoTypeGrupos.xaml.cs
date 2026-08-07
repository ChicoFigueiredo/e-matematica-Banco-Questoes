using KnowChico.DB.BancoQuestoes;
using BancoQuestoesWPFControls.Controls.TrueFalseControl;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using KnowChico.Controls;
using KnowChico.Controls.Latex;
using Fluent;
using KnowChico.Controls.Publicações;

namespace BancoQuestoesWPFControls.Controls.QuestionsControls.TiposQuestao
{
    /// <summary>
    /// Interação lógica para QuestaoTypeGrupos.xam
    /// </summary>
    public partial class QuestaoTypeGrupos : UserControl
    {
        public dbBancoQuestoes db { get; set; } = GlobalVariables.serviceProvider?.GetService<dbBancoQuestoes>();
        public Questao _question = new Questao();
        public QuestaoTypeGrupos(Questao q)
        {
            _question = q;
            DataContext = _question;
            InitializeComponent();

        }


        private void TrueFalseRadioControl_ValueChanged(object Sender, EventArgs ev)
        {
            //MessageBox.Show((Sender as TrueFalseRadioControl).ToString());
        }


        public PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }

        private void EditItemQuestion_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender != null)
            {
                if (sender is TextEditorEx) // GO HORSE: ESSE TRECHO CORRIGE UM BUG DE DATABING PARA OS ITENS DE UMA QUESTÃO
                {
                    if ((sender as TextEditorEx).GetBindingExpression(TextEditorEx.TextSourceProperty) == null)
                    {
                        Binding binding = new Binding("latexItem");
                        binding.Mode = BindingMode.TwoWay;
                        binding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                        (sender as TextEditorEx).SetBinding(TextEditorEx.TextSourceProperty, binding);
                    }
                }
            }
        }

        private void EditResolucao_ItemQuestion_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender != null)
            {
                if (sender is TextEditorEx) // GO HORSE: ESSE TRECHO CORRIGE UM BUG DE DATABING PARA OS ITENS DE UMA QUESTÃO
                {
                    if ((sender as TextEditorEx).GetBindingExpression(TextEditorEx.TextSourceProperty) == null)
                    {
                        Binding binding = new Binding("latexResposta");
                        binding.Mode = BindingMode.TwoWay;
                        binding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                        (sender as TextEditorEx).SetBinding(TextEditorEx.TextSourceProperty, binding);
                    }
                }
            }

        }

        private void btnDeleteItem_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Controls.Button bt = sender as System.Windows.Controls.Button;
            bt.IsEnabled = false;
            Questao questao = DataContext as Questao;
            Questao_Itens it = (sender as Control).DataContext as Questao_Itens;
            _question.dbQuestoes.Remove(it);
            questao.Questao_Itens.Remove(it);

            _question.dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();

            Itens_da_Questao.ItemsSource = questao.Questao_Itens;
            Itens_da_Questao.Items.Refresh();
            
            Resolucao_Itens_da_Questao.ItemsSource = questao.Questao_Itens;
            Resolucao_Itens_da_Questao.Items.Refresh();

            Itens_da_Questao.UpdateLayout();
            Resolucao_Itens_da_Questao.UpdateLayout();
            bt.IsEnabled = false;
        }

        private void btnAddItem_Click(object sender, RoutedEventArgs e)
        {
            Questao questao = DataContext as Questao;
            Questao_Itens it = new() { IdQuestao = questao.IdQuestao };
            string marcacao = (questao.Questao_Itens?.Count == 0 ? "`" : questao.Questao_Itens?.Last()?.Marcacao ?? "`").Trim();
            char marcacao_char = marcacao.ToCharArray(0, 1)[0];
            it.Marcacao = (++marcacao_char).ToString();
            questao.Questao_Itens.Add(it);
            _question.dbQuestoes.Questao_Itens.Add(it);

            _question.dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();

            Itens_da_Questao.ItemsSource = questao.Questao_Itens;
            Itens_da_Questao.Items.Refresh();

            Resolucao_Itens_da_Questao.ItemsSource = questao.Questao_Itens;
            Resolucao_Itens_da_Questao.Items.Refresh();

            Itens_da_Questao.UpdateLayout();
            Resolucao_Itens_da_Questao.UpdateLayout();
        }
    }


}
