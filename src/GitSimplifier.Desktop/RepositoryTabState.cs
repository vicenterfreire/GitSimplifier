using GitSimplifier.Domain.Entities;

namespace GitSimplifier.Desktop;

public sealed class RepositoryTabState
{
    public RepositoryTabState(string path)
        : this(Guid.NewGuid().ToString("N"), path, PanelView.Branches, string.Empty)
    {
    }

    public RepositoryTabState(string id, string path, PanelView view, string selectedBranchName)
    {
        Id = id;
        Path = path;
        View = view;
        SelectedBranchName = selectedBranchName;

        var trimmedPath = path.TrimEnd(System.IO.Path.DirectorySeparatorChar, System.IO.Path.AltDirectorySeparatorChar);
        Name = System.IO.Path.GetFileName(trimmedPath);
        if (string.IsNullOrWhiteSpace(Name))
        {
            Name = trimmedPath;
        }
    }

    public string Id { get; }

    public string Path { get; }

    public string Name { get; }

    public PanelView View { get; set; }

    public string SelectedBranchName { get; set; }

    public string CommitMessage { get; set; } = string.Empty;

    public string NewBranchName { get; set; } = string.Empty;

    public string Diff { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public bool StatusIsError { get; set; }

    public bool IsLoading { get; set; } = true;

    public List<Branch> Branches { get; } = [];

    public List<Commit> Commits { get; } = [];

    public Branch? CurrentBranch => Branches.FirstOrDefault(branch => branch.IsCurrent);

    public Branch? SelectedBranch
        => Branches.FirstOrDefault(branch => branch.Name == SelectedBranchName);

    public void SetStatus(string message, bool isError)
    {
        Status = message;
        StatusIsError = isError;
    }

    public void ClearStatus()
    {
        Status = string.Empty;
        StatusIsError = false;
    }
}
