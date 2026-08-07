using KnowChico.DB.BancoQuestoes;
using MaterialDesignThemes.Wpf;
using System;
using System.Windows;
using System.Windows.Controls;
using System.ComponentModel;
using System.Collections.Generic;
using KnowChico.DB.Classes;
using System.Linq;
using System.Windows.Data;
using Microsoft.Extensions.DependencyInjection;
using KnowChico.Controls;
using KnowChico.Controls.Publicações;
using static Helpers.EventSignatures;

namespace KnowChico.Controls.Publicações
{
    /// <summary>
    /// Interação lógica para PublicationDetails.xam
    /// </summary>
    public partial class PublicationDetails : UserControl
    {

        private const int LimitAtualWidth = 350;
        private const int buttomWidthExpanded = 80;
        private const int buttomWidthMini = 40;

        public event EventHandler CallSaveChanges;
        public event EventHandler CallAddNew;
        public event EventHandler CallDelete;
        public event EventHandler CallSelect;
        public event EventHandler CallCancel;
        public event EventHandler CallNext;
        public event EventHandler CallPrevious;
        public event EventHandler OnTagSearchChanged;

        public dbBancoQuestoes db { get; set; } //= GlobalVariables.serviceProvider?.GetService<dbBancoQuestoes>();
        //public dbBancoQuestoes dbConf { get => dbBancoQuestoes.dbQuestionShared; set { dbBancoQuestoes.dbQuestionShared = value; _this_Initialized(null,null); } }

        public PublicationDetails()
        {
            InitializeComponent();
        }

        private void _this_Initialized(object sender, EventArgs e)
        {
            Initialize_Lists();
        }

        public void Initialize_Lists()
        {
        }

        public DataGrid LinkedDataGrid { get; set; }

        public List<string> AuthorLists { get => (List<string>)TagAuthors.TagListSource; set => TagAuthors.TagListSource = value; }

