using System.Diagnostics;
using System.Text;

namespace Cspro;

public static class Tray
{
    public static void Start()
    {
        if (!OperatingSystem.IsWindows()) return;
        try
        {
            var file = Path.Combine(Organizer.DataDir, "tray.ps1");
            File.WriteAllText(file, Script, new UTF8Encoding(true));
            var info = new ProcessStartInfo("powershell") { CreateNoWindow = true };
            foreach (var a in new[] { "-NoProfile", "-STA", "-ExecutionPolicy", "Bypass", "-File", file, Environment.ProcessId.ToString(), Environment.ProcessPath!, Organizer.DataDir })
                info.ArgumentList.Add(a);
            Process.Start(info);
        }
        catch (Exception e) { Console.Error.WriteLine(e.Message); }
    }

    const string Script = """
param($parent, $exe, $data)
Add-Type -AssemblyName PresentationFramework, System.Windows.Forms, System.Drawing
Add-Type @'
using System; using System.Runtime.InteropServices;
public static class U {
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern IntPtr FindWindow(string c, string t);
  [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int n);
  [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
  [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
  [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
  [DllImport("gdi32.dll")] public static extern IntPtr CreateRoundRectRgn(int a, int b, int c, int d, int e, int f);
  [DllImport("user32.dll")] public static extern int SetWindowRgn(IntPtr h, IntPtr r, bool draw);
  [StructLayout(LayoutKind.Sequential)] struct Accent { public int State, Flags, Color, Anim; }
  [StructLayout(LayoutKind.Sequential)] struct Data { public int Attr; public IntPtr Ptr; public int Size; }
  [DllImport("user32.dll")] static extern int SetWindowCompositionAttribute(IntPtr h, ref Data d);
  public static void Blur(IntPtr h) {
    var p = Marshal.AllocHGlobal(16);
    Marshal.StructureToPtr(new Accent { State = 4, Color = 0x26402818 }, p, false);
    var d = new Data { Attr = 19, Ptr = p, Size = 16 };
    SetWindowCompositionAttribute(h, ref d);
    Marshal.FreeHGlobal(p);
  }
}
'@
$toasts = New-Object Collections.ArrayList
$queue = New-Object Collections.Queue
$journal = Join-Path $data 'journal.jsonl'
$pos = if (Test-Path $journal) { (Get-Item $journal).Length } else { 0 }
$ticks = 0

function AppWindow { [U]::FindWindow('Chrome_WidgetWin_1', 'cspro') }

function Slide($w, $property, $to) {
  $a = New-Object Windows.Media.Animation.DoubleAnimation($to, [TimeSpan]::FromMilliseconds(280))
  $a.EasingFunction = New-Object Windows.Media.Animation.CubicEase
  $w.BeginAnimation($property, $a)
}

function Corner {
  try { (Get-Content (Join-Path $data 'config.json') -Raw -Encoding UTF8 | ConvertFrom-Json).corner } catch { 'top-right' }
}

function Arrange {
  $area = [Windows.SystemParameters]::WorkArea
  $corner = Corner
  $i = 0
  foreach ($w in $toasts) {
    if ($w.Tag.leaving) { continue }
    $top = if ($corner -like 'bottom*') { $area.Bottom - 40 - ($i + 1) * 86 } else { $area.Top + 40 + $i * 86 }
    Slide $w ([Windows.Window]::TopProperty) $top
    $i++
  }
}

function Dismiss($w) {
  if ($w.Tag.leaving) { return }
  $w.Tag.leaving = $true
  $w.Tag.until = (Get-Date).AddMilliseconds(300)
  $area = [Windows.SystemParameters]::WorkArea
  $out = if ((Corner) -like '*left') { $area.Left - 330 } else { $area.Right + 10 }
  Slide $w ([Windows.Window]::LeftProperty) $out
  Arrange
}

function Show-Toast($title, $text) {
  $w = [Windows.Markup.XamlReader]::Parse('<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" WindowStyle="None" AllowsTransparency="True" Background="#01000000" Topmost="True" ShowInTaskbar="False" ShowActivated="False" Width="320" Height="76"><Border CornerRadius="16" BorderThickness="1" BorderBrush="#66FFFFFF" Background="#1E101428" Padding="14,8"><DockPanel><Border Width="42" Height="42" CornerRadius="12" Margin="0,0,12,0"><Border.Background><LinearGradientBrush StartPoint="0,0" EndPoint="1,1"><GradientStop Color="#7C4DFF" Offset="0"/><GradientStop Color="#00D5E8" Offset="1"/></LinearGradientBrush></Border.Background><TextBlock Text="&#x2713;" Foreground="White" FontSize="22" HorizontalAlignment="Center" VerticalAlignment="Center"/></Border><StackPanel VerticalAlignment="Center"><TextBlock Foreground="White" FontSize="14" FontWeight="SemiBold" TextTrimming="CharacterEllipsis"/><TextBlock Foreground="#E0E8FF" FontSize="12" Margin="0,4,0,0" TextTrimming="CharacterEllipsis"/></StackPanel></DockPanel></Border></Window>')
  $w.Content.Child.Children[1].Children[0].Text = $title
  $w.Content.Child.Children[1].Children[1].Text = $text
  $w.Tag = @{ leaving = $false; until = (Get-Date).AddSeconds(3) }
  $area = [Windows.SystemParameters]::WorkArea
  $corner = Corner
  $left = $corner -like '*left'
  $w.Left = if ($left) { $area.Left - 320 } else { $area.Right }
  $w.Top = if ($corner -like 'bottom*') { $area.Bottom - 116 } else { $area.Top + 40 }
  $w.add_MouseEnter({ param($s) Dismiss $s })
  $w.Show()
  $h = (New-Object Windows.Interop.WindowInteropHelper($w)).Handle
  [U]::Blur($h)
  $s = [Windows.PresentationSource]::FromVisual($w).CompositionTarget.TransformToDevice.M11
  [void][U]::SetWindowRgn($h, [U]::CreateRoundRectRgn(0, 0, [int](320 * $s) + 1, [int](76 * $s) + 1, [int](32 * $s), [int](32 * $s)), $true)
  $toasts.Insert(0, $w)
  $target = if ($left) { $area.Left + 56 } else { $area.Right - 376 }
  Slide $w ([Windows.Window]::LeftProperty) $target
  Arrange
}

function Read-News {
  if (!(Test-Path $journal)) { return }
  $f = [IO.File]::Open($journal, 'Open', 'Read', 'ReadWrite')
  try {
    if ($f.Length -lt $script:pos) { $script:pos = $f.Length }
    $bytes = New-Object byte[] ($f.Length - $script:pos)
    [void]$f.Seek($script:pos, 'Begin')
    [void]$f.Read($bytes, 0, $bytes.Length)
  } finally { $f.Dispose() }
  $end = [Array]::LastIndexOf($bytes, [byte]10)
  if ($end -lt 0) { return }
  $script:pos += $end + 1
  [Text.Encoding]::UTF8.GetString($bytes, 0, $end).Split("`n") | ForEach-Object { $_ | ConvertFrom-Json }
}

function Api($name) {
  Invoke-RestMethod -Method Post "http://localhost:47615/api/$name" -Headers @{ 'X-Token' = (Get-Content (Join-Path $data 'token') -Raw) } -Body ''
}

$script:menu = $null
function Show-Menu {
  if ($script:menu) { $script:menu.Close() }
  $script:menu = [Windows.Markup.XamlReader]::Parse('<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" WindowStyle="None" AllowsTransparency="True" Background="Transparent" Topmost="True" ShowInTaskbar="False" SizeToContent="WidthAndHeight"><Border Margin="8" Padding="6" Width="220" CornerRadius="16" BorderThickness="1" BorderBrush="#887C4DFF" Background="#F5141A30"><StackPanel><TextBlock Text="cspro 1.0" Foreground="#8F73FF" FontWeight="Bold" FontSize="15" Margin="12,8,12,10"/></StackPanel></Border></Window>')
  $panel = $script:menu.Content.Child
  $items = [ordered]@{
    'Open cspro' = { Start-Process $exe }
    'Sort now' = { Api 'sort' }
    'Pause organizing' = { Api 'pause' }
    'Open library' = { Start-Process (Api 'state').library }
    'Quit' = { Api 'quit' }
  }
  foreach ($key in $items.Keys) {
    $b = [Windows.Markup.XamlReader]::Parse('<Button xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml" Cursor="Hand" Foreground="#EAF2FF" FontSize="13"><Button.Template><ControlTemplate TargetType="Button"><Border x:Name="b" CornerRadius="9" Padding="12,9" Background="Transparent"><ContentPresenter/></Border><ControlTemplate.Triggers><Trigger Property="IsMouseOver" Value="True"><Setter TargetName="b" Property="Background" Value="#667C4DFF"/></Trigger></ControlTemplate.Triggers></ControlTemplate></Button.Template></Button>')
    $b.Content = $key
    $b.Tag = $items[$key]
    $b.add_Click({ param($s) $script:menu.Hide(); try { & $s.Tag } catch {} })
    [void]$panel.Children.Add($b)
  }
  $point = [Windows.Forms.Cursor]::Position
  $script:menu.Left = -10000
  $script:menu.Show()
  $scale = [Windows.PresentationSource]::FromVisual($script:menu).CompositionTarget.TransformToDevice.M11
  $area = [Windows.SystemParameters]::WorkArea
  $script:menu.Left = [Math]::Max($area.Left, [Math]::Min($point.X / $scale, $area.Right - $script:menu.ActualWidth))
  $script:menu.Top = [Math]::Max($area.Top, [Math]::Min($point.Y / $scale, $area.Bottom) - $script:menu.ActualHeight)
  $script:menu.add_Deactivated({ param($s) $s.Hide() })
  [void][U]::SetForegroundWindow((New-Object Windows.Interop.WindowInteropHelper($script:menu)).Handle)
  [void]$script:menu.Activate()
}

$tray = New-Object Windows.Forms.NotifyIcon
$tray.Icon = [Drawing.Icon]::ExtractAssociatedIcon($exe)
$tray.Text = 'cspro'
$tray.add_MouseUp({ param($s, $e) if ($e.Button -eq 'Right') { Show-Menu } })
$tray.add_MouseClick({ param($s, $e) if ($e.Button -eq 'Left') { Start-Process $exe } })
$tray.Visible = $true

$timer = New-Object Windows.Threading.DispatcherTimer
$timer.Interval = [TimeSpan]::FromMilliseconds(100)
$timer.add_Tick({
  $script:ticks++
  foreach ($w in @($toasts)) {
    if ((Get-Date) -lt $w.Tag.until) { continue }
    if ($w.Tag.leaving) { $w.Close(); $toasts.Remove($w) } else { Dismiss $w }
  }
  if ($queue.Count -and $toasts.Count -lt 5 -and $ticks % 3 -eq 0) { $n = $queue.Dequeue(); Show-Toast $n[0] $n[1] }
  if ($ticks % 4) { return }
  $h = AppWindow
  if (!(Get-Process -Id $parent -ErrorAction SilentlyContinue)) {
    if ($h -ne [IntPtr]::Zero) { [void][U]::PostMessage($h, 0x10, [IntPtr]::Zero, [IntPtr]::Zero) }
    $tray.Dispose()
    [Windows.Threading.Dispatcher]::CurrentDispatcher.InvokeShutdown()
    return
  }
  if ($h -ne [IntPtr]::Zero -and [U]::IsIconic($h)) { [void][U]::ShowWindow($h, 0) }
  $news = @(Read-News | Where-Object { $_.kind -ne 'Empty' })
  if ($h -ne [IntPtr]::Zero -and [U]::IsWindowVisible($h)) { return }
  foreach ($e in ($news | Select-Object -First 5)) {
    $queue.Enqueue(@([IO.Path]::GetFileName($e.from), ('Moved to ' + [IO.Path]::GetFileName([IO.Path]::GetDirectoryName($e.to)))))
  }
  if ($news.Count -gt 5) { $queue.Enqueue(@("+$($news.Count - 5) more files", 'See Activity in cspro')) }
})
$timer.Start()
[Windows.Threading.Dispatcher]::Run()
""";
}
