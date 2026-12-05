using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using Seigetsu.Data;
using Seigetsu.Services;

namespace Seigetsu;

public partial class App : Application
{
    public static SeigetsuDatabase Database { get; private set; } = null!;

    /// <summary>集中タイマーはアプリに 1 つだけ。どの画面に移っても動き続ける。</summary>
    public static FocusTimer Timer { get; private set; } = null!;

    /// <summary>BGM プレイヤーもアプリに 1 つだけ。ほかの画面に移っても流れ続ける。</summary>
    public static MusicPlayer Player { get; private set; } = null!;

    /// <summary>自動更新（インストールした霽月だけで動く）。</summary>
    public static UpdateService Updates { get; private set; } = null!;

    /// <summary>デスクトップに出している付箋の窓。</summary>
    public static DesktopStickies DesktopStickies { get; private set; } = null!;

    /// <summary>天気（ホームに出す）。</summary>
    public static WeatherService Weather { get; private set; } = null!;

    /// <summary>長崎大学モードの自動更新（時間割と LACS の課題）。</summary>
    public static NagasakiSync Nagasaki { get; private set; } = null!;

    private SingleInstance? _instance;
    private string? _restoreOnExit;

    internal void RestoreAndQuit(string backupPath)
    {
        _restoreOnExit = backupPath;
        ((Seigetsu.MainWindow)MainWindow).QuitApp();
        Shutdown(); // 別に開いた時計などの窓も閉じ、終了時の復元を実行する。
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnUnhandledException;

        // すでに動いていれば、そちらの窓を出して、こちらは何もせずに終わる
        _instance = new SingleInstance(AppPaths.DataDir);
        if (!_instance.IsFirst)
        {
            _instance.SignalFirstInstance();
            Shutdown();
            return;
        }

        // 日付の表示などを日本語にする（WPF は何もしないと英語になる）
        FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage("ja-JP")));

        Database = new SeigetsuDatabase(AppPaths.DatabasePath);
        Timer = new FocusTimer(Database);
        // 音量は v6 と同じく "0.50" のような形で保存されている
        var volume = double.TryParse(Database.GetSetting(SettingKeys.Volume, "0.5"),
            System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : 0.5;
        Player = new MusicPlayer(volume);
        Player.SetTracks(Database.GetPlaylist());
        ThemeService.Apply(Database.GetSetting(SettingKeys.Appearance, "LIGHT"));

        Updates = new UpdateService();
        // Windows の起動時の自動起動は、はじめはオンにする（一度だけ。自分でオフにしたら、そのまま）。
        // 開発中にビルドしたものを登録しないよう、インストールした霽月のときだけ
        if (Updates.CanUpdate && Database.GetSetting(SettingKeys.AutoStartDefaulted, "") == "")
        {
            AutoStart.SetEnabled(true);
            Database.SetSetting(SettingKeys.AutoStartDefaulted, "1");
        }
        DesktopStickies = new DesktopStickies();
        Weather = new WeatherService();
        Nagasaki = new NagasakiSync();
        // Windows の通知のボタンが押されたのを受け取る（通知から起動したときも、ここで受け取る）
        Toasts.Initialize(Dispatcher);

        // 起動アニメーション。Windows の起動で自動に立ち上がったときや、設定でオフにしたときは出さない。
        // はじめて開いたときだけ画面全体の大きな演出にして、2 回目からは小さな演出にする
        if (!AutoStart.LaunchedAtStartup && Database.GetSetting(SettingKeys.Splash, "1") == "1")
        {
            ISplash splash;
            if (Database.GetSetting(SettingKeys.IntroShown, "") == "")
            {
                splash = new SplashWindow();
                Database.SetSetting(SettingKeys.IntroShown, "1");
            }
            else
            {
                splash = new QuickSplashWindow();
            }
            splash.Finished += (_, _) =>
            {
                ShowMainWindow();
                splash.FadeOutAndClose();
            };
            splash.Show();
            return;
        }
        ShowMainWindow();
    }

    private void ShowMainWindow()
    {
        var main = new MainWindow();
        // 起動アニメーションの窓が先にできているので、こちらをアプリの窓だとはっきり決めておく
        MainWindow = main;
        if (AutoStart.LaunchedAtStartup)
        {
            // Windows の起動で自動に立ち上がったときは、作業のじゃまにならないよう小さくしておく
            main.WindowState = WindowState.Minimized;
            main.ShowActivated = false;
            main.Show();
            // 手前に出さないのは自動起動時だけ。以後は最大化した窓も再表示できるようにする。
            main.ShowActivated = true;
            // × でタスクトレイに隠す設定なら、タスクトレイだけに置いておく
            if (Database.GetSetting(SettingKeys.CloseAction, SettingKeys.CloseActionDefault) == "tray")
                main.Hide();
        }
        else
        {
            main.Show();
        }
        // 前回デスクトップに出していた付箋を、同じ場所に出し直す
        DesktopStickies.Refresh();
        Weather.Start();
        Nagasaki.Start();
        _instance!.ListenForShow(Dispatcher, main.ShowFromTray);
        Updates.Start(Dispatcher);

        // 「Windows に合わせる」のときは、Windows 側で明るい／暗いを切り替えたらすぐについていく
        Microsoft.Win32.SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
    }

    private void OnUserPreferenceChanged(object sender, Microsoft.Win32.UserPreferenceChangedEventArgs e)
    {
        if (e.Category != Microsoft.Win32.UserPreferenceCategory.General)
            return;
        Dispatcher.BeginInvoke(() =>
        {
            if (Database.GetSetting(SettingKeys.Appearance, "LIGHT") == "SYSTEM" && Current.MainWindow is Seigetsu.MainWindow main)
                main.ApplyAppearance("SYSTEM");
        });
    }

    // Windows のサインアウトやシャットダウンのときは、タスクトレイに隠さずに終わる
    protected override void OnSessionEnding(SessionEndingCancelEventArgs e)
    {
        if (Current.MainWindow is Seigetsu.MainWindow main)
            main.QuitApp();
        base.OnSessionEnding(e);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        // SystemEvents は静的なイベントなので、終わるときに外しておく
        Microsoft.Win32.SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
        Nagasaki?.Stop();
        // 窓やタイマーが最後の変更を書き終えてから、単一起動のロックを手放す前に復元する。
        if (_restoreOnExit is { } backup)
        {
            var safety = Path.Combine(DailyBackup.Folder, $"before-restore-{DateTime.Now:yyyy-MM-dd-HHmmss-fffffff}.db");
            try
            {
                Database.RestoreBackup(backup, safety);
                MessageBox.Show($"復元しました。次に霽月を開くと反映されます。\n\n復元直前のデータ：\n{safety}",
                    "バックアップから復元", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException
                or InvalidDataException or Microsoft.Data.Sqlite.SqliteException)
            {
                MessageBox.Show($"復元できませんでした。\n\n{error.Message}", "バックアップから復元",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        _instance?.Dispose();
        base.OnExit(e);
    }

    private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        try
        {
            Directory.CreateDirectory(AppPaths.DataDir);
            File.AppendAllText(AppPaths.ErrorLogPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {e.Exception}\n\n");
        }
        catch
        {
            // ログが書けなくても、下のメッセージは出す
        }
        MessageBox.Show($"予期しないエラーが起きました。\n\n{e.Exception.Message}", "霽月", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}
