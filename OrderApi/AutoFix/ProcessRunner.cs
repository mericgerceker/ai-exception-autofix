public static class ProcessRunner
{
    public static async Task<(int ExitCode, string Output, string Error)> RunAsync(
        string workDir, string fileName, params string[] args)
    {
        var startInfo = new ProcessStartInfo(fileName)
        {
            WorkingDirectory = workDir,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        foreach (var arg in args) startInfo.ArgumentList.Add(arg);

        using var process = Process.Start(startInfo)!;

        // Çıktıları aynı anda oku, aksi halde büyük çıktılarda süreç takılabilir
        var outputTask = process.StandardOutput.ReadToEndAsync();
        var errorTask = process.StandardError.ReadToEndAsync();
        await Task.WhenAll(outputTask, errorTask);
        await process.WaitForExitAsync();

        return (process.ExitCode, outputTask.Result, errorTask.Result);
    }

    public static async Task RunOrThrowAsync(string workDir, string fileName, params string[] args)
    {
        var (exitCode, output, error) = await RunAsync(workDir, fileName, args);
        if (exitCode != 0)
            throw new InvalidOperationException(
                $"{fileName} {string.Join(' ', args)} başarısız oldu:\n{output}{error}");
    }
}
