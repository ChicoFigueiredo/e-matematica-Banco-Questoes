dotnet ef dbcontext scaffold  "Server=(LocalDB)\MSSQLLocalDB;Database=BancoQuestoes;Trusted_Connection=True;TrustServerCertificate=True;"   Microsoft.EntityFrameworkCore.SqlServer -f -o  ./Models/BancoQuestoes  -c dbBancoQuestoes  --use-database-names --no-pluralize

dotnet ef migrations add <<>> --context dbBancoQuestoes