        public static DependencyProperty AuthorListsProperty =
            DependencyProperty.Register("AuthorLists", typeof(List<string>), typeof(PublicationDetails),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                PublicationDetails target = (PublicationDetails)obj;
                target.AuthorLists = (List<string>)args.NewValue;
            })
        );

        public List<string> TagLists { get => (List<string>)TagTags.TagListSource; set => TagTags.TagListSource = value; }
        public static DependencyProperty TagListsProperty =
            DependencyProperty.Register("TagLists", typeof(List<string>), typeof(PublicationDetails),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                PublicationDetails target = (PublicationDetails)obj;
                target.TagLists = (List<string>)args.NewValue;
            })
        );

        public List<string> PublisherList { get => (List<string>)PublisherTags.TagListSource; set => PublisherTags.TagListSource = value; }
        public static DependencyProperty PublisherListProperty =
            DependencyProperty.Register("PublisherList", typeof(List<string>), typeof(PublicationDetails),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                PublicationDetails target = (PublicationDetails)obj;
                target.PublisherList = (List<string>)args.NewValue;
            })
        );


        public PublicationSelect LinkedPublicationsControl { get; set; }
        public static DependencyProperty LinkedPublicationsControlProperty =
            DependencyProperty.Register("LinkedPublicationsControl", typeof(PublicationSelect), typeof(PublicationDetails),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                PublicationDetails target = (PublicationDetails)obj;
                target.LinkedPublicationsControl = (PublicationSelect)args.NewValue;
            })
        );

        public string SelectText { get; set; } = "Selecionar";
        public static DependencyProperty SelectTextProperty =
            DependencyProperty.Register("SelectText", typeof(string), typeof(PublicationDetails),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                PublicationDetails target = (PublicationDetails)obj;
                target.SelectText = (string)args.NewValue;
            })
        );

        public Visibility SelectVisibility { get; set; } = Visibility.Collapsed;
        public static DependencyProperty SelectVisibilityProperty =
            DependencyProperty.Register("SelectVisibility", typeof(Visibility), typeof(PublicationDetails),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                PublicationDetails target = (PublicationDetails)obj;
                target.SelectVisibility = (Visibility)args.NewValue;
            })
        );

        public PackIconKind SelectIcon { get => this.IconSelect.Kind; set => this.IconSelect.Kind = value; }
        public static DependencyProperty SelectIconProperty =
            DependencyProperty.Register("SelectIcon", typeof(PackIconKind), typeof(PublicationDetails),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                PublicationDetails target = (PublicationDetails)obj;
                target.SelectIcon = (PackIconKind)args.NewValue;
            })
        );

        public string CancelText { get; set; } = "Selecionar";
        public static DependencyProperty CancelTextProperty =
            DependencyProperty.Register("CancelText", typeof(string), typeof(PublicationDetails),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                PublicationDetails target = (PublicationDetails)obj;
                target.CancelText = (string)args.NewValue;
            })
        );

        public Visibility CancelVisibility { get; set; } = Visibility.Collapsed;
        public static DependencyProperty CancelVisibilityProperty =
            DependencyProperty.Register("CancelVisibility", typeof(Visibility), typeof(PublicationDetails),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                PublicationDetails target = (PublicationDetails)obj;
                target.CancelVisibility = (Visibility)args.NewValue;
            })
        );

        public PackIconKind CancelIcon { get => this.IconCancel.Kind; set => this.IconCancel.Kind = value; }
        public static DependencyProperty CancelIconProperty =
            DependencyProperty.Register("CancelIcon", typeof(PackIconKind), typeof(PublicationDetails),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                PublicationDetails target = (PublicationDetails)obj;
                target.CancelIcon = (PackIconKind)args.NewValue;
            })
        );

        public event QuestionSelectionChangedEvent SelectionChanged;

        private void btnPrevious_Click(object sender, RoutedEventArgs e)
        {
            DataContext = LinkedPublicationsControl.Previous();
            CallNext?.Invoke(sender, e);
        }

        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
            DataContext = LinkedPublicationsControl.Next();
            CallNext?.Invoke(sender, e);
        }

        private void Image_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {

        }

        private void Image_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {

        }

        private void TagAuthors_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "TokenStringList")
            {
                Publication p = (Publication)DataContext;
                p.AuthorTextList = TagAuthors.TokenStringList;
                this.AuthorLists = p.dbQuestoes.Author.Select(s => s.AuthorName).ToList<string>();
            }
        }

        private void TagTags_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "TokenStringList")
            {
                Publication p = (Publication)DataContext;
                p.TagsTextList = TagTags.TokenStringList;
                this.TagLists = p.dbQuestoes.Tag.Select(s => s.TagName).ToList<string>();
            }
        }

        private void PublisherTags_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "TokenStringList")
            {
                Publication p = (Publication)DataContext;
                p.PublisherTextList = PublisherTags.TokenStringList;
                this.PublisherList = p.dbQuestoes.Publisher.Select(s => s.PublisherName).ToList<string>();
            }
        }

        private void AutoSaveDatabaseData(object sender, EventArgs e)
        {
            Publication p = (Publication)DataContext;

            p.dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();
            if (((LinkedDataGrid.SelectedItem as Publication)?.FolderPath ?? "") == "")
                //MessageBox.Show("Pasta da publicação com erro");
                Console.Write("Pasta da publicação com erro");

            CallSaveChanges?.Invoke(sender, e);
        }

        private void PublicationName_OnEndTimeTrigger(object sender, EventArgs e)
        {
            AutoSaveDatabaseData(sender, e);
        }

        private void btnSalve_Click(object sender, RoutedEventArgs e)
        {
            AutoSaveDatabaseData(sender, e);
        }

        private void PublicationName_LostFocus(object sender, RoutedEventArgs e)
        {
            AutoSaveDatabaseData(sender, e);
        }

        private void FitImage_LayoutUpdated(object sender, EventArgs e)
        {

        }

        public void FormEditListenerGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            TabItem ti = TabDocument.SelectedItem as TabItem;
            if (ti.Header.ToString().ToUpper() == "PDF")
            {
                Publication p = LinkedDataGrid.SelectedItem as Publication;
                if (p.PDFPath != null)
                   PDFWebViewer.Source = new Uri(@$"{p?.PDFPath?.Replace(@"/",@"\")}");
            }
            else if (ti.Header.ToString().ToUpper() == "ARQUIVOS")
            {
                Publication p = LinkedDataGrid.SelectedItem as Publication;
                try
                {
                    FileWebViewer.Source = new Uri(@$"{p?.FolderPath}");
                    //FileWebViewer.CoreWebView2.Navigate(@$"{p?.FolderPath}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void TabDocument_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            TabItem ti = TabDocument.SelectedItem as TabItem;
            if (ti.Header.ToString().ToUpper() != "CAPA")
            {
                FormEditListenerGrid_SelectionChanged(sender, null);
            }
        }

        private void FileWebViewer_Navigated(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {
            //MessageBox.Show(e.WebResponse.ContentLength.ToString());
        }

        private void Button_Open_Click(object sender, RoutedEventArgs e)
        {
            Publication p = LinkedDataGrid.SelectedItem as Publication;
            new System.Diagnostics.Process
            {
                StartInfo = new System.Diagnostics.ProcessStartInfo(@$"{p?.PDFPath.Replace('/', '\\')}")
                {
                    UseShellExecute = true
                }
            }.Start();
        }

        private void FileWebViewer_NavigationCompleted(object sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs e)
        {

        }

        private void _this_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void _this_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            Publication pub = this.DataContext as Publication;
            if (pub.dbQuestoes == null) {
                throw new Exception("Cade o db?");
            }
            AuthorLists = pub.dbQuestoes.Author.Select(s => s.AuthorName).ToList<string>();
            TagLists = pub.dbQuestoes.Tag.Select(s => s.TagName).ToList<string>();
            PublisherList = pub.dbQuestoes.Publisher.Select(s => s.PublisherName).ToList<string>();
        }

        private void ListaQuestoes_SelectionChanged(object sender, Questao e)
        {
            SelectionChanged?.Invoke(sender, e);
        }
    }
}
