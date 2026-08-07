using KnowChico.DB.BancoQuestoes;
using MaterialDesignThemes.Wpf;
using System;
using System.Windows;
using System.Windows.Controls;
using System.ComponentModel;

namespace KnowChico.Controls.Publicações
{
    /// <summary>
    /// Interação lógica para PublicationsForm.xam
    /// </summary>
    public partial class PublicationResume : UserControl
    {
        private const int LimitAtualWidth = 350;
        private const int buttomWidthExpanded = 80;
        private const int buttomWidthMini = 40;

        public event EventHandler CallSaveChanges;
        public event EventHandler CallAddNew;
        public event EventHandler CallDelete;
        public event EventHandler CallSelect;
        public event EventHandler CallCancel;
        public event EventHandler OnTagSearchChanged;

        public PublicationResume()
        {
            InitializeComponent();
        }

        public string SelectText { get; set; } = "Selecionar";
        public static DependencyProperty SelectTextProperty =
            DependencyProperty.Register("SelectText", typeof(string), typeof(PublicationResume),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                PublicationResume target = (PublicationResume)obj;
                target.SelectText = (string)args.NewValue;
            })
        );

        public Visibility SelectVisibility { get; set; } = Visibility.Collapsed;
        public static DependencyProperty SelectVisibilityProperty =
            DependencyProperty.Register("SelectVisibility", typeof(Visibility), typeof(PublicationResume),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                PublicationResume target = (PublicationResume)obj;
                target.SelectVisibility = (Visibility)args.NewValue;
            })
        );

        public PackIconKind SelectIcon { get => this.IconSelect.Kind; set => this.IconSelect.Kind = value; }
        public static DependencyProperty SelectIconProperty =
            DependencyProperty.Register("SelectIcon", typeof(PackIconKind), typeof(PublicationResume),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                PublicationResume target = (PublicationResume)obj;
                target.SelectIcon = (PackIconKind)args.NewValue;
            })
        );

        public string CancelText { get; set; } = "Selecionar";
        public static DependencyProperty CancelTextProperty =
            DependencyProperty.Register("CancelText", typeof(string), typeof(PublicationResume),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                PublicationResume target = (PublicationResume)obj;
                target.CancelText = (string)args.NewValue;
            })
        );

        public Visibility CancelVisibility { get; set; } = Visibility.Collapsed;
        public static DependencyProperty CancelVisibilityProperty =
            DependencyProperty.Register("CancelVisibility", typeof(Visibility), typeof(PublicationResume),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                PublicationResume target = (PublicationResume)obj;
                target.CancelVisibility = (Visibility)args.NewValue;
            })
        );

        public PackIconKind CancelIcon { get => this.IconCancel.Kind; set => this.IconCancel.Kind = value; }
        public static DependencyProperty CancelIconProperty =
            DependencyProperty.Register("CancelIcon", typeof(PackIconKind), typeof(PublicationResume),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                PublicationResume target = (PublicationResume)obj;
                target.CancelIcon = (PackIconKind)args.NewValue;
            })
        );

        public bool IsFindOnTags { get => FindOnTags.IsChecked ?? false; }

        private void AutoSaveDatabaseData(object sender, EventArgs e)
        {
            //this.InputBindings.Count;
            if (DataContext is Publication)
            {
                CallSaveChanges?.Invoke(sender, e);
            }
            else
            {
                CallSaveChanges?.Invoke(sender, e);
            }
        }

        private void AutoSaveDatabaseData_LostFocus(object sender, RoutedEventArgs e)
        {
            AutoSaveDatabaseData(sender, null);
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            CallDelete?.Invoke(sender, e);
        }

        private void btnAddNew_Click(object sender, RoutedEventArgs e)
        {
            CallAddNew?.Invoke(sender, e);
        }

        private void btnSalve_Click(object sender, RoutedEventArgs e)
        {
            AutoSaveDatabaseData(sender, e);
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            CallCancel?.Invoke(sender, e);
        }

        private void btnSelect_Click(object sender, RoutedEventArgs e)
        {
            CallSelect?.Invoke(sender, e);
        }

        private void FindOnTags_Checked(object sender, RoutedEventArgs e)
        {
            OnTagSearchChanged?.Invoke(sender, e);
        }

        private void TextBlock_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            FindOnTags.IsChecked = !FindOnTags.IsChecked;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
                handler(this, e);
        }

        protected void OnPropertyChanged(string propertyName)
        {
            OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }

        public int ButtonsWidth
        {
            get
            {
                if (FitImage.ActualWidth > LimitAtualWidth)
                    return buttomWidthExpanded;
                else
                    return buttomWidthMini;
            }
            set => OnPropertyChanged("ButtonsWidth");
        }

        public Visibility ButtonsTextVisibility
        {
            get
            {
                if (FitImage.ActualWidth > LimitAtualWidth)
                    return Visibility.Visible;
                else
                    return Visibility.Collapsed;
            }
            set => OnPropertyChanged("ButtonsTextVisibility");
        }

        private void _this_LayoutUpdated(object sender, EventArgs e)
        {

        }

        private void FitImage_LayoutUpdated(object sender, EventArgs e)
        {
            int buttonWith = buttomWidthExpanded;
            Visibility buttonTextVisible = Visibility.Visible;
            if (FitImage.ActualWidth <= LimitAtualWidth)
            {
                buttonWith = buttomWidthMini;
                buttonTextVisible = Visibility.Collapsed;
            }
            foreach (UIElement p in StackPanelButtons?.Children)
            {
                if (p is Control)
                {
                    Control pc = (p as Control);
                    if (pc.Name.ToLower().Contains("btn") && !pc.Name.ToLower().Contains("text"))
                    {
                        Button b = (pc as Button);
                        b.Width = buttonWith;
                        foreach (UIElement pi in (b.Content as StackPanel).Children)
                        {
                            if (pi is TextBlock)
                            {
                                TextBlock pci = (pi as TextBlock);
                                if (pci.Name.ToLower().Contains("btn") && pci.Name.ToLower().Contains("text"))
                                {
                                    pci.Visibility = buttonTextVisible;
                                }
                            }
                        }
                    }

                    if (pc.Name.ToLower().Contains("btn") && pc.Name.ToLower().Contains("text"))
                        pc.Visibility = buttonTextVisible;
                }
            }
        }


        private void btnOpenPDF_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is Publication)
            {
                Publication p = (Publication)DataContext;
                new System.Diagnostics.Process
                {
                    StartInfo = new System.Diagnostics.ProcessStartInfo(@$"{p?.PDFPath.Replace('/', '\\')}")
                    {
                        UseShellExecute = true
                    }
                }.Start();
            }
        }
    }
}
