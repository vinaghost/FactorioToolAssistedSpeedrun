using System.Windows;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.DependencyInjection;
using CommunityToolkit.Mvvm.Input;

using FactorioToolAssistedSpeedrun.Commands.Steps;
using FactorioToolAssistedSpeedrun.Queries;
using FactorioToolAssistedSpeedrun.Services;

using Microsoft.Extensions.DependencyInjection;

namespace FactorioToolAssistedSpeedrun.ViewModels
{
    public partial class ReplaceViewModel : ObservableObject
    {
        private readonly IDataService _dataService;
        private readonly ICommandStack _commandStack;

        public ReplaceViewModel()
        {
            _dataService = Ioc.Default.GetRequiredService<IDataService>();
            _commandStack = Ioc.Default.GetRequiredService<ICommandStack>();
        }

        [ActivatorUtilitiesConstructor]
        public ReplaceViewModel(IDataService dataService, ICommandStack commandStack)
        {
            _dataService = dataService;
            _commandStack = commandStack;
        }

        [ObservableProperty]
        private string _findX = "";

        [ObservableProperty]
        private string _findY = "";

        [ObservableProperty]
        private string _replaceX = "";

        [ObservableProperty]
        private string _replaceY = "";

        [ObservableProperty]
        private int _instancesFound;

        [RelayCommand]
        private void Find()
        {
            if (!_dataService.IsProjectDataLoaded)
            {
                MessageBox.Show("Project data is not loaded. Please load the project data file first.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var findXValid = double.TryParse(FindX, out var findX);
            var findYValid = double.TryParse(FindY, out var findY);
            if (!findXValid || !findYValid)
            {
                MessageBox.Show("Invalid coordinates. Please enter valid numeric values for Find X and Find Y.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var countPointQuery = new CountPointQuery
            {
                ProjectDataFile = _dataService.ProjectDataFile,
                X = findX,
                Y = findY
            };

            InstancesFound = countPointQuery.Execute();
        }

        [RelayCommand]
        private void Replace()
        {
            if (!_dataService.IsProjectDataLoaded)
            {
                MessageBox.Show("Project data is not loaded. Please load the project data file first.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var findXValid = double.TryParse(FindX, out var findX);
            var findYValid = double.TryParse(FindY, out var findY);
            var replaceXValid = double.TryParse(ReplaceX, out var replaceX);
            var replaceYValid = double.TryParse(ReplaceY, out var replaceY);
            if (!findXValid || !findYValid || !replaceXValid || !replaceYValid)
            {
                MessageBox.Show("Invalid coordinates. Please enter valid numeric values for Find X, Find Y, Replace X, and Replace Y.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var command = _commandStack.Push<ReplacePointCommand>();
            if (command is not null)
            {
                command.Setup(new("", findX, findY, replaceX, replaceY));
                command.Commit();
            }

            MessageBox.Show($"Replaced {InstancesFound} instances of point ({findX}, {findY}) with ({replaceX}, {replaceY}).", "Replace Complete", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}