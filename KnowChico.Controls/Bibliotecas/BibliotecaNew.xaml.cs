using KnowChico.DB.BancoQuestoesAdmin;
using System.IO;
using System.Windows;
using System.Windows.Forms;
using MessageBox = System.Windows.MessageBox;

namespace Bibliotecas
{
    /// <summary>
    /// Lógica interna para BibliotecaNew.xaml
    /// </summary>
    public partial class BibliotecaNew : Window
    {
        FolderBrowserDialog fd = new() { ShowNewFolderButton= true, Description = "Abrir pasta de arquivos KnowChico", UseDescriptionForTitle=true};

        public BibliotecaNew(BibliotecasKnowChico bnc)
        {
            InitializeComponent();
            DataContext = bnc;
        }

        private void btnCriar_Salvar_Click(object sender, RoutedEventArgs e)
        {
            if (txtName.Text.Trim().Length < 3)
            {
                MessageBox.Show("A biblioteca precisa de um nome de ao menos 3 caracteres", "Atenção!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!(new DirectoryInfo(txtPathFolder.Text).Exists))
            {
                MessageBox.Show("A pasta para a biblioteca não existe", "Atenção!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if ((new FileInfo(Path.Combine(txtPathFolder.Text,txtMetadataFile.Text)).Exists))
            {
                if (MessageBox.Show("Aparentemente já existe uma biblioteca na pasta, continuar?", "Atenção!", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
                {
                    return;
                }
            }
            DialogResult = true;
            Close();
        }

        private void btnAcharPasta_Click(object sender, RoutedEventArgs e)
        {
            if (fd.ShowDialog() == System.Windows.Forms.DialogResult.OK) {
                this.txtPathFolder.Text = fd.SelectedPath;
                (DataContext as BibliotecasKnowChico).PathFolder = fd.SelectedPath;
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
}
}
