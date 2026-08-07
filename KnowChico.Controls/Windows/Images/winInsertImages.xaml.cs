using KnowChico.DB.BancoQuestoes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Path = System.IO.Path;

namespace KnowChico.Controls
{
    /// <summary>
    /// Lógica interna para winInsertImages.xaml
    /// </summary>
    public partial class winInsertImages : Window
    {
        private Questao _q;
        private BitmapSource _image;

        public winInsertImages()
        {
            InitializeComponent();
            txtLarguraAltura_TextChanged(this, null);
            Opções_Graficas_Radiobutton_Checked(this, null);
            cbPosicaoLegenda_DropDownClosed(this, null);
        }

        public winInsertImages(Questao questao, BitmapSource img) : this()
        {
            _image = img;
            imgPreview.Source = _image;
            _q = questao;
            //this.txtFileName.Text = $"{_q.QuestionPath.Replace("\\","/")}/images/clipboard_{DateTime.Now.ToString("yyyy.MM.dd.HH.mm.ffffff")}.png";
            this.txtFileName.Text = $"images/clipboard_{DateTime.Now.ToString("yyyy.MM.dd.HH.mm.ffffff")}.png";

        }

        public string GetPictureFromClipboard()
        {
            string _pic = PictureLatex;
            if (Clipboard.ContainsImage() && imgPreview.Source == null)
            {
                _image = Clipboard.GetImage();
                imgPreview.Source = _image;
            }
            
            if (this.ShowDialog() == true)
            {
                if (!Directory.Exists(Path.Combine(_q.QuestionPath.Replace("\\", "/"),"images")))
                    Directory.CreateDirectory(Path.Combine(_q.QuestionPath.Replace("\\", "/"), "images"));

                string filePath = $"{_q.QuestionPath.Replace("\\", "/")}/{this.txtFileName.Text}";
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    BitmapEncoder encoder = new PngBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(_image));
                    encoder.Save(fileStream);
                }
                return _pic;
            }

            return "";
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
                    txtUserDefined.Text += (txtUserDefined.Text != "" ? ", " : "") + "width=" + txtLargura.Text.Trim() + cbLargura.Text;

