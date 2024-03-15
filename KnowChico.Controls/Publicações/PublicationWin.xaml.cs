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
using KnowChico.DB.Classes;
using KnowChico.DB.LatexSimbols;
using System.IO;
using ICSharpCode.AvalonEdit.Editing;
using ICSharpCode.AvalonEdit;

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
        
        private static dbLatexMetadata dbLatex = GlobalVariables.serviceProvider.GetService<dbLatexMetadata>();

        public PublicationWin(){
            InitializeComponent();
            Build_Toolbar();
        } 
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
                                   .Include(p => p.Questao).ThenInclude(q => q.QuestaoTagConhecimento)
                                   .FirstOrDefault();

            DetalhesPublicacao.LinkedDataGrid.SelectionChanged += DetalhesPublicacao.FormEditListenerGrid_SelectionChanged;

            /*dbConf
                 .Questao
                 .Where(w => w.idPublication == pub.idPublication)
                 .ToList();      */
            Update_Title(null, null);
        }

        private void Build_Toolbar()
        {
            List<LatexIconMenu> iconesMenu = dbLatex.LatexIconMenus
                                                    .Where(w => w.idLatexIconMenu_SubGroup == BancoQuestoesConstants.defaultButtonsLatexEditor)
                                                    .ToList();
            
            iconesMenu = iconesMenu.OrderBy(o => o.vGrupo)
                                   .ThenByDescending(o => o.iTipoIcone)
                                   .ThenBy(o => o.idLatexIcon_Menu)
                                   .ToList();

            string grupoAtual = "";
            RibbonGroupBox GroupAtual = null;

            foreach (var ic in iconesMenu)
            {
                if (grupoAtual != ic.vGrupo)
                {
                    grupoAtual = ic.vGrupo;
                    GroupAtual = new() { Name = grupoAtual, Header = grupoAtual };
                    menuTabEdicao.Groups.Add(GroupAtual);
                }

                BitmapImage bi = new BitmapImage();
                bi.BeginInit();
                bi.StreamSource = new MemoryStream(Convert.FromBase64String(ic.vImagemBase64));
                bi.EndInit();
                Image img = new Image() { Source = bi, Width = 20, Height = 20 };

                Fluent.Button btn = new() { Name = ic.vNome.Replace(" ","_"), Header = ic.vNome, DataContext = ic };
                btn.Click += Dinamic_Button_Click;
                if (ic.iTipoIcone == 1) btn.Icon = img;
                if (ic.iTipoIcone == 2) btn.MediumIcon = img;
                if (ic.iTipoIcone == 3) btn.LargeIcon = img;
                if (ic.vKeyShortcut != null) btn.ToolTip = $"CTRL + {ic.vKeyShortcut}";
                GroupAtual.Items.Add(btn);
            }

            GlobalVariables.TabEdicaoAtual = menuTabEdicao;

        }

        private void Dinamic_Button_Click(object sender, RoutedEventArgs e)
        {
            TextEditorEx textEditor = GlobalVariables.LatexEditorAtual;
            TextArea textArea = textEditor.TextArea;
            Fluent.Button btn = sender as Fluent.Button;

            LatexIconMenu ic = btn.DataContext as LatexIconMenu;

            string strReplacement = ic.vTemplateLatex;

            int initialSelectionOffset = textArea.Selection.IsEmpty ?
                                                  textArea.Caret.Offset :
                                                  Math.Min(textArea.Document.GetOffset(textArea.Selection.StartPosition.Line, textArea.Selection.StartPosition.Column),
                                                  textArea.Document.GetOffset(textArea.Selection.EndPosition.Line, textArea.Selection.EndPosition.Column));

            int diffOffset = strReplacement.IndexOf(textEditor.DelimiterTemplateAssistant);
            int diffOffset2 = strReplacement.IndexOf(textEditor.DelimiterTemplateAssistant, diffOffset + 1);
            int lenghtOfSubst = 0;
            if (diffOffset2 > 0)
                lenghtOfSubst = diffOffset2 - diffOffset;

            //textArea.Document.Replace(textArea.Document.GetOffset(textArea.Caret.Location), 0, strReplacement);
            string strSelecaoAnterior = textArea.Selection.GetText() ?? "";
            textArea.Selection.ReplaceSelectionWithText(strReplacement);
            if (diffOffset >= 0)
            {
                textArea.Caret.Offset = initialSelectionOffset + diffOffset;
                //textArea.Selection = Selection.Create(textArea, textArea.Caret.Offset, textArea.Caret.Offset + lenghtOfSubst + 1);
                textArea.Selection = Selection.Create(textArea, textArea.Caret.Offset, textArea.Caret.Offset + lenghtOfSubst + 1);
                if (strSelecaoAnterior != "" && !strSelecaoAnterior.Contains(textEditor.DelimiterTemplateAssistant))
                    textArea.Selection.ReplaceSelectionWithText(strSelecaoAnterior);
            }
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

                await QuestaoSelecionada.dbQuestoes.SaveChangesAsync();//.GetAwaiter().GetResult();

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

        private void PublicationWindow_GotFocus(object sender, RoutedEventArgs e)
        {
            GlobalVariables.TabEdicaoAtual = menuTabEdicao;
        }
    }


}
