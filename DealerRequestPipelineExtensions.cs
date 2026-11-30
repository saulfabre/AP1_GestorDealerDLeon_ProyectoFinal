using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace AP1_GestorDealer_ProyectoFinal;

public static class DealerRequestPipelineExtensions
{
    public static WebApplication UseDealerRequestPipeline(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error", createScopeForErrors: true);
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
        // Solo se redirige a HTTPS cuando hay un puerto HTTPS configurado (perfil "https" o producción).
        // Con el perfil "http" no existe, y la redirección solo llenaba la consola con
        // "Failed to determine the https port for redirect".
        var urls = app.Configuration["ASPNETCORE_URLS"] ?? app.Configuration["urls"] ?? "";
        if (!app.Environment.IsDevelopment() || urls.Contains("https://", StringComparison.OrdinalIgnoreCase))
        {
            app.UseHttpsRedirection();
        }

        app.Use(async (context, next) =>
        {
            if (context.Request.Path.Value?.EndsWith(".avif", StringComparison.OrdinalIgnoreCase) == true)
            {
                context.Response.OnStarting(() =>
                {
                    if (context.Response.StatusCode == StatusCodes.Status200OK)
                    {
                        context.Response.ContentType = "image/avif";
                    }

                    return Task.CompletedTask;
                });
            }

            await next();
        });

        return app;
    }
}
