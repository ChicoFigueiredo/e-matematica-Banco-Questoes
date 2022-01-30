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
    public partial class QuestaoDetails : UserControl
    {

        public dbBancoQuestoes dbBancoQuestoesConn { get => dbBancoQuestoes.dbQuestionShared; set { dbBancoQuestoes.dbQuestionShared = value; _this_Initialized(null, null); } }
        public static DependencyProperty dbBancoQuestoesConnProperty =
            DependencyProperty.Register("dbBancoQuestoesConn", typeof(dbBancoQuestoes), typeof(QuestaoDetails),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                QuestaoDetails target = (QuestaoDetails)obj;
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

        public QuestaoDetails()
        {
            InitializeComponent();
            _this_Initialized(null,null);
            //this.DataContext = (this.Parent as UserControl).DataContext;
        }

        private void _this_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (DataContext is Questao)
            {
                Questao questaoSel = (Questao)DataContext;
                switch (questaoSel.Tipo_Questao) {
                    case TiposQuestoes.Com_5_Alternativas: 
                        dbBancoQuestoesConn.Entry(questaoSel).Collection(p => p.Questao_Itens).Load();
                        if (questaoSel.Questao_Itens.Count != 5)
                        {
                            if (questaoSel.Questao_Itens.Count < 5)
                            {
                                while (questaoSel.Questao_Itens.Count < 5)
                                {
                                    Questao_Itens qi = new();
                                    qi.IdQuestao = questaoSel.IdQuestao;
                                    dbBancoQuestoesConn.Questao_Itens.Add(qi);
                                    //dbBancoQuestoesConn.SaveChangesAsync().GetAwaiter().GetResult();
                                    dbBancoQuestoesConn.Entry(questaoSel).Collection(p => p.Questao_Itens).Load();
                                }
                                char marq = 'a';
                                foreach (Questao_Itens qi in questaoSel.Questao_Itens)
                                {
                                    qi.Marcacao = marq.ToString();
                                    marq++;
                                }
                            }
                        }
                        dbBancoQuestoesConn.SaveChangesAsync().GetAwaiter().GetResult();
                        ScrolData.Content = new QuestaoType5Alternativas(questaoSel);
                        ScrolData.UpdateLayout();
                        break;
                }
                
            }
        }
    }
}
