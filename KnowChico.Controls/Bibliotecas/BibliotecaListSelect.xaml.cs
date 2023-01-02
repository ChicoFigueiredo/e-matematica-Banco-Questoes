using Bibliotecas;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KnowChico.Controls.Bibliotecas
{
    /// <summary>
    /// Interação lógica para BibliotecaListSelect.xam
    /// </summary>
    public partial class BibliotecaListSelect : UserControl
    {
        public event SelectionChangedEventHandler SelectionChanged;

        public object SelectedItem { get => ListarBibliotecasKnowChico.SelectedItem; set => ListarBibliotecasKnowChico.SelectedItem = value; }
        public IList SelectedItems { get => ListarBibliotecasKnowChico.SelectedItems;}
        public int SelectedIndex { get => ListarBibliotecasKnowChico.SelectedIndex; set => ListarBibliotecasKnowChico.SelectedIndex = value; }

        public BibliotecaListSelect()
        {
            InitializeComponent();
            
        }

        private void ListarBibliotecasKnowChico_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SelectionChanged?.Invoke(sender, e);
        }

        private void ListarBibliotecasKnowChico_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }

        private void BtnDeleteBibliotecaLogicly_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnNewBibliotecaKnowChico_Click(object sender, RoutedEventArgs e)
        {
            BibliotecaNew wn = new();
            wn.ShowDialog();
        }

    }
}