                if ((bool)chkAltura.IsChecked)
                    txtUserDefined.Text += (txtUserDefined.Text != "" ? ", " : "") + "height=" + txtAltura.Text.Trim() + cbAltura.Text;
            }
        }

        private void Opções_Graficas_Radiobutton_Checked(object sender, RoutedEventArgs e)
        {
            if(grpitemLarguraAltura != null && grpitemUserDefined != null)
            {
                griditemLarguraAltura.IsEnabled = (bool)grpitemLarguraAltura.IsChecked;
                gridItemUserDefined.IsEnabled = (bool)grpitemUserDefined.IsChecked;
            }
        }

        private void chkAltura_Checked(object sender, RoutedEventArgs e)
        {
            if (txtAltura != null)
            {
                if (txtAltura.Text.Trim().Length == 0)
                    txtAltura.Text = "0,95";
                txtLarguraAltura_TextChanged(this, null);
            }
        }

        private void chkLargura_Checked(object sender, RoutedEventArgs e)
        {
            if (txtLargura != null)
            {
                if (txtLargura.Text.Trim().Length == 0)
                    txtLargura.Text = "0,95";
                txtLarguraAltura_TextChanged(this, null);
            }
        }

        private void cbAlturaLargura_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void cbAltura_DropDownClosed(object sender, EventArgs e)
        {
            txtLarguraAltura_TextChanged(this, null);
        }

        private void CheckPosição_Checked(object sender, RoutedEventArgs e)
        {
            txtPosicao.Text = "";
            txtPosicao.Text += (chkPosicaoTopo.IsChecked == true) ? "t" : "";
            txtPosicao.Text += (chkPosicaoBase.IsChecked == true) ? "b" : "";
            txtPosicao.Text += (chkPosicaoPagina.IsChecked == true) ? "p" : "";
            txtPosicao.Text += (chkPosicaoAqui.IsChecked == true) ? "h" : "";
            txtPosicao.Text += (chkPosicaoAquiH.IsChecked == true) ? "H" : "";
            txtPosicao.Text += (chkPosicaoIgnorarParametros.IsChecked == true) ? "!" : "";
        }

        private void txtPosicao_KeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
            if (e.Key == Key.T) { chkPosicaoTopo.IsChecked = !chkPosicaoTopo.IsChecked; }
            if (e.Key == Key.B) { chkPosicaoBase.IsChecked = !chkPosicaoBase.IsChecked; }
            if (e.Key == Key.P) { chkPosicaoPagina.IsChecked = !chkPosicaoPagina.IsChecked; }
            if (e.Key == Key.H) { 
                if ((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)
                    chkPosicaoAquiH.IsChecked = !chkPosicaoAquiH.IsChecked; 
                else
                    chkPosicaoAqui.IsChecked = !chkPosicaoAqui.IsChecked;
            }
            if (e.Key == Key.D1 && ((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)) { chkPosicaoIgnorarParametros.IsChecked = !chkPosicaoIgnorarParametros.IsChecked; }
        }

        public string PictureLatex
        {
            get
            {
                string ___temp = "\n\n";
                ___temp += $"\\begin{{figure{ (chkInserirEmAmbienteFigure.IsChecked == true ? (chkCombinar2Colunas.IsChecked == true ? "*" : "") : "") }}}[";
                
                CheckPosição_Checked(this, null);
                ___temp += chkInserirEmAmbienteFigure.IsChecked == true ? txtPosicao.Text : "";
                ___temp += "]\n";
                if (chkHorizontalCenter.IsChecked == true) 
                    ___temp += "     \\centering\n";

                txtLarguraAltura_TextChanged(this, null);
                ___temp += $"     \\includegraphics[{ txtUserDefined.Text }]{{{txtFileName.Text }}}\n";

                if (chkInserirEmAmbienteFigure.IsChecked == true)
                {
                    if (!cbPosicaoLegenda.Text.Contains("Sem Legenda") && (txtLegendaCurta.Text.Trim().Length > 0 || txtLegendaLonga.Text.Trim().Length > 0)) 
                        ___temp += $"     \\caption[{txtLegendaCurta.Text}]{{{txtLegendaLonga.Text}}}\n";

                    if (!cbPosicaoLegenda.Text.Contains("Sem Legenda") && txtRotulo.Text.Trim().Length > 0)
                        ___temp += $"     \\label{{{txtRotulo.Text}}}\n";
                }
                ___temp += $"\\end{{figure{(chkInserirEmAmbienteFigure.IsChecked == true ? (chkCombinar2Colunas.IsChecked == true ? "*" : "") : "")}}}";

                return ___temp + "\n\n";
            }
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {

        }

        private void cbPosicaoLegenda_DropDownClosed(object sender, EventArgs e)
        {
            if (cbPosicaoLegenda != null)
            {
                if (cbPosicaoLegenda.Text.Contains("Sem Legenda"))
                {
                    if (txtLegendaCurta != null)
                        txtLegendaCurta.IsEnabled = false;

                    if (txtLegendaLonga != null)
                        txtLegendaLonga.IsEnabled = false;

                } else
                {

                    if (txtLegendaCurta != null)
                        txtLegendaCurta.IsEnabled = true;

                    if (txtLegendaLonga != null)
                        txtLegendaLonga.IsEnabled = true;

                }
            }
        }
    }
}


/*
 
\begin{figure*}[tbphH!]
	\centering
	\includegraphics[width=0.7\linewidth, height=0.8\textheight]{../../../../temp/screenshot002}
	\caption[TESTE]{TESTE 2}
	\label{fig:screenshot002}
\end{figure*}

\begin{figure}[tbphH!]
	\centering
	\includegraphics[width=0.7\linewidth]{../../../../temp/screenshot003}
	\caption{}
	\label{fig:screenshot003}
\end{figure}

 */