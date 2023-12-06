using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace KnowChico.App.Commands
{
    public static class KnowChicoCommands
    {
        public static readonly RoutedUICommand ImportCalibrePublication =
            new RoutedUICommand("Importar Livro &Calibre", "ImportCalibrePublication", typeof(KnowChicoCommands), new InputGestureCollection() { new KeyGesture(Key.F7) });

        public static readonly RoutedUICommand AddBiblioteca =
            new RoutedUICommand("Criar/Importar &Biblioteca", "ImportBiblioteca", typeof(KnowChicoCommands), new InputGestureCollection() { new KeyGesture(Key.F6) });

        public static readonly RoutedUICommand GetOCR =
            new RoutedUICommand("Capturar OCR", "GetOCR", typeof(KnowChicoCommands), new InputGestureCollection() { new KeyGesture(Key.F9) });

        public static readonly RoutedUICommand GeraBibliografiaLaTex =
            new RoutedUICommand("Gerar Bibliografia Latex", "GenerateBiBitex", typeof(KnowChicoCommands), new InputGestureCollection() { new KeyGesture(Key.F10) });

        public static readonly RoutedUICommand CopiarBibliografiaLaTex =
            new RoutedUICommand("Copiar Bibliografia Latex do Livro", "GenerateBiBitex", typeof(KnowChicoCommands), new InputGestureCollection() { new KeyGesture(Key.F11) });
    }
}
