using ToneVault;

var app = await StudioServer.CreateAsync(WebApplication.CreateBuilder(args));
await app.RunAsync();
