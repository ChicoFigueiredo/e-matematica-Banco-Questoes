using KnowChico.Controls.Latex;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KnowChico.Controls
{
    public static class GlobalVariables
    {
        public static ServiceProvider serviceProvider { get; set; }
        public static TextEditorEx LatexEditorAtual { get; set; }
        public static Fluent.RibbonTabItem TabEdicaoAtual { get; set; }
        public static Fluent.RibbonTabItem TabSimbolosAtual { get; set; }
    }
}
