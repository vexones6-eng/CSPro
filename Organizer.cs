using System.Buffers.Binary;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Cspro;

public record Move(string From, string To, string Kind);
public record Loose(string Name, bool Fragile);
public record Item(string Name, bool Folder, long Size, DateTime Modified);
public record Listing(List<Item> Items, bool More);
public record Entry(long Run, DateTime Time, string From, string To, string Kind);

public class Config
{
    public bool Enabled { get; set; }
    public bool Autostart { get; set; } = true;
    public bool WholeDrives { get; set; } = true;
    public int DelayMinutes { get; set; } = 1;
    public string Corner { get; set; } = "top-right";
    public string Theme { get; set; } = "aurora";
    public string Library { get; set; } = "";
    public string Extra { get; set; } = "";
    public string Excluded { get; set; } = "";
    public bool CleanEmpty { get; set; } = true;
    public string Previous { get; set; } = "";
    public int Version { get; set; }
}

public partial class Organizer
{
    static string Named(string parent, string suffix = "")
    {
        var legacy = Path.Combine(parent, "Shelf" + suffix);
        return Directory.Exists(legacy) ? legacy : Path.Combine(parent, "cspro" + suffix);
    }

    public static readonly string DataDir = Named(Folder(Environment.SpecialFolder.LocalApplicationData));
    static readonly string Home = Folder(Environment.SpecialFolder.UserProfile);
    static readonly StringComparer Paths = OperatingSystem.IsLinux() ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase;
    static readonly string ConfigFile = Path.Combine(DataDir, "config.json");
    static readonly string JournalFile = Path.Combine(DataDir, "journal.jsonl");
    static readonly string PlaybackFile = Path.Combine(DataDir, "playback.json");

    const string VideoTypes = ".mp4.mkv.avi.mov.wmv.webm.m4v.flv.mpg.mpeg.3gp.ogv.rmvb.divx.";
    const string AudioTypes = ".mp3.flac.m4a.wav.ogg.aac.wma.opus.aiff.m4b.ape.wv.amr.mid.";
    const string ImageTypes = ".jpg.jpeg.png.gif.webp.bmp.heic.svg.tif.tiff.ico.avif.jfif.raw.cr2.nef.arw.dng.";
    const string ArchiveTypes = ".zip.rar.7z.tar.gz.xz.bz2.tgz.zst.cab.lzma.lz.lzh.arj.001.r00.r01.";
    const string SetupTypes = ".exe.msi.dmg.pkg.deb.rpm.appimage.apk.iso.msix.msixbundle.appx.appxbundle.msu.xapk.apks.apkm.aab.ipa.img.run.snap.flatpak.jar.";
    const string KeepTypes = ".lnk.url.ini.tmp.crdownload.part.download.partial.aria2.dll.sys.bat.cmd.ps1.";
    const string RomTypes = ".nes.sfc.smc.gb.gbc.gba.nds.3ds.cia.n64.z64.v64.nsp.xci.wbfs.rvz.gcm.cso.pbp.chd.mcworld.mcpack.mcaddon.osz.";
    const string CompanionTypes = ".srt.ass.vtt.sub.idx.bin.mtl.";
    const string ModelTypes = ".blend.fbx.obj.stl.3mf.glb.gltf.dae.3ds.ply.bbmodel.";
    const string ModelExtras = ".mtl.bin.png.jpg.jpeg.tga.dds.exr.hdr.tif.txt.blend1.";
    const string AnywhereTypes = ".pdf.doc.docx.xls.xlsx.ppt.pptx.odt.ods.odp.epub.zip.rar.7z.msi.apk.xapk.iso.psd.ai.fig.xd.sketch.";
    const string StayTypes = ".lnk.url.sys.tmp.crdownload.part.download.partial.aria2.";
    const string ProgramTypes = ".exe.dll.bat.cmd.ps1.ini.";
    List<string> modelFolders = [];

    public Config Config { get; set; } = new();
    readonly Dictionary<(string, long, DateTime), string> hashes = new();
    readonly Dictionary<string, double> playback = new(Paths);

    List<string> driveFiles = [];
    DateTime driveScan;
    string? picked;
    public Dictionary<string, int> Drives { get; private set; } = [];

    public string Root => Config.Library.Trim() is { Length: > 0 } set ? set
        : picked ?? Named(OperatingSystem.IsWindows() ? Path.GetPathRoot(Home)! : Home);

    void Pick(List<string> skip)
    {
        IEnumerable<string> found = driveFiles;
        if (!(Config.WholeDrives && OperatingSystem.IsWindows()))
        {
            var options = new EnumerationOptions { IgnoreInaccessible = true, RecurseSubdirectories = true };
            found = Lines(Config.Extra).Prepend(Path.Combine(Home, "Downloads")).Prepend(Folder(Environment.SpecialFolder.MyVideos))
                .Where(Directory.Exists).SelectMany(d => Directory.EnumerateFiles(d, "*", options));
        }
        Drives = found.Where(f => Is(f, VideoTypes) && !skip.Any(s => Inside(f, s))).Distinct(Paths)
            .GroupBy(f => Path.GetPathRoot(f)!, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.Count());
        var best = Drives.OrderByDescending(d => d.Value).Select(d => d.Key).FirstOrDefault();
        picked = OperatingSystem.IsWindows() && best != null ? Named(best) : null;
    }

    public Organizer()
    {
        try { Config = JsonSerializer.Deserialize(File.ReadAllText(ConfigFile), Json.Default.Config) ?? new(); } catch { }
        try
        {
            foreach (var p in JsonSerializer.Deserialize(File.ReadAllText(PlaybackFile), Json.Default.DictionaryStringDouble)!)
                playback[p.Key] = p.Value;
        }
        catch { }
        if (Config.Version < 3)
        {
            (Config.Enabled, Config.DelayMinutes, Config.Version) = (true, 1, 3);
            Save();
        }
    }

    string Place => OperatingSystem.IsWindows() ? Path.GetPathRoot(Root)! : Path.GetDirectoryName(Root)!;

