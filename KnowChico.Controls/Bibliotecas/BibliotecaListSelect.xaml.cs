using KnowChico.DB.Classes;
using KnowChico.DB.BancoQuestoes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Collections.ObjectModel;
using KnowChico.DB.BancoQuestoesAdmin;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using BancoQuestoesWPFControls.Controls.PublicationsControls;

namespace KnowChico.Controls.Bibliotecas
{
    /// <summary>
    /// Interação lógica para PublicationsMainWindow.xam
    /// </summary>
    public partial class BibliotecaListSelect : UserControl
    {
        #region DB
        public dbBancoQuestoes db { get; set; } = GlobalVariables.serviceProvider?.GetService<dbBancoQuestoes>();
        #endregion

        private ObservableCollection<Publication> ListFull;
        public event EventHandler CallClose;

        public BibliotecaListSelect()
        {
            InitializeComponent();
        }

        private void ListFull_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
        }

        private void gridPublication_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
        }

        private void gridPublication_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        private async void SearchBox_OnWriteEvent(object sender, EventArgs e)
        {
        }

        private void SearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (SearchBox.Text != "")
                ClearSearchBox.Visibility = Visibility.Visible;
            else
                ClearSearchBox.Visibility = Visibility.Collapsed;
        }

        private void ClearSearchBox_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            ClearSearchBox.Visibility = Visibility.Collapsed;
            SearchBox_OnWriteEvent(sender, e);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            SearchBox_OnWriteEvent(sender, e);
        }

        private void SaveChanges()
        {
        }

        private void PublicationForm_CallSaveChanges(object sender, EventArgs e)
        {
        }

        private void PublicationForm_CallAddNew(object sender, EventArgs e)
        {
        }

        private void PublicationForm_CallDelete(object sender, EventArgs e)
        {
        }

        private void PublicationForm_CallCancelar(object sender, EventArgs e)
        {
            CallClose?.Invoke(sender, e);
        }

        private void CalibreBookForm_CallCancel(object sender, EventArgs e)
        {

        }

        public event EventHandler CallSelect;

        private void PublicationForm_CallSelect(object sender, EventArgs e)
        {
            CallSelect?.Invoke(sender, e);
        }

        private void CalibreBookForm_CallSelect(object sender, EventArgs e)
        {

        }

        private void gridPublication_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
        }

        private void CalibreFromDetail_OnTagSearchChanged(object sender, EventArgs e)
        {
        }

        public void AddNewPublication(Publication pub)
        {
        }

        private void gridPublication_PreviewKeyDown(object sender, KeyEventArgs e)
        {
        }

        public Publication Next()
        {
            return null;
        }
        public Publication Previous()
        {
            return null;
        }
    }
}
