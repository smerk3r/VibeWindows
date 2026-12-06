using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using WinForms = System.Windows.Forms;
using Drawing = System.Drawing;

namespace VibeWindows;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _clockTimer = new() { Interval = TimeSpan.FromSeconds(15), Priority = DispatcherPriority.Background };
    private readonly DispatcherTimer _gameTimer = new() { Interval = TimeSpan.FromSeconds(2), Priority = DispatcherPriority.Background };
    private readonly WinForms.NotifyIcon _trayIcon;
    private readonly string _settingsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VibeWindows", "settings.json");
    private AppSettings _settings = new();
    private bool _expanded;
    private bool _hiddenForFullscreen;
    private bool _focusMode;
    private bool _timerRunning;
    private DateTime _timerEndsAt;
    private bool _allowClose;

    public MainWindow()
    {
        InitializeComponent();
        _settings = LoadSettings();
        _trayIcon = new WinForms.NotifyIcon
        {
            Text = "VibeWindows",
            Icon = Drawing.SystemIcons.Application,
            Visible = true,
            ContextMenuStrip = new WinForms.ContextMenuStrip()
        };
        _trayIcon.ContextMenuStrip.Items.Add("Показать / скрыть", null, (_, _) => Dispatcher.Invoke(ToggleVisibility));
        _trayIcon.ContextMenuStrip.Items.Add("Выход", null, (_, _) => Dispatcher.Invoke(ExitApplication));
        _trayIcon.DoubleClick += (_, _) => Dispatcher.Invoke(ToggleVisibility);

        _clockTimer.Tick += (_, _) => UpdateClock();
        _gameTimer.Tick += (_, _) => CheckFullscreen();
        SourceInitialized += (_, _) => RegisterHotKey();
        UpdateClock();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        PositionIsland();
        _clockTimer.Start();
        _gameTimer.Start();
        if (_settings.HideInFullscreen) CheckFullscreen();
    }

    private void PositionIsland()
    {
        var area = SystemParameters.WorkArea;
        Left = area.Left + (area.Width - Width) / 2;
        Top = area.Top + 8;
    }

    private void UpdateClock()
    {
        ClockText.Text = DateTime.Now.ToString("HH:mm");
        if (_timerRunning)
        {
            var left = _timerEndsAt - DateTime.Now;
            if (left <= TimeSpan.Zero)
            {
                _timerRunning = false;
                StatusText.Text = "Таймер завершён";
                DetailText.Text = "Время вышло.";
                System.Media.SystemSounds.Asterisk.Play();
            }
            else StatusText.Text = $"Таймер · {left:mm\\:ss}";
        }
    }

    private void Window_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e) => SetExpanded(true);
    private void Window_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e) => SetExpanded(false);

    private void SetExpanded(bool expand)
    {
        if (_hiddenForFullscreen || _expanded == expand) return;
        _expanded = expand;
        ExpandedPanel.Visibility = expand ? Visibility.Visible : Visibility.Collapsed;
        var target = expand ? 184d : 82d;
        var animation = new DoubleAnimation(target, TimeSpan.FromMilliseconds(160))
        {
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
        };
        BeginAnimation(HeightProperty, animation);
    }

    private void CheckFullscreen()
    {
        if (!_settings.HideInFullscreen) return;
        var fullscreen = IsForegroundFullscreen();
        if (fullscreen && IsVisible)
        {
            _hiddenForFullscreen = true;
            Hide();
        }
        else if (!fullscreen && _hiddenForFullscreen)
        {
            _hiddenForFullscreen = false;
            Show();
            PositionIsland();
        }
    }

    private static bool IsForegroundFullscreen()
    {
        var hwnd = GetForegroundWindow();
        if (hwnd == IntPtr.Zero || !GetWindowRect(hwnd, out var rect)) return false;
        GetWindowThreadProcessId(hwnd, out var pid);
        if (pid == (uint)Environment.ProcessId) return false;
        var monitor = MonitorFromWindow(hwnd, 2);
        var info = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
        if (!GetMonitorInfo(monitor, ref info)) return false;
        const int tolerance = 3;
        return rect.Left <= info.Monitor.Left + tolerance &&
               rect.Top <= info.Monitor.Top + tolerance &&
               rect.Right >= info.Monitor.Right - tolerance &&
               rect.Bottom >= info.Monitor.Bottom - tolerance;
    }

    private void Timer_Click(object sender, RoutedEventArgs e)
    {
        if (_timerRunning)
        {
            _timerRunning = false;
            StatusText.Text = "Таймер остановлен";
            DetailText.Text = "Нажми «Таймер», чтобы запустить снова.";
        }
        else
        {
            _timerEndsAt = DateTime.Now.AddMinutes(5);
            _timerRunning = true;
            StatusText.Text = "Таймер · 05:00";
            DetailText.Text = "Запущен короткий таймер на 5 минут.";
        }
    }

    private void Focus_Click(object sender, RoutedEventArgs e)
    {
        _focusMode = !_focusMode;
        StatusText.Text = _focusMode ? "Режим фокуса включён" : "Режим фокуса выключен";
        DetailText.Text = _focusMode ? "Островок будет показывать минимум информации." : "Обычный режим.";
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        _settings.HideInFullscreen = !_settings.HideInFullscreen;
        SaveSettings();
        DetailText.Text = _settings.HideInFullscreen
            ? "Автоскрытие в полноэкранных приложениях включено."
            : "Автоскрытие в полноэкранных приложениях выключено.";
    }

    private void ToggleVisibility()
    {
        if (IsVisible) Hide();
        else { Show(); PositionIsland(); }
    }

    private void ExitApplication()
    {
        _allowClose = true;
        _trayIcon.Visible = false;
        _trayIcon.Dispose();
        UnregisterHotKey(new System.Windows.Interop.WindowInteropHelper(this).Handle, 1);
        Close();
        System.Windows.Application.Current.Shutdown();
    }

    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (!_allowClose)
        {
            e.Cancel = true;
            Hide();
        }
        else
        {
            _clockTimer.Stop();
            _gameTimer.Stop();
            _trayIcon.Visible = false;
        }
    }

    private AppSettings LoadSettings()
    {
        try
        {
            if (File.Exists(_settingsPath))
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(_settingsPath)) ?? new AppSettings();
        }
        catch { }
        return new AppSettings();
    }

    private void SaveSettings()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_settingsPath)!);
            File.WriteAllText(_settingsPath, JsonSerializer.Serialize(_settings, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { }
    }

    private void RegisterHotKey()
    {
        var hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
        RegisterHotKey(hwnd, 1, MOD_CONTROL | MOD_ALT, 0x56); // Ctrl + Alt + V
        var source = System.Windows.Interop.HwndSource.FromHwnd(hwnd);
        source?.AddHook((IntPtr h, int msg, IntPtr wp, IntPtr lp, ref bool handled) =>
        {
            if (msg == WM_HOTKEY && wp.ToInt32() == 1) { ToggleVisibility(); handled = true; }
            return IntPtr.Zero;
        });
    }

    private const int WM_HOTKEY = 0x0312;
    private const uint MOD_ALT = 0x0001, MOD_CONTROL = 0x0002;
    [DllImport("user32.dll")] private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
    [DllImport("user32.dll")] private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr hWnd, out RectNative rect);
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);
    [DllImport("user32.dll")] private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint flags);
    [DllImport("user32.dll", CharSet = CharSet.Auto)] private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MonitorInfo info);

    [StructLayout(LayoutKind.Sequential)] private struct RectNative { public int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private struct MonitorInfo
    {
        public int Size;
        public RectNative Monitor;
        public RectNative Work;
        public uint Flags;
    }

    private sealed class AppSettings { public bool HideInFullscreen { get; set; } = true; }
}