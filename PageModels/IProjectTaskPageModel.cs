using CommunityToolkit.Mvvm.Input;
using Mini_aplikacija.Models;

namespace Mini_aplikacija.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}