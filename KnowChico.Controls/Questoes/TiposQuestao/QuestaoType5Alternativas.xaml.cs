using KnowChico.DB.BancoQuestoes;
using BancoQuestoesWPFControls.Controls.TrueFalseControl;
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
using KnowChico.Controls.Latex;

namespace BancoQuestoesWPFControls.Controls.QuestionsControls.TiposQuestao
{
    /// <summary>
    /// Interação lógica para QuestaoType5Alternativas.xam
    /// </summary>
    public partial class QuestaoType5Alternativas : UserControl
    {
        public Questao _question = new Questao();
        public QuestaoType5Alternativas(Questao q)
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

    }


}
