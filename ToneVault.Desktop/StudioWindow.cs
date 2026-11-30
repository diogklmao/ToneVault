using System.Net;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.FileProviders;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace ToneVault.Desktop;

internal sealed class StudioWindow : Form
{
    private readonly string[] arguments;
    private readonly WebView2 browser = new() { Dock = DockStyle.Fill, Visible = false };
    private readonly Label status = new()
    {
        Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Text = "A abrir o estúdio…"
    };
    private readonly CancellationTokenSource lifetime = new();
    private WebApplication? server;
    private Task startup = Task.CompletedTask;
    private bool closing;
    private bool canClose;

    public StudioWindow(string[] arguments)
    {
        this.arguments = arguments;
        Text = "ToneVault";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        StartPosition = FormStartPosition.CenterScreen;
        var area = Screen.FromPoint(Cursor.Position).WorkingArea;
        Size = new Size(Math.Min(1440, area.Width), Math.Min(940, area.Height));
        MinimumSize = new Size(380, 420);
        BackColor = Color.FromArgb(16, 17, 18);
        ForeColor = Color.WhiteSmoke;
        browser.DefaultBackgroundColor = BackColor;
        Controls.Add(status);
        Controls.Add(browser);
        Shown += (_, _) => startup = OpenStudioAsync();
        FormClosing += CloseStudio;
        FormClosed += (_, _) => lifetime.Dispose();
    }

    private async Task OpenStudioAsync()
    {
        try
        {
            string folder = Environment.GetEnvironmentVariable("TONEVAULT_DATA_DIR") ??
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ToneVault");
            folder = Path.GetFullPath(folder);
            CoreWebView2Environment.GetAvailableBrowserVersionString();
            var profile = await CoreWebView2Environment.CreateAsync(null, Path.Combine(folder, "WebView2"));
            await browser.EnsureCoreWebView2Async(profile);
            lifetime.Token.ThrowIfCancellationRequested();

            string key = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                ApplicationName = typeof(StudioServer).Assembly.GetName().Name,
                ContentRootPath = AppContext.BaseDirectory,
                EnvironmentName = "Desktop"
            });
            builder.Configuration["ConnectionStrings:ToneVaultDb"] = DesktopLibrary.Prepare(folder, arguments);
            builder.Environment.WebRootFileProvider = new ManifestEmbeddedFileProvider(typeof(StudioWindow).Assembly, "wwwroot");
            builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0));
            server = await StudioServer.CreateAsync(builder, lifetime.Token, app => app.Use(async (context, next) =>
            {
                if (context.Request.Headers["X-ToneVault-Desktop"].ToString() == key)
                    await next(context);
                else
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
            }));
            await server.StartAsync(lifetime.Token);
            var origin = new Uri(server.Urls.Single());
            var web = browser.CoreWebView2;
            bool IsLocal(string address) => Uri.TryCreate(address, UriKind.Absolute, out var uri)
                && uri.Scheme == origin.Scheme && uri.Authority == origin.Authority;
            web.AddWebResourceRequestedFilter(origin.AbsoluteUri + "*", CoreWebView2WebResourceContext.All,
                CoreWebView2WebResourceRequestSourceKinds.All);
            web.WebResourceRequested += (_, e) =>
            {
                if (IsLocal(e.Request.Uri)) e.Request.Headers.SetHeader("X-ToneVault-Desktop", key);
            };
            web.NavigationStarting += (_, e) => e.Cancel = !IsLocal(e.Uri);
            web.NewWindowRequested += (_, e) =>
            {
                e.Handled = true;
                if (IsLocal(e.Uri)) web.Navigate(e.Uri);
            };
            web.DocumentTitleChanged += (_, _) => Text = string.IsNullOrWhiteSpace(web.DocumentTitle) ? "ToneVault" : web.DocumentTitle;
            web.NavigationCompleted += (_, e) =>
            {
                if (closing || lifetime.IsCancellationRequested) return;
                // HTTP error responses include the application's own recovery links.
                browser.Visible = e.IsSuccess || (e.HttpStatusCode >= 400 && e.HttpStatusCode != 403);
                status.Visible = !browser.Visible;
                if (browser.Visible) browser.Focus();
                else status.Text = "Não foi possível abrir a página. Fecha e volta a abrir o ToneVault.";
            };
            web.Navigate(origin.AbsoluteUri);
        }
        catch (OperationCanceledException) when (lifetime.IsCancellationRequested) { }
        catch (Exception error)
        {
            if (closing) return;
            MessageBox.Show(this, error is WebView2RuntimeNotFoundException
                ? "Instala o Microsoft Edge WebView2 Runtime e volta a abrir o ToneVault."
                : "Não foi possível abrir o estúdio.\n\n" + error.Message,
                "ToneVault", MessageBoxButtons.OK, MessageBoxIcon.Error);
            BeginInvoke(Close);
        }
    }

    private async void CloseStudio(object? sender, FormClosingEventArgs e)
    {
        if (canClose) return;
        e.Cancel = true;
        if (closing) return;
        closing = true;
        try
        {
            if (browser.Visible && browser.CoreWebView2 != null)
            {
                string clean = await browser.CoreWebView2.ExecuteScriptAsync(
                    "window.dispatchEvent(new Event('tonevault:closing', {cancelable:true}))").WaitAsync(TimeSpan.FromSeconds(2));
                if (clean == "false" && MessageBox.Show(this, "Queres fechar o ToneVault e descartar as alterações ao preset?",
                        "Alterações por guardar", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                        MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    closing = false;
                    return;
                }
            }
        }
        catch (Exception error) when (error is InvalidOperationException or TimeoutException or System.Runtime.InteropServices.COMException) { }

        try
        {
            lifetime.Cancel();
            await startup;
            browser.Dispose();
            if (server != null)
            {
                try { await server.StopAsync(TimeSpan.FromSeconds(5)); }
                finally { await server.DisposeAsync(); }
            }
        }
        finally
        {
            canClose = true;
            BeginInvoke(Close);
        }
    }
}
