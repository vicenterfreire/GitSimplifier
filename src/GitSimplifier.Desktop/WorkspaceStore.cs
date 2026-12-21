using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GitSimplifier.Desktop;

public interface IWorkspaceStore
{
    SavedWorkspace? Load();

    void Save(SavedWorkspace workspace);
}

public sealed class SavedWorkspace
{
    public string ActiveTabId { get; set; } = string.Empty;

    public List<SavedTab> Tabs { get; set; } = [];
}

public sealed class SavedTab
{
    public string Id { get; set; } = string.Empty;

    public string Path { get; set; } = string.Empty;

    public PanelView View { get; set; }

    public string SelectedBranchName { get; set; } = string.Empty;
}

public sealed class JsonWorkspaceStore : IWorkspaceStore
{
    private static readonly string DirectoryPath = System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "GitSimplifier");

    private static readonly string FilePath = System.IO.Path.Combine(DirectoryPath, "workspaces.json");

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public SavedWorkspace? Load()
    {
        if (!File.Exists(FilePath))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<SavedWorkspace>(File.ReadAllText(FilePath), Options);
        }
        catch
        {
            return null;
        }
    }

    public void Save(SavedWorkspace workspace)
    {
        Directory.CreateDirectory(DirectoryPath);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(workspace, Options));
    }
}
