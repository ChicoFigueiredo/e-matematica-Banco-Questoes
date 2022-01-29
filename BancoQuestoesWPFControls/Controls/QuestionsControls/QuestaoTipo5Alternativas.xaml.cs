using BancoQuestoesDBModels.Models.BancoQuestoes;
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
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BancoQuestoesWPFControls.Controls.QuestionsControls
{
    /// <summary>
    /// Interação lógica para QuestaoTipo5Alternativas.xam
    /// </summary>
    public partial class QuestaoTipo5Alternativas : UserControl
    {
        public Questao _question = new Questao();
        public QuestaoTipo5Alternativas(Questao q)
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

        private void UserControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

        }

        private void QuestaoCorpo_KeyUp(object sender, KeyEventArgs e)
        {

        }
    }
}
