using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace KnowChico.DB.BancoQuestoesAdmin
{
    public partial class dbBancoQuestoesAdmin : DbContext
    {
        public dbBancoQuestoesAdmin(string connStr) : base((new DbContextOptionsBuilder<dbBancoQuestoesAdmin>()).UseSqlServer(connStr).Options) { }

    }
}
