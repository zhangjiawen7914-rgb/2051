using _2051.Models;
using CommunityToolkit.Mvvm.Input;

namespace _2051.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}