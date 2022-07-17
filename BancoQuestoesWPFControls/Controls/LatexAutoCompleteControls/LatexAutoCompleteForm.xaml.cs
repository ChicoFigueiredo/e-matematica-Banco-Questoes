using KnowChico.DB.BancoQuestoesAdmin;
using KnowChico.DB.LatexSimbols;
using MaterialDesignThemes.Wpf;
using System;
using System.Windows;
using System.Windows.Controls;

namespace BancoQuestoesWPFControls.Controls.LatexAutoCompleteControls
{
    /// <summary>
    /// Interação lógica para LatexAutoCompleteForm.xam
    /// </summary>
    public partial class LatexAutoCompleteForm : UserControl
    {
        public event EventHandler CallSaveChanges;
        public event EventHandler CallAddNew;
        public event EventHandler CallDelete;
        public event EventHandler CallCancel;

        public string CancelText { get; set; } = "Cancel";
        public static DependencyProperty CancelTextProperty =
            DependencyProperty.Register("CancelText", typeof(string), typeof(LatexAutoCompleteForm),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                LatexAutoCompleteForm target = (LatexAutoCompleteForm)obj;
                target.CancelText = (string)args.NewValue;
            })
        );

        public Visibility CancelVisibility { get; set; } = Visibility.Collapsed;
        public static DependencyProperty CancelVisibilityProperty =
            DependencyProperty.Register("CancelVisibility", typeof(Visibility), typeof(LatexAutoCompleteForm),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                LatexAutoCompleteForm target = (LatexAutoCompleteForm)obj;
                target.CancelVisibility = (Visibility)args.NewValue;
            })
        );

        public PackIconKind CancelIcon { get => this.IconCancel.Kind; set => this.IconCancel.Kind = value; }
        public static DependencyProperty CancelIconProperty =
            DependencyProperty.Register("CancelIcon", typeof(PackIconKind), typeof(LatexAutoCompleteForm),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                LatexAutoCompleteForm target = (LatexAutoCompleteForm)obj;
                target.CancelIcon = (PackIconKind)args.NewValue;
            })
        );
        public LatexAutoCompleteForm()
        {
            InitializeComponent();
        }

        private void AutoSaveDatabaseData(object sender, EventArgs e)
        {
            //this.InputBindings.Count;
            if (DataContext is LatexAutoComplete)
            {
                (DataContext as LatexAutoComplete).AutoComplete = AutoComplete.Text;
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
    }
}
