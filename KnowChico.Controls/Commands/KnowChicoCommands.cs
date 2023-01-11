using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace KnowChico.Controls.Commands
{
    public static class KnowChicoControlsCommands
    {

        public static readonly RoutedUICommand GetOCR =
            new RoutedUICommand("Capturar OCR", "GetOCR", typeof(KnowChicoControlsCommands), new InputGestureCollection() { new KeyGesture(Key.F9) });

        public static readonly RoutedUICommand SaveQuestion =
            new RoutedUICommand("Save Question", "SaveQuestion", typeof(KnowChicoControlsCommands), new InputGestureCollection() { new KeyGesture(Key.S,ModifierKeys.Control) });


    }
}
