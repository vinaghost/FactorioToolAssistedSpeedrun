using System.Collections.ObjectModel;

using FactorioToolAssistedSpeedrun.Models.UI;

namespace FactorioToolAssistedSpeedrun.Commands.Steps
{
    public interface IUICommand
    {
        void UICommit(ObservableCollection<StepModel> collection);

        void UIRollback(ObservableCollection<StepModel> collection);
    }
}