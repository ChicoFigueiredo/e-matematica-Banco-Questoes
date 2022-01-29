using BancoQuestoesDBModels.Classes;
using BancoQuestoesDBModels.Models.BancoQuestoes;
using BancoQuestoesDBModels.Models.Calibre;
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

namespace BancoQuestoesWPFControls.Controls.CalibreBooksControls
{
    /// <summary>
    /// Lógica interna para CalibreBooksWindow.xaml
    /// </summary>
    public partial class CalibreBooksWindow : Window
    {
        dbBancoQuestoes db = DBModels.CreateBancoQuestoesContext();
        CalibreDB CalibreLibrary;

        public CalibreBooksWindow(CalibreDB calibre=null)
        {
            InitializeComponent();
            if (calibre != null)
                CalibreLibrary = calibre;
            else
                CalibreLibrary = db.CalibreDB.FirstOrDefault();

            dbCalibre CalibreConn = DBModels.CreatedbCalibreContext(CalibreLibrary.FullPath);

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
