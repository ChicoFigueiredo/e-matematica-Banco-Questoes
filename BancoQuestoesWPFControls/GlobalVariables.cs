using BancoQuestoesWPFControls.Controls;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoQuestoesWPFControls
{
    public static class GlobalVariables
    {
        public static ServiceProvider serviceProvider { get; set; }
        public static TextEditorEx LatexEditorAtual { get; set; }
    }
}
