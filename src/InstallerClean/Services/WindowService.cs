using System.Windows;
using InstallerClean.Helpers;
using InstallerClean.ViewModels;

namespace InstallerClean.Services;

/// <summary>
/// Opens the windows the main window offers: the two Details windows, About and the
/// report window. Each is owned by the main window and shown with <c>ShowDialog</c>, so
/// none of them can be reached or used on its own.
///
/// That ownership is why each of them carries <c>ShowInTaskbar="False"</c> in its
/// own XAML, as does every Window in the app bar the main one. Without it a
/// window opened here would put a second InstallerClean button in the taskbar and
/// a second entry in Alt+Tab for as long as it was open, offering a switch to a
/// window that can only be reached through the one already there.
/// </summary>
public sealed class WindowService : IWindowService
{
    private readonly ISettingsService _settingsService;
    private readonly IWindowsRegion _windowsRegion;

    /// <summary>
    /// <paramref name="settingsService"/> and <paramref name="windowsRegion"/> go to
    /// the About window: the first for its update-check box, the second for the
    /// address its tip pill opens.
    /// </summary>
    public WindowService(ISettingsService settingsService, IWindowsRegion windowsRegion)
    {
        _settingsService = settingsService;
        _windowsRegion = windowsRegion;
    }

    private int _openDialogs;

    public bool IsDialogOpen => _openDialogs > 0;

    public event EventHandler? DialogsClosed;

    /// <summary>Shows <paramref name="window"/> modally, counted while it is open.</summary>
    private void ShowCounted(Window window)
    {
        _openDialogs++;
        try
        {
            window.ShowDialog();
        }
        finally
        {
            if (--_openDialogs == 0)
                DialogsClosed?.Invoke(this, EventArgs.Empty);
        }
    }

    public void ShowOrphanedDetails(OrphanedFilesViewModel viewModel)
    {
        if (Application.Current is null) return;
        var window = new OrphanedFilesWindow(viewModel)
        {
            Owner = Application.Current.MainWindow,
        };
        ShowCounted(window);
    }

    public void ShowRegisteredDetails(RegisteredFilesViewModel viewModel)
    {
        if (Application.Current is null) return;
        var window = new RegisteredFilesWindow(viewModel)
        {
            Owner = Application.Current.MainWindow,
        };
        ShowCounted(window);
    }

    public void ShowAbout()
    {
        if (Application.Current is null) return;
        var window = new AboutWindow(_settingsService, _windowsRegion)
        {
            Owner = Application.Current.MainWindow,
        };
        ShowCounted(window);
    }

    public void ShowReport(string? report)
    {
        if (Application.Current is null) return;
        var window = new ReportWindow(report)
        {
            Owner = Application.Current.MainWindow,
        };
        ShowCounted(window);
    }

    public void CloseMainWindow()
    {
        Application.Current?.MainWindow?.Close();
    }

    public void OpenUrl(string url) => UrlLauncher.OpenUrl(url);

    public bool CopyToClipboard(string text) => UrlLauncher.TryCopyToClipboard(text);

    public void RelaunchForLanguageChange()
        => (Application.Current as App)?.RelaunchForLanguageChange();

    public Task<bool> StartUpdateAndCloseAsync(PreparedUpdate prepared)
        => Application.Current is App app
            ? app.StartUpdateAndCloseAsync(prepared)
            : Task.FromResult(false);

    public bool IsInstanceLockLost() => App.IsInstanceLockLost();
}
