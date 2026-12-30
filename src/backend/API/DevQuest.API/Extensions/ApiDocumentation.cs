using Microsoft.OpenApi.Models;

namespace DevQuest.API.Extensions;

internal static class ApiDocumentation
{
    public static void AddApiDocumentation(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "DevQuest",
                Version = "v1",
                Description = "API individual de estudo. Enviar provas, salvar rascunhos ou resgatar prêmios altera o banco configurado."
            });
            options.DocInclusionPredicate((_, operation) =>
                operation.RelativePath?.StartsWith("api/v1/", StringComparison.OrdinalIgnoreCase) == true);
        });
    }

    public static void UseApiDocumentation(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "DevQuest v1"));
        }
        else
        {
            // Impede o fallback da SPA de devolver HTML com status 200 em /swagger.
            app.Use(async (context, next) =>
            {
                if (context.Request.Path.StartsWithSegments("/swagger"))
                {
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    return;
                }
                await next();
            });
        }
    }
}
