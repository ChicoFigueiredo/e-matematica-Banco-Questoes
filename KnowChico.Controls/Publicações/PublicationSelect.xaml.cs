using KnowChico.DB.Classes;
using KnowChico.DB.BancoQuestoes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Collections.ObjectModel;
using KnowChico.DB.Calibre;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using KnowChico.Controls;

namespace KnowChico.Controls.Publicações
{
    /// <summary>
    /// Interação lógica para PublicationsMainWindow.xam
    /// </summary>
    public partial class PublicationSelect : UserControl
    {
        #region DB
        //public dbBancoQuestoes dbConf { get; set; } = DBModels.CreateBancoQuestoesContext();

        public dbBancoQuestoes dbQuestoes { get; set; } //= GlobalVariables.serviceProvider?.GetService<dbBancoQuestoes>();
        #endregion

        private ObservableCollection<Publication> ListFull;
        public event EventHandler CallClose;

        private PublicationSelectMVVM DataChildren = new();

        public PublicationSelect()
        {
            InitializeComponent();
        }

        private void ListFull_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
            }
            if (e.OldItems != null)
            {
                if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Remove)
                {
                    ObservableCollection<Publication> filteredList = (gridPublication.ItemsSource as ObservableCollection<Publication>);
                    int index = gridPublication.SelectedIndex;
                    foreach (Publication lac in e.OldItems)
                    {
                        dbQuestoes.ChangeTracker.Clear();
                        dbQuestoes.Remove(lac);
                        dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();
                        filteredList.Remove(lac);
                        //ListFull.Remove(lac);
                    }
                    try
                    {
                        if (index > gridPublication.Items.Count)
                            gridPublication.SelectedItem = (gridPublication.ItemsSource as ObservableCollection<Publication>)[gridPublication.Items.Count - 1];
                        else
                            gridPublication.SelectedItem = (gridPublication.ItemsSource as ObservableCollection<Publication>)[index];
                    }
                    catch(Exception ex)
                    {

                    }
                    finally
                    {
                        gridPublication.Focus();
                    }
                }
            }
        }

        private void gridPublication_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            gridPublication.Columns[0].Width = gridPublication.Columns[0].Width.Value + .001;
        }

        public Publication Publicationelected { get => (gridPublication.SelectedItem is Publication) ? (Publication)gridPublication.SelectedItem : null; }

        private void gridPublication_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SaveChanges();
            DataContext = gridPublication.SelectedItem;
        }

        private async void SearchBox_OnWriteEvent(object sender, EventArgs e)
        {
            string query = SearchBox.Text.Trim().ToUpper();
            Publication currentItem = (Publication)gridPublication.SelectedItem;
            if (query != "")
            {
                ObservableCollection<Publication> filteredList;
                if (CalibreFromDetail.IsFindOnTags)
                {
                    filteredList =
                        new ObservableCollection<Publication>(ListFull.Where(w =>
                               w.AuthorSort.ToUpper().Contains(query)
                            || w.PublicationName.ToUpper().Contains(query)
                            || w.AuthorSort.ToUpper().Contains(query)
                            )
                        );
                }
                else
                {
                    filteredList =
                        new ObservableCollection<Publication>(ListFull.Where(w =>
                               w.AuthorSort.ToUpper().Contains(query)
                            || w.PublicationName.ToUpper().Contains(query)
                            )
                        );
                }
                gridPublication.ItemsSource = filteredList;
                if (filteredList.Contains(currentItem))
                    gridPublication.ScrollIntoView(currentItem);
            }
            else
            {
                gridPublication.ItemsSource = ListFull;
                gridPublication.ScrollIntoView(currentItem);
            }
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
            if (DataContext is Publication)
            {
                if (dbQuestoes.ChangeTracker.HasChanges())
                    dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();

                if (((gridPublication.SelectedItem as Publication)?.FolderPath ?? "") == "")
                    MessageBox.Show("Pasta da publicação com erro");
            }
            else
            {
                //Publication newRow = (Publication)gridPublication.SelectedItem;
                //dbLatexMetadata.Entry<Publication>(newRow).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                //dbLatexMetadata.SaveChangesAsync().GetAwaiter().GetResult();
            }
        }

        private void PublicationForm_CallSaveChanges(object sender, EventArgs e)
        {
            SaveChanges();
        }

        private void PublicationForm_CallAddNew(object sender, EventArgs e)
        {
            /*Publication newLAC = new Publication()
            {
            };
            newLAC = dbConf.Add<Publication>(newLAC).Entity;
            DataContext = newLAC;
            ListFull.Add(newLAC);
            gridPublication.ItemsSource = ListFull;
            ObservableCollection<Publication> filteredList = (gridPublication.ItemsSource as ObservableCollection<Publication>);
            if (filteredList != ListFull)
                (gridPublication.ItemsSource as ObservableCollection<Publication>).Add(newLAC);
            gridPublication.SelectedItem = newLAC;
            gridPublication.ScrollIntoView(gridPublication.SelectedItem);*/
        }

        private void PublicationForm_CallDelete(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja realmente deletar esse registro? Essa ação é irreversível!", "Atenção para deleção de registro", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes)
            {
                Publication deleteRow = (Publication)DataContext;
                ListFull.Remove(deleteRow);
                /*
                try
                {
                    dbConf.Publication.Remove(deleteRow);
                    dbConf.SaveChangesAsync().GetAwaiter().GetResult();
                    ObservableCollection<Publication> filteredList = (gridPublication.ItemsSource as ObservableCollection<Publication>);
                    int index = 0;
                    if (filteredList != ListFull)
                    {
                        index = filteredList.IndexOf(deleteRow);
                        filteredList.Remove(deleteRow);
                    }
                    ListFull.Remove(deleteRow);
                    if (index > filteredList.Count)
                        gridPublication.SelectedIndex = filteredList.Count - 1;
                    else
                        gridPublication.SelectedIndex = index - 1;                    
                }
                catch (Exception ex)
                {

                }
                finally
                {
                }*/
            }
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
            PublicationForm_CallSelect(sender, e);
            if (true)
            {
                PublicationWindow ed = new PublicationWindow(dbQuestoes, this);
                ed.ShowDialog();
            }
            e.Handled = true;
        }

        private void CalibreFromDetail_OnTagSearchChanged(object sender, EventArgs e)
        {
            SearchBox_OnWriteEvent(sender, e);
        }

        public void AddNewPublication(Publication pub)
        {
            ListFull.Add(pub);
            ObservableCollection<Publication> ListFiltered = (gridPublication.ItemsSource as ObservableCollection<Publication>);
            
            if (ListFiltered != ListFull )
                ListFiltered.Add(pub);

            gridPublication.SelectedItem = pub;
        }

        private void gridPublication_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Delete)
            {
                e.Handled = true;
                PublicationForm_CallDelete(sender, e);
            }
        }

        public Publication Next()
        {
            if (gridPublication.SelectedIndex + 1 < gridPublication.Items.Count)
                if (gridPublication.Items[gridPublication.SelectedIndex + 1] is Publication)
                    gridPublication.SelectedItem = gridPublication.Items[gridPublication.SelectedIndex + 1];

            return gridPublication.SelectedItem as Publication;
        }
        public Publication Previous()
        {
            if (gridPublication.SelectedIndex > 0)
                gridPublication.SelectedItem = gridPublication.Items[gridPublication.SelectedIndex - 1];
            return gridPublication.SelectedItem as Publication;
        }

        private void PublicationSelectControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is dbBancoQuestoes)
            {
                dbQuestoes = e.NewValue as dbBancoQuestoes;
                DataChildren.PublicationList?.Clear();
                
                RefreshGrid();
                //ListFull.CollectionChanged += ListFull_CollectionChanged;
                //gridPublication.ItemsSource = ListFull;
                //if (ListFull.Count > 0)
                //    gridPublication.SelectedItem = ListFull[0];
                //else
                //{
                //    PublicationForm_CallAddNew(null, null);
                //}

                //Task.Run(new Action(() => { ListFull.ToList().ForEach(e => { var z = e.authors_string_list + e.publishers_string_list + e.tags_string_list; }); })).GetAwaiter().GetResult();

            }

        }

        public void RefreshGrid()
        {
            DataChildren.PublicationList = new ObservableCollection<Publication>(
                    dbQuestoes.Publication
                      .Include(p => p.PublicationAuthor).ThenInclude(pa => pa.idAuthorNavigation)
                      .Include(p => p.PublicationPublisher).ThenInclude(pp => pp.idPublisherNavigation)
                      .Include(p => p.PublicationTag).ThenInclude(pt => pt.idTagNavigation)
                      .Include(p => p.PublicationFormats).ThenInclude(pf => pf.FormatNavigation)
                      .OrderByDescending(o => o.LastModified)
                      .ToList<Publication>()
                );
            gridPublication.DataContext = DataChildren;
            gridPublication.ItemsSource = DataChildren.PublicationList;
            gridPublication.UpdateLayout();
        }

        private void gridPublication_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            //if (e.NewValue is PublicationSelectMVVM)
            //{
            //    PublicationSelectMVVM publicationSelectMVVM = e.NewValue as PublicationSelectMVVM;
            //    gridPublication.ItemsSource = publicationSelectMVVM.PublicationList;
            //}
        }
    }
}
