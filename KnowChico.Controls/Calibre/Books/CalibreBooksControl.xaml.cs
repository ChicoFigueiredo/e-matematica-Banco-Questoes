using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Collections.ObjectModel;
using KnowChico.DB.Calibre;
using KnowChico.DB.Classes;
using System.Data.Entity;

namespace BancoQuestoesWPFControls.Controls.CalibreBooksControls
{
    /// <summary>
    /// Interação lógica para CalibreBooksControl.xam
    /// </summary>
    public partial class CalibreBooksControl : UserControl
    {
        public dbCalibre dbCalibreConn { get; set; } = DBModels.CreatedbCalibreContext();
        public static DependencyProperty CancelTextProperty =
            DependencyProperty.Register("db", typeof(dbCalibre), typeof(CalibreBooksControl),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                CalibreBooksControl target = (CalibreBooksControl)obj;
                target.dbCalibreConn = (dbCalibre)args.NewValue;
            })
        );

        private ObservableCollection<books> ListFull;
        public event EventHandler CallClose;

        public CalibreBooksControl()
        {
            InitializeComponent();
            var listbooks = dbCalibreConn.books.ToList<books>();
            ListFull = new ObservableCollection<books>(listbooks);
            ListFull.CollectionChanged += ListFull_CollectionChanged;
            gridbooks.ItemsSource = ListFull;
            if (ListFull.Count > 0)
                gridbooks.SelectedItem = ListFull[0];
            else
            {
                booksForm_CallAddNew(null, null);
            }

            //Task.Run(new Action(() => { ListFull.ToList().ForEach(e => { var z = e.authors_string_list + e.publishers_string_list + e.tags_string_list; }); })).GetAwaiter().GetResult();
            
        }

        private void ListFull_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                MessageBox.Show("add");
            }
            if (e.OldItems != null)
            {
                if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Remove)
                {
                    if (MessageBox.Show("Deseja realmente deletar esse registro? Essa ação é irreversível!", "Atenção para deleção de registro", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes)
                    {
                        ObservableCollection<books> filteredList = (gridbooks.ItemsSource as ObservableCollection<books>);
                        foreach (books lac in e.OldItems)
                        {
                            dbCalibreConn.Remove(lac);
                            dbCalibreConn.SaveChangesAsync().GetAwaiter().GetResult();
                            filteredList.Remove(lac);
                            ListFull.Remove(lac);
                        }
                    }
                }
            }
        }

        private void gridbooks_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            gridbooks.Columns[0].Width = gridbooks.Columns[0].Width.Value + .001;
        }

        public books BookSelected { get => (gridbooks.SelectedItem is books)?(books)gridbooks.SelectedItem: null; }

        private void gridbooks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SaveChanges();
            DataContext = gridbooks.SelectedItem;
        }

        private async void SearchBox_OnWriteEvent(object sender, EventArgs e)
        {
            string query = SearchBox.Text.Trim().ToUpper();
            books currentItem = (books)gridbooks.SelectedItem;
            if (query != "")
            {
                ObservableCollection<books> filteredList;
                if (CalibreFromDetail.IsFindOnTags)
                {
                    filteredList =
                        new ObservableCollection<books>(ListFull.Where(w => 
                               w.author_sort.ToUpper().Contains(query)
                            || w.title.ToUpper().Contains(query)
                            || w.tags_string_list.ToUpper().Contains(query)
                            )
                        );
                }
                else
                {
                    filteredList =
                        new ObservableCollection<books>(ListFull.Where(w =>
                               w.author_sort.ToUpper().Contains(query)
                            || w.title.ToUpper().Contains(query)
                            )
                        );
                }
                gridbooks.ItemsSource = filteredList;
                if (filteredList.Contains(currentItem))
                    gridbooks.ScrollIntoView(currentItem);
            }
            else
            {
                gridbooks.ItemsSource = ListFull;
                gridbooks.ScrollIntoView(currentItem);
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
            if (DataContext is books)
            {
                if (dbCalibreConn.ChangeTracker.HasChanges())
                    dbCalibreConn.SaveChangesAsync().GetAwaiter().GetResult();
            }
            else
            {
                //books newRow = (books)gridbooks.SelectedItem;
                //dbLatexMetadata.Entry<books>(newRow).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                //dbLatexMetadata.SaveChangesAsync().GetAwaiter().GetResult();
            }
        }

        private void booksForm_CallSaveChanges(object sender, EventArgs e)
        {
            SaveChanges();
        }

        private void booksForm_CallAddNew(object sender, EventArgs e)
        {
            //books newLAC = new books()
            //{
            //};
            //newLAC = dbCalibreConn.Add<books>(newLAC).Entity;
            //DataContext = newLAC;
            //ListFull.Add(newLAC);
            //gridbooks.ItemsSource = ListFull;
            //ObservableCollection<books> filteredList = (gridbooks.ItemsSource as ObservableCollection<books>);
            //if (filteredList != ListFull)
            //    (gridbooks.ItemsSource as ObservableCollection<books>).Add(newLAC);
            //gridbooks.SelectedItem = newLAC;
            //gridbooks.ScrollIntoView(gridbooks.SelectedItem);
        }

        private void booksForm_CallDelete(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja realmente deletar esse registro? Essa ação é irreversível!", "Atenção para deleção de registro", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes)
            {
                books deleteRow = (books)DataContext;
                try
                {
                    dbCalibreConn.books.Remove(deleteRow);
                    dbCalibreConn.SaveChangesAsync().GetAwaiter().GetResult();
                    ObservableCollection<books> filteredList = (gridbooks.ItemsSource as ObservableCollection<books>);
                    int index = filteredList.IndexOf(deleteRow);
                    ListFull.Remove(deleteRow);
                    filteredList.Remove(deleteRow);
                    if (index > filteredList.Count)
                        gridbooks.SelectedIndex = filteredList.Count - 1;
                    else
                        gridbooks.SelectedIndex = index - 1;
                }
                catch (Exception ex)
                {

                }
                finally
                {
                }
            }
        }

        private void booksForm_CallCancelar(object sender, EventArgs e)
        {
            CallClose?.Invoke(sender, e);
        }

        private void CalibreBookForm_CallCancel(object sender, EventArgs e)
        {

        }

        public event EventHandler CallSelect;

        private void booksForm_CallSelect(object sender, EventArgs e)
        {
            CallSelect?.Invoke(sender, e);
        }

        private void CalibreBookForm_CallSelect(object sender, EventArgs e)
        {

        }

        private void gridbooks_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            booksForm_CallSelect(sender, e);
            e.Handled = true;
        }

        private void CalibreFromDetail_OnTagSearchChanged(object sender, EventArgs e)
        {
            SearchBox_OnWriteEvent(sender, e);
        }
    }
}
