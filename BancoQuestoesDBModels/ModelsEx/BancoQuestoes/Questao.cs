using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoes
{
    public enum TiposQuestoes
    {
        Capitulo = -10,
        Seção = -9,
        Grupo_de_Questões = -1,
        Discursiva = 1 ,
        Com_5_Alternativas = 2,
        Classifique_em_Verdadeiro_Falso = 3,
        Resolva_itens_relacionados = 4,
        Padrão_CESPE = 5,
        Múltiplas_Questões_Certas = 6,
        Somatório_de_Itens_Certos = 7,
    }

    public partial class Questao
    {
        private List<Questao_Itens> _Questao_Itens_Trash = new();

        [NotMapped]
        public virtual ICollection<Questao> Filhos { get => InverseIdQuestao_PaiNavigation; }
        
        [NotMapped]
        public virtual Questao Pai { get => IdQuestao_PaiNavigation; }

        [NotMapped]
        public ObservableCollection<Questao_Itens> Itens => new ObservableCollection<Questao_Itens>(this.Questao_Itens);


        [NotMapped]
        public ObservableCollection<Questao> FilhosWatch => new ObservableCollection<Questao>(this.InverseIdQuestao_PaiNavigation);

        private int _Quantidade_Itens = 0;
        [NotMapped]
        public int Quantidade_Itens { get => _Quantidade_Itens; set => _Quantidade_Itens = value; }

        [NotMapped]
        public TiposQuestoes Tipo_Questao { 
            get => (TiposQuestoes)TipoQuestao;
            set { 
                TipoQuestao = (short)value;
                switch ((TiposQuestoes)TipoQuestao)
                {
                    case TiposQuestoes.Discursiva: _Quantidade_Itens = 0; break;

                    case TiposQuestoes.Com_5_Alternativas: _Quantidade_Itens = 5; break;

                    case TiposQuestoes.Classifique_em_Verdadeiro_Falso: _Quantidade_Itens = 0; break;
                }
            }
        }



        public List<Questao> AllFilhos(bool meInclude = true, bool retroagir = false)
        {
            if (this.Nivel > 0 && retroagir)
            {
                return this.Pai?.AllFilhos();
            }
            else
            {
                List<Questao> _resumo = new();
                if (meInclude) 
                    _resumo.Add(this);
                this.Filhos.ToList().ForEach(e => {
                    _resumo.AddRange(e.AllFilhos(true, false));
                });
                return _resumo;
            }
        }
       
    }
}
