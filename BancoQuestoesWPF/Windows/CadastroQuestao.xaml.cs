using BancoQuestoesDBModels.Models.BancoQuestoes;
using BancoQuestoesWPFControls;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace BancoQuestoesWPF.Windows
{
    /// <summary>
    /// Lógica interna para CadastroQuestao.xaml
    /// </summary>
    public partial class CadastroQuestao : Window
    {
        public dbBancoQuestoes db { get; set; } = GlobalVariables.serviceProvider.GetService<dbBancoQuestoes>();
        public Questao questaoAtual { get; set; }

        public CadastroQuestao(Questao _questaoAtual = null)
        {
            questaoAtual = _questaoAtual;
            DataContext = questaoAtual;
            InitializeComponent();
        }
    }
}
