using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Fluent;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using KnowChico.DB.BancoQuestoes;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using KnowChico.OCR.Windows;
using KnowChico.OCR.Classes;
using Questoes;
using KnowChico.Controls.Latex;
using System.Text.RegularExpressions;
using LatexRender5.Queue;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Channels;

namespace KnowChico.Controls.Publicações
{
    /// <summary>
    /// Lógica interna para PublicationWin.xaml
    /// </summary>
    public partial class PublicationWin : RibbonWindow
    {
        public Publication Publicacao { get; set; }
        private PublicationSelect LinkedPublicationsControl { get; set; }
        public Channel<LatexJob> _channelQueue { get; set; } = GlobalVariables.serviceProvider?.GetService<Channel<LatexJob>>();

        public Questao QuestaoSelecionada { get; set; }

        public PublicationWin() => InitializeComponent();
        public PublicationWin(Publication Pub, PublicationSelect _LinkedPublicationsControl = null) : this()
        {
            Publicacao = Pub;
            LinkedPublicationsControl = _LinkedPublicationsControl;
        }
     
        private void PublicationWindow_Loaded(object sender, RoutedEventArgs e)
        {

            //this.dbQuestion = dbBancoQuestoesConn;
            DetalhesPublicacao.DataContext = Publicacao;
            DetalhesPublicacao.LinkedPublicationsControl = LinkedPublicationsControl;
            DetalhesPublicacao.LinkedDataGrid = LinkedPublicationsControl.gridPublication;

            Publicacao = Publicacao.dbQuestoes
                                   .Publication
                                   .Where(p => p.idPublication == Publicacao.idPublication)
                                   .Include(p => p.Questao).ThenInclude(q => q.Questao_Itens)
                                   .Include(p => p.Questao).ThenInclude(q => q.Questao_Imagens)
                                   .FirstOrDefault();

            DetalhesPublicacao.LinkedDataGrid.SelectionChanged += DetalhesPublicacao.FormEditListenerGrid_SelectionChanged;

            /*dbConf
                 .Questao
                 .Where(w => w.idPublication == pub.idPublication)
                 .ToList();      */
            Update_Title(null, null);
        }

        private void Update_Title(object sender, EventArgs e)
        {
            this.Title = "Publicação " + ((DetalhesPublicacao.DataContext as Publication)?.PublicationName ?? "");
        }

        private void FormEdit_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void DetalhesPublicacao_CallAddNew(object sender, EventArgs e)
        {
            OpenFileDialog fd = new() {
                Filter = "*.pdf|PDF|*.epub|*.ePUB",
                InitialDirectory = Properties.Settings.Default.LastOpenFolder,
            };
            if ((bool)fd.ShowDialog())
            {
                MessageBox.Show(fd.FileName);
            }
            
        }

        private void CommandBinding_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {

        }

        private void SaveQuestion_CanExecute(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = true;
        private void GetOCR_CanExecute(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = true;

        private Regex rxRemove = new(@"(\r|\n){1,}$",RegexOptions.Singleline | RegexOptions.Multiline | RegexOptions.CultureInvariant | RegexOptions.Compiled);
        private void GetOCR_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            //MessageBox.Show("asd");
            if (GlobalVariables.LatexEditorAtual != null)
            {
                TextEditorEx ed = (TextEditorEx)GlobalVariables.LatexEditorAtual;
                string ocr_text = GetTextFromCapture.GetText();
                ocr_text = rxRemove.Replace(ocr_text,"");
                ed.SelectedText= ocr_text;
            }
            else
            {
                MessageBox.Show("Não é um editor!");
            }
            
        }

        private async void SaveQuestion_Executed(object sender, ExecutedRoutedEventArgs e)
        {

            if (QuestaoSelecionada != null)
            {

                QuestaoSelecionada.idPublicationNavigation.LastModified = DateTime.Now;

                QuestaoSelecionada.dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();

                LatexJob lj = new() { Questao_a_Renderizar = QuestaoSelecionada };
                lj.largura = 150;
                await _channelQueue.Writer.WriteAsync(lj);

            }

        }


        private void FormEdit_SelectionChanged(object sender, Questao q)
        {
        }

        private void DetalhesPublicacao_SelectionChanged(object sender, Questao q)
        {
            if (q != null)
                QuestaoSelecionada = q;

        }
    }


}
