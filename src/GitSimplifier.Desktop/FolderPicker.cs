using System.IO;

namespace GitSimplifier.Desktop;

public interface IFolderPicker
{
    string? PickFolder(string? initialPath = null);
}

public sealed class WpfFolderPicker : IFolderPicker
{
    public string? PickFolder(string? initialPath = null)
        => System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            var dialog = new Microsoft.Win32.OpenFolderDialog
            {
                Title = "Selecione o repositório Git"
            };

            if (!string.IsNullOrWhiteSpace(initialPath) && Directory.Exists(initialPath))
            {
                dialog.InitialDirectory = initialPath;
            }

            return dialog.ShowDialog() == true
                ? dialog.FolderName
                : null;
        });
}
