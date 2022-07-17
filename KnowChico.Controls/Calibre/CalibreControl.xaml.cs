using KnowChico.DB.Classes;
using KnowChico.DB.BancoQuestoes;
using KnowChico.DB.BancoQuestoesAdmin;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using KnowChico.DB.BancoQuestoesAdmin;
using Microsoft.Extensions.DependencyInjection;
using KnowChico.Controls;

namespace BancoQuestoesWPFControls.Controls.CalibreControls
{
    /// <summary>
    /// Interação lógica para CalibreControl.xam
    /// </summary>
    public partial class CalibreControl : UserControl
    {

        private dbBancoQuestoes db { get; set; } = DBModels.CreateBancoQuestoesContext();
        private dbAdminConfigs dbAdminConfigs { get; set; } = GlobalVariables.serviceProvider?.GetService<dbAdminConfigs>();

        public static DependencyProperty CancelTextProperty =
            DependencyProperty.Register("db", typeof(dbBancoQuestoes), typeof(CalibreControl),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                CalibreControl target = (CalibreControl)obj;
                target.db = (dbBancoQuestoes)args.NewValue;
            })
        );

        private ObservableCollection<BibliotecasCalibre> ListFull;
        public event EventHandler CallClose;

        public CalibreControl()
        {
            InitializeComponent();
            ListFull = new ObservableCollection<BibliotecasCalibre>(dbAdminConfigs.BibliotecasCalibres.ToList<BibliotecasCalibre>());
            ListFull.CollectionChanged += ListFull_CollectionChanged;
            gridCalibreDB.ItemsSource = ListFull;
            if (ListFull.Count > 0)
                gridCalibreDB.SelectedItem = ListFull[0];
            else
            {
                CalibreDBForm_CallAddNew(null, null);
            }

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
                        ObservableCollection<BibliotecasCalibre> filteredList = (gridCalibreDB.ItemsSource as ObservableCollection<BibliotecasCalibre>);
                        foreach (BibliotecasCalibre lac in e.OldItems)
                        {
                            db.Remove(lac);
                            db.SaveChangesAsync().GetAwaiter().GetResult();
                            filteredList.Remove(lac);
                            ListFull.Remove(lac);
                        }
                    }
                }
            }
        }

        private void gridCalibreDB_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            gridCalibreDB.Columns[0].Width = gridCalibreDB.Columns[0].Width.Value + .001;
        }

        private void gridCalibreDB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SaveChanges();
            DataContext = gridCalibreDB.SelectedItem;
        }

        private void SearchBox_OnWriteEvent(object sender, EventArgs e)
        {
            string query = SearchBox.Text.Trim().ToUpper();
            BibliotecasCalibre currentItem = (BibliotecasCalibre)gridCalibreDB.SelectedItem;
            if (query != "")
            {
                ObservableCollection<BibliotecasCalibre> filteredList = new ObservableCollection<BibliotecasCalibre>(ListFull.Where(w => w.CalibeName.ToUpper().Contains(query) || w.Path.ToUpper().Contains(query)));
                gridCalibreDB.ItemsSource = filteredList;
                if (filteredList.Contains(currentItem))
                    gridCalibreDB.ScrollIntoView(currentItem);
            }
            else
            {
                gridCalibreDB.ItemsSource = ListFull;
                gridCalibreDB.ScrollIntoView(currentItem);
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
            if (DataContext is BibliotecasCalibre)
            {
                if (db.ChangeTracker.HasChanges())
                    db.SaveChangesAsync().GetAwaiter().GetResult();
            }
            else
            {
                //BibliotecasCalibre newRow = (BibliotecasCalibre)gridCalibreDB.SelectedItem;
                //dbLatexMetadata.Entry<BibliotecasCalibre>(newRow).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                //dbLatexMetadata.SaveChangesAsync().GetAwaiter().GetResult();
            }
        }

        private void CalibreDBForm_CallSaveChanges(object sender, EventArgs e)
        {
            SaveChanges();
        }

        private void CalibreDBForm_CallAddNew(object sender, EventArgs e)
        {
            BibliotecasCalibre newLAC = new BibliotecasCalibre()
            {
            };
            newLAC = db.Add<BibliotecasCalibre>(newLAC).Entity;
            DataContext = newLAC;
            ListFull.Add(newLAC);
            gridCalibreDB.ItemsSource = ListFull;
            ObservableCollection<BibliotecasCalibre> filteredList = (gridCalibreDB.ItemsSource as ObservableCollection<BibliotecasCalibre>);
            if (filteredList != ListFull)
                (gridCalibreDB.ItemsSource as ObservableCollection<BibliotecasCalibre>).Add(newLAC);
            gridCalibreDB.SelectedItem = newLAC;
            gridCalibreDB.ScrollIntoView(gridCalibreDB.SelectedItem);
        }

        private void CalibreDBForm_CallDelete(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja realmente deletar esse registro? Essa ação é irreversível!", "Atenção para deleção de registro", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes)
            {
                BibliotecasCalibre deleteRow = (BibliotecasCalibre)DataContext;
                try
                {
                    dbAdminConfigs.BibliotecasCalibres.Remove(deleteRow);
                    db.SaveChangesAsync().GetAwaiter().GetResult();
                    ObservableCollection<BibliotecasCalibre> filteredList = (gridCalibreDB.ItemsSource as ObservableCollection<BibliotecasCalibre>);
                    int index = filteredList.IndexOf(deleteRow);
                    ListFull.Remove(deleteRow);
                    filteredList.Remove(deleteRow);
                    if (index > filteredList.Count)
                        gridCalibreDB.SelectedIndex = filteredList.Count - 1;
                    else
                        gridCalibreDB.SelectedIndex = index - 1;
                }
                catch (Exception ex)
                {

                }
                finally
                {
                }
            }
        }

        private void CalibreDBForm_CallCancelar(object sender, EventArgs e)
        {
            CallClose?.Invoke(sender, e);
        }
    }
}
