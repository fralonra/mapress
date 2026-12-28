using System.Collections.ObjectModel;
using System.Reactive.Threading.Tasks;
using System.Threading.Tasks;
using Mapress.Services;
using Mapress.Views;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class StartupWindowViewModel : ViewModelBase
{
    public ReadOnlyObservableCollection<LocalFileViewModel> RecentFiles { get; } = RecentFilesService.Current.List;

    public NewProjectViewModel NewProject { get; } = new();

    public async Task OpenRecentFile(string path)
    {
        await OpenCommand.Execute(path).ToTask();
    }

    [ReactiveCommand]
    private void New()
    {
        WorkspaceService.Current.NewProjectAndSetCurrent(NewProject.GetParameter());
        LifetimeService.Current.TrySwitchWindow<EditorWindow>();
    }

    [ReactiveCommand]
    private async Task OpenAsync(string? path)
    {
        var opened = await GlobalCmdsViewModel.Current.OpenCommand.Execute(path).ToTask();
        if (opened)
        {
            LifetimeService.Current.TrySwitchWindow<EditorWindow>();
        }
    }
}