using KnowChico.DB.BancoQuestoes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace KnowChico.DB.BancoQuestoesAdmin
{
    public partial class BibliotecasCalibre
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int idCalibreDB { get; set; }

        public string CalibeName { get; set; }
        public string Path { get; set; }
        public string FullPath { get; set; }
        [Required]
        public bool IsSelected { get; set; } = false;
    }
}
