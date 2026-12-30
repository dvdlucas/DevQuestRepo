using DevQuest.API.Extensions;
using DevQuest.API.Middlewares;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;

namespace DevQuest.API;

public static class ApiHost
{
    public static WebApplication Build(WebApplicationBuilder builder)
    {
        var services = builder.Services;
        services.AddSerilog((_, log) => log
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
            .MinimumLevel.Override("Microsoft.AspNetCore.Diagnostics", LogEventLevel.Fatal)
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", LogEventLevel.Fatal)
            .WriteTo.Console(new RenderedCompactJsonFormatter()));

        services.AddControllers().ConfigureApiBehaviorOptions(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
                new BadRequestObjectResult(ApiError.InvalidRequest(context.HttpContext));
        });
        services.AddDevQuest(builder.Configuration);
        services.AddExceptionHandler<ApiErrors>();
        services.AddProblemDetails();
        if (builder.Environment.IsDevelopment()) services.AddApiDocumentation();

        var app = builder.Build();
        app.UseRouting();
        app.UseMiddleware<RequestLog>();
        app.UseExceptionHandler();
        app.UseApiDocumentation();
        app.UseDefaultFiles();
        app.UseStaticFiles();
        app.MapControllers();
        app.MapFallbackToFile("index.html");
        return app;
    }
}
