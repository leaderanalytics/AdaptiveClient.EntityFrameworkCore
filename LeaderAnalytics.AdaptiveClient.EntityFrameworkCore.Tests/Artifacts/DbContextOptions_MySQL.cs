namespace LeaderAnalytics.AdaptiveClient.EntityFrameworkCore.Tests.Artifacts;

public class DbContextOptions_MySQL : IDbContextOptions
{
    public DbContextOptions Options { get; set; }

    public DbContextOptions_MySQL(string connectionString)
    {
        DbContextOptionsBuilder builder = new DbContextOptionsBuilder();
        builder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString), options => options.SchemaBehavior(Microting.EntityFrameworkCore.MySql.Infrastructure.MySqlSchemaBehavior.Translate, (schema, table) => $"{schema}_{table}")); 
        Options = builder.Options;
    }
}
