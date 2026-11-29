public record FixResult(bool Success, string Explanation);

public class AiFixClient(IConfiguration config)
{
    private readonly string _repoPath = Path.GetFullPath(config["AutoFix:RepoPath"]!);

    public async Task<FixResult> FixAsync(ErrorContext error, string workDir)
    {
        // Stack trace'teki dosya yolları asıl repoyu gösteriyor.
        // Claude Code'un sadece kendi çalışma klasöründeki dosyaları düzenlemesi için yolları göreli hale getiriyoruz.
        var stackTrace = error.StackTrace.Replace(_repoPath, ".");

        var prompt = $"""
            Bu ASP.NET Core projesinde aşağıdaki hata oluştu.

            Hata: {error.ExceptionType}: {error.Message}
            Request: {error.Request}

            Stack trace:
            {stackTrace}

            Görevin:
            1. Kod tabanını inceleyerek hatanın asıl sebebini bul. Sadece hatanın fırlatıldığı
               satıra değil, verinin nereden ve neden bu şekilde geldiğine de bak.
            2. Kalıcı bir çözüm için gerekli değişikliği doğrudan dosyalar üzerinde yap.
               Build veya testleri çalıştırmana gerek yok, testleri senden sonra biz çalıştıracağız.
            3. Son olarak "Asıl sebep" ve "Çözüm" başlıkları altında, Türkçe olarak
               ne bulduğunu ve ne değiştirdiğini kısaca açıkla.
            """;

        var (exitCode, output, stdErr) = await ProcessRunner.RunAsync(workDir, "claude",
            "-p", prompt,
            "--permission-mode", "acceptEdits",
            "--output-format", "json");

        if (exitCode != 0)
            return new FixResult(false, output + stdErr);

        var result = JsonDocument.Parse(output).RootElement.GetProperty("result").GetString() ?? "";
        return new FixResult(true, result);
    }
}
