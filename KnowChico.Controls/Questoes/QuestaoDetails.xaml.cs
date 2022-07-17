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

namespace BancoQuestoesWPFControls.Controls.QuestionsControls
{
    /// <summary>
    /// Interação lógica para QuestaoDetails.xam
    /// </summary>
    public partial class QuestaoDetails : UserControl
    {
        public dbBancoQuestoes db { get; set; } = GlobalVariables.serviceProvider?.GetService<dbBancoQuestoes>();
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
                if (File.Exists(q.PreviewPNGPath))
                {
                    watcher.Path = System.IO.Path.GetDirectoryName(q.PreviewPNGPath);
                    watcher.Filter = "*.png";
                    watcher.IncludeSubdirectories = true;
                    watcher.EnableRaisingEvents = true;
                    QuestionPNGPreview.Source = GetFromFile(q.PreviewPNGPath);
                }
                else
                    QuestionPNGPreview.Source = null;
            }
        }


        public void ChangeQuestionTypeContent()
        {
            Questao questaoSel = (Questao)DataContext;
            switch (questaoSel.Tipo_Questao)
            {
                case TiposQuestoes.Com_5_Alternativas:
                    db.Entry(questaoSel).Collection(p => p.Questao_Itens).Load();
                    if (questaoSel.Questao_Itens.Count != 5)
                    {
                        if (questaoSel.Questao_Itens.Count < 5)
                        {
                            while (questaoSel.Questao_Itens.Count < 5)
                            {
                                Questao_Itens qi = new();
                                qi.IdQuestao = questaoSel.IdQuestao;
                                db.Questao_Itens.Add(qi);
                                db.Entry(questaoSel).Collection(p => p.Questao_Itens).Load();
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
                    db.SaveChangesAsync().GetAwaiter().GetResult();
                    ScrolData.Content = new QuestaoType5Alternativas(questaoSel);
                    ScrolData.UpdateLayout();
                    break;

                case TiposQuestoes.Grupo_de_Questões:
                    db.Entry(questaoSel).Collection(p => p.Questao_Itens).Load();
                    db.SaveChangesAsync().GetAwaiter().GetResult();
                    ScrolData.Content = new QuestaoTypeGrupos(questaoSel);
                    ScrolData.UpdateLayout();
                    break;

                case TiposQuestoes.Discursiva:
                case TiposQuestoes.Capitulo:
                case TiposQuestoes.Seção:
                    db.SaveChangesAsync().GetAwaiter().GetResult();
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


        private void Loading_Selects_Options()
        {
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
}