    public List<Loose> LooseFolders()
    {
        var options = new EnumerationOptions { IgnoreInaccessible = true, AttributesToSkip = FileAttributes.Hidden | FileAttributes.System | FileAttributes.ReparsePoint };
        var special = Enum.GetValues<Environment.SpecialFolder>().Select(Folder).ToList();
        return Directory.EnumerateDirectories(Place, "*", options)
            .Where(d => !Inside(Root, d) && Path.GetFileName(d) != "Users" && !SystemFolder().IsMatch(Path.GetFileName(d))
                && !special.Any(s => s.Length > 0 && Inside(s, d)) && !Lines(Config.Excluded).Any(s => Inside(d, s) || Inside(s, d)))
            .Select(d => new Loose(Path.GetFileName(d), Fragile(d))).ToList();
    }

    static bool Fragile(string dir)
    {
        try
        {
            var options = new EnumerationOptions { IgnoreInaccessible = true, RecurseSubdirectories = true, MaxRecursionDepth = 3, AttributesToSkip = 0 };
            return Directory.EnumerateFileSystemEntries(dir, "*", options).Any(e => ProgramMarker().IsMatch(Path.GetFileName(e)));
        }
        catch { return true; }
    }

    public void Gather(List<string> names)
    {
        var taken = new HashSet<string>(Paths);
        Apply(LooseFolders().Where(f => names.Contains(f.Name))
            .Select(f => new Move(Path.Combine(Place, f.Name), Unique(Path.Combine(Root, "Folders", f.Name), taken), "Folder")).ToList());
    }

    public void CreateFolders()
    {
        if (Config.Library.Trim().Length == 0 && picked != null) Config.Library = picked;
        foreach (var name in Categories) Directory.CreateDirectory(Lib(name));
        LinkPrograms();
    }

    void LinkPrograms()
    {
        if (!OperatingSystem.IsWindows()) return;
        var all = new EnumerationOptions { IgnoreInaccessible = true, RecurseSubdirectories = true };
        var sources = new[] { Environment.SpecialFolder.CommonPrograms, Environment.SpecialFolder.Programs,
            Environment.SpecialFolder.CommonDesktopDirectory, Environment.SpecialFolder.DesktopDirectory };
        foreach (var link in sources.Select(Folder).Where(Directory.Exists).SelectMany(d => Directory.EnumerateFiles(d, "*", all)))
        {
            try
            {
                if (!Is(link, ".lnk.url.") || Helper().IsMatch(Path.GetFileNameWithoutExtension(link))) continue;
                var bytes = File.ReadAllBytes(link);
                var game = GameLink().IsMatch(Encoding.Latin1.GetString(bytes))
                    || GameLink().IsMatch(Encoding.Unicode.GetString(bytes)) || GameLink().IsMatch(Encoding.Unicode.GetString(bytes.AsSpan(1)));
                if (Is(link, ".url.") && !game) continue;
                var to = Path.Combine(game ? Games : Apps, Path.GetFileName(link));
                if (!File.Exists(to)) File.Copy(link, to);
            }
            catch (Exception e) { Console.Error.WriteLine(e.Message); }
        }
    }

    public Dictionary<string, int> Folders() => Categories.Append("Folders").ToDictionary(n => n, n =>
    {
        if (!Directory.Exists(Lib(n))) return 0;
        var options = new EnumerationOptions { IgnoreInaccessible = true, RecurseSubdirectories = n is not ("Apps" or "Games") };
        return n is "Apps" or "Games" ? Directory.EnumerateFileSystemEntries(Lib(n), "*", options).Count()
            : Directory.EnumerateFiles(Lib(n), "*", options).Count();
    });

    public string? Resolve(string relative)
    {
        var category = relative.Split('/')[0];
        if (category != "Folders" && !Categories.Contains(category)) return null;
        var full = Path.GetFullPath(Path.Combine(Root, relative));
        return Inside(full, Path.GetFullPath(Lib(category))) ? full : null;
    }

