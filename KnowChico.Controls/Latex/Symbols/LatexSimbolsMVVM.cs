using KnowChico.DB.LatexSimbols;
using System.Collections.ObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using KnowChico.Controls;

namespace BancoQuestoesWPFControls.Controls.LatexSimbols
{
    public class LatexSimbolsMVVM
    {
        dbLatexMetadata db = GlobalVariables.serviceProvider.GetService<dbLatexMetadata>();
        
        List<LatexSimbol> ListSimbols;
        public ObservableCollection <LatexSimbol> Simbols { get; set; }

        //public LatexSimbolGroup GrupoSelecionado { get; set; }
        public List<LatexSimbolGroup> Grupos { get; set; }
        public int GrupoSelecionadoIndex { get; set; } = 0;

        public LatexSimbolsMVVM()
        {
            //ListSimbols = dbConf.LatexSimbols.Where(w => w.IdSimbolGroup == 1).OrderBy(o => o.IdSimbolGroup).ThenBy(o => o.IdSimbol).ToList<LatexSimbol>();
            Grupos = db.LatexSimbolGroups.OrderBy(o => o.Order).ToList();
            ChangeSimbols(GrupoSelecionadoIndex);
        }

        public void ChangeSimbols(int SimbolGroup)
        {
            ListSimbols = db.LatexSimbols.Where(w => w.SimbolGroupId == SimbolGroup).OrderBy(o => o.SimbolGroupId).ThenBy(o => o.IdSimbol).ToList<LatexSimbol>();
            Simbols = new(ListSimbols);
        }
    }
}
