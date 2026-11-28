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
        app.UseHttpsRedirection();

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