    public Listing List(string relative)
    {
        if (Resolve(relative) is not { } dir || !Directory.Exists(dir)) return new([], false);
        var options = new EnumerationOptions { IgnoreInaccessible = true, AttributesToSkip = FileAttributes.Hidden | FileAttributes.System };
        var items = new List<Item>();
        foreach (var entry in new DirectoryInfo(dir).EnumerateFileSystemInfos("*", options))
        {
            try { items.Add(new(entry.Name, entry is DirectoryInfo, entry is FileInfo file ? file.Length : 0, entry.LastWriteTimeUtc)); }
            catch (IOException) { }
        }
        return new(items.OrderByDescending(i => i.Folder).ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase).Take(2000).ToList(), items.Count > 2000);
    }

    public Listing Index()
    {
        var options = new EnumerationOptions { IgnoreInaccessible = true, RecurseSubdirectories = true,
            AttributesToSkip = FileAttributes.Hidden | FileAttributes.System | FileAttributes.ReparsePoint };
        var items = new List<Item>();
        foreach (var dir in Categories.Append("Folders").Select(Lib).Where(Directory.Exists))
            foreach (var file in new DirectoryInfo(dir).EnumerateFiles("*", options))
            {
                if (items.Count == 50000) return new(items, true);
                try { items.Add(new(Path.GetRelativePath(Root, file.FullName).Replace(Path.DirectorySeparatorChar, '/'), false, file.Length, file.LastWriteTimeUtc)); }
                catch (IOException) { }
            }
        return new(items, false);
    }

    public void Save() => File.WriteAllText(ConfigFile, JsonSerializer.Serialize(Config, Json.Default.Config));

    static string Folder(Environment.SpecialFolder f) => Environment.GetFolderPath(f, Environment.SpecialFolderOption.DoNotVerify);
    string Lib(string name) => Path.Combine(Root, name);
    string Videos => Lib("Videos");
    string Music => Lib("Music");
    string Pictures => Lib("Pictures");
    string Documents => Lib("Documents");
    string Games => Lib("Games");
    string Installers => Lib("Installers");
    string Apps => Lib("Apps");
    public static readonly string[] Categories = "Apps|Games|Videos|Music|Pictures|Documents|3D Models|Installers|Archives|Design|Code|Fonts|Torrents|Other|Duplicates".Split('|');
    string Archives => Lib("Archives");
    string Duplicates => Lib("Duplicates");

    static bool Is(string path, string types) =>
        Path.GetExtension(path) is { Length: > 1 } e && types.Contains(e.ToLowerInvariant() + ".");

    static bool Inside(string path, string root) => root.Length > 0 &&
        (Paths.Equals(path, root) || path.StartsWith(Path.TrimEndingDirectorySeparator(root) + Path.DirectorySeparatorChar,
            OperatingSystem.IsLinux() ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase));

    static IEnumerable<string> Lines(string text) =>
        text.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Select(Path.TrimEndingDirectorySeparator);

    public List<Move> Plan(bool rescan = false)
    {
        if (rescan || DateTime.UtcNow - driveScan > TimeSpan.FromMinutes(30)) StartScan();
        if (pickNeeded) { pickNeeded = false; Pick(Lines(Config.Excluded).ToList()); Scanned = true; }
        var skip = Lines(Config.Excluded).Concat([Duplicates, Games, Installers, Archives, DataDir, Apps, Path.Combine(Root, "Folders")])
            .Concat(new[] { "Shelf Duplicates", "cspro Duplicates", "Games", "Installers", "Archives" }.Select(n => Path.Combine(Home, n))).ToList();
        var downloads = Path.Combine(Home, "Downloads");
        var roots = new List<(string Dir, bool Inbox)>
        {
            (downloads, true), (Folder(Environment.SpecialFolder.DesktopDirectory), true),
            (Videos, false), (Music, false),
            (Folder(Environment.SpecialFolder.MyVideos), false), (Folder(Environment.SpecialFolder.MyMusic), false),
            (Folder(Environment.SpecialFolder.MyPictures), false), (Folder(Environment.SpecialFolder.MyDocuments), false)
        };
        roots.AddRange(Lines(Config.Extra).Select(d => (d, false)));
        if (Config.Previous.Length > 0)
            roots.AddRange([(Path.Combine(Config.Previous, "Videos"), false), (Path.Combine(Config.Previous, "Music"), false)]);

        var files = new List<string>();
        var moves = new List<Move>();
        var seen = new HashSet<string>(Paths);
        var taken = new HashSet<string>(Paths);

        void Walk(string dir, bool inbox, int depth)
        {
            if (depth > 8 || skip.Any(s => Inside(dir, s))) return;
            var options = new EnumerationOptions
            {
                IgnoreInaccessible = true,
                AttributesToSkip = FileAttributes.Hidden | FileAttributes.System | FileAttributes.ReparsePoint
                    | FileAttributes.Offline | (FileAttributes)0x400000
            };
            foreach (var file in Directory.EnumerateFiles(dir, "*", options))
            {
                var media = Is(file, VideoTypes) || Is(file, AudioTypes);
                var loose = inbox && depth == 0 && !Is(file, KeepTypes) && !Is(file, CompanionTypes)
                    && (!Is(file, ".exe.appimage.jar.") || Paths.Equals(dir, downloads) || InstallerName().IsMatch(Path.GetFileName(file)));
                if ((media || loose) && seen.Add(file) && Ready(file)) files.Add(file);
            }
            foreach (var sub in Directory.EnumerateDirectories(dir, "*", options))
            {
                if (skip.Any(s => Inside(sub, s))) continue;
                var home = !inbox || depth != 0 ? null : IsGameFolder(sub) ? Games : IsProgramFolder(sub) ? Apps : null;
                if (home != null)
                {
                    if (seen.Add(sub) && !Running(sub) && Directory.EnumerateFiles(sub, "*", SearchOption.AllDirectories).All(Old))
                        moves.Add(new(sub, Unique(Path.Combine(home, Path.GetFileName(sub)), taken), home == Games ? "Game" : "App"));
                }
                else if (!IsProtected(sub)) Walk(sub, inbox, depth + 1);
            }
        }

        foreach (var (dir, inbox) in roots)
        {
            try { if (Directory.Exists(dir)) Walk(Path.TrimEndingDirectorySeparator(dir), inbox, 0); }
            catch (Exception e) { Console.Error.WriteLine(e.Message); }
        }

        if (Config.WholeDrives && OperatingSystem.IsWindows())
        {
            files.AddRange(driveFiles.Where(f => !skip.Any(s => Inside(f, s)) && File.Exists(f) && seen.Add(f) && Ready(f)));
        }

        if (Config.WholeDrives && OperatingSystem.IsWindows())
            foreach (var folder in modelFolders.Where(d => Directory.Exists(d) && !skip.Any(s => Inside(d, s))))
                if (Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).All(Old))
                    moves.Add(new(folder, Unique(Path.Combine(Lib("3D Models"), Path.GetFileName(folder)), taken), "Move"));

        var rootFiles = RootFiles().Where(f => !skip.Any(s => Inside(f, s))).ToHashSet(Paths);
        files.AddRange(rootFiles.Where(seen.Add));

        var extra = new HashSet<string>(Paths);
        var media = files.Where(f => Is(f, VideoTypes) || Is(f, AudioTypes) || Is(f, ImageTypes));
        foreach (var sameSize in media.GroupBy(f => new FileInfo(f).Length).Where(g => g.Count() > 1))
            foreach (var copies in sameSize.GroupBy(Hash).Where(g => g.Key.Length > 0 && g.Count() > 1))
                foreach (var copy in copies.OrderByDescending(f => Inside(f, Videos) || Inside(f, Music)).ThenBy(f => f.Length).Skip(1))
                    extra.Add(copy);

        var topics = files.Where(f => Is(f, VideoTypes)).GroupBy(Topic, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);

        foreach (var file in files)
        {
            var duplicate = extra.Contains(file);
            var program = rootFiles.Contains(file) && Is(file, ProgramTypes) && !InstallerName().IsMatch(Path.GetFileName(file));
            var dir = duplicate ? Duplicates : program ? Path.Combine(Apps, "Loose programs") : Target(file, topics);
            if (dir == null || Paths.Equals(dir, Path.GetDirectoryName(file))) continue;
            var to = Unique(Path.Combine(dir, Path.GetFileName(file)), taken);
            moves.Add(new(file, to, duplicate ? "Duplicate" : program ? "App" : Inside(to, Games) ? "Game" : "Move"));
            if (!duplicate) moves.AddRange(Companions(file, to, taken));
        }
        if (Config.CleanEmpty)
        {
            var tops = Config.WholeDrives && OperatingSystem.IsWindows()
                ? DriveInfo.GetDrives().Where(d => d.DriveType == DriveType.Fixed && d.IsReady).Select(d => d.RootDirectory.FullName)
                : roots.Select(r => r.Dir).Where(Directory.Exists).Distinct(Paths);
            foreach (var top in tops.ToList()) Sweep(top, 0, skip, moves);
        }
        return moves;
    }

    bool Sweep(string dir, int depth, List<string> skip, List<Move> moves)
    {
        var kept = false;
        try
        {
            var all = new EnumerationOptions { AttributesToSkip = 0 };
            var profiles = Path.GetDirectoryName(Home)!;
            foreach (var entry in new DirectoryInfo(dir).EnumerateFileSystemInfos("*", all))
            {
                if (Junk(entry.Name)) continue;
                var sub = entry.FullName;
                var enter = entry is DirectoryInfo && depth < 10
                    && (entry.Attributes & (FileAttributes.Hidden | FileAttributes.System | FileAttributes.ReparsePoint | FileAttributes.Offline)) == 0
                    && !SystemFolder().IsMatch(entry.Name) && !skip.Any(s => Inside(sub, s))
                    && (!Paths.Equals(dir, profiles) || Paths.Equals(sub, Home) || entry.Name == "Public")
                    && (Paths.Equals(sub, Home) || UserFolder().IsMatch(entry.Name) || !IsProtected(sub));
                if (!enter || !Sweep(sub, depth + 1, skip, moves)) kept = true;
            }
            if (kept || !Removable(dir) || !Old(new DirectoryInfo(dir))) return false;
        }
        catch { return false; }
        moves.Add(new(dir, "", "Empty"));
        return true;
    }

    static bool Junk(string name) => name is "Thumbs.db" or ".DS_Store";

    static bool IsEmpty(string dir) =>
        Directory.EnumerateFileSystemEntries(dir).All(e => Junk(Path.GetFileName(e)));

    bool Removable(string dir)
    {
        var parent = Path.GetDirectoryName(dir);
        if (parent == null || Paths.Equals(parent, Home) || Paths.Equals(parent, Path.GetDirectoryName(Home))
            || Path.GetFileName(parent) == "Public" || Paths.Equals(parent, Root)
            || Paths.Equals(parent, Path.GetPathRoot(dir)) || Inside(dir, Path.Combine(Root, "Folders"))) return false;
        return !Enum.GetValues<Environment.SpecialFolder>().Select(Folder).Concat(Lines(Config.Extra)).Append(Root).Append(Home)
            .Any(k => Paths.Equals(dir, k)) && !Lines(Config.Excluded).Any(s => Inside(dir, s));
    }

    static void Remove(string dir)
    {
        foreach (var junk in Directory.GetFiles(dir)) File.Delete(junk);
        Directory.Delete(dir);
    }

    List<string> RootFiles()
    {
        var found = new List<string>();
        if (!(Config.WholeDrives && OperatingSystem.IsWindows())) return found;
        var system = Path.GetPathRoot(Environment.SystemDirectory)!;
        var options = new EnumerationOptions
        {
            IgnoreInaccessible = true,
            AttributesToSkip = FileAttributes.Hidden | FileAttributes.System | FileAttributes.ReparsePoint
                | FileAttributes.Offline | (FileAttributes)0x400000
        };
        foreach (var drive in DriveInfo.GetDrives().Where(d => d.DriveType == DriveType.Fixed && d.IsReady))
        {
            var top = drive.RootDirectory.FullName;
            if (Paths.Equals(top, system)) continue;
            try
            {
                var busy = Busy(top);
                found.AddRange(Directory.EnumerateFiles(top, "*", options).Where(f => !Is(f, StayTypes) && !Is(f, CompanionTypes)
                    && !(busy && Is(f, ProgramTypes)) && Old(f) && !File.Exists(f + ".part") && !File.Exists(f + ".aria2") && !Locked(f)));
            }
            catch (Exception e) { Console.Error.WriteLine(e.Message); }
        }
        return found;
    }

    int scanning;
    volatile bool pickNeeded;
    public bool Scanned { get; private set; }

    void StartScan()
    {
        if (Interlocked.Exchange(ref scanning, 1) == 1) return;
        driveScan = DateTime.UtcNow;
        var skip = Lines(Config.Excluded).Append(DataDir).Append(Root).ToList();
        new Thread(() =>
        {
            try { if (Config.WholeDrives && OperatingSystem.IsWindows()) ScanDrives(skip); }
            catch (Exception e) { Console.Error.WriteLine(e.Message); }
            finally { pickNeeded = true; scanning = 0; }
        }) { IsBackground = true, Priority = ThreadPriority.BelowNormal }.Start();
    }

    readonly Dictionary<string, (DateTime At, bool Busy)> busyDrives = new();
    bool Busy(string top)
    {
        if (!busyDrives.TryGetValue(top, out var seen) || DateTime.UtcNow - seen.At > TimeSpan.FromSeconds(15))
            busyDrives[top] = seen = (DateTime.UtcNow, Running(top, false));
        return seen.Busy;
    }

    void ScanDrives(List<string> skip)
    {
        var profiles = Path.GetDirectoryName(Home)!;
        var found = new List<string>();
        var models = new List<string>();
        var options = new EnumerationOptions
        {
            IgnoreInaccessible = true,
            AttributesToSkip = FileAttributes.Hidden | FileAttributes.System | FileAttributes.ReparsePoint
                | FileAttributes.Offline | (FileAttributes)0x400000
        };

        void Visit(string dir, int depth)
        {
            try
            {
                if (depth > 0 && !Paths.Equals(dir, Home) && !Paths.Equals(Path.GetDirectoryName(dir), Home)
                    && !UserFolder().IsMatch(Path.GetFileName(dir)) && Directory.EnumerateFiles(dir, "*", options).Any(f => Is(f, ModelTypes))
                    && Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories).All(f => Is(f, ModelTypes) || Is(f, ModelExtras)))
                {
                    models.Add(dir);
                    return;
                }
                foreach (var file in new DirectoryInfo(dir).EnumerateFiles("*", options))
                {
                    var n = file.Name;
                    if (Is(n, VideoTypes) && file.Length > 5 << 20 || Is(n, AudioTypes) && file.Length > 1 << 20
                        || Is(n, ImageTypes) && file.Length > 100 << 10 || Is(n, AnywhereTypes) || Is(n, ModelTypes) || Is(n, RomTypes)
                        || Is(n, ".exe.") && InstallerName().IsMatch(n))
                        found.Add(file.FullName);
                }
                if (depth >= 10) return;
                foreach (var sub in Directory.EnumerateDirectories(dir, "*", options))
                {
                    var name = Path.GetFileName(sub);
                    if (SystemFolder().IsMatch(name) || skip.Any(s => Inside(sub, s))) continue;
                    if (Paths.Equals(dir, profiles) && !Paths.Equals(sub, Home) && name != "Public") continue;
                    if (Paths.Equals(sub, Home) || UserFolder().IsMatch(name) || !IsProtected(sub)) Visit(sub, depth + 1);
                }
            }
            catch (Exception e) { Console.Error.WriteLine(e.Message); }
        }

        foreach (var drive in DriveInfo.GetDrives().Where(d => d.DriveType == DriveType.Fixed && d.IsReady))
            Visit(drive.RootDirectory.FullName, 0);
        driveFiles = found;
        modelFolders = models;
    }

    string? Target(string file, Dictionary<string, int> topics)
    {
        var name = Path.GetFileNameWithoutExtension(file);
        bool Arranged(string root) => Inside(file, root) && !Paths.Equals(Path.GetDirectoryName(file), root);

        string Keep(string from, string to) => Path.GetFullPath(Path.Combine(to, Path.GetRelativePath(from, Path.GetDirectoryName(file)!)));

        if (Is(file, VideoTypes))
        {
            if (Arranged(Videos)) return null;
            if (Config.Previous.Length > 0 && Arranged(Path.Combine(Config.Previous, "Videos")))
                return Keep(Path.Combine(Config.Previous, "Videos"), Videos);
            if (Arranged(Folder(Environment.SpecialFolder.MyVideos))) return Keep(Folder(Environment.SpecialFolder.MyVideos), Videos);
            if (Episode().Match(name) is { Success: true } m)
                return Path.Combine(Videos, "Series", Clean(m.Groups[1].Value, "Unknown"), $"Season {int.Parse(m.Groups[2].Value):00}");
            if (Camera().IsMatch(name)) return Path.Combine(Videos, "Camera");
            if (Recording().IsMatch(name)) return Path.Combine(Videos, "Recordings");
            if (Year().IsMatch(name)) return Path.Combine(Videos, "Movies");
            var topic = Topic(file);
            return topic.Length > 2 && topics.GetValueOrDefault(topic) > 1
                ? Path.Combine(Videos, "Collections", topic) : Path.Combine(Videos, "Other");
        }
        if (Is(file, AudioTypes))
        {
            if (Arranged(Music)) return null;
            if (Config.Previous.Length > 0 && Arranged(Path.Combine(Config.Previous, "Music")))
                return Keep(Path.Combine(Config.Previous, "Music"), Music);
            if (Arranged(Folder(Environment.SpecialFolder.MyMusic))) return Keep(Folder(Environment.SpecialFolder.MyMusic), Music);
            var artist = TagArtist(file) ?? ArtistInName().Match(name).Groups[1].Value;
            return Path.Combine(Music, artist.All(char.IsDigit) ? "Unsorted" : Clean(artist, "Unsorted"));
        }
        if (Is(file, ImageTypes) && Arranged(Folder(Environment.SpecialFolder.MyPictures)))
            return Keep(Folder(Environment.SpecialFolder.MyPictures), Pictures);
        if (Is(file, ImageTypes)) return Path.Combine(Pictures, File.GetLastWriteTime(file).ToString("yyyy-MM"));
        var ext = Path.GetExtension(file).ToLowerInvariant();
        if (Is(file, ModelTypes)) return Path.Combine(Lib("3D Models"), ext[1..].ToUpperInvariant());
        if (Is(file, RomTypes)) return Path.Combine(Games, "ROMs");
        if (Is(file, ArchiveTypes))
            return Path.Combine(Archives, ext switch
            {
                ".zip" => "ZIP",
                ".rar" or ".r00" or ".r01" => "RAR",
                ".7z" => "7z",
                _ => "Other"
            });
        if (Is(file, SetupTypes))
            return Path.Combine(Installers, GameName().IsMatch(name) ? "Games" : ext switch
            {
                ".apk" or ".xapk" or ".apks" or ".apkm" or ".aab" => "Android",
                ".iso" or ".img" => "Disc images",
                ".dmg" or ".pkg" or ".ipa" => "Apple",
                ".deb" or ".rpm" or ".appimage" or ".run" or ".snap" or ".flatpak" => "Linux",
                ".jar" => "Java",
                _ => "Windows"
            });
        if (DocumentKind(file) is { } kind) return Path.Combine(Documents, kind);
        return Lib(ext switch
        {
            ".ttf" or ".otf" or ".woff" or ".woff2" => "Fonts",
            ".torrent" => "Torrents",
            ".psd" or ".ai" or ".fig" or ".xd" or ".sketch" or ".indd" or ".cdr" => "Design",
            ".py" or ".js" or ".ts" or ".cs" or ".cpp" or ".html" or ".css" or ".json" or ".java" or ".php" or ".go" or ".rs" or ".lua" or ".sql" or ".sh" or ".yml" or ".yaml" or ".toml" or ".ipynb" or ".gd" or ".kt" or ".swift" or ".c" or ".h" => "Code",
            _ => "Other"
        });
    }

    static string? DocumentKind(string file) => Path.GetExtension(file).ToLowerInvariant() switch
    {
        ".pdf" or ".xps" => "PDF",
        ".doc" or ".docx" or ".odt" or ".rtf" or ".docm" or ".dotx" or ".pages" => "Word",
        ".xls" or ".xlsx" or ".ods" or ".csv" or ".xlsm" or ".xlsb" or ".tsv" => "Spreadsheets",
        ".ppt" or ".pptx" or ".odp" or ".pptm" or ".ppsx" or ".key" => "Slides",
        ".txt" or ".md" or ".epub" or ".log" or ".mobi" or ".azw3" or ".fb2" or ".djvu" or ".tex" => "Text",
        _ => null
    };

    static string Topic(string file) => Clean(TopicPrefix().Match(Path.GetFileNameWithoutExtension(file)).Value, "");

    static string Clean(string name, string fallback)
    {
        var text = new string(name.Select(c => c < ' ' || "<>:\"/\\|?*".Contains(c) || c is '_' or '.' ? ' ' : c).ToArray()).Trim(' ', '-');
        return text.Length is > 0 and < 80 ? text : fallback;
    }

    static string Unique(string path, HashSet<string> taken)
    {
        var (dir, name, ext) = (Path.GetDirectoryName(path)!, Path.GetFileNameWithoutExtension(path), Path.GetExtension(path));
        for (var n = 2; File.Exists(path) || Directory.Exists(path) || !taken.Add(path); n++)
            path = Path.Combine(dir, $"{name} ({n}){ext}");
        return path;
    }

    static IEnumerable<Move> Companions(string file, string to, HashSet<string> taken)
    {
        if (!Is(file, VideoTypes) && !Is(file, SetupTypes) && !Is(file, ModelTypes)) yield break;
        var name = Path.GetFileNameWithoutExtension(file);
        var newName = Path.GetFileNameWithoutExtension(to);
        foreach (var other in Directory.GetFiles(Path.GetDirectoryName(file)!))
        {
            var otherName = Path.GetFileName(other);
            if (Is(other, CompanionTypes) && (otherName.StartsWith(name + ".") || otherName.StartsWith(name + "-")))
                yield return new(other, Unique(Path.Combine(Path.GetDirectoryName(to)!, newName + otherName[name.Length..]), taken), "Extra");
        }
    }

    bool Old(FileSystemInfo info)
    {
        var newest = info.CreationTimeUtc > info.LastWriteTimeUtc ? info.CreationTimeUtc : info.LastWriteTimeUtc;
        return DateTime.UtcNow - newest >= TimeSpan.FromMinutes(Config.DelayMinutes);
    }

    bool Old(string file) => Old(new FileInfo(file));

    bool Ready(string file) =>
        new FileInfo(file).Length > 0 && Old(file) && !File.Exists(file + ".part") && !File.Exists(file + ".aria2") && !Locked(file);

    static bool Locked(string file)
    {
        try { using var s = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.None); return false; }
        catch { return true; }
    }

    static bool IsProtected(string dir)
    {
        if (dir.EndsWith(".app", StringComparison.OrdinalIgnoreCase)) return true;
        try
        {
            return Directory.EnumerateFileSystemEntries(dir).Select(e => Path.GetFileName(e)).Any(n => ProgramMarker().IsMatch(n) && !(n.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && InstallerName().IsMatch(n)))
                || Directory.EnumerateDirectories(dir).Where(d => BinaryFolder().IsMatch(Path.GetFileName(d)))
                    .Any(d => Directory.EnumerateFiles(d).Any(f => Is(f, ".exe.dll.")));
        }
        catch { return true; }
    }

    static bool IsGameFolder(string dir)
    {
        try
        {
            var names = Directory.EnumerateFileSystemEntries(dir).Select(e => Path.GetFileName(e)).ToList();
            return names.Any(n => n.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) || n.EndsWith(".x86_64")) &&
                (GameName().IsMatch(Path.GetFileName(dir)) || names.Any(n => GameEngine().IsMatch(n)));
        }
        catch { return false; }
    }

    static bool IsProgramFolder(string dir)
    {
        try
        {
            var names = Directory.EnumerateFileSystemEntries(dir).Select(e => Path.GetFileName(e)).ToList();
            return names.Any(n => n.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && !InstallerName().IsMatch(n))
                && !names.Any(n => ProjectMarker().IsMatch(n)) && !Inside(Environment.ProcessPath!, dir);
        }
        catch { return false; }
    }

    static bool Running(string dir, bool deep = true) => Process.GetProcesses().Any(p =>
    {
        try
        {
            var exe = p.MainModule!.FileName;
            return deep ? Inside(exe, dir) : Paths.Equals(Path.GetDirectoryName(exe), dir);
        }
        catch { return false; }
    });

    string Hash(string file)
    {
        try
        {
            var info = new FileInfo(file);
            var key = (file, info.Length, info.LastWriteTimeUtc);
            if (hashes.TryGetValue(key, out var hash)) return hash;
            using var stream = File.OpenRead(file);
            return hashes[key] = Convert.ToHexString(SHA256.HashData(stream));
        }
        catch { return ""; }
    }

    public void Apply(List<Move> moves)
    {
        if (moves.Count > 0 && Config.Library.Trim().Length == 0 && picked != null)
        {
            Config.Library = picked;
            Save();
        }
        var run = DateTime.UtcNow.Ticks;
        foreach (var m in moves)
        {
            void Log(string from, string to, string kind) =>
                File.AppendAllText(JournalFile, JsonSerializer.Serialize(new Entry(run, DateTime.Now, from, to, kind), Json.Default.Entry) + "\n");
            try
            {
                if (m.Kind == "Empty")
                {
                    if (Directory.Exists(m.From) && IsEmpty(m.From)) { Remove(m.From); Log(m.From, "", "Empty"); }
                    continue;
                }
                Relocate(m.From, m.To);
                Log(m.From, m.To, m.Kind);
                for (var d = Path.GetDirectoryName(m.From); Config.CleanEmpty && d != null && Removable(d) && Directory.Exists(d) && IsEmpty(d); d = Path.GetDirectoryName(d))
                {
                    Remove(d);
                    Log(d, "", "Empty");
                }
            }
            catch (Exception e) { Console.Error.WriteLine($"{m.From}: {e.Message}"); }
        }
    }

    static void Relocate(string from, string to)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(to)!);
        if (!Directory.Exists(from)) { File.Move(from, to); return; }
        if (Paths.Equals(Path.GetPathRoot(from), Path.GetPathRoot(to))) { Directory.Move(from, to); return; }
        if (Directory.Exists(to)) throw new IOException("Destination already exists");
        try
        {
            Directory.CreateDirectory(to);
            foreach (var d in Directory.EnumerateDirectories(from, "*", SearchOption.AllDirectories))
                Directory.CreateDirectory(Path.Combine(to, Path.GetRelativePath(from, d)));
            foreach (var f in Directory.EnumerateFiles(from, "*", SearchOption.AllDirectories))
                File.Copy(f, Path.Combine(to, Path.GetRelativePath(from, f)));
        }
        catch { Directory.Delete(to, true); throw; }
        Directory.Delete(from, true);
    }

    public List<Entry> History()
    {
        if (!File.Exists(JournalFile)) return [];
        return File.ReadLines(JournalFile).Select(l => JsonSerializer.Deserialize(l, Json.Default.Entry)!).ToList();
    }

    public void Undo()
    {
        var history = History();
        if (history.Count == 0) return;
        var run = history[^1].Run;
        var failed = new List<Entry>();
        foreach (var e in history.Where(e => e.Run == run).Reverse())
        {
            try
            {
                if (e.Kind == "Empty") Directory.CreateDirectory(e.From);
                else Relocate(e.To, e.From);
            }
            catch { failed.Add(e); }
        }
        File.WriteAllLines(JournalFile, history.Where(e => e.Run != run).Concat(failed)
            .Select(e => JsonSerializer.Serialize(e, Json.Default.Entry)));
        Config.Enabled = false;
        Save();
    }

    public void TrackPlayback(int seconds)
    {
        var watched = Path.Combine(Videos, "Watched");
        var open = OpenVideos();
        open.RemoveWhere(f => !Is(f, VideoTypes) || !Inside(f, Videos) || Inside(f, watched));
        var changed = open.Count > 0;
        foreach (var file in open) playback[file] = playback.GetValueOrDefault(file) + seconds;
        foreach (var (file, time) in playback.Where(p => !open.Contains(p.Key)).ToList())
        {
            var length = File.Exists(file) ? Duration(file) : -1;
            if (length < 0) changed = playback.Remove(file);
            else if (length > 0 && time >= length * 0.9)
            {
                var taken = new HashSet<string>(Paths);
                var to = Unique(Path.Combine(watched, Path.GetFileName(file)), taken);
                Apply([new(file, to, "Watched"), .. Companions(file, to, taken)]);
                changed = playback.Remove(file);
            }
        }
        if (changed) File.WriteAllText(PlaybackFile, JsonSerializer.Serialize(playback, Json.Default.DictionaryStringDouble));
    }

    HashSet<string> OpenVideos()
    {
        var open = new HashSet<string>(Paths);
        try
        {
            if (OperatingSystem.IsMacOS())
            {
                var info = new ProcessStartInfo("lsof", "-Fn -c VLC -c mpv -c IINA -c QuickTime") { RedirectStandardOutput = true };
                using var lsof = Process.Start(info)!;
                while (lsof.StandardOutput.ReadLine() is { } line)
                    if (line.StartsWith('n')) open.Add(line[1..]);
                return open;
            }
            var players = Process.GetProcesses().Where(p => Player().IsMatch(p.ProcessName)).ToList();
            if (OperatingSystem.IsLinux())
                foreach (var p in players)
                    foreach (var fd in Directory.GetFileSystemEntries($"/proc/{p.Id}/fd"))
                    {
                        if (new FileInfo(fd).LinkTarget is { } target) open.Add(target);
                    }
            else if (players.Count > 0 && Directory.Exists(Videos))
                open.UnionWith(Directory.EnumerateFiles(Videos, "*", SearchOption.AllDirectories)
                    .Where(f => Is(f, VideoTypes) && Locked(f)));
        }
        catch (Exception e) { Console.Error.WriteLine(e.Message); }
        return open;
    }

    static double Duration(string file)
    {
        try
        {
            using var stream = File.OpenRead(file);
            byte[] Read(long start, int size)
            {
                var buffer = new byte[(int)Math.Min(size, stream.Length - start)];
                stream.Position = start;
                stream.ReadExactly(buffer);
                return buffer;
            }
            var head = Read(0, 4 << 20);
            if (Is(file, ".mkv.webm."))
            {
                double scale = 1_000_000;
                var s = head.AsSpan().IndexOf([(byte)0x2A, (byte)0xD7, (byte)0xB1]);
                if (s >= 0)
                {
                    long value = 0;
                    for (var i = 0; i < (head[s + 3] & 0x7F); i++) value = value << 8 | head[s + 4 + i];
                    scale = value;
                }
                var d = head.AsSpan().IndexOf([(byte)0x44, (byte)0x89, (byte)0x88]);
                if (d >= 0) return BinaryPrimitives.ReadDoubleBigEndian(head.AsSpan(d + 3)) * scale / 1e9;
                d = head.AsSpan().IndexOf([(byte)0x44, (byte)0x89, (byte)0x84]);
                return d >= 0 ? BinaryPrimitives.ReadSingleBigEndian(head.AsSpan(d + 3)) * scale / 1e9 : 0;
            }
            var data = head;
            var at = data.AsSpan().IndexOf("mvhd"u8);
            if (at < 0)
            {
                data = Read(Math.Max(0, stream.Length - (8 << 20)), 8 << 20);
                at = data.AsSpan().IndexOf("mvhd"u8);
            }
            if (at < 0) return 0;
            var box = data.AsSpan(at);
            return box[4] == 1
                ? (double)BinaryPrimitives.ReadUInt64BigEndian(box[28..]) / BinaryPrimitives.ReadUInt32BigEndian(box[24..])
                : (double)BinaryPrimitives.ReadUInt32BigEndian(box[20..]) / BinaryPrimitives.ReadUInt32BigEndian(box[16..]);
        }
        catch { return 0; }
    }

    static string? TagArtist(string file)
    {
        try
        {
            using var stream = File.OpenRead(file);
            var header = new byte[10];
            stream.ReadExactly(header);
            if (!header.AsSpan(0, 3).SequenceEqual("ID3"u8) || header[3] < 3) return null;
            static int Safe(byte[] b, int i) => b[i] << 21 | b[i + 1] << 14 | b[i + 2] << 7 | b[i + 3];
            var tag = new byte[Math.Min(Safe(header, 6), 1 << 20)];
            stream.ReadExactly(tag);
            for (var i = 0; i + 10 <= tag.Length;)
            {
                var size = header[3] == 4 ? Safe(tag, i + 4) : BinaryPrimitives.ReadInt32BigEndian(tag.AsSpan(i + 4));
                if (size <= 0 || size > tag.Length - i - 10) break;
                if (tag.AsSpan(i, 4).SequenceEqual("TPE1"u8))
                {
                    var encoding = tag[i + 10] switch { 1 => Encoding.Unicode, 2 => Encoding.BigEndianUnicode, 3 => Encoding.UTF8, _ => Encoding.Latin1 };
                    var artist = encoding.GetString(tag, i + 11, size - 1).Trim('\0', '\uFEFF', ' ');
                    return artist.Length > 0 ? artist : null;
                }
                i += 10 + size;
            }
        }
        catch { }
        return null;
    }

    [GeneratedRegex(@"^(.*?)[ ._-]*[Ss](\d{1,2})[ ._-]?[Ee]\d{1,3}")] private static partial Regex Episode();
    [GeneratedRegex(@"^(VID|MOV|PXL|DSC|GOPR|MVI)[_-]?\d", RegexOptions.IgnoreCase)] private static partial Regex Camera();
    [GeneratedRegex(@"screen.?record|screencast|^\d{4}-\d\d-\d\d[ _]\d\d-\d\d-\d\d", RegexOptions.IgnoreCase)] private static partial Regex Recording();
    [GeneratedRegex(@"(?<!\d)(19|20)\d\d(?!\d)")] private static partial Regex Year();
    [GeneratedRegex(@"^[^\d\-\(\[]+")] private static partial Regex TopicPrefix();
    [GeneratedRegex(@"^(?:\d{1,3}[ .\-]+)?(.+?) - .+")] private static partial Regex ArtistInName();
    [GeneratedRegex(@"(?<![a-z])(game|repack|fitgirl|dodi|gog|steam|codex|skidrow)(?![a-z])", RegexOptions.IgnoreCase)] private static partial Regex GameName();
    [GeneratedRegex(@"^(UnityPlayer\.dll|steam_api(64)?\.dll|Engine|.+_Data|.+\.pak|.+\.pck)$", RegexOptions.IgnoreCase)] private static partial Regex GameEngine();
    [GeneratedRegex(@"\.(exe|dll|so|sln|csproj|uproject|jar|bat|cmd|ps1|py)$|^(index\.html|server\.properties|\.git|\.shelfignore|package\.json|project\.godot|ProjectSettings|CMakeLists\.txt|Makefile)$", RegexOptions.IgnoreCase)] private static partial Regex ProgramMarker();
    [GeneratedRegex(@"^(Windows|Windows\.old|Program Files.*|ProgramData|AppData|\$.*|System Volume Information|Recovery|PerfLogs|Boot|EFI|MSOCache|Drivers|Intel|AMD|NVIDIA|inetpub|WindowsApps|Games|Steam|SteamLibrary|steamapps|Epic Games|XboxGames|Riot Games|GOG Games|Ubisoft|My Games|Saved Games|node_modules)$", RegexOptions.IgnoreCase)] private static partial Regex SystemFolder();
    [GeneratedRegex(@"^(Downloads|Desktop|Videos|Movies|Music|Documents|Pictures)$", RegexOptions.IgnoreCase)] private static partial Regex UserFolder();
    [GeneratedRegex(@"^(bin|binaries|win32|win64|x64|x86)$", RegexOptions.IgnoreCase)] private static partial Regex BinaryFolder();
    [GeneratedRegex(@"\.(sln|csproj|uproject|py)$|^(\.git|\.shelfignore|package\.json|project\.godot|ProjectSettings|CMakeLists\.txt|Makefile|server\.properties)$", RegexOptions.IgnoreCase)] private static partial Regex ProjectMarker();
    [GeneratedRegex(@"uninstall|read ?me|help|website|manual|licen[sc]e|documentation", RegexOptions.IgnoreCase)] private static partial Regex Helper();
    [GeneratedRegex(@"steam://rungameid|com\.epicgames\.launcher://apps|\\(steamapps|Epic Games|Riot Games|XboxGames|GOG Games|Games)\\", RegexOptions.IgnoreCase)] private static partial Regex GameLink();
    [GeneratedRegex("setup|(?<!un)install", RegexOptions.IgnoreCase)] private static partial Regex InstallerName();
    [GeneratedRegex(@"^(vlc|mpv|mpc-hc|mpc-be|potplayer|kmplayer|wmplayer|video\.ui|microsoft\.media\.player|totem|celluloid|smplayer|haruna)", RegexOptions.IgnoreCase)] private static partial Regex Player();
}
