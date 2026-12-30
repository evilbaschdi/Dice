using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Dice.Avalonia.ViewModels;
using Dice.Core;
using Dice.Core.Settings;
using SWalter.Core.AppHelpers;
using SWalter.Core.Avalonia.DependencyInjection;
using FluentAvalonia.UI.Windowing;

namespace Dice.Avalonia;

/// <inheritdoc />
public partial class MainWindow : FAAppWindow
{
    private string _initialDirectory;
    private IInitialDirectoryFromSettings _initialDirectoryFromSettings;
    private IProcessByPath _processByPath;

    /// <summary>
    ///     Constructor
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();

        var topLevel = ApplicationServices.GetRequiredService<ITopLevel>();
        topLevel.Value = TopLevel.GetTopLevel(this);
        // Here you can reference various services like Clipboard or StorageProvider from topLevel instance.

        Load();
    }

    private void Load()
    {
        _processByPath = new ProcessByPath();

        _initialDirectoryFromSettings = ApplicationServices.GetRequiredService<IInitialDirectoryFromSettings>();

        _initialDirectory = _initialDirectoryFromSettings.Value;
        ThrowTheDice.IsEnabled = !string.IsNullOrWhiteSpace(_initialDirectory) && Directory.Exists(_initialDirectory);
        InitialDirectory.Text = _initialDirectory;
    }

    [SuppressMessage("ReSharper", "UnusedParameter.Local")]
    // ReSharper disable once UnusedMember.Local
    private void InitialDirectoryOnLostFocus(object sender, RoutedEventArgs e)
    {
        ApplyDirectory(InitialDirectory.Text);
    }

    private void ApplyDirectory(string path)
    {
        ThrowTheDice.IsEnabled = Directory.Exists(path);
        if (!ThrowTheDice.IsEnabled || path == _initialDirectory)
        {
            return;
        }

        _initialDirectory = path;
        _initialDirectoryFromSettings.Value = path;
        ApplicationServices.GetRequiredService<IRollTheDiceResultPath>().Value = null;
    }

    [SuppressMessage("ReSharper", "UnusedParameter.Local")]
    // ReSharper disable once UnusedMember.Local
    private async void BrowseClick(object sender, RoutedEventArgs e)
    {
        var storageProvider = GetTopLevel().StorageProvider;

        var folderPickerOpenOptions = new FolderPickerOpenOptions
                                      {
                                          Title = "Choose Directory to dice",
                                          //SuggestedStartLocation = 
                                          AllowMultiple = false
                                      };
        var folderPicker = await storageProvider.OpenFolderPickerAsync(folderPickerOpenOptions);

        if (folderPicker.Count == 0)
        {
            return;
        }

        var path = folderPicker[0].Path.LocalPath;
        InitialDirectory.Text = path;
        ApplyDirectory(path);
    }

    private TopLevel GetTopLevel() => TopLevel.GetTopLevel(this);
    // Here you can reference various services like Clipboard or StorageProvider from topLevel instance. as TopLevel ?? throw new NullReferenceException("Invalid Owner");

    [SuppressMessage("ReSharper", "UnusedParameter.Local")]
    // ReSharper disable once UnusedMember.Local
    private void ThrowTheDiceOnPointerPressed(object sender, PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        var dicedPath = ApplicationServices.GetRequiredService<IRollTheDiceResultPath>()?.Value;

        var propertiesPointerUpdateKind = e.GetCurrentPoint(this).Properties.PointerUpdateKind;
        if (propertiesPointerUpdateKind == PointerUpdateKind.RightButtonPressed)
        {
            try
            {
                var path = dicedPath ?? _initialDirectory;
                if (!string.IsNullOrWhiteSpace(path))
                {
                    _processByPath.RunFor(path);
                }
            }
            catch (Exception)
            {
                //this.ShowMessageAsync(e.GetType().ToString(), e.Message);
            }
        }
    }
}