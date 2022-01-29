using BancoQuestoesDBModels.Models.BancoQuestoes;
using BancoQuestoesDBModels.Models.BancoQuestoesAdmin;
using MaterialDesignThemes.Wpf;
using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace BancoQuestoesWPFControls.Controls.CalibreBooksControls
{
    /// <summary>
    /// Interação lógica para CalibreBookForm.xam
    /// </summary>
    public partial class CalibreBookForm : UserControl
    {
        public event EventHandler CallSaveChanges;
        public event EventHandler CallAddNew;
        public event EventHandler CallDelete;
        public event EventHandler CallSelect;
        public event EventHandler CallCancel;
        public event EventHandler OnTagSearchChanged;


        public string SelectText { get; set; } = "Selecionar";
        public static DependencyProperty SelectTextProperty =
            DependencyProperty.Register("SelectText", typeof(string), typeof(CalibreBookForm),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                CalibreBookForm target = (CalibreBookForm)obj;
                target.SelectText = (string)args.NewValue;
            })
        );

        public Visibility SelectVisibility { get; set; } = Visibility.Collapsed;
        public static DependencyProperty SelectVisibilityProperty =
            DependencyProperty.Register("SelectVisibility", typeof(Visibility), typeof(CalibreBookForm),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                CalibreBookForm target = (CalibreBookForm)obj;
                target.SelectVisibility = (Visibility)args.NewValue;
            })
        );

        public PackIconKind SelectIcon { get => this.IconSelect.Kind; set => this.IconSelect.Kind = value; }
        public static DependencyProperty SelectIconProperty =
            DependencyProperty.Register("SelectIcon", typeof(PackIconKind), typeof(CalibreBookForm),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                CalibreBookForm target = (CalibreBookForm)obj;
                target.SelectIcon = (PackIconKind)args.NewValue;
            })
        );

        public string CancelText { get; set; } = "Selecionar";
        public static DependencyProperty CancelTextProperty =
            DependencyProperty.Register("CancelText", typeof(string), typeof(CalibreBookForm),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                CalibreBookForm target = (CalibreBookForm)obj;
                target.CancelText = (string)args.NewValue;
            })
        );

        public Visibility CancelVisibility { get; set; } = Visibility.Collapsed;
        public static DependencyProperty CancelVisibilityProperty =
            DependencyProperty.Register("CancelVisibility", typeof(Visibility), typeof(CalibreBookForm),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                CalibreBookForm target = (CalibreBookForm)obj;
                target.CancelVisibility = (Visibility)args.NewValue;
            })
        );

        public PackIconKind CancelIcon { get => this.IconCancel.Kind; set => this.IconCancel.Kind = value; }
        public static DependencyProperty CancelIconProperty =
            DependencyProperty.Register("CancelIcon", typeof(PackIconKind), typeof(CalibreBookForm),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                CalibreBookForm target = (CalibreBookForm)obj;
                target.CancelIcon = (PackIconKind)args.NewValue;
            })
        );

        public bool IsFindOnTags { get => FindOnTags.IsChecked ?? false; }

        public CalibreBookForm()
        {
            InitializeComponent();
        }

        private void AutoSaveDatabaseData(object sender, EventArgs e)
        {
            //this.InputBindings.Count;
            if (DataContext is CalibreDB)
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
    }
}
