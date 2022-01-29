using BancoQuestoesDBModels.Models.BancoQuestoes;
using BancoQuestoesDBModels.Models.BancoQuestoesAdmin;
using MaterialDesignThemes.Wpf;
using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;


namespace BancoQuestoesWPFControls.Controls.CalibreControls
{
    /// <summary>
    /// Interação lógica para CalibreForm.xam
    /// </summary>
    public partial class CalibreForm : UserControl
    {
        public event EventHandler CallSaveChanges;
        public event EventHandler CallAddNew;
        public event EventHandler CallDelete;
        public event EventHandler CallCancel;

        public string CancelText { get; set; } = "Cancel";
        public static DependencyProperty CancelTextProperty =
            DependencyProperty.Register("CancelText", typeof(string), typeof(CalibreForm),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                CalibreForm target = (CalibreForm)obj;
                target.CancelText = (string)args.NewValue;
            })
        );

        public Visibility CancelVisibility { get; set; } = Visibility.Collapsed;
        public static DependencyProperty CancelVisibilityProperty =
            DependencyProperty.Register("CancelVisibility", typeof(Visibility), typeof(CalibreForm),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                CalibreForm target = (CalibreForm)obj;
                target.CancelVisibility = (Visibility)args.NewValue;
            })
        );

        public PackIconKind CancelIcon { get => this.IconCancel.Kind; set => this.IconCancel.Kind = value; }
        public static DependencyProperty CancelIconProperty =
            DependencyProperty.Register("CancelIcon", typeof(PackIconKind), typeof(CalibreForm),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                CalibreForm target = (CalibreForm)obj;
                target.CancelIcon = (PackIconKind)args.NewValue;
            })
        );
        public CalibreForm()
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

        private void btnFindFolder_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog fd = new OpenFileDialog();
            fd.Filter = "Arquivo Metadata do Calibre|metadata.db";
            fd.InitialDirectory = this.txtFolder?.Text ?? "";
            if (fd.ShowDialog() == true)
            {
                FileInfo fi = new FileInfo(fd.FileName);
                if (fi.Length>0 && fi.Name.ToLower() == "metadata.db")
                {
                    this.txtFolder.Text = fi.DirectoryName;
                    (DataContext as CalibreDB).Path = fi.DirectoryName;
                    CallSaveChanges?.Invoke(sender, e);
                }
                else
                {
                    MessageBox.Show("O arquivo/Pasta do calibre escolhido não é compatível");
                }
                
            }
        }
    }
}
