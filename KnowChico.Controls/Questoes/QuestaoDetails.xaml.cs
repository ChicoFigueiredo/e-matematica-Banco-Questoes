using KnowChico.DB.BancoQuestoes;
using BancoQuestoesWPFControls.Controls.QuestionsControls.TiposQuestao;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.IO;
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
using KnowChico.Controls;
using Microsoft.VisualBasic.Devices;
using Keyboard = System.Windows.Input.Keyboard;
using KnowChico.Controls.Latex;
using System.ComponentModel;
using KnowChico.Controls.Publicações;
using KnowChico.Controls.Tags;
using System.Text.RegularExpressions;

namespace KnowChico.Controls.Questoes
{
    /// <summary>
    /// Interação lógica para QuestaoDetails.xam
    /// </summary>
    public partial class QuestaoDetails : UserControl
    {
        //public dbBancoQuestoes dbQuestion { get; set; } = GlobalVariables.serviceProvider?.GetService<dbBancoQuestoes>();
        FileSystemWatcher watcher = new FileSystemWatcher();

        public QuestaoDetails()
        {
            InitializeComponent();
            Loading_Selects_Options();
            
            watcher.NotifyFilter =     NotifyFilters.Attributes
                                     | NotifyFilters.CreationTime
                                     | NotifyFilters.DirectoryName
                                     | NotifyFilters.FileName
                                     | NotifyFilters.LastAccess
                                     | NotifyFilters.LastWrite
                                     | NotifyFilters.Security
                                     | NotifyFilters.Size;

            watcher.Changed += OnWatchFile;
            watcher.Created += OnWatchFile; 
            this.PreviewKeyDown += OnKeyDown;

        }


        private void OnWatchFile(object sender, FileSystemEventArgs e)
        {
            if (e.ChangeType == WatcherChangeTypes.Changed || e.ChangeType == WatcherChangeTypes.Created)
            {
                Dispatcher.Invoke(() =>
                {
                    Questao q = DataContext as Questao;
                    if (e.FullPath.Replace('/','\\').ToUpper() == q.PreviewPNGPath.Replace('/', '\\').ToUpper())
                    {
                        if (File.Exists(q.PreviewPNGPath))
                        { 
                            QuestionPNGPreview.Source = GetFromFile(q.PreviewPNGPath);
                            QuestionPNGPreview.UpdateLayout();
                        }
                    }
                });
            }
            Console.WriteLine($"Changed: {e.FullPath}");
        }


        private BitmapImage GetFromFile(string fileName)
        {
            try
            {
                BitmapImage bitmap = new BitmapImage();
                var stream = File.OpenRead(fileName);

                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = stream;
                bitmap.EndInit();
                stream.Close();
                stream.Dispose();
                return bitmap;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return null;
        }

    private void QuestaoDetailControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (DataContext is Questao)
            {
                Questao q = DataContext as Questao;
                ChangeQuestionTypeContent();
                //if (File.Exists(q.PreviewPNGPath))
                //{
                if (!Directory.Exists(System.IO.Path.GetDirectoryName(q.PreviewPNGPath)))
                    Directory.CreateDirectory(System.IO.Path.GetDirectoryName(q.PreviewPNGPath));
                    watcher.Path = System.IO.Path.GetDirectoryName(q.PreviewPNGPath);
                    watcher.Filter = "*.png";
                    watcher.IncludeSubdirectories = true;
                    watcher.EnableRaisingEvents = true;
                    QuestionPNGPreview.Source = GetFromFile(q.PreviewPNGPath);
                //}
                //else
                //    QuestionPNGPreview.Source = null;

                Loading_Selects_Options();
                
                this.TagConhecimentoList = q.dbQuestoes.TagConhecimento.Select(s => s.TagConhecimento1).ToList<string>();
            }
        }


