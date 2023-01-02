using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Bibliotecas
{
    /// <summary>
    /// Lógica interna para BibliotecaNew.xaml
    /// </summary>
    public partial class BibliotecaNew : Window
    {
        public BibliotecaNew()
        {
            InitializeComponent();
        }

        private void btnCriar_Salvar_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnAcharPasta_Click(object sender, RoutedEventArgs e)
        {
            FolderBrowserDialog fd = new() { ShowNewFolderButton= true, Description = "Abrir pasta de arquivos KnowChico", UseDescriptionForTitle=true};
            if (fd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                this.PathFolder.Text = fd.SelectedPath;
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
