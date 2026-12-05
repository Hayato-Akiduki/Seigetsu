namespace Seigetsu.Data;

/// <summary>保存先のパス。v6（Python 版）と同じ場所を使うので、データをそのまま引き継げる。</summary>
public static class AppPaths
{
    public static string DataDir { get; } = ResolveDataDir();

    public static string DatabasePath => Path.Combine(DataDir, "seigetsu.db");

    // v6 の error.log と混ざらないよう、C# 版は別のファイルに書く
    public static string ErrorLogPath => Path.Combine(DataDir, "error-v7.log");

    /// <summary>長崎大学モードのブラウザ（WebView2）のログイン状態などを置く場所。</summary>
    public static string WebViewDir => Path.Combine(DataDir, "webview");

    /// <summary>LACS の授業の窓で開いた PDF などを一時的に置く場所（古いものは窓を開くときに消す）。</summary>
    public static string LacsFilesDir => Path.Combine(DataDir, "lacs-files");

    private static string ResolveDataDir()
    {
        // テスト用に保存先を切り替えられる（v6 と同じ環境変数）
        var overrideDir = Environment.GetEnvironmentVariable("SEIGETSU_DATA_DIR");
        if (!string.IsNullOrWhiteSpace(overrideDir))
            return overrideDir;
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "akidesk");
    }
}

/// <summary>settings テーブルのキー（v6 と同じ名前）。</summary>
public static class SettingKeys
{
    public const string Appearance = "appearance_mode";   // LIGHT / DARK / SYSTEM
    public const string Background = "background_image";
    public const string City = "weather_city";
    public const string WorkMinutes = "pomodoro_work_min";
    public const string BreakMinutes = "pomodoro_break_min";
    public const string CountdownSeconds = "countdown_seconds";     // 普通のタイマーの長さ（秒。v7 だけの設定）
    public const string CloseAction = "close_action";     // quit / tray
    public const string CloseActionDefault = "tray";      // × ボタンは、はじめはタスクトレイに格納する
    public const string Splash = "splash_enabled";         // 1 / 0 起動アニメーション（v7 だけの設定）
    public const string IntroShown = "splash_intro_shown"; // 初回の大きな起動アニメーションを出したか
    public const string AutoStartDefaulted = "autostart_defaulted"; // 自動起動をはじめにオンにしたか（一度だけ。オフにしたら戻さない）
    public const string Volume = "music_volume";
    public const string SidebarCollapsed = "sidebar_collapsed"; // 1 / 0（v7 だけの設定）
    public const string FocusLock = "focus_lock";               // 1 / 0 集中タイマーのあいだ全画面でロックするか（v7 だけの設定）
    public const string DueNotify = "due_notify";               // 1 / 0 締切の通知（v7 だけの設定）
    public const string DueNotifiedOn = "due_notified_on";      // 締切を最後に知らせた日（yyyy-MM-dd）
    public const string DueEveningOn = "due_evening_on";        // 夜の締切の通知（残っている今日の分と、明日の分）を最後に出した日
    public const string SoundTimer = "notify_sound_timer";      // 通知の音（タイマー）。default / reminder / mail / im / sms / silent（v7 だけの設定）
    public const string SoundDue = "notify_sound_due";          // 通知の音（締切）
    public const string SoundClasses = "notify_sound_classes";  // 通知の音（授業の変更）
    public const string SoundStudy = "notify_sound_study";      // 通知の音（10・14・18 時の勉強の通知）
    public const string StudyNotify = "study_notify";           // 1 / 0 10・14・18 時に課題や勉強の通知を出すか（v7 だけの設定）
    public const string StudyNotified = "study_notified";       // 勉強の通知を最後に出した枠（yyyy-MM-dd HH）
    public const string NagasakiMode = "nagasaki_mode";         // 1 / 0 長崎大学モード（v7 だけの設定）
    public const string NagasakiSyncedAt = "nagasaki_synced_at";  // 大学の情報を最後に読み込めた日時
    public const string NagasakiFailedCourses = "nagasaki_failed_courses";
    public const string LacsAnnouncementsInitialized = "lacs_announcements_initialized";
    public const string NuWebNoticesInitialized = "nuweb_notices_initialized";
    public const string NagasakiStatus = "nagasaki_status";       // 前回の自動更新の結果（設定画面に出す 1 行）
    public const string LacsCurrentOnly = "lacs_current_only";    // 1 / 0 LACS の画面で、今の学期の授業だけ出すか
    public const string LacsInfoPanel = "lacs_info_panel";        // 1 / 0 LACS の画面の右に「課題と連絡」を出すか
    public const string LacsLastCourse = "lacs_last_course";      // LACS の画面で最後に選んだ授業の id
    public const string LacsListWidth = "lacs_list_width";        // LACS の画面の授業の一覧の幅
    public const string LacsInfoWidth = "lacs_info_width";        // LACS の画面の「課題と連絡」の幅
    // 背景画像を出す場所（v7 だけの設定。1 / 0）
    public const string BackgroundBanner = "background_on_banner"; // ホームの上帯
    public const string BackgroundWindow = "background_on_window"; // 窓全体
    public const string BackgroundClock = "background_on_clock";   // 時計の大画面
    public const string BackgroundStrength = "background_strength"; // 窓全体に敷いた画像の濃さ STRONG / NORMAL / WEAK
    // ホームの上帯に出すことば（v7 だけの設定）
    public const string BannerKinds = "banner_kinds";       // 出す種類（greeting,quote,season,tasks,custom をカンマで区切る）
    public const string BannerInterval = "banner_interval"; // 切り替える間隔（秒）
    public const string BannerCustom = "banner_custom";     // 自分で書いたことば（1 行に 1 つ）
}
