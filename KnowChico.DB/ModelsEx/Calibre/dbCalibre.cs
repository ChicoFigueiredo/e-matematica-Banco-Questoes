using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace KnowChico.DB.Calibre
{
    public partial class dbCalibre : DbContext
    {
        public string dbCalibrePath { get; set; } = "";
    }
}