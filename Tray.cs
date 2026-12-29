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
}
'@

# Same glyphs and category colours as the app.
$glyphs = @{
  'Apps' = @('M 5.5 3.5 h 3 a 2 2 0 0 1 2 2 v 3 a 2 2 0 0 1 -2 2 h -3 a 2 2 0 0 1 -2 -2 v -3 a 2 2 0 0 1 2 -2 Z M 13.5 17 a 3.5 3.5 0 1 0 7 0 a 3.5 3.5 0 1 0 -7 0 Z', 'M 5.5 3.5 h 3 a 2 2 0 0 1 2 2 v 3 a 2 2 0 0 1 -2 2 h -3 a 2 2 0 0 1 -2 -2 v -3 a 2 2 0 0 1 2 -2 Z M 15.5 3.5 h 3 a 2 2 0 0 1 2 2 v 3 a 2 2 0 0 1 -2 2 h -3 a 2 2 0 0 1 -2 -2 v -3 a 2 2 0 0 1 2 -2 Z M 5.5 13.5 h 3 a 2 2 0 0 1 2 2 v 3 a 2 2 0 0 1 -2 2 h -3 a 2 2 0 0 1 -2 -2 v -3 a 2 2 0 0 1 2 -2 Z M 13.5 17 a 3.5 3.5 0 1 0 7 0 a 3.5 3.5 0 1 0 -7 0 Z')
  'Games' = @('M 7.5 7 h 9 a 5 5 0 0 1 4.9 4.1 l 0.9 5 a 2.6 2.6 0 0 1 -4.4 2.2 L 15.5 16 h -7 l -2.4 2.3 a 2.6 2.6 0 0 1 -4.4 -2.2 l 0.9 -5 A 5 5 0 0 1 7.5 7 Z', 'M 7.5 7 h 9 a 5 5 0 0 1 4.9 4.1 l 0.9 5 a 2.6 2.6 0 0 1 -4.4 2.2 L 15.5 16 h -7 l -2.4 2.3 a 2.6 2.6 0 0 1 -4.4 -2.2 l 0.9 -5 A 5 5 0 0 1 7.5 7 Z M 8 10 v 4 M 6 12 h 4 M 15.5 11 h 0.01 M 17.5 13 h 0.01')
  'Videos' = @('M 5 9 h 14 a 2 2 0 0 1 2 2 v 8 a 2 2 0 0 1 -2 2 h -14 a 2 2 0 0 1 -2 -2 v -8 a 2 2 0 0 1 2 -2 Z', 'M 5 9 h 14 a 2 2 0 0 1 2 2 v 8 a 2 2 0 0 1 -2 2 h -14 a 2 2 0 0 1 -2 -2 v -8 a 2 2 0 0 1 2 -2 Z M 3 9 l 1.2 -4.2 L 19.5 3 l 1 3.8 L 5 9 M 8.5 4.3 l 2.2 3.4 M 13.5 3.7 l 2.2 3.4 M 10.5 12.5 l 4 2.5 -4 2.5 Z')
  'Music' = @('M 3.5 17.5 a 3 3 0 1 0 6 0 a 3 3 0 1 0 -6 0 Z M 14.5 15.5 a 3 3 0 1 0 6 0 a 3 3 0 1 0 -6 0 Z', 'M 3.5 17.5 a 3 3 0 1 0 6 0 a 3 3 0 1 0 -6 0 Z M 14.5 15.5 a 3 3 0 1 0 6 0 a 3 3 0 1 0 -6 0 Z M 9.5 17.5 V 6 l 11 -2.5 v 12 M 9.5 9.5 l 11 -2.5')
  'Pictures' = @('M 5 20 l 5 -6 3.5 4 2.5 -2.5 4 4.5 Z', 'M 5.5 4 h 13 a 2.5 2.5 0 0 1 2.5 2.5 v 11 a 2.5 2.5 0 0 1 -2.5 2.5 h -13 a 2.5 2.5 0 0 1 -2.5 -2.5 v -11 a 2.5 2.5 0 0 1 2.5 -2.5 Z M 6.9 9 a 1.6 1.6 0 1 0 3.2 0 a 1.6 1.6 0 1 0 -3.2 0 Z M 4.5 19.5 l 5.5 -6 4 4.5 2.5 -2.5 4 4')
  'Documents' = @('M 6 3 h 8 l 5 5 v 11 a 2 2 0 0 1 -2 2 H 6 a 2 2 0 0 1 -2 -2 V 5 a 2 2 0 0 1 2 -2 Z', 'M 6 3 h 8 l 5 5 v 11 a 2 2 0 0 1 -2 2 H 6 a 2 2 0 0 1 -2 -2 V 5 a 2 2 0 0 1 2 -2 Z M 14 3 v 5 h 5 M 8 12.5 h 8 M 8 16 h 5.5')
  '3D Models' = @('M 12 12.2 L 4.5 8 v 8.2 L 12 20.8 Z', 'M 12 3 l 7.5 4.5 v 9 L 12 21 l -7.5 -4.5 v -9 Z M 4.5 7.5 L 12 12 l 7.5 -4.5 M 12 12 v 9')
  'Installers' = @('M 5 13 h 14 a 2 2 0 0 1 2 2 v 4 a 2 2 0 0 1 -2 2 h -14 a 2 2 0 0 1 -2 -2 v -4 a 2 2 0 0 1 2 -2 Z', 'M 12 3 v 11 M 7.5 10 l 4.5 4.5 L 16.5 10 M 3 15 v 3.5 a 2.5 2.5 0 0 0 2.5 2.5 h 13 a 2.5 2.5 0 0 0 2.5 -2.5 V 15')
  'Archives' = @('M 4.5 4 h 15 a 1.5 1.5 0 0 1 1.5 1.5 v 2 a 1.5 1.5 0 0 1 -1.5 1.5 h -15 a 1.5 1.5 0 0 1 -1.5 -1.5 v -2 a 1.5 1.5 0 0 1 1.5 -1.5 Z', 'M 4.5 4 h 15 a 1.5 1.5 0 0 1 1.5 1.5 v 2 a 1.5 1.5 0 0 1 -1.5 1.5 h -15 a 1.5 1.5 0 0 1 -1.5 -1.5 v -2 a 1.5 1.5 0 0 1 1.5 -1.5 Z M 5 9 v 9 a 2 2 0 0 0 2 2 h 10 a 2 2 0 0 0 2 -2 V 9 M 9.5 13 h 5')
  'Design' = @('M 12 3 l 7 9 -4 6 H 9 l -4 -6 Z', 'M 12 3 l 7 9 -4 6 H 9 l -4 -6 Z M 12 3 v 7.5 M 9 21 h 6 M 10.4 12.2 a 1.6 1.6 0 1 0 3.2 0 a 1.6 1.6 0 1 0 -3.2 0 Z')
  'Code' = @('M 6 4 h 12 a 3 3 0 0 1 3 3 v 10 a 3 3 0 0 1 -3 3 h -12 a 3 3 0 0 1 -3 -3 v -10 a 3 3 0 0 1 3 -3 Z', 'M 6 4 h 12 a 3 3 0 0 1 3 3 v 10 a 3 3 0 0 1 -3 3 h -12 a 3 3 0 0 1 -3 -3 v -10 a 3 3 0 0 1 3 -3 Z M 9 9.5 L 6.5 12 9 14.5 M 15 9.5 l 2.5 2.5 -2.5 2.5 M 13 8.5 l -2 7')
  'Fonts' = @('', 'M 3 19 L 8.5 5 14 19 M 5 14.5 h 7 M 14.3 15.5 a 3.2 3.2 0 1 0 6.4 0 a 3.2 3.2 0 1 0 -6.4 0 Z M 20.7 12 v 7')
  'Torrents' = @('M 5 4 h 4.5 v 4 H 5 Z M 14.5 4 H 19 v 4 h -4.5 Z', 'M 5 4 h 4.5 v 8.5 a 2.5 2.5 0 0 0 5 0 V 4 H 19 v 8.5 a 7 7 0 0 1 -14 0 Z M 5 8 h 4.5 M 14.5 8 H 19')
  'Folders' = @('M 3 7 a 2 2 0 0 1 2 -2 h 4 l 2 2.5 h 8 a 2 2 0 0 1 2 2 V 17 a 2 2 0 0 1 -2 2 H 5 a 2 2 0 0 1 -2 -2 Z', 'M 3 7 a 2 2 0 0 1 2 -2 h 4 l 2 2.5 h 8 a 2 2 0 0 1 2 2 V 17 a 2 2 0 0 1 -2 2 H 5 a 2 2 0 0 1 -2 -2 Z M 6 2.5 h 4 l 1.5 1.5 H 19')
  'Other' = @('M 3 7 a 2 2 0 0 1 2 -2 h 4 l 2 2.5 h 8 a 2 2 0 0 1 2 2 V 17 a 2 2 0 0 1 -2 2 H 5 a 2 2 0 0 1 -2 -2 Z', 'M 3 7 a 2 2 0 0 1 2 -2 h 4 l 2 2.5 h 8 a 2 2 0 0 1 2 2 V 17 a 2 2 0 0 1 -2 2 H 5 a 2 2 0 0 1 -2 -2 Z M 8 13.5 h 0.01 M 12 13.5 h 0.01 M 16 13.5 h 0.01')
  'Duplicates' = @('M 11.5 9 h 7 a 2.5 2.5 0 0 1 2.5 2.5 v 7 a 2.5 2.5 0 0 1 -2.5 2.5 h -7 a 2.5 2.5 0 0 1 -2.5 -2.5 v -7 a 2.5 2.5 0 0 1 2.5 -2.5 Z', 'M 11.5 9 h 7 a 2.5 2.5 0 0 1 2.5 2.5 v 7 a 2.5 2.5 0 0 1 -2.5 2.5 h -7 a 2.5 2.5 0 0 1 -2.5 -2.5 v -7 a 2.5 2.5 0 0 1 2.5 -2.5 Z M 5 15 a 2 2 0 0 1 -2 -2 V 5 a 2 2 0 0 1 2 -2 h 8 a 2 2 0 0 1 2 2 M 13 15 h 4')
  'file' = @('M 6 3 h 8 l 5 5 v 11 a 2 2 0 0 1 -2 2 H 6 a 2 2 0 0 1 -2 -2 V 5 a 2 2 0 0 1 2 -2 Z', 'M 6 3 h 8 l 5 5 v 11 a 2 2 0 0 1 -2 2 H 6 a 2 2 0 0 1 -2 -2 V 5 a 2 2 0 0 1 2 -2 Z M 14 3 v 5 h 5')
  'folder' = @('M 3 7 a 2 2 0 0 1 2 -2 h 4 l 2 2.5 h 8 a 2 2 0 0 1 2 2 V 17 a 2 2 0 0 1 -2 2 H 5 a 2 2 0 0 1 -2 -2 Z', 'M 3 7 a 2 2 0 0 1 2 -2 h 4 l 2 2.5 h 8 a 2 2 0 0 1 2 2 V 17 a 2 2 0 0 1 -2 2 H 5 a 2 2 0 0 1 -2 -2 Z')
  'list' = @('', 'M 9 6 h 12 M 9 12 h 12 M 9 18 h 12 M 4 6 h 0.01 M 4 12 h 0.01 M 4 18 h 0.01')
  'check' = @('', 'M 4.5 12.5 l 5 5 10 -11')
  'pause' = @('M 7 5 h 2 a 1 1 0 0 1 1 1 v 12 a 1 1 0 0 1 -1 1 h -2 a 1 1 0 0 1 -1 -1 v -12 a 1 1 0 0 1 1 -1 Z M 15 5 h 2 a 1 1 0 0 1 1 1 v 12 a 1 1 0 0 1 -1 1 h -2 a 1 1 0 0 1 -1 -1 v -12 a 1 1 0 0 1 1 -1 Z', 'M 7 5 h 2 a 1 1 0 0 1 1 1 v 12 a 1 1 0 0 1 -1 1 h -2 a 1 1 0 0 1 -1 -1 v -12 a 1 1 0 0 1 1 -1 Z M 15 5 h 2 a 1 1 0 0 1 1 1 v 12 a 1 1 0 0 1 -1 1 h -2 a 1 1 0 0 1 -1 -1 v -12 a 1 1 0 0 1 1 -1 Z')
  'bolt' = @('M 13 2 L 4 14 h 7 l -1 8 9 -12 h -7 Z', 'M 13 2 L 4 14 h 7 l -1 8 9 -12 h -7 Z')
  'sparkles' = @('M 10 4 l 2 5 5 2 -5 2 -2 5 -2 -5 -5 -2 5 -2 Z', 'M 10 4 l 2 5 5 2 -5 2 -2 5 -2 -5 -5 -2 5 -2 Z M 18 3 v 5 M 15.5 5.5 h 5 M 18.5 16 v 4 M 16.5 18 h 4')
  'external' = @('', 'M 14 4 h 6 v 6 M 20 4 l -9 9 M 18 14 v 4 a 2 2 0 0 1 -2 2 H 6 a 2 2 0 0 1 -2 -2 V 8 a 2 2 0 0 1 2 -2 h 4')
  'power' = @('', 'M 12 3 v 8 M 6.5 6.5 a 8 8 0 1 0 11 0')
}
$colors = @{ 'Apps' = '#6E6BF2'; 'Games' = '#A557E8'; 'Videos' = '#F0654A'; 'Music' = '#EC4F8B'; 'Pictures' = '#14A98B'; 'Documents' = '#3B86F0'; '3D Models' = '#11A5C4'; 'Installers' = '#6B86A8'; 'Archives' = '#D08A2E'; 'Design' = '#D455B8'; 'Code' = '#4A7C96'; 'Fonts' = '#8E9E2F'; 'Torrents' = '#35A862'; 'Folders' = '#5872D6'; 'Other' = '#83909C'; 'Duplicates' = '#B08468' }

$themes = @{
  aurora    = @{ bg='#181C33'; line='#343A62'; text='#EEF0FF'; muted='#9EA6CA'; accent='#9283FF'; hover='#2B3054'; r=18; bw=1; depth=8;  blur=24; shade=0.45 }
  paper     = @{ bg='#FFFFFF'; line='#D3DAE7'; text='#17213B'; muted='#566280'; accent='#2D55DD'; hover='#EEF1F7'; r=12; bw=1; depth=6;  blur=20; shade=0.22 }
  blueprint = @{ bg='#0B2A5C'; line='#7FA6DC'; text='#ECF4FF'; muted='#AFC9EF'; accent='#FFD45C'; hover='#1B427C'; r=3;  bw=1; depth=6;  blur=16; shade=0.35 }
  arcade    = @{ bg='#2B1B61'; line='#0B0620'; text='#FFF7FF'; muted='#C9B8F4'; accent='#FF62B0'; hover='#3C2884'; r=16; bw=3; depth=8;  blur=0;  shade=1.0 }
  graphite  = @{ bg='#1F2125'; line='#373C44'; text='#E9EBEE'; muted='#959DA9'; accent='#5BD6A8'; hover='#2A2E34'; r=8;  bw=1; depth=5;  blur=18; shade=0.4 }
}

$toasts = New-Object Collections.ArrayList
$queue = New-Object Collections.Queue
$journal = Join-Path $data 'journal.jsonl'
$pos = if (Test-Path $journal) { (Get-Item $journal).Length } else { 0 }
$ticks = 0
$preview = $null
$life = 4500

function AppWindow { [U]::FindWindow('Chrome_WidgetWin_1', 'cspro') }

function Settings {
  try { Get-Content (Join-Path $data 'config.json') -Raw -Encoding UTF8 | ConvertFrom-Json } catch { $null }
}

function Theme {
  $name = [string](Settings).theme
  if ($name -eq 'system') {
    $light = (Get-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize' -ErrorAction SilentlyContinue).AppsUseLightTheme
    $name = if ($light -eq 1) { 'paper' } else { 'aurora' }
  }
  if ($name -and $themes.ContainsKey($name)) { $themes[$name] } else { $themes['aurora'] }
}

function Corner {
  if ($script:preview -and (Get-Date) -lt $script:preview.until) { return $script:preview.corner }
  $corner = (Settings).corner
  if ($corner) { $corner } else { 'top-right' }
}

function Brush($color) { [Windows.Media.BrushConverter]::new().ConvertFromString($color) }

function Paint($xaml, $t) {
  foreach ($key in 'bg', 'line', 'text', 'muted', 'accent', 'hover') { $xaml = $xaml.Replace("{$key}", $t[$key]) }
  $xaml.Replace('{r}', "$($t.r)").Replace('{bw}', "$($t.bw)").Replace('{depth}', "$($t.depth)").Replace('{blur}', "$($t.blur)").Replace('{shade}', "$($t.shade)")
}

function Glyph($canvas, $name, $color) {
  $g = $glyphs[$name]
  if (!$g) { $g = $glyphs['file'] }
  $canvas.Children.Clear()
  if ($g[0]) {
    $soft = New-Object Windows.Shapes.Path
    $soft.Data = [Windows.Media.Geometry]::Parse($g[0])
    $soft.Fill = Brush $color
    $soft.Opacity = 0.25
    [void]$canvas.Children.Add($soft)
  }
  $line = New-Object Windows.Shapes.Path
  $line.Data = [Windows.Media.Geometry]::Parse($g[1])
  $line.Stroke = Brush $color
  $line.StrokeThickness = 1.75
  $line.StrokeStartLineCap = 'Round'
  $line.StrokeEndLineCap = 'Round'
  $line.StrokeLineJoin = 'Round'
  [void]$canvas.Children.Add($line)
}

function Animate($target, $property, $to, $ms) {
  $a = New-Object Windows.Media.Animation.DoubleAnimation($to, [TimeSpan]::FromMilliseconds($ms))
  $a.EasingFunction = New-Object Windows.Media.Animation.CubicEase
  $target.BeginAnimation($property, $a)
}

function Arrange {
  $area = [Windows.SystemParameters]::WorkArea
  $corner = Corner
  $i = 0
  foreach ($w in $toasts) {
    if ($w.Tag.leaving) { continue }
    $top = if ($corner -like 'bottom*') { $area.Bottom - 28 - 116 - $i * 104 } else { $area.Top + 28 + $i * 104 }
    Animate $w ([Windows.Window]::TopProperty) $top 280
    $i++
  }
}

function Dismiss($w) {
  if ($w.Tag.leaving) { return }
  $w.Tag.leaving = $true
  $w.Tag.gone = (Get-Date).AddMilliseconds(260)
  $area = [Windows.SystemParameters]::WorkArea
  $out = if ((Corner) -like '*left') { $area.Left - 300 } else { $area.Right - 100 }
  Animate $w ([Windows.Window]::LeftProperty) $out 240
  Animate $w ([Windows.UIElement]::OpacityProperty) 0 220
  Arrange
}

# The countdown bar drains while the pointer is away and waits while it rests on the card.
function Drain($w) {
  $bar = $w.FindName('Bar').RenderTransform
  $w.Tag.since = Get-Date
  $a = New-Object Windows.Media.Animation.DoubleAnimation(($w.Tag.left / $life), 0, [TimeSpan]::FromMilliseconds($w.Tag.left))
  $bar.BeginAnimation([Windows.Media.ScaleTransform]::ScaleXProperty, $a)
}

function Hold($w) {
  if ($w.Tag.held) { return }
  $w.Tag.held = $true
  $w.Tag.left = [Math]::Max(600, $w.Tag.left - ((Get-Date) - $w.Tag.since).TotalMilliseconds)
  $bar = $w.FindName('Bar').RenderTransform
  $bar.BeginAnimation([Windows.Media.ScaleTransform]::ScaleXProperty, $null)
  $bar.ScaleX = $w.Tag.left / $life
}

$toastXaml = @'
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
  WindowStyle="None" AllowsTransparency="True" Background="Transparent" Topmost="True" ShowInTaskbar="False" ShowActivated="False"
  Width="404" Height="116" Opacity="0" FontFamily="Segoe UI Variable Text, Segoe UI">
  <Grid Margin="12">
    <Border CornerRadius="{r}" Background="{bg}">
      <Border.Effect><DropShadowEffect Color="#000000" Direction="300" ShadowDepth="{depth}" BlurRadius="{blur}" Opacity="{shade}"/></Border.Effect>
    </Border>
    <Border x:Name="Card" CornerRadius="{r}" Background="{bg}" BorderBrush="{line}" BorderThickness="{bw}" Cursor="Hand">
      <Grid>
        <Grid Margin="14,10,8,12">
          <Grid.ColumnDefinitions><ColumnDefinition Width="Auto"/><ColumnDefinition Width="*"/><ColumnDefinition Width="Auto"/></Grid.ColumnDefinitions>
          <Border x:Name="Tile" Width="46" Height="46" CornerRadius="12" VerticalAlignment="Center">
            <Viewbox Width="26" Height="26"><Canvas x:Name="Icon" Width="24" Height="24"/></Viewbox>
          </Border>
          <StackPanel Grid.Column="1" Margin="13,0,6,0" VerticalAlignment="Center">
            <TextBlock x:Name="App" Foreground="{accent}" FontSize="11" FontWeight="Bold"/>
            <TextBlock x:Name="Title" Foreground="{text}" FontSize="14" FontWeight="SemiBold" TextTrimming="CharacterEllipsis"/>
            <TextBlock x:Name="Body" Foreground="{muted}" FontSize="12" TextTrimming="CharacterEllipsis"/>
          </StackPanel>
          <Border x:Name="Close" Grid.Column="2" Width="26" Height="26" CornerRadius="8" Background="Transparent" VerticalAlignment="Top">
            <TextBlock Text="&#x2715;" Foreground="{muted}" FontSize="11" HorizontalAlignment="Center" VerticalAlignment="Center"/>
          </Border>
        </Grid>
        <Border x:Name="Bar" Height="3" CornerRadius="2" Margin="14,0,14,2" VerticalAlignment="Bottom" RenderTransformOrigin="0,0.5">
          <Border.RenderTransform><ScaleTransform/></Border.RenderTransform>
        </Border>
      </Grid>
    </Border>
  </Grid>
</Window>
'@

function Show-Toast($n) {
  $t = Theme
  $w = [Windows.Markup.XamlReader]::Parse((Paint $toastXaml $t))
  $w.FindName('App').Text = "cspro  $(Get-Date -Format t)"
  $w.FindName('Title').Text = $n.title
  $w.FindName('Body').Text = $n.text
  $w.FindName('Tile').Background = Brush ('#33' + $n.color.Substring(1))
  $w.FindName('Bar').Background = Brush $n.color
  Glyph $w.FindName('Icon') $n.glyph $n.color
  $w.Tag = @{ leaving = $false; held = $false; left = [double]$life; since = Get-Date; gone = $null; path = $n.path }
  $area = [Windows.SystemParameters]::WorkArea
  $corner = Corner
  $left = $corner -like '*left'
  $w.Left = if ($left) { $area.Left - 200 } else { $area.Right - 200 }
  $w.Top = if ($corner -like 'bottom*') { $area.Bottom - 144 } else { $area.Top + 28 }
  $w.add_MouseEnter({ param($s) Hold $s })
  $w.add_MouseLeave({ param($s) if (!$s.Tag.leaving) { $s.Tag.held = $false; Drain $s } })
  $close = $w.FindName('Close')
  $close.Tag = $w
  $close.add_MouseEnter({ param($s) $s.Background = Brush (Theme).hover })
  $close.add_MouseLeave({ param($s) $s.Background = Brush '#00000000' })
  $close.add_MouseLeftButtonUp({ param($s, $e) $e.Handled = $true; Dismiss $s.Tag })
  $card = $w.FindName('Card')
  $card.Tag = $w
  # Clicking the card shows the file where it landed, or opens the app.
  $card.add_MouseLeftButtonUp({
    param($s)
    $path = $s.Tag.Tag.path
    if ($path -and (Test-Path -LiteralPath $path)) { Start-Process explorer.exe "/select,`"$path`"" } else { Start-Process $exe }
    Dismiss $s.Tag
  })
  $w.Show()
  $toasts.Insert(0, $w)
  $target = if ($left) { $area.Left + 32 } else { $area.Right - 436 }
  Animate $w ([Windows.Window]::LeftProperty) $target 300
  Animate $w ([Windows.UIElement]::OpacityProperty) 1 220
  Drain $w
  Arrange
}

function Describe($e) {
  $folder = [IO.Path]::GetFileName([IO.Path]::GetDirectoryName($e.to))
  $category = $null
  $parts = @([IO.Path]::GetDirectoryName($e.to) -split '[\\/]')
  [Array]::Reverse($parts)
  foreach ($p in $parts) { if ($colors.ContainsKey($p)) { $category = $p; break } }
  if (!$category) { $category = 'Other' }
  $n = @{ title = [IO.Path]::GetFileName($e.from); text = "Moved to $folder"; glyph = $category; color = $colors[$category]; path = $e.to }
  if ($e.kind -eq 'Duplicate') { $n.text = 'Identical copy set aside'; $n.glyph = 'Duplicates'; $n.color = $colors['Duplicates'] }
  if ($e.kind -eq 'Watched') { $n.text = 'Watched. Moved to Videos\Watched'; $n.glyph = 'check'; $n.color = '#35A862' }
  $n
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
  Invoke-RestMethod -Method Post "http://localhost:47615/api/$name" -Headers @{ 'X-Token' = (Get-Content (Join-Path $data 'token') -Raw) } -Body '' -TimeoutSec 4
}

$menuXaml = @'
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
  WindowStyle="None" AllowsTransparency="True" Background="Transparent" Topmost="True" ShowInTaskbar="False" SizeToContent="WidthAndHeight"
  FontFamily="Segoe UI Variable Text, Segoe UI">
  <Grid Margin="16">
    <Border CornerRadius="{r}" Background="{bg}">
      <Border.Effect><DropShadowEffect Color="#000000" Direction="300" ShadowDepth="{depth}" BlurRadius="{blur}" Opacity="{shade}"/></Border.Effect>
    </Border>
    <Border CornerRadius="{r}" Background="{bg}" BorderBrush="{line}" BorderThickness="{bw}" Padding="6" Width="250">
      <StackPanel x:Name="Panel">
        <StackPanel Orientation="Horizontal" Margin="8,8,8,10">
          <Image x:Name="Logo" Width="34" Height="34"/>
          <StackPanel Margin="11,0,0,0" VerticalAlignment="Center">
            <TextBlock Text="cspro" Foreground="{text}" FontSize="15" FontWeight="Bold"/>
            <StackPanel Orientation="Horizontal">
              <Ellipse x:Name="Dot" Width="7" Height="7" Margin="0,1,6,0" VerticalAlignment="Center"/>
              <TextBlock x:Name="Status" Foreground="{muted}" FontSize="11"/>
            </StackPanel>
          </StackPanel>
        </StackPanel>
      </StackPanel>
    </Border>
  </Grid>
</Window>
'@

$itemXaml = @'
<Button xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml" Cursor="Hand" Foreground="{text}" FontSize="13">
  <Button.Template>
    <ControlTemplate TargetType="Button">
      <Border x:Name="b" CornerRadius="8" Padding="10,8" Background="Transparent">
        <StackPanel Orientation="Horizontal">
          <Viewbox Width="18" Height="18" Margin="0,0,12,0"><Canvas x:Name="Icon" Width="24" Height="24"/></Viewbox>
          <ContentPresenter VerticalAlignment="Center"/>
        </StackPanel>
      </Border>
      <ControlTemplate.Triggers>
        <Trigger Property="IsMouseOver" Value="True"><Setter TargetName="b" Property="Background" Value="{hover}"/></Trigger>
        <Trigger Property="IsKeyboardFocused" Value="True"><Setter TargetName="b" Property="Background" Value="{hover}"/></Trigger>
      </ControlTemplate.Triggers>
    </ControlTemplate>
  </Button.Template>
</Button>
'@

$script:menu = $null
function Show-Menu {
  if ($script:menu) { $script:menu.Close() }
  $t = Theme
  $script:menu = [Windows.Markup.XamlReader]::Parse((Paint $menuXaml $t))
  $panel = $script:menu.FindName('Panel')
  $icon = [Drawing.Icon]::ExtractAssociatedIcon($exe)
  $script:menu.FindName('Logo').Source = [Windows.Interop.Imaging]::CreateBitmapSourceFromHIcon($icon.Handle, [Windows.Int32Rect]::Empty, [Windows.Media.Imaging.BitmapSizeOptions]::FromEmptyOptions())
  $on = $false
  try { $on = (Api 'state').config.enabled } catch {}
  $script:menu.FindName('Status').Text = if ($on) { 'Organizing is on' } else { 'Organizing is off' }
  $script:menu.FindName('Dot').Fill = Brush $(if ($on) { '#35C987' } else { $t.muted })

  $toggle = if ($on) { @('Pause organizing', 'pause', { Api 'pause' }) } else { @('Turn on in cspro', 'bolt', { Start-Process $exe }) }
  $items = @(
    @('Open cspro', 'external', { Start-Process $exe }),
    @('Sort now', 'sparkles', { Api 'sort' }),
    $toggle,
    @('Open library', 'folder', { Start-Process (Api 'state').library }),
    $null,
    @('Quit', 'power', { Api 'quit' })
  )
  foreach ($item in $items) {
    if (!$item) {
      $rule = New-Object Windows.Controls.Border
      $rule.Height = 1
      $rule.Margin = '8,5,8,5'
      $rule.Background = Brush $(if ($t.bw -gt 1) { $t.hover } else { $t.line })
      [void]$panel.Children.Add($rule)
      continue
    }
    $b = [Windows.Markup.XamlReader]::Parse((Paint $itemXaml $t))
    $b.Content = $item[0]
    $b.Tag = $item[2]
    $b.add_Click({ param($s) $script:menu.Hide(); try { & $s.Tag } catch {} })
    [void]$panel.Children.Add($b)
    [void]$b.ApplyTemplate()
    $color = if ($item[0] -eq 'Quit') { '#FF6B7D' } else { $t.accent }
    Glyph $b.Template.FindName('Icon', $b) $item[1] $color
  }

  $point = [Windows.Forms.Cursor]::Position
  $script:menu.Left = -10000
  $script:menu.Show()
  $scale = [Windows.PresentationSource]::FromVisual($script:menu).CompositionTarget.TransformToDevice.M11
  $area = [Windows.SystemParameters]::WorkArea
  $script:menu.Left = [Math]::Max($area.Left, [Math]::Min($point.X / $scale, $area.Right - $script:menu.ActualWidth))
  $script:menu.Top = [Math]::Max($area.Top, [Math]::Min($point.Y / $scale, $area.Bottom) - $script:menu.ActualHeight)
  $script:menu.add_Deactivated({ param($s) $s.Hide() })
  $script:menu.add_KeyDown({ param($s, $e) if ($e.Key -eq 'Escape') { $s.Hide() } })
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
    if ($w.Tag.leaving) {
      if ((Get-Date) -ge $w.Tag.gone) { $w.Close(); $toasts.Remove($w) }
    }
    elseif (!$w.Tag.held -and ((Get-Date) - $w.Tag.since).TotalMilliseconds -ge $w.Tag.left) { Dismiss $w }
  }
  if ($queue.Count -and $toasts.Count -lt 4 -and $ticks % 3 -eq 0) { Show-Toast $queue.Dequeue() }
  if ($ticks % 4) { return }
  $h = AppWindow
  if (!(Get-Process -Id $parent -ErrorAction SilentlyContinue)) {
    if ($h -ne [IntPtr]::Zero) { [void][U]::PostMessage($h, 0x10, [IntPtr]::Zero, [IntPtr]::Zero) }
    $tray.Dispose()
    [Windows.Threading.Dispatcher]::CurrentDispatcher.InvokeShutdown()
    return
  }
  if ($h -ne [IntPtr]::Zero -and [U]::IsIconic($h)) { [void][U]::ShowWindow($h, 0) }
  # "Show a test notification" in Settings leaves this file behind.
  $test = Join-Path $data 'toast.test'
  if (Test-Path $test) {
    $script:preview = @{ corner = (Get-Content $test -Raw).Trim(); until = (Get-Date).AddMilliseconds($life + 1500) }
    Remove-Item $test -ErrorAction SilentlyContinue
    $queue.Enqueue(@{ title = 'holiday-video.mp4'; text = 'Moved to Videos'; glyph = 'Videos'; color = $colors['Videos']; path = $null })
  }
  $news = @(Read-News | Where-Object { $_.kind -ne 'Empty' })
  if ($h -ne [IntPtr]::Zero -and [U]::IsWindowVisible($h)) { return }
  foreach ($e in ($news | Select-Object -First 3)) { $queue.Enqueue((Describe $e)) }
  if ($news.Count -gt 3) {
    $queue.Enqueue(@{ title = "$($news.Count - 3) more files"; text = 'Click to see Activity in cspro'; glyph = 'list'; color = (Theme).accent; path = $null })
  }
})
$timer.Start()
[Windows.Threading.Dispatcher]::Run()
""";
}
