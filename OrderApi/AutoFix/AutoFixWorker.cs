public class AutoFixWorker(
    Channel<ErrorContext> channel,
    AiFixClient aiClient,
    IConfiguration config,
    ILogger<AutoFixWorker> logger) : BackgroundService
{
    private readonly HashSet<string> _handledErrors = [];

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        await foreach (var error in channel.Reader.ReadAllAsync(ct))
        {
            if (!_handledErrors.Add(error.Signature))
                continue; // Bu hata daha önce işlendi

            try
            {
                await HandleAsync(error);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "AutoFix başarısız oldu: {Signature}", error.Signature);
            }
        }
    }

    private async Task HandleAsync(ErrorContext error)
    {
        var repoPath = Path.GetFullPath(config["AutoFix:RepoPath"]!);
        var branch = $"autofix/{DateTime.UtcNow:yyyyMMdd-HHmmss}";
        var workDir = Path.Combine(Path.GetTempPath(), branch.Replace('/', '-'));

        // 1. Ayrı bir klasörde yeni bir branch aç
        await ProcessRunner.RunOrThrowAsync(repoPath, "git", "worktree", "add", workDir, "-b", branch);

        try
        {
            // 2. Claude Code'u bu klasörde çalıştır: kodu incelesin ve düzeltsin
            logger.LogInformation("Claude Code hatayı inceliyor...");
            var fix = await aiClient.FixAsync(error, workDir);

            if (!fix.Success)
            {
                logger.LogWarning("Claude Code çalıştırılamadı:\n{Output}", fix.Explanation);
                return;
            }

            logger.LogInformation("Claude Code'un açıklaması:\n{Explanation}", fix.Explanation);

            var (_, changes, _) = await ProcessRunner.RunAsync(workDir, "git", "status", "--porcelain");
            if (string.IsNullOrWhiteSpace(changes))
            {
                logger.LogWarning("Claude Code herhangi bir değişiklik yapmadı.");
                return;
            }

            // 3. Testleri çalıştır
            var (exitCode, testOutput, testError) = await ProcessRunner.RunAsync(workDir, "dotnet", "test");
            if (exitCode != 0)
            {
                logger.LogWarning("Claude Code'un çözümü testlerden geçemedi:\n{Output}{Error}", testOutput, testError);
                return;
            }

            // 4. Commit, push ve PR
            await ProcessRunner.RunOrThrowAsync(workDir, "git", "add", "-A");
            await ProcessRunner.RunOrThrowAsync(workDir, "git", "commit", "-m", $"AutoFix: {error.ExceptionType} düzeltildi");
            await ProcessRunner.RunOrThrowAsync(workDir, "git", "push", "-u", "origin", branch);
            await ProcessRunner.RunOrThrowAsync(workDir, "gh", "pr", "create",
                "--title", $"[AutoFix] {error.ExceptionType} - {error.Request}",
                "--body", $"""
                    ## Hata
                    `{error.ExceptionType}: {error.Message}`
                    Request: `{error.Request}`

                    {fix.Explanation}

                    ✅ Tüm testler başarıyla geçti.

                    > Bu PR AI tarafından otomatik olarak oluşturulmuştur. Lütfen dikkatlice inceleyin.
                    """);

            logger.LogInformation("AutoFix PR'ı oluşturuldu: {Branch}", branch);
        }
        finally
        {
            // Geçici klasörü temizle (branch remote'ta kalmaya devam eder)
            await ProcessRunner.RunAsync(repoPath, "git", "worktree", "remove", "--force", workDir);
        }
    }
}
