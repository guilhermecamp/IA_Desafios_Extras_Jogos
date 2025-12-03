using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ML_2025.Models;
using ML_2025.Services;
using System.Text.Json;
using System.IO; 
using Microsoft.AspNetCore.Hosting; 
using System.Collections.Generic; 
using System.Threading.Tasks; 
using System; 
public class IndexModel : PageModel
{
    private readonly IWebHostEnvironment _environment;
    private static readonly object _fileLock = new object();

    [BindProperty]
    public string InputSituation { get; set; } = string.Empty;

    public ChallengeResponse? CurrentChallenges { get; set; }
    public UserProgress Progress { get; set; } = new UserProgress();
    public bool ShowCertificateButton { get; set; } = false;
    public IndexModel(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public void OnGet()
    {
        LoadProgressFromSession();
        LoadCurrentChallengesFromSession();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(InputSituation))
        {
            TempData["Error"] = "Por favor, digite uma situação para analisar.";
            return Page();
        }

        LoadProgressFromSession();

        try
        {
            var detectedGame = ChallengeService.DetectGameFromSituation(InputSituation.Trim());

            if (detectedGame == null)
            {
                TempData["Error"] = "Não foi possível identificar o jogo. Tente ser mais específico ou mencionar o nome do jogo.";
                CurrentChallenges = null;
                return Page();
            }
            CurrentChallenges = ChallengeService.GetChallengesForGameAndLog(detectedGame, InputSituation.Trim(), _environment);

            if (CurrentChallenges == null)
            {
                TempData["Error"] = "Jogo identificado, mas não há desafios disponíveis para este jogo.";
                return Page();
            }

            TempData["Success"] = $"Jogo detectado: {detectedGame}. Desafios gerados com sucesso!";
            SaveCurrentChallengesToSession();
            SaveToSession("LastInput", InputSituation);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Erro ao processar sua situação: {ex.Message}. Tente novamente.";
            CurrentChallenges = null;
        }

        return Page();
    }

    public IActionResult OnPostCompleteChallenge(string difficulty, string challenge)
    {
        if (string.IsNullOrWhiteSpace(difficulty) || string.IsNullOrWhiteSpace(challenge))
        {
            LoadProgressFromSession();
            LoadCurrentChallengesFromSession();
            TempData["Error"] = "Erro interno - tente gerar novos desafios.";
            return Page();
        }

        LoadProgressFromSession();

        string difficultyPt = difficulty.ToLower() switch
        {
            "easy" => "fácil",
            "medium" => "médio",
            "hard" => "difícil",
            _ => difficulty
        };

        Progress.CompletedChallenges++;
        Progress.CompletedList.Add($"{difficultyPt}: {challenge}");

        switch (difficulty.ToLower())
        {
            case "easy":
                Progress.EasyChallenges++;
                break;
            case "medium":
                Progress.MediumChallenges++;
                break;
            case "hard":
                Progress.HardChallenges++;
                break;
        }

        SaveProgressToSession();

        if (Progress.IsComplete)
        {
            ShowCertificateButton = true;
            CurrentChallenges = null;
            TempData["Success"] = "Parabéns! Você completou todos os desafios! Baixe seu certificado.";
        }
        else
        {
            CurrentChallenges = null;
            TempData["Success"] = $"Desafio completado! Restam {5 - Progress.CompletedChallenges} desafios. Digite uma nova situação para continuar.";
        }

        HttpContext.Session.Remove("CurrentChallenges");

        return Page();
    }

    public async Task<IActionResult> OnPostMarkUsefulAsync(string difficulty, string challenge)
    {
        try
        {
            LoadCurrentChallengesFromSession();
            var lastInput = GetFromSession<string>("LastInput");

            var entry = new InputLogEntry
            {
                SituacaoDigitada = lastInput,
                DataRegistro = DateTime.Now,
                DesafiosGerados = CurrentChallenges ?? new ChallengeResponse()
            };

            try
            {
                FeedbackLogger.AppendUsefulRequest(_environment, entry);
                TempData["Success"] = "Registro marcado como útil e salvo.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Não foi possível salvar o feedback: {ex.Message}";
            }
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Não foi possível salvar o feedback: {ex.Message}";
        }

        return RedirectToPage();
    }

    public IActionResult OnPostMarkNotUseful(string difficulty, string challenge)
    {
        TempData["Success"] = "Feedback registrado (não útil). Obrigado pelo retorno.";
        return RedirectToPage();
    }

    public IActionResult OnGetDownloadCertificate()
    {
        LoadProgressFromSession();

        if (!Progress.IsComplete)
        {
            return RedirectToPage();
        }

        try
        {
            var pdfBytes = PdfCertificateGenerator.GenerateCertificate(Progress);
            var fileName = $"Certificado_Gamer_{Progress.GetTitle().Replace(" ", "_")}_{DateTime.Now:yyyyMMdd}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Erro ao gerar certificado: {ex.Message}";
            return RedirectToPage();
        }
    }

    private void LoadProgressFromSession()
    {
        Progress = GetFromSession<UserProgress>("UserProgress") ?? new UserProgress();
        ShowCertificateButton = Progress.IsComplete;
    }
    private void SaveProgressToSession() => SaveToSession("UserProgress", Progress);
    private void LoadCurrentChallengesFromSession() => CurrentChallenges = GetFromSession<ChallengeResponse>("CurrentChallenges");
    private void SaveCurrentChallengesToSession() => SaveToSession("CurrentChallenges", CurrentChallenges);

    private T? GetFromSession<T>(string key) where T : class
    {
        try
        {
            var json = HttpContext.Session.GetString(key);
            return string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<T>(json);
        }
        catch
        {
            return null;
        }
    }

    private void SaveToSession<T>(string key, T? value) where T : class
    {
        if (value != null)
        {
            HttpContext.Session.SetString(key, JsonSerializer.Serialize(value));
        }
    }
}