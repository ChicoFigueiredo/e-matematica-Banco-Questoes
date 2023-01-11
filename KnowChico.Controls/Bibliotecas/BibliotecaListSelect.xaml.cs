using Bibliotecas;
using KnowChico.DB.BancoQuestoesAdmin;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
            if (e.AddedItems.Count> 0)
            {
                BibliotecasKnowChico kc = (e.AddedItems[0] as BibliotecasKnowChico);
                if (kc != null)
                {
                    kc.UltimoAcesso = DateTime.Now;
                    dbAppConfigs _db = (DataContext as dbAppConfigs);
                    _db.SaveChanges();
                }
            }
            SelectionChanged?.Invoke(sender, e);
        }

        private void ListarBibliotecasKnowChico_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }

        private void BtnDeleteBibliotecaLogicly_Click(object sender, RoutedEventArgs e)
        {
            if (((System.Windows.FrameworkElement)e.OriginalSource).DataContext is BibliotecasKnowChico)
            {
                dbAppConfigs _db = (DataContext as dbAppConfigs);
                BibliotecasKnowChico bc = ((System.Windows.FrameworkElement)e.OriginalSource).DataContext as BibliotecasKnowChico;
                _db.BibliotecasKnowChicos.Remove(bc);
                _db.ListaBibliotecasKnowChico.Remove(_db.ListaBibliotecasKnowChico.FirstOrDefault(w => w.IdBiblio == bc.IdBiblio));
                _db.SaveChangesAsync().GetAwaiter().GetResult();
                ListarBibliotecasKnowChico.ItemsSource = _db.ListaBibliotecasKnowChico;
                ListarBibliotecasKnowChico.Items.Refresh();
                ListarBibliotecasKnowChico.UpdateLayout();
            }
        }

        private void btnNewBibliotecaKnowChico_Click(object sender, RoutedEventArgs e)
        {
            dbAppConfigs _db = (DataContext as dbAppConfigs);
            BibliotecasKnowChico NewBibliotecasKnowChico = new();
            BibliotecaNew wn = new(NewBibliotecasKnowChico);
            if (wn.ShowDialog() == true)
            {
                _db.BibliotecasKnowChicos.Add(NewBibliotecasKnowChico) ;
                _db.SaveChangesAsync().GetAwaiter().GetResult();
                _db.ListaBibliotecasKnowChico.Add(NewBibliotecasKnowChico);
                ListarBibliotecasKnowChico.ItemsSource = _db.ListaBibliotecasKnowChico;
                ListarBibliotecasKnowChico.Items.Refresh();
                ListarBibliotecasKnowChico.UpdateLayout();
            }
            
        }

    }
}