        public void ChangeQuestionTypeContent()
        {
            Questao questaoSel = (Questao)DataContext;
            switch (questaoSel.Tipo_Questao)
            {
                case TiposQuestoes.Com_5_Alternativas:
                    questaoSel.dbQuestoes.Entry(questaoSel).Collection(p => p.Questao_Itens).Load();
                    if (questaoSel.Questao_Itens.Count != 5)
                    {
                        if (questaoSel.Questao_Itens.Count < 5)
                        {
                            while (questaoSel.Questao_Itens.Count < 5)
                            {
                                Questao_Itens qi = new();
                                qi.IdQuestao = questaoSel.IdQuestao;
                                questaoSel.dbQuestoes.Questao_Itens.Add(qi);
                                questaoSel.dbQuestoes.Entry(questaoSel).Collection(p => p.Questao_Itens).Load();
                            }
                            char marq = 'a';
                            short ordem = 1;
                            foreach (Questao_Itens qi in questaoSel.Questao_Itens)
                            {
                                qi.Marcacao = marq.ToString();
                                qi.Ordem = ordem;
                                marq++;
                                ordem++;
                            }
                        }
                    }
                    questaoSel.dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();
                    ScrolData.Content = new QuestaoType5Alternativas(questaoSel);
                    ScrolData.UpdateLayout();
                    break;

                case TiposQuestoes.Grupo_de_Questões:
                    questaoSel.dbQuestoes.Entry(questaoSel).Collection(p => p.Questao_Itens).Load();
                    questaoSel.dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();
                    ScrolData.Content = new QuestaoTypeGrupos(questaoSel);
                    ScrolData.UpdateLayout();
                    break;

                case TiposQuestoes.Discursiva:
                case TiposQuestoes.Capitulo:
                case TiposQuestoes.Seção:
                    questaoSel.dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();
                    ScrolData.Content = new QuestaoTypeDiscursiva(questaoSel);
                    ScrolData.UpdateLayout();
                    break;

                default:
                    ScrolData.Content = null;
                    ScrolData.UpdateLayout();
                    break;
            }
        }

