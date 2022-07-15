using BancoQuestoesDBModels.Model.LatexSimbols;
using System.Collections.ObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace BancoQuestoesWPFControls.Controls.LatexSimbols
{
    public class LatexSimbolsMVVM
    {
        dbLatexMetadata db = new("./Assets/LatexSimbolsMetadata.db");
        
        List<LatexSimbol> ListSimbols;
        public ObservableCollection <LatexSimbol> Simbols { get; set; }

        //public LatexSimbolGroup GrupoSelecionado { get; set; }
        public List<LatexSimbolGroup> Grupos { get; set; }
        public int GrupoSelecionadoIndex { get; set; }

        public LatexSimbolsMVVM()
        {
            //ListSimbols = db.LatexSimbols.Where(w => w.IdSimbolGroup == 1).OrderBy(o => o.IdSimbolGroup).ThenBy(o => o.IdSimbol).ToList<LatexSimbol>();
            Grupos = db.LatexSimbolGroups.OrderBy(o => o.Order).ToList();
            GrupoSelecionadoIndex = Grupos.FindIndex(f => f.Order == 1);
            ChangeSimbols(GrupoSelecionadoIndex);
        }

        public void ChangeSimbols(int SimbolGroup)
        {
            ListSimbols = db.LatexSimbols.Where(w => w.IdSimbolGroup == SimbolGroup).OrderBy(o => o.IdSimbolGroup).ThenBy(o => o.IdSimbol).ToList<LatexSimbol>();
            Simbols = new(ListSimbols);
        }
    }
}
