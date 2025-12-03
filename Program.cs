using ML_2025.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

GameModelBuilder.InitializeModel();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();
app.MapRazorPages();

app.MapPost("/predict", (object request) =>
{
    var texto = request.GetType().GetProperty("Text")?.GetValue(request)?.ToString() ?? "";
    var detectedGame = ChallengeService.DetectGameFromSituation(texto);
    var method = GameModelBuilder.IsModelReady ? "ML.NET" : "Keywords";
    
    if (detectedGame == null)
    {
        return Results.Ok(new { 
            PredictedGame = (string?)null, 
            Method = method,
            IsSuccessful = false,
            Message = "Não foi possível identificar o jogo. Tente ser mais específico."
        });
    }
    
    return Results.Ok(new { 
        PredictedGame = detectedGame, 
        Method = method,
        IsSuccessful = true 
    });
});

app.Run();