using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace KnowChico.DB.Models.BancoQuestoes
{
    public partial class dbBancoQuestoes : DbContext
    {
        public static dbBancoQuestoes dbQuestionShared = null;
        public static string PathRoot { get; set; } = null;
    }
}
