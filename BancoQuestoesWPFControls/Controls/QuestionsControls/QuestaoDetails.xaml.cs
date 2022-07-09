using BancoQuestoesDBModels.Models.BancoQuestoes;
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
    /// Interação lógica para QuestionsMainWindow.xam
    /// </summary>
    public partial class QuestaoDetails : UserControl
    {

        //public dbBancoQuestoes db { get => dbBancoQuestoes.dbQuestionShared; set { dbBancoQuestoes.dbQuestionShared = value; QuestaoDetailControl_Initialized(null, null); } }
        public dbBancoQuestoes db { get; set; } = GlobalVariables.serviceProvider?.GetService<dbBancoQuestoes>();


        public ObservableCollection<Questao_Tipo> QuestionsTypesList = new ObservableCollection<Questao_Tipo>();
        public void QuestaoDetailControl_Initialized(object sender, EventArgs e)
        {
            if (db != null)
            {
                QuestionsTypesList = new ObservableCollection<Questao_Tipo>(db?.Questao_Tipo.ToList<Questao_Tipo>());
                TipoQuestao.ItemsSource = QuestionsTypesList;
                TipoQuestao.SelectedValuePath = "TipoQuestao";
                TipoQuestao.DisplayMemberPath = "Nome";
            }
        }

        public QuestaoDetails()
        {
            InitializeComponent();
            QuestaoDetailControl_Initialized(null,null);
            //this.DataContext = (this.Parent as UserControl).DataContext;
        }


        private void QuestaoDetailControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (DataContext is Questao)
            {
                Questao questaoSel = (Questao)DataContext;
                switch (questaoSel.Tipo_Questao)
                {
                    case TiposQuestoes.Com_5_Alternativas:
                        db.Entry(questaoSel).Collection(p => p.Questao_Itens).Load();
                        if (questaoSel.Questao_Itens.Count != 5)
                        {
                            if (questaoSel.Questao_Itens.Count < 5)
                            {
                                while (questaoSel.Questao_Itens.Count < 5)
                                {
                                    Questao_Itens qi = new();
                                    qi.IdQuestao = questaoSel.IdQuestao;
                                    db.Questao_Itens.Add(qi);
                                    //db.SaveChangesAsync().GetAwaiter().GetResult();
                                    db.Entry(questaoSel).Collection(p => p.Questao_Itens).Load();
                                }
                                char marq = 'e';
                                foreach (Questao_Itens qi in questaoSel.Questao_Itens)
                                {
                                    qi.Marcacao = marq.ToString();
                                    marq--;
                                }
                            }
                        }
                        db.SaveChangesAsync().GetAwaiter().GetResult();
                        ScrolData.Content = new QuestaoType5Alternativas(questaoSel);
                        ScrolData.UpdateLayout();
                        break;
                }
            }
        }
    }
}
