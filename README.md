# Order API – AI Destekli AutoFix Örneği

"Uygulamalar Hatalarını Kendileri Düzeltebilir mi? AI Destekli Exception Yönetimi" yazısındaki örnek proje.

Uygulamada bir exception oluştuğunda:

1. Hata yakalanır ve ilgili bilgiler (exception, stack trace, request) toplanır.
2. Ayrı bir klasörde yeni bir branch açılır (`git worktree`).
3. Claude Code bu klasörde çalıştırılır; kod tabanını inceleyip asıl sebebi bulur ve düzeltmeyi yapar.
4. Testler çalıştırılır, geçerse otomatik olarak bir pull request açılır.

## Gereksinimler

- .NET 8 SDK
- Git
- [GitHub CLI](https://cli.github.com/) (`gh auth login` ile giriş yapılmış olmalı)
- [Claude Code](https://code.claude.com/docs/en/setup) (Pro, Max, Team veya Enterprise hesabıyla giriş yapılmış olmalı)

## Çalıştırma

```bash
cd OrderApi
dotnet run
```

Başka bir terminalden:

```bash
curl http://localhost:5000/orders/1   # Sorunsuz çalışır
curl http://localhost:5000/orders/3   # NullReferenceException → AutoFix devreye girer
```

Uygulamanın loglarından Claude Code'un açıklamasını ve açılan PR'ı takip edebilirsiniz.

> ⚠️ Bu proje eğitim amaçlıdır. AI'ın açtığı PR'ları mutlaka inceleyin ve production ortamında bu şekilde kullanmayın.
