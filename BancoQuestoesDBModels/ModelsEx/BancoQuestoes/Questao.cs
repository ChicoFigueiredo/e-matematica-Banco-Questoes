using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoes
{
    public enum TiposQuestoes
    {
        Discursiva = 1 ,
        Com_5_Alternativas = 2,
        Classifique_em_Verdadeiro_Falso = 3,
        Resolva_itens_relacionados = 4,
        Padrão_CESPE = 5,
    }

    public partial class Questao
    {
        private List<Questao_Itens> _Questao_Itens_Trash = new();

        [NotMapped]
        public virtual bool IsExpanded { get; set; } = false;

        [NotMapped]
        public virtual bool IsSelected { get; set; } = false;

        [NotMapped]
        public ObservableCollection<Questao_Itens> Itens => new ObservableCollection<Questao_Itens>(this.Questao_Itens);


        [NotMapped]
        public ObservableCollection<Questao> FilhosWatch => new ObservableCollection<Questao>(this.InverseIdQuestao_PaiNavigation);


        [NotMapped]
        public TiposQuestoes Tipo_Questao { 
            get => (TiposQuestoes)TipoQuestao;
            set { 
                TipoQuestao = (short)value;
                int quantidadePadraoItens = 0;
                switch ((TiposQuestoes)TipoQuestao)
                {
                    case TiposQuestoes.Discursiva:
                        quantidadePadraoItens = 0;
                        break;

                    case TiposQuestoes.Com_5_Alternativas:
                        quantidadePadraoItens = 5;
                        break;

                    case TiposQuestoes.Classifique_em_Verdadeiro_Falso:
                        quantidadePadraoItens = 0;
                        break;
                }
            }
        }
        
    }
}
