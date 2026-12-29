using System.Diagnostics;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Cspro;

const string Address = "http://localhost:47615/";
var background = args.Contains("--background");

Directory.CreateDirectory(Organizer.DataDir);
var tokenFile = Path.Combine(Organizer.DataDir, "token");
if (!File.Exists(tokenFile)) File.WriteAllText(tokenFile, Convert.ToHexString(RandomNumberGenerator.GetBytes(16)));
if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(tokenFile, UnixFileMode.UserRead | UnixFileMode.UserWrite);
var token = File.ReadAllText(tokenFile);
var page = $"{Address}?t={token}";

var listener = new HttpListener();
listener.Prefixes.Add(Address);
try { listener.Start(); }
catch
{
    if (!background)
    {
        var existing = OperatingSystem.IsWindows() ? FindWindow("Chrome_WidgetWin_1", "cspro") : 0;
        if (existing != 0) { ShowWindow(existing, 9); SetForegroundWindow(existing); }
        else OpenWindow(page);
    }
    return;
}

var organizer = new Organizer();
var gate = new Lock();
Tray.Start();
if (organizer.Config.Enabled) SetAutostart(organizer.Config.Autostart);
try { Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.BelowNormal; } catch { }

var snapshot = Snapshot([]);
_ = Task.Run(async () =>
{
    for (var tick = 0; ; tick++)
    {
        var clock = Stopwatch.StartNew();
        try
        {
            lock (gate)
            {
                var plan = organizer.Plan();
                if (organizer.Config.Enabled && organizer.Scanned)
                {
                    if (tick % 15 == 0) organizer.TrackPlayback(15);
                    if (plan.Count > 0 || tick % 60 == 0)
                    {
                        organizer.Apply(plan);
                        organizer.CreateFolders();
                        plan = organizer.Plan();
                    }
                }
                snapshot = Snapshot(plan);
            }
        }
        catch (Exception e) { Console.Error.WriteLine(e.Message); }
        await Task.Delay(TimeSpan.FromMilliseconds(Math.Max(1000, clock.ElapsedMilliseconds * 3)));
    }
});

if (!background) OpenWindow(page);

while (true)
{
    var context = await listener.GetContextAsync();
    try { Handle(context); }
    catch (Exception e)
    {
        Console.Error.WriteLine(e.Message);
        context.Response.Abort();
    }
}

