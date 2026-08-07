using KnowChico.Controls;
using KnowChico.DB.LatexSimbols;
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

namespace BancoQuestoesWPFControls.Controls.LatexSimbols
{
    /// <summary>
    /// Interação lógica para LatexSimbolsControl.xam
    /// </summary>
    public partial class LatexSimbolsControl : UserControl
    {
        private readonly LatexSimbolsMVVM vm = new();

        public LatexSimbolsControl()
        {
            InitializeComponent();
            DataContext = vm;
        }

        private void btnSimbol_Click(object sender, RoutedEventArgs e)
        {
            if (GlobalVariables.LatexEditorAtual != null)
            {
                LatexSimbol ls = (sender as Control).DataContext as LatexSimbol;
                GlobalVariables.LatexEditorAtual.TextArea.Selection.ReplaceSelectionWithText(ls.LatexCommand);
                GlobalVariables.LatexEditorAtual.Focus();
            }
            
        }

        private void cbGrupo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count > 0)
            {
                LatexSimbolGroup g = e.AddedItems[0] as LatexSimbolGroup;
                vm.ChangeSimbols(g.IdSimbolGroup);
                Items_Imagens.ItemsSource = vm.Simbols;
            }
        }
    }
}
