var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", () => Results.Text("xgs-dotnet-native-ok"));
app.MapGet("/healthz", () => Results.Text("ok"));
app.Run();
