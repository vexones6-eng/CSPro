using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Cspro;

public record Game(string Name, string Path, string Id);

public static class Pc
{
    static string Special(Environment.SpecialFolder f) => Environment.GetFolderPath(f);
    static bool Within(string path, string root) => root.Length > 0 && (path.Equals(root, StringComparison.OrdinalIgnoreCase)
        || path.StartsWith(Path.TrimEndingDirectorySeparator(root) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase));

    public static Listing List(string path)
    {
        if (path == "") return new(DriveInfo.GetDrives().Where(d => d.IsReady && (OperatingSystem.IsWindows() || d.Name == "/"))
            .Select(d => new Item(d.Name, true, d.TotalSize - d.AvailableFreeSpace, DateTime.UtcNow)).ToList(), false);
        var items = new DirectoryInfo(path).EnumerateFileSystemInfos("*", new EnumerationOptions { IgnoreInaccessible = true })
            .Select(e => new Item(e.FullName, e is DirectoryInfo, e is FileInfo f ? f.Length : 0, e.LastWriteTimeUtc))
            .OrderByDescending(i => i.Folder).ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase).Take(3001).ToList();
        return new(items.Take(3000).ToList(), items.Count > 3000);
    }

    static void Guard(string path, string library)
    {
        var windows = Special(Environment.SpecialFolder.Windows);
        string[] keep = [windows, Special(Environment.SpecialFolder.ProgramFiles), Special(Environment.SpecialFolder.ProgramFilesX86),
            Special(Environment.SpecialFolder.CommonApplicationData), Special(Environment.SpecialFolder.UserProfile), library, Organizer.DataDir, Environment.ProcessPath!];
        if (Path.GetDirectoryName(path) == null || Within(path, windows) || keep.Any(k => Within(k, path)))
            throw new IOException("This is a protected system or cspro folder.");
    }

    static string Free(string path)
    {
        var (dir, name, ext) = (Path.GetDirectoryName(path)!, Path.GetFileNameWithoutExtension(path), Path.GetExtension(path));
        for (var n = 2; Path.Exists(path); n++) path = Path.Combine(dir, $"{name} ({n}){ext}");
        return path;
    }

    static void Copy(string from, string to)
    {
        if (File.Exists(from)) { File.Copy(from, to); return; }
        var source = new DirectoryInfo(from);
        if (source.LinkTarget != null) throw new IOException("Folders containing links cannot be copied.");
        Directory.CreateDirectory(to);
        foreach (var e in source.EnumerateFileSystemInfos("*", new EnumerationOptions { AttributesToSkip = 0 }))
            Copy(e.FullName, Path.Combine(to, e.Name));
    }

    public static void Run(string op, string path, string arg, string library)
    {
        path = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
        string Child() => arg.Length > 0 && arg == Path.GetFileName(arg) && arg is not ("." or "..")
            ? Path.Combine(path, arg) : throw new IOException("Invalid name.");
        switch (op)
        {
            case "open": Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); break;
            case "mkdir": Directory.CreateDirectory(Free(Child())); break;
            case "mkfile": new FileStream(Child(), FileMode.CreateNew).Dispose(); break;
            case "rename":
                Guard(path, library);
                var named = Path.Combine(Path.GetDirectoryName(path)!, Path.GetFileName(arg));
                if (Directory.Exists(path)) Directory.Move(path, named); else File.Move(path, named);
                break;
            case "copy" or "move":
                if (op == "move") Guard(path, library);
                if (Within(Path.GetFullPath(arg), path)) throw new IOException("A folder cannot go inside itself.");
                var to = Free(Path.Combine(arg, Path.GetFileName(path)));
                if (op == "move" && Path.GetPathRoot(path) == Path.GetPathRoot(to))
                {
                    if (Directory.Exists(path)) Directory.Move(path, to); else File.Move(path, to);
                    break;
                }
                try { Copy(path, to); }
                catch
                {
                    if (Directory.Exists(to)) Directory.Delete(to, true);
                    throw;
                }
                if (op == "move") { if (Directory.Exists(path)) Directory.Delete(path, true); else File.Delete(path); }
                break;
            case "delete":
                Guard(path, library);
                Recycle(path);
                break;
        }
    }

    static void Recycle(string path)
    {
        if (!OperatingSystem.IsWindows())
        {
            var trash = Directory.CreateDirectory(Path.Combine(Organizer.DataDir, "Trash")).FullName;
            var to = Free(Path.Combine(trash, Path.GetFileName(path)));
            if (Directory.Exists(path)) Directory.Move(path, to); else File.Move(path, to);
            return;
        }
        if (new DriveInfo(Path.GetPathRoot(path)!).DriveType != DriveType.Fixed) throw new IOException("This drive has no Recycle Bin.");
        var kind = Directory.Exists(path) ? "Directory" : "File";
        var info = new ProcessStartInfo("powershell") { CreateNoWindow = true };
        info.Environment["SHELF_PATH"] = path;
        foreach (var a in new[] { "-NoProfile", "-STA", "-Command", $"Add-Type -AssemblyName Microsoft.VisualBasic;[Microsoft.VisualBasic.FileIO.FileSystem]::Delete{kind}($env:SHELF_PATH,'AllDialogs','SendToRecycleBin')" })
            info.ArgumentList.Add(a);
        using var process = Process.Start(info)!;
        process.WaitForExit();
        if (Path.Exists(path)) throw new IOException("Not deleted.");
    }

    public static string SteamDir => OperatingSystem.IsWindows()
        ? Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam")?.GetValue("SteamPath") as string ?? "" : "";

    public static List<Game> Games(string folder)
    {
        Directory.CreateDirectory(folder);
        void Link(string name, string url)
        {
            var file = Path.Combine(folder, string.Concat(name.Split(Path.GetInvalidFileNameChars())) + ".url");
            if (!File.Exists(file)) File.WriteAllText(file, $"[InternetShortcut]\r\nURL={url}\r\n");
        }
        try
        {
            var vdf = Path.Combine(SteamDir, "steamapps", "libraryfolders.vdf");
            if (SteamDir != "" && File.Exists(vdf))
                foreach (Match lib in Regex.Matches(File.ReadAllText(vdf), "\"path\"\\s+\"(.+?)\""))
                {
                    var apps = Path.Combine(lib.Groups[1].Value.Replace(@"\\", @"\"), "steamapps");
                    if (!Directory.Exists(apps)) continue;
                    foreach (var manifest in Directory.GetFiles(apps, "appmanifest_*.acf"))
                    {
                        var text = File.ReadAllText(manifest);
                        var id = Regex.Match(text, "\"appid\"\\s+\"(\\d+)\"").Groups[1].Value;
                        var name = Regex.Match(text, "\"name\"\\s+\"(.+?)\"").Groups[1].Value;
                        if (id != "" && name != "" && !Regex.IsMatch(name, "Redistributable|Proton|Steam Linux Runtime"))
                            Link(name, "steam://rungameid/" + id);
                    }
                }
            var epic = Path.Combine(Special(Environment.SpecialFolder.CommonApplicationData), "Epic", "EpicGamesLauncher", "Data", "Manifests");
            if (Directory.Exists(epic))
                foreach (var item in Directory.GetFiles(epic, "*.item"))
                {
                    using var json = JsonDocument.Parse(File.ReadAllText(item));
                    Link(json.RootElement.GetProperty("DisplayName").GetString()!,
                        $"com.epicgames.launcher://apps/{json.RootElement.GetProperty("AppName").GetString()}?action=launch&silent=true");
                }
        }
        catch (Exception e) { Console.Error.WriteLine(e.Message); }
        return Directory.GetFiles(folder).Where(f => f.EndsWith(".url") || f.EndsWith(".lnk")).Order()
            .Select(f => new Game(Path.GetFileNameWithoutExtension(f), f,
                f.EndsWith(".url") ? Regex.Match(File.ReadAllText(f), @"rungameid/(\d+)").Groups[1].Value : "")).ToList();
    }

    public static string? Cover(string id)
    {
        if (!long.TryParse(id, out _) || SteamDir == "") return null;
        var cache = Path.Combine(SteamDir, "appcache", "librarycache");
        var flat = Path.Combine(cache, id + "_library_600x900.jpg");
        if (File.Exists(flat)) return flat;
        var dir = Path.Combine(cache, id);
        return Directory.Exists(dir) ? Directory.EnumerateFiles(dir, "library_600x900.jpg", SearchOption.AllDirectories).FirstOrDefault() : null;
    }
}
