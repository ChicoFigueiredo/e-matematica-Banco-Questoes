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
    /// Interação lógica para QuestionsMainWindow.xam
    /// </summary>
    public partial class QuestionEditControl : UserControl
    {

        public dbBancoQuestoes dbBancoQuestoesConn { get => dbBancoQuestoes.dbQuestionShared; set { dbBancoQuestoes.dbQuestionShared = value; _this_Initialized(null, null); } }
        public static DependencyProperty dbBancoQuestoesConnProperty =
            DependencyProperty.Register("dbBancoQuestoesConn", typeof(dbBancoQuestoes), typeof(QuestionEditControl),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                QuestionEditControl target = (QuestionEditControl)obj;
                target.dbBancoQuestoesConn = (dbBancoQuestoes)args.NewValue;
            })
        );

        public List<Questao_Tipo> QuestionsTypesList = new List<Questao_Tipo>();
        private void _this_Initialized(object sender, EventArgs e)
        {
            QuestionsTypesList = dbBancoQuestoesConn?.Questao_Tipo.ToList<Questao_Tipo>();
            TipoQuestao.ItemsSource = QuestionsTypesList;
            TipoQuestao.SelectedValuePath = "TipoQuestao";
            TipoQuestao.DisplayMemberPath = "Nome";
        }

        public QuestionEditControl()
        {
            InitializeComponent();
            _this_Initialized(null,null);
            //this.DataContext = (this.Parent as UserControl).DataContext;
        }

        private void _this_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (DataContext is Questao)
            {
                ScrolData.Content = new QuestaoTipo5Alternativas(DataContext as Questao);
            }
        }
    }
}
