using BancoQuestoesDBModels.Models.BancoQuestoes;
using BancoQuestoesWPFControls.Controls.QuestionsControls.TiposQuestao;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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

namespace BancoQuestoesWPFControls.Controls.QuestionsControls
{
    /// <summary>
    /// Interação lógica para QuestionsMainWindow.xam
    /// </summary>
    public partial class QuestaoDetails2 : UserControl
    {

        //public dbBancoQuestoes db { get => dbBancoQuestoes.dbQuestionShared; set { dbBancoQuestoes.dbQuestionShared = value; QuestaoDetailControl_Initialized(null, null); } }
        public dbBancoQuestoes db { get; set; } = GlobalVariables.serviceProvider?.GetService<dbBancoQuestoes>();
        //FileSystemWatcher watcher = new FileSystemWatcher();

        public void QuestaoDetailControl_Initialized(object sender, EventArgs e)
        {
            if (db != null)
                Loading_Selects_Options();
        }

        public QuestaoDetails2()
        {
            InitializeComponent();
            QuestaoDetailControl_Initialized(null,null);
            //this.DataContext = (this.Parent as UserControl).DataContext;
            //watcher.NotifyFilter = NotifyFilters.Attributes
            //                         | NotifyFilters.CreationTime
            //                         | NotifyFilters.DirectoryName
            //                         | NotifyFilters.FileName
            //                         | NotifyFilters.LastAccess
            //                         | NotifyFilters.LastWrite
            //                         | NotifyFilters.Security
            //                         | NotifyFilters.Size;

            //watcher.Changed += OnWatchFile;
            //watcher.Created += OnWatchFile;
            
        }

        private void OnWatchFile(object sender, FileSystemEventArgs e)
        {
            if (e.ChangeType != WatcherChangeTypes.Changed)
            {
                Questao q = DataContext as Questao;
                if (e.FullPath.ToUpper() == q.PreviewPNGPath.ToUpper())
                {
                    if (File.Exists(q.PreviewPNGPath))
                    {
                        //QuestionPNGPreview.Source = new BitmapImage(new Uri(q.PreviewPNGPath));
                        //QuestionPNGPreview.UpdateLayout();
                    }
                }
            }
            Console.WriteLine($"Changed: {e.FullPath}");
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

        private void QuestaoDetailControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (DataContext is Questao)
            {
                Questao q = DataContext as Questao;
                ChangeQuestionTypeContent();
                //watcher.Path = q.PreviewPNGPath;
                if (File.Exists(q.PreviewPNGPath))
                {
                    //QuestionPNGPreview.Source = new BitmapImage(new Uri(q.PreviewPNGPath));
                }
                //else
                    //QuestionPNGPreview.Source = null;
            }
        }

        private void selTipoQuestao_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is Questao)
            {
                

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
    }
}
