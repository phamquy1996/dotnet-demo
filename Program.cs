var builder = WebApplication.CreateBuilder(args);

// Configure port to 8088
builder.WebHost.UseUrls("http://localhost:8088");

var app = builder.Build();

app.MapGet("/", () => Results.Content("""
    <!DOCTYPE html>
    <html lang="vi">
    <head>
        <meta charset="UTF-8">
        <meta name="viewport" content="width=device-width, initial-scale=1.0">
        <title>C# .NET 8 Web Server (Port 8088)</title>
        <style>
            body {
                font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
                background: linear-gradient(135deg, #0f172a 0%, #311042 100%);
                color: #f8fafc;
                min-height: 100vh;
                display: flex;
                align-items: center;
                justify-content: center;
                margin: 0;
            }
            .card {
                background: rgba(49, 16, 66, 0.75);
                backdrop-filter: blur(12px);
                border: 1px solid rgba(255, 255, 255, 0.1);
                border-radius: 16px;
                padding: 40px;
                max-width: 520px;
                text-align: center;
                box-shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.5);
            }
            .badge {
                background: #512bd4;
                color: #ffffff;
                font-weight: bold;
                padding: 6px 16px;
                border-radius: 20px;
                font-size: 14px;
                display: inline-block;
                margin-bottom: 20px;
            }
            h1 { font-size: 28px; margin-bottom: 12px; }
            p { color: #cbd5e1; font-size: 16px; line-height: 1.6; }
            .btn {
                display: inline-block;
                margin-top: 20px;
                padding: 12px 24px;
                background: #a855f7;
                color: #ffffff;
                font-weight: 700;
                border-radius: 8px;
                text-decoration: none;
                transition: transform 0.2s;
            }
            .btn:hover { transform: translateY(-2px); }
        </style>
    </head>
    <body>
        <div class="card">
            <div class="badge">🔷 C# .NET 8 Web API</div>
            <h1>Ứng dụng C# đang chạy trên cổng 8088! 🚀</h1>
            <p>Server C# ASP.NET Core Minimal API của bạn đang hoạt động tại cổng 8088.</p>
            <a href="/api/hello?name=PhamDucQuy" class="btn">Thử nghiệm API JSON</a>
        </div>
    </body>
    </html>
""", "text/html; charset=utf-8"));

app.MapGet("/api/hello", (string? name) =>
{
    var displayName = string.IsNullOrWhiteSpace(name) ? "C# Learner" : name;
    return Results.Json(new
    {
        status = "success",
        message = $"Chào mừng {displayName} đến với C# ASP.NET Core Backend!",
        engine = "C# .NET 8",
        port = 8088,
        timestamp = DateTime.UtcNow
    });
});

app.MapGet("/api/health", () => Results.Json(new { status = "UP", engine = "C# .NET 8.0" }));

Console.WriteLine("🚀 C# .NET Server đang chạy tại http://localhost:8088");
app.Run();
