using BancoQuestoesDBModels.Classes;
using BancoQuestoesDBModels.Models.BancoQuestoesAdmin;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BancoQuestoesWPFControls.Controls.LatexAutoCompleteControls
{
    /// <summary>
    /// Interação lógica para LatexAutoCompleteOptions.xam
    /// </summary>
    public partial class LatexAutoCompleteControl : UserControl
    {
        private dbBancoQuestoesAdmin dbAdm { get; set; } = DBModels.CreateBancoQuestoesAdminContext();
        public static DependencyProperty CancelTextProperty =
            DependencyProperty.Register("dbAdm", typeof(dbBancoQuestoesAdmin), typeof(LatexAutoCompleteControl),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                LatexAutoCompleteControl target = (LatexAutoCompleteControl)obj;
                target.dbAdm = (dbBancoQuestoesAdmin)args.NewValue;
            })
        );

        private ObservableCollection<LatexAutoComplete> ListFull;
        public event EventHandler CallClose;

        public LatexAutoCompleteControl()
        {
            InitializeComponent();
            ListFull = new ObservableCollection<LatexAutoComplete>(dbAdm.LatexAutoComplete.ToList<LatexAutoComplete>());
            ListFull.CollectionChanged += ListFull_CollectionChanged;
            gridLatexAutoComplete.ItemsSource = ListFull;
            if (ListFull.Count > 0)
                gridLatexAutoComplete.SelectedItem = ListFull[0];
        }

        private void ListFull_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                MessageBox.Show("add");
            }
            if (e.OldItems != null)
            {
                if(e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Remove)
                {
                    if (MessageBox.Show("Deseja realmente deletar esse registro? Essa ação é irreversível!", "Atenção para deleção de registro", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes)
                    {
                        ObservableCollection<LatexAutoComplete> filteredList = (gridLatexAutoComplete.ItemsSource as ObservableCollection<LatexAutoComplete>);
                        foreach (LatexAutoComplete lac in e.OldItems)
                        {
                            dbAdm.Remove(lac);
                            dbAdm.SaveChangesAsync().GetAwaiter().GetResult();
                            filteredList.Remove(lac);
                            ListFull.Remove(lac);
                        }
                    }
                }
            }
        }

        private void gridLatexAutoComplete_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            gridLatexAutoComplete.Columns[0].Width = gridLatexAutoComplete.Columns[0].Width.Value + .001;
        }

        private void gridLatexAutoComplete_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SaveChanges();
            DataContext = gridLatexAutoComplete.SelectedItem;
        }

        private void SearchBox_OnWriteEvent(object sender, EventArgs e)
        {
            string query = SearchBox.Text.Trim().ToUpper();
            LatexAutoComplete currentItem = (LatexAutoComplete)gridLatexAutoComplete.SelectedItem;
            if (query != "")
            {
                ObservableCollection<LatexAutoComplete> filteredList = new ObservableCollection<LatexAutoComplete>(ListFull.Where(w => w.Content.ToUpper().Contains(query) || w.Description.ToUpper().Contains(query)).ToList<LatexAutoComplete>());
                gridLatexAutoComplete.ItemsSource = filteredList;
                if (filteredList.Contains(currentItem))
                    gridLatexAutoComplete.ScrollIntoView(currentItem);
            }
            else
            {
                gridLatexAutoComplete.ItemsSource = ListFull;
                gridLatexAutoComplete.ScrollIntoView(currentItem);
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
            if (DataContext is LatexAutoComplete)
            {
                if (dbAdm.ChangeTracker.HasChanges())
                    dbAdm.SaveChangesAsync().GetAwaiter().GetResult();
            } else
            {
                //LatexAutoComplete newRow = (LatexAutoComplete)gridLatexAutoComplete.SelectedItem;
                //dbAdm.Entry<LatexAutoComplete>(newRow).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                //dbAdm.SaveChangesAsync().GetAwaiter().GetResult();
            }
        }

        private void LatexAutoCompleteForm_CallSaveChanges(object sender, EventArgs e)
        {
            SaveChanges();
        }

        private void LatexAutoCompleteForm_CallAddNew(object sender, EventArgs e)
        {
            LatexAutoComplete newLAC = new LatexAutoComplete() {
                AutoComplete = "",
                Content = "",
                Description = "",
                PrimaryPriority = 0,
                Text = ""
            };
            newLAC = dbAdm.Add<LatexAutoComplete>(newLAC).Entity;
            DataContext = newLAC;
            ListFull.Add(newLAC);
            //gridLatexAutoComplete.ItemsSource = ListFull;
            ObservableCollection<LatexAutoComplete> filteredList = (gridLatexAutoComplete.ItemsSource as ObservableCollection<LatexAutoComplete>);
            if (filteredList != ListFull)
                (gridLatexAutoComplete.ItemsSource as ObservableCollection<LatexAutoComplete>).Add(newLAC);
            gridLatexAutoComplete.SelectedItem = newLAC;
            gridLatexAutoComplete.ScrollIntoView(gridLatexAutoComplete.SelectedItem);
        }

        private void LatexAutoCompleteForm_CallDelete(object sender, EventArgs e)
        {
            if(MessageBox.Show("Deseja realmente deletar esse registro? Essa ação é irreversível!","Atenção para deleção de registro",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No) == MessageBoxResult.Yes)
            {
                LatexAutoComplete deleteRow = (LatexAutoComplete)DataContext;
                try
                {
                    dbAdm.LatexAutoComplete.Remove(deleteRow);
                    dbAdm.SaveChangesAsync().GetAwaiter().GetResult();
                    ObservableCollection<LatexAutoComplete> filteredList = (gridLatexAutoComplete.ItemsSource as ObservableCollection<LatexAutoComplete>);
                    int index = filteredList.IndexOf(deleteRow);
                    ListFull.Remove(deleteRow);
                    filteredList.Remove(deleteRow);
                    if (index > filteredList.Count)
                        gridLatexAutoComplete.SelectedIndex = filteredList.Count - 1;
                    else
                        gridLatexAutoComplete.SelectedIndex = index - 1;
                }
                catch (Exception ex)
                {

                }
                finally
                {
                }
            }
        }

        private void LatexAutoCompleteForm_CallCancelar(object sender, EventArgs e)
        {
            CallClose?.Invoke(sender, e);
        }
    }
}