void Handle(HttpListenerContext context)
{
    var request = context.Request;
    var path = request.Url!.AbsolutePath;

    if (path == "/" && request.QueryString["t"] == token)
    {
        Reply(context, "text/html", Ui.Html);
        return;
    }
    if (path == "/room.js") // the 3D workshop: static code, no user data
    {
        using var script = typeof(Ui).Assembly.GetManifestResourceStream("room.js")!;
        context.Response.ContentType = "text/javascript; charset=utf-8";
        context.Response.ContentLength64 = script.Length;
        script.CopyTo(context.Response.OutputStream);
        context.Response.Close();
        return;
    }
    if (path == "/cover" && request.QueryString["t"] == token)
    {
        if (Pc.Cover(request.QueryString["id"] ?? "") is { } image)
        {
            context.Response.ContentType = "image/jpeg";
            context.Response.Close(File.ReadAllBytes(image), true);
        }
        else { context.Response.StatusCode = 404; context.Response.Close(); }
        return;
    }
    if (request.HttpMethod != "POST" || request.Headers["X-Token"] != token)
    {
        context.Response.StatusCode = 403;
        context.Response.Close();
        return;
    }
    if (path == "/api/quit")
    {
        Reply(context, "application/json", "{}");
        Environment.Exit(0);
    }

    if (path == "/api/browse")
    {
        Reply(context, "text/plain", PickFolder());
        return;
    }

    if (path == "/api/testtoast")
    {
        var corner = JsonSerializer.Deserialize(request.InputStream, Json.Default.ListString) is [var chosen]
            && chosen is "top-left" or "top-right" or "bottom-left" or "bottom-right" ? chosen : "top-right";
        if (OperatingSystem.IsWindows()) File.WriteAllText(Path.Combine(Organizer.DataDir, "toast.test"), corner);
        Reply(context, "text/plain", OperatingSystem.IsWindows() ? "windows" : "other");
        return;
    }

    if (path == "/api/loose")
    {
        lock (gate) Reply(context, "application/json", JsonSerializer.Serialize(organizer.LooseFolders(), Json.Default.ListLoose));
        return;
    }
    if (path == "/api/pc")
    {
        var a = JsonSerializer.Deserialize(request.InputStream, Json.Default.ListString)!;
        var library = organizer.Root;
        _ = Task.Run(() => // long copies must not freeze the app
        {
            try
            {
                if (a[0] == "list") Reply(context, "application/json", JsonSerializer.Serialize(Pc.List(a[1]), Json.Default.Listing));
                else { Pc.Run(a[0], a[1], a[2], library); Reply(context, "text/plain", ""); }
            }
            catch (Exception e)
            {
                context.Response.StatusCode = 400;
                Reply(context, "text/plain", e.Message);
            }
        });
        return;
    }
    if (path == "/api/games")
    {
        lock (gate) Reply(context, "application/json", JsonSerializer.Serialize(Pc.Games(Path.Combine(organizer.Root, "Games")), Json.Default.ListGame));
        return;
    }
    if (path == "/api/index")
    {
        Reply(context, "application/json", JsonSerializer.Serialize(organizer.Index(), Json.Default.Listing));
        return;
    }
    if (path is "/api/list" or "/api/open")
    {
        var relative = new StreamReader(request.InputStream, Encoding.UTF8).ReadToEnd();
        if (path == "/api/list")
        {
            Reply(context, "application/json", JsonSerializer.Serialize(organizer.List(relative), Json.Default.Listing));
            return;
        }
        if (organizer.Resolve(relative) is { } target && Path.Exists(target))
        {
            try { Process.Start(new ProcessStartInfo(target) { UseShellExecute = true }); }
            catch (Exception e)
            {
                Console.Error.WriteLine(e.Message);
                context.Response.StatusCode = 500;
            }
        }
        else context.Response.StatusCode = 404;
        Reply(context, "text/plain", "");
        return;
    }

    if (path == "/api/state")
    {
        Reply(context, "application/json", snapshot);
        return;
    }
    lock (gate)
    {
        var config = organizer.Config;
        switch (path)
        {
            case "/api/apply":
                config.Enabled = true;
                config.Version = 3;
                organizer.Plan();
                organizer.CreateFolders();
                organizer.Save();
                SetAutostart(config.Autostart);
                organizer.Apply(organizer.Plan());
                break;
            case "/api/pause":
                config.Enabled = false;
                organizer.Save();
                break;
            case "/api/sort":
                organizer.Apply(organizer.Plan());
                break;
            case "/api/gather":
                organizer.Gather(JsonSerializer.Deserialize(request.InputStream, Json.Default.ListString)!);
                break;
            case "/api/undo":
                organizer.Undo();
                break;
            case "/api/theme":
                var picked = JsonSerializer.Deserialize(request.InputStream, Json.Default.ListString)!;
                if (picked is [var name] && name is "aurora" or "paper" or "blueprint" or "arcade" or "graphite" or "system")
                {
                    config.Theme = name;
                    organizer.Save();
                }
                break;
            case "/api/settings":
                var next = JsonSerializer.Deserialize(request.InputStream, Json.Default.Config)!;
                next.Enabled = config.Enabled;
                next.Version = config.Version;
                next.Theme = config.Theme;
                next.DelayMinutes = Math.Clamp(next.DelayMinutes, 1, 1440);
                var old = organizer.Root;
                if (next.Library.Trim() is { Length: > 0 } chosen && !Path.IsPathFullyQualified(chosen)) next.Library = config.Library;
                next.Previous = config.Previous;
                organizer.Config = next;
                if (!string.Equals(organizer.Root, old, StringComparison.OrdinalIgnoreCase)) next.Previous = old;
                organizer.Save();
                SetAutostart(next.Autostart);
                break;
        }

        snapshot = Snapshot(organizer.Plan());
        Reply(context, "application/json", snapshot);
    }
}

