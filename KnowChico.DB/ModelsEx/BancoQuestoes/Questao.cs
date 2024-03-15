using KnowChico.ToolKit.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

#nullable disable

namespace KnowChico.DB.BancoQuestoes
{
    public enum TiposQuestoes
    {
        Capitulo = -10,
        Seção = -9,
        SubSeção = -8,
        SubSubSeção = -7,
        Grupo_de_Questões = -1,
        Discursiva = 1,
        Com_5_Alternativas = 2,
        Classifique_em_Verdadeiro_Falso = 3,
        Resolva_itens_relacionados = 4,
        Padrão_CESPE = 5,
        Múltiplas_Questões_Certas = 6,
        Somatório_de_Itens_Certos = 7,
    }

    public enum TiposNumeracao
    {
        Normal = 0,
        Romana = 13,
        Letras = 27,
    }


    public partial class Questao
    {
        private List<Questao_Itens> _Questao_Itens_Trash = new();
        public dbBancoQuestoes dbQuestoes = null;

        public Questao(dbBancoQuestoes __db):this() => dbQuestoes = __db;

        [NotMapped]
        public virtual ICollection<Questao> Filhos { get => InverseIdQuestao_PaiNavigation; }
        
        [NotMapped]
        public virtual Questao Pai { get => IdQuestao_PaiNavigation; }

        [NotMapped]
        public ObservableCollection<Questao_Itens> Itens => new ObservableCollection<Questao_Itens>(this.Questao_Itens);

        [NotMapped]
        public ObservableCollection<Questao> FilhosWatch => new ObservableCollection<Questao>(this.InverseIdQuestao_PaiNavigation);

        [NotMapped]
        public string PreviewPNGPath { get => System.IO.Path.Combine(this.idPublicationNavigation.FolderPath, $"idQuestion{this.IdQuestao}", "preview.png"); }

        [NotMapped]
        public string QuestionPath { get => System.IO.Path.Combine(this.idPublicationNavigation.FolderPath, $"idQuestion{this.IdQuestao}"); }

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

        [NotMapped]
        public TiposNumeracao Tipo_Numeracao { get => (TiposNumeracao)this.Numeracao; set => this.Numeracao = (byte)value; }

        [NotMapped]
        public string Numeracao_Next
        {
            get
            {
                if (Tipo_Numeracao == TiposNumeracao.Normal)
                {
                    long val = 0;
                    long.TryParse(this.Numeracao_Original, out val);
                    return (++val).ToString();
                }
                else if (Tipo_Numeracao == TiposNumeracao.Romana)
                {
                    long val = RomanNumbers.RomanToInt(this.Numeracao_Original ?? "I");
                    return RomanNumbers.IntToRoman(++val);
                }
                else
                    return this.Numeracao_Original;
            }
        }


        private string _KnoleadgeTags = null;
        [NotMapped]
        public string TagConhecimentoTextList
        {
            get
            {
                if (_KnoleadgeTags == null && this.QuestaoTagConhecimento?.Count > 0)
                {
                    List<string> taglist = this.QuestaoTagConhecimento.Select(pa => pa.IdTagConhecimentoNavigation.TagConhecimento1).OrderBy(o => o).ToList<string>();
                    _KnoleadgeTags = taglist.Count > 0 ? taglist.Aggregate<string>((acc, next) => acc + ", " + next) : "";
                }
                return _KnoleadgeTags;
            }

            set
            {
                if (value != TagConhecimentoTextList && QuestaoTagConhecimento != null)
                {
                    List<String> ListOfKnowleadgeTags = value.Split(", ").ToList<string>();
                    List<QuestaoTagConhecimento> ListOfQuestaoTagConhecimento = this.QuestaoTagConhecimento?.ToList();
                    ListOfQuestaoTagConhecimento?.ForEach(e =>
                    {
                        if (!ListOfKnowleadgeTags.Contains(e.IdTagConhecimentoNavigation.TagConhecimento1))
                        {
                            this.QuestaoTagConhecimento.Remove(e);
                            dbQuestoes.Entry(e).State = EntityState.Deleted;
                        }
                    });
                    dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();
                    ListOfKnowleadgeTags.ForEach(tag =>
                    {
                        TagConhecimento tc = this.dbQuestoes.TagConhecimento?.Where(w => w.TagConhecimento1 == tag).FirstOrDefault();
                        if (tc == null)
                        {
                            TagConhecimento t = new();
                            t.TagConhecimento1 = tag;
                            dbQuestoes.Entry(t).State = EntityState.Added;
                            //dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();
                            tc = t;
                        }
                        QuestaoTagConhecimento qtc = new() { IdQuestao = this.IdQuestao, IdTagConhecimento = tc.IdTagConhecimento };
                        this.QuestaoTagConhecimento.Add(qtc);
                        dbQuestoes.Entry(qtc).State = EntityState.Added;
                    });
                    dbQuestoes.SaveChangesAsync().GetAwaiter().GetResult();
                    _KnoleadgeTags = value;
                }
                else
                {
                    _KnoleadgeTags = value;
                }
            }
        }

        public void CopyDataTo(Questao q)
        {
            q.Ano = this.Ano;
            q.Apelido = this.Apelido;
            q.Banca = this.Banca;   
            q.Cargo = this.Cargo;   
            q.Correta = this.Correta;
            q.Dificuldade = this.Dificuldade;
            q.Editora = this.Editora;
            q.idPublication = this.idPublication;
            //q.IdQuestao = this.IdQuestao;
            q.imgGerada = this.imgGerada;
            q.imgOriginal = this.imgOriginal;
            q.Instituição = this.Instituição;
            q.latexOrigin = this.latexOrigin;   
            q.latexQuestao = this.latexQuestao;
            q.latexResposta = this.latexResposta;   
            q.Nivel = this.Nivel;
            q.Nivel_Cargo = this.Nivel_Cargo;
            //q.Numeracao = this.Numeracao;
            q.Ordem = this.Ordem;
            q.TipoQuestao = this.TipoQuestao;
            q.Tipo_Numeracao = this.Tipo_Numeracao;
            q.VideoLink = this.VideoLink;
            foreach (var i in q.Itens)
            {
                var j = this.Itens.Where(w => w.Marcacao == i.Marcacao).First();
                i.latexItem = j.latexItem;
                i.latexOrigin = j.latexOrigin;
                i.latexResposta = j.latexResposta;
                i.Marcacao = j.Marcacao;
                i.Ordem = j.Ordem;
                i.Correta = j.Correta;
            };
        }

    }
}
