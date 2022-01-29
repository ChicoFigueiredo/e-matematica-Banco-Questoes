using BancoQuestoesDBModels.Models.BancoQuestoes;
using System.Windows;

namespace BancoQuestoesWPF.Windows
{
    /// <summary>
    /// Lógica interna para CadastroQuestao.xaml
    /// </summary>
    public partial class CadastroQuestao : Window
    {
        public dbBancoQuestoes db { get; set; }
        public Questao questaoAtual { get; set; }

        public CadastroQuestao(dbBancoQuestoes _db = null, Questao _questaoAtual = null)
        {
            db = _db;
            questaoAtual = _questaoAtual;
            DataContext = questaoAtual;
            InitializeComponent();
        }
    }
}
