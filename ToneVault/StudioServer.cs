using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using ToneVault.Data;
using ToneVault.Services;

namespace ToneVault;

public static class StudioServer
{
    public static async Task<WebApplication> CreateAsync(WebApplicationBuilder builder, CancellationToken cancellationToken = default,
        Action<WebApplication>? configureDesktopAccess = null)
    {
        builder.Services.AddLocalization();
        builder.Services.AddControllersWithViews(options =>
        {
            options.ModelBindingMessageProvider.SetValueIsInvalidAccessor(
                value => $"O valor «{value}» não é válido.");
            options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor(
                (value, field) => $"O valor «{value}» não é válido para {field}.");
            options.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(
                field => $"O campo {field} tem de ser um número.");
            options.ModelBindingMessageProvider.SetMissingBindRequiredValueAccessor(
                field => $"Falta o valor do campo {field}.");
            options.ModelBindingMessageProvider.SetUnknownValueIsInvalidAccessor(
                field => $"O valor indicado para {field} não é válido.");
            options.ModelBindingMessageProvider.SetNonPropertyValueMustBeANumberAccessor(
                () => "Tem de ser indicado um número.");
        });
        builder.Services.AddDbContext<ToneVaultDbContext>(options =>
            options.UseSqlite(builder.Configuration.GetConnectionString("ToneVaultDb")));
        builder.Services.AddScoped<IPresetService, PresetService>();

        var app = builder.Build();
        configureDesktopAccess?.Invoke(app);
        bool desktop = app.Environment.IsEnvironment("Desktop");

        var supportedCultures = new[] { new CultureInfo("pt-PT") };
        app.UseRequestLocalization(new RequestLocalizationOptions
        {
            DefaultRequestCulture = new RequestCulture("pt-PT"),
            SupportedCultures = supportedCultures,
            SupportedUICultures = supportedCultures
        });

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            if (!desktop) app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute("/status/{0}");
        if (desktop) app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthorization();

        app.MapControllers();
        var conventionalRoutes = app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
        if (!desktop)
        {
            app.MapStaticAssets();
            conventionalRoutes.WithStaticAssets();
        }

        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ToneVaultDbContext>();
            await db.Database.MigrateAsync(cancellationToken);
            await ToneVaultSeeder.SeedAsync(db, cancellationToken);
        }

        return app;
    }
}
