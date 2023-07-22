using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace KnowChico.Controls
{
    /// <summary>
    /// Lógica interna para winInsertImages.xaml
    /// </summary>
    public partial class winInsertImages : Window
    {
        public winInsertImages()
        {
            InitializeComponent();
            txtLarguraAltura_TextChanged(this, null);
        }

        private void chkInserirEmAmbienteFigure_Checked(object sender, RoutedEventArgs e)
        {
            if (gridPosicaoAmbiente != null)
                gridPosicaoAmbiente.IsEnabled = (bool)chkInserirEmAmbienteFigure.IsChecked;
        }

        private void txtLarguraAltura_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtUserDefined != null)
            {
                txtUserDefined.Text = "";
                if ((bool)chkLargura.IsChecked)
                    txtUserDefined.Text += (txtUserDefined.Text != "" ? ", " : "") + txtLargura.Text.Trim() + cbLargura.Text;
                if ((bool)chkAltura.IsChecked)
                    txtUserDefined.Text += (txtUserDefined.Text != "" ? ", " : "") + txtAltura.Text.Trim() + cbAltura.Text;
            }
        }
    }
}