string Snapshot(List<Move> plan)
{
    var history = organizer.History();
    var state = new State(organizer.Config, plan.Take(5000).ToList(),
        history.TakeLast(300).Reverse().ToList(),
        history.Count(e => e.Kind is "Move" or "Game" or "App"),
        history.Count(e => e.Kind == "Duplicate"),
        history.Count(e => e.Kind == "Watched"),
        history.Count(e => e.Kind == "Game"),
        organizer.Root, organizer.Drives, organizer.Folders());
    return JsonSerializer.Serialize(state, Json.Default.State);
}

[DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern nint FindWindow(string type, string title);
[DllImport("user32.dll")] static extern bool ShowWindow(nint window, int command);
[DllImport("user32.dll")] static extern bool SetForegroundWindow(nint window);

static void Reply(HttpListenerContext context, string type, string body)
{
    var bytes = Encoding.UTF8.GetBytes(body);
    context.Response.ContentType = type + "; charset=utf-8";
    context.Response.Headers["Cache-Control"] = "no-store";
    context.Response.Close(bytes, true);
}

static string PickFolder()
{
    if (!OperatingSystem.IsWindows()) return "";
    const string script = "[Console]::OutputEncoding=[Text.Encoding]::UTF8;Add-Type -AssemblyName System.Windows.Forms;$o=New-Object Windows.Forms.Form -Property @{TopMost=$true};$d=New-Object Windows.Forms.FolderBrowserDialog;if($d.ShowDialog($o) -eq 'OK'){$d.SelectedPath}";
    var info = new ProcessStartInfo("powershell") { RedirectStandardOutput = true, CreateNoWindow = true, StandardOutputEncoding = Encoding.UTF8 };
    foreach (var arg in new[] { "-NoProfile", "-STA", "-Command", script }) info.ArgumentList.Add(arg);
    using var process = Process.Start(info)!;
    return process.StandardOutput.ReadToEnd().Trim();
}

static void OpenWindow(string url)
{
    try
    {
        if (OperatingSystem.IsWindows())
        {
            try { Process.Start(new ProcessStartInfo("msedge", $"--app={url}") { UseShellExecute = true }); }
            catch { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
        }
        else Process.Start(OperatingSystem.IsMacOS() ? "open" : "xdg-open", url);
    }
    catch (Exception e) { Console.Error.WriteLine($"Open this address: {url} ({e.Message})"); }
}

static void SetAutostart(bool on)
{
    var app = Environment.ProcessPath!;
    var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    if (OperatingSystem.IsWindows())
    {
        using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run");
        if (on) key.SetValue("cspro", $"\"{app}\" --background");
        else key.DeleteValue("cspro", false);
        key.DeleteValue("Shelf", false);
        return;
    }
    var file = OperatingSystem.IsMacOS()
        ? Path.Combine(home, "Library/LaunchAgents/com.shelf.app.plist")
        : Path.Combine(home, ".config/autostart/shelf.desktop");
    if (!on) { if (File.Exists(file)) File.Delete(file); return; }
    Directory.CreateDirectory(Path.GetDirectoryName(file)!);
    File.WriteAllText(file, OperatingSystem.IsMacOS()
        ? $"""
          <?xml version="1.0" encoding="UTF-8"?>
          <plist version="1.0"><dict>
          <key>Label</key><string>com.shelf.app</string>
          <key>ProgramArguments</key><array><string>{WebUtility.HtmlEncode(app)}</string><string>--background</string></array>
          <key>RunAtLoad</key><true/>
          </dict></plist>
          """
        : $"""
          [Desktop Entry]
          Type=Application
          Name=cspro
          Exec="{app}" --background
          Terminal=false
          """);
}

public record State(Config Config, List<Move> Plan, List<Entry> Log, int Sorted, int Duplicates, int Watched, int Games, string Library, Dictionary<string, int> Drives, Dictionary<string, int> Folders);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(Config))]
[JsonSerializable(typeof(Entry))]
[JsonSerializable(typeof(State))]
[JsonSerializable(typeof(List<Loose>))]
[JsonSerializable(typeof(Listing))]
[JsonSerializable(typeof(List<Game>))]
[JsonSerializable(typeof(List<string>))]
[JsonSerializable(typeof(Dictionary<string, double>))]
partial class Json : JsonSerializerContext;