        private void selTipoQuestao_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is Questao)
                ChangeQuestionTypeContent();
        }

        private dbBancoQuestoes __dbAnterior;
        private void Loading_Selects_Options()
        {
            if(DataContext is Questao)
            {
                Questao q = DataContext as Questao;
                dbBancoQuestoes db = q.dbQuestoes;
                if (__dbAnterior == null)
                    __dbAnterior = db;
                else if (__dbAnterior == db)
                    return;

                selTipoQuestao.ItemsSource = db?.Questao_Tipo.ToList<Questao_Tipo>();
                selTipoQuestao.SelectedValuePath = "TipoQuestao";
                selTipoQuestao.DisplayMemberPath = "Apelido_TipoQuestao";

                selDificuldade.ItemsSource = db?.Questao_Dificuldade.ToList<Questao_Dificuldade>();
                selDificuldade.SelectedValuePath = "Dificuldade";
                selDificuldade.DisplayMemberPath = "Apelido_Dificuldade";

                selNumeracao.ItemsSource = db?.Questoes_Numeracao.ToList<Questoes_Numeracao>();
                selNumeracao.SelectedValuePath = "Numeracao";
                selNumeracao.DisplayMemberPath = "Apelido_Numeracao";
            }
        }

        Regex translate_5questions = new(@"(?<corpo>.*?)\na[)](?<a>.*?)\nb[)](?<b>.*?)\nc[)](?<c>.*?)\nd[)](?<d>.*?)\ne[)](?<e>.*?)$", RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.Singleline);
        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.V)
            {
                if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    if (Clipboard.ContainsImage())
                    {
                        if (DataContext is Questao)
                        {
                            Questao question = (Questao)DataContext;
                            BitmapSource img = Clipboard.GetImage();
                            winInsertImages wi = new(question,img);
                            string _pic = wi.GetPictureFromClipboard();
                            if (_pic != "")  
                            {
                                GlobalVariables.LatexEditorAtual.AppendText(_pic);
                                e.Handled = true;
                            }
                        }
                    }
                    else if (Clipboard.ContainsText())
                    {
                        string _str = Clipboard.GetText();
                        Match mtc = translate_5questions.Match( _str );
                        if ( mtc.Success )
                        {
                            Questao question = (Questao)DataContext;
                            string questao = mtc.Groups["corpo"].Value;
                            questao = questao.Replace(@"$", @"\$").Replace(@"%", @"\%").Trim();
                            question.latexQuestao = questao;

                            string letra_a = mtc.Groups["a"].Value;
                            letra_a = letra_a.Replace(@"$", @"\$").Replace(@"%", @"\%").Trim();
                            question.Questao_Itens.Where(w => w.Marcacao == "a").First().latexItem = letra_a;

                            string letra_b = mtc.Groups["b"].Value;
                            letra_b = letra_b.Replace(@"$", @"\$").Replace(@"%", @"\%").Trim();
                            question.Questao_Itens.Where(w => w.Marcacao == "b").First().latexItem = letra_b;

                            string letra_c = mtc.Groups["c"].Value;
                            letra_c = letra_c.Replace(@"$", @"\$").Replace(@"%", @"\%").Trim();
                            question.Questao_Itens.Where(w => w.Marcacao == "c").First().latexItem = letra_c;

                            string letra_d = mtc.Groups["d"].Value;
                            letra_d = letra_d.Replace(@"$", @"\$").Replace(@"%", @"\%").Trim();
                            question.Questao_Itens.Where(w => w.Marcacao == "d").First().latexItem = letra_d;

                            string letra_e = mtc.Groups["e"].Value;
                            letra_e = letra_e.Replace(@"$", @"\$").Replace(@"%", @"\%").Trim();
                            question.Questao_Itens.Where(w => w.Marcacao == "e").First().latexItem = letra_e;

                            e.Handled = true;

                            question.dbQuestoes.SaveChanges();

                            DataContext = null;
                            this.UpdateLayout();
                            DataContext = question;
                            this.UpdateLayout();

                        }
                        else
                        {
                            if ((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)
                            {
                                _str = _str.Replace(@"$", @"\$").Replace(@"%", @"\%");
                                GlobalVariables.LatexEditorAtual.AppendText(_str);
                                e.Handled = true;
                            }

                        }
                    }
                }
            }
            else if (e.Key == Key.F3)
            {
                if (this.IdQuestao_Original.Text.Length > 0)
                {
                    long id_q_o = -1;
                    long.TryParse(this.IdQuestao_Original.Text.Trim(), out id_q_o);
                    if (id_q_o > 0)
                    {
                        Questao question = (Questao)DataContext;
                        Questao question_origin = question.dbQuestoes.Questao.Find(id_q_o);
                        if (question_origin != null)
                        {
                            question_origin.CopyDataTo(question);
                        }

                    }
                }
            }
        }

        private void Image_MouseEnter(object sender, MouseEventArgs e)
        {

        }

        private void Image_MouseLeave(object sender, MouseEventArgs e)
        {

        }


        public IList<String> TagConhecimentoSource { get; set; }
        public static DependencyProperty TagConhecimentoSourceProperty =
            DependencyProperty.Register("TagConhecimentoSource", typeof(IList<String>), typeof(TokenizingControlEx),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                TokenizingControlEx target = (TokenizingControlEx)obj;
                target.TagListSource = (IList<String>)args.NewValue;
            })
        );

        public List<string> TagConhecimentoList { get => (List<string>)TagTags.TagListSource; set => TagTags.TagListSource = value; }

        public static DependencyProperty TagConhecimentoListsProperty =
            DependencyProperty.Register("TagConhecimentoList", typeof(List<string>), typeof(QuestaoDetails),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                QuestaoDetails target = (QuestaoDetails)obj;
                target.TagConhecimentoList = (List<string>)args.NewValue;
            })
        );

        private void TagConhecimento_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "TokenStringList")  //if (e.PropertyName == "TagConhecimentoTextList")
            {
                Questao q = (Questao)DataContext;
                if (q != null)
                    q.TagConhecimentoTextList = TagTags.TokenStringList;
                this.TagConhecimentoList = q.dbQuestoes.TagConhecimento.Select(s => s.TagConhecimento1).ToList<string>();
            }
        }
    }
}
