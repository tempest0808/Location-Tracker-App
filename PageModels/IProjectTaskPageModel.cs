using CommunityToolkit.Mvvm.Input;
using TrackerApp1.Models;

namespace TrackerApp1.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}