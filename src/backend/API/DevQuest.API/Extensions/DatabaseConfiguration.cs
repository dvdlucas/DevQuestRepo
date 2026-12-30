namespace DevQuest.API.Extensions;

public static class DatabaseConfiguration
{
    public static string ResolveDatabase(this IConfiguration configuration)
    {
        // Preserva os scripts e ambientes que já usam DEVQUEST_SQL.
        var legacy = configuration["DEVQUEST_SQL"];
        if (!string.IsNullOrWhiteSpace(legacy)) return legacy;

        var value = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException("Configure ConnectionStrings:DefaultConnection ou DEVQUEST_SQL.");
        return value;
    }
}
