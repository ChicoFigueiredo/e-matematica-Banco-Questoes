using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

#nullable disable

namespace KnowChico.DB.BancoQuestoes
{
    public partial class Questao
    {
        public Questao()
        {
            InverseIdQuestao_PaiNavigation = new HashSet<Questao>();
            InverseIdQuestao_OriginalNavigation = new HashSet<Questao>();
            Questao_Imagens = new HashSet<Questao_Imagens>();
            Questao_Itens = new HashSet<Questao_Itens>();
        }

        public long IdQuestao { get; set; }
        public long? IdQuestao_Pai { get; set; }
        public byte Nivel { get; set; }
        public long? idPublication { get; set; }
        public int Ordem { get; set; }
        public string Apelido { get; set; }
        public short? Ano { get; set; }
        public string Publicacao { get; set; }
        public string Editora { get; set; }
        public bool Correta { get; set; }
        public short TipoQuestao { get; set; }
        public string latexOrigin { get; set; }
        public string latexQuestao { get; set; }
        public string latexResposta { get; set; }
        public string Path { get; set; }
        public byte[] imgGerada { get; set; }
        public byte[] imgOriginal { get; set; }
        public bool Deleted { get; set; }
        public byte Dificuldade { get; set; }
        public string Numeracao_Original { get; set; }
        public bool IsExpanded { get; set; }
        public bool IsSelected { get; set; }
        public byte Numeracao { get; set; }
        public string VideoLink { get; set; }

        [MaxLength(100)]
        public string? Banca { get; set; }
        [MaxLength(100)]
        public string? Instituição { get; set; }
        [MaxLength(100)]
        public string? Cargo { get; set; }
        [MaxLength(50)]
        public string? Nivel_Cargo { get; set; }

        public string latexComplemento { get; set; }

        public long? IdQuestao_Original { get; set; }



        public virtual Questao_Dificuldade DificuldadeNavigation { get; set; }
        public virtual Editor EditoraNavigation { get; set; }
        public virtual Questao IdQuestao_PaiNavigation { get; set; }
        public virtual Questoes_Numeracao NumeracaoNavigation { get; set; }
        public virtual Questao_Tipo TipoQuestaoNavigation { get; set; }
        public virtual Publication idPublicationNavigation { get; set; }
        public virtual ICollection<Questao> InverseIdQuestao_PaiNavigation { get; set; }
        public virtual ICollection<QuestaoTagConhecimento> QuestaoTagConhecimento { get; set; }
        public virtual ICollection<Questao_Imagens> Questao_Imagens { get; set; }
        public virtual ICollection<Questao_Itens> Questao_Itens { get; set; }

        public virtual Questao IdQuestao_OriginalNavigation { get; set; }
        public virtual ICollection<Questao> InverseIdQuestao_OriginalNavigation { get; set; }

    }
}
