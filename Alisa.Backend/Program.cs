using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapPost("/alice", async (HttpContext context) =>
{
    var aliceRequest = await context.Request.ReadFromJsonAsync<AliceRequest>();
    var command = aliceRequest?.Request?.Command?.ToLower() ?? "";

    var responseText = "Команда не распознана";
    var tts = "Команда не распознана";

    if (command.Contains("открой visual studio"))
    {
        try
        {
            Process.Start(@"C:\\Program Files\\Microsoft Visual Studio\\18\\Community\\Common7\\IDE\\devenv.exe\"); responseText = "Открываю Visual Studio";
            tts = "Открываю Visual-Studio";
        }
        catch (Exception ex)
        {
            responseText = "Не удалось открыть Visual Studio.";
            tts = "Не удалось открыть Visual-Studio.";
            Console.WriteLine(ex.Message);
        }
    }
    else if (command.Contains("открой rider"))
    {
        try
        {
            Process.Start("rider64.exe");
            responseText = "Открываю Rider";
            tts = "Открываю Райдер";
        }
        catch (Exception ex)
        {
            responseText = "Не удалось открыть Rider.";
            tts = "Не удалось открыть Райдер.";
            Console.WriteLine(ex.Message);
        }
    }
    else if (command.Contains("открой телеграм") || command.Contains("открой telegram"))
    {
        try
        {
            Process.Start(@"C:\Users\Shxdw\AppData\Roaming\Telegram Desktop\Telegram.exe");
            responseText = "Открываю Телеграм";
            tts = "Открываю телегр+ам";
        }
        catch (Exception ex)
        {
            responseText = "Не удалось открыть Телеграм.";
            tts = "Не удалось открыть телегр+ам.";
            Console.WriteLine(ex.Message);
        }
    }
    else if (command.Contains("открой vpn") || command.Contains("включи vpn") || command.Contains("открой happ"))
    {
        try
        {
            Process.Start(@"C:\Program Files\FlyFrogLLC\Happ\Happ.exe");
            responseText = "Запускаю VPN";
            tts = "Запускаю ви пи эн";
        }
        catch (Exception ex)
        {
            responseText = "Не удалось открыть VPN.";
            tts = "Не удалось открыть ви пи эн.";
            Console.WriteLine(ex.Message);
        }
    }
    
    else if (command.Contains("открой браузер") || command.Contains("открой google"))
    {
        try
        {
            Process.Start(@"C:\Program Files\Google\Chrome\Application\chrome.exe");
            responseText = "Запускаю Браузер.";
            tts = "Запускаю Браузер";
        }
        catch (Exception ex)
        {
            responseText = "Не удалось открыть Браузер.";
            tts = "Не удалось открыть Браузер.";
            Console.WriteLine(ex.Message);
        }
    }
    
    
    else if (command.Contains("открой стим") || command.Contains("открой steam"))
    {
        try
        {
            Process.Start(@"C:\Program Files (x86)\Steam\steam.exe");
            responseText = "Запускаю Steam.";
            tts = "Запускаю Стим";
        }
        catch (Exception ex)
        {
            responseText = "Не удалось открыть Стим.";
            tts = "Не удалось открыть Стим.";
            Console.WriteLine(ex.Message);
        }
    }
    
    else if (command.Contains("открой дискорд") || command.Contains("открой discord"))
    {
        try
        {
            Process.Start(@"C:\Users\Shxdw\AppData\Local\Discord\Update.exe --processStart Discord.exe");
            responseText = "Запускаю Discord.";
            tts = "Запускаю Discord.";
        }
        catch (Exception ex)
        {
            responseText = "Не удалось открыть Discord.";
            tts = "Не удалось открыть Discord.";
            Console.WriteLine(ex.Message);
        }
    }
    
    else if (command.Contains("открой visual studio code") || command.Contains("открой вс код"))
    {
        try
        {
            Process.Start("Code.exe");
            responseText = "Запускаю Visual Studio Code.";
            tts = "Запускаю Visual Studio Code.";
        }
        catch (Exception ex)
        {
            responseText = "Не удалось открыть Visual Studio Code.";
            tts = "Не удалось открыть Visual Studio Code.";
            Console.WriteLine(ex.Message);
        }
    }

    var response = new
    {
        response = new
        {
            text = responseText,
            tts = tts,
            end_session = false
        },
        version = "1.0"
    };

    return Results.Json(response);
});

app.Run();

public class AliceRequest
{
    public Request? Request { get; set; }
}

public class Request
{
    public string? Command { get; set; }
}