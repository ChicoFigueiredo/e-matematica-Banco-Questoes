using KnowChico.DB.Classes;
using KnowChico.DB.BancoQuestoes;
using KnowChico.DB.Calibre;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using KnowChico.DB.BancoQuestoesAdmin;
using KnowChico.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace BancoQuestoesWPFControls.Controls.CalibreBooksControls
{
    /// <summary>
    /// Lógica interna para CalibreBooksWindow.xaml
    /// </summary>
    public partial class CalibreBooksWindow : Window
    {
        dbAdminConfigs db = GlobalVariables.serviceProvider.GetService<dbAdminConfigs>(); //new("configs.db"); //DBModels.CreateBancoQuestoesContext();
        BibliotecasCalibre CalibreLibrary;

        public CalibreBooksWindow(BibliotecasCalibre calibre =null)
        {
            InitializeComponent();
            if (calibre != null)
                CalibreLibrary = calibre;
            else
                CalibreLibrary = db.BibliotecasCalibres.FirstOrDefault();

            dbCalibre CalibreConn = new(CalibreLibrary.FullPath); //DBModels.CreatedbCalibreContext(CalibreLibrary.FullPath);

            CalibreBooks.dbCalibreConn = CalibreConn;
        }

        private books _bookSelecionado = null;

        public books SelecionarBook()
        {
            this.ShowDialog();
            return _bookSelecionado;
        }

        private void CalibreBooks_CallSelect(object sender, EventArgs e)
        {
            _bookSelecionado = this.CalibreBooks.BookSelected;
            this.Close();
        }

        private void CalibreBooks_CallClose(object sender, EventArgs e)
        {
            _bookSelecionado = null;
            this.Close();
        }
    }
}
