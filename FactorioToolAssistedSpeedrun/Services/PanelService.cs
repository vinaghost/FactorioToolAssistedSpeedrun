using System.Collections.ObjectModel;

using CommunityToolkit.Mvvm.ComponentModel;

using FactorioToolAssistedSpeedrun.Commands.Features;
using FactorioToolAssistedSpeedrun.Constants;
using FactorioToolAssistedSpeedrun.Entities;
using FactorioToolAssistedSpeedrun.Enums;
using FactorioToolAssistedSpeedrun.Misc;
using FactorioToolAssistedSpeedrun.Models.UI;
using FactorioToolAssistedSpeedrun.Queries;

using Microsoft.Data.Sqlite;

namespace FactorioToolAssistedSpeedrun.Services
{
    public partial class PanelService : ObservableObject
    {
        private readonly IDataService _dataService;

        public PanelService(IDataService dataService)
        {
            _dataService = dataService;

            _dataService.OnProjectDataLoaded += OnProjectDataLoaded;
        }

        private void OnProjectDataLoaded()
        {
            var getStepsQuery = new GetStepsQuery
            {
                Name = "",
                ProjectDataFile = _dataService.ProjectDataFile,
            };
            var steps = getStepsQuery.Execute();

            var getSelectedRowQuery = new GetSelectedRowQuery
            {
                ProjectDataFile = _dataService.ProjectDataFile
            };
            var row = getSelectedRowQuery.Execute() + 1;

            var getTemplatesQuery = new GetTemplatesQuery()
            {
                ProjectDataFile = _dataService.ProjectDataFile,
            };
            var templates = getTemplatesQuery.Execute();

            var getCraftingStepQUery = new GetCraftingStepQuery()
            {
                ProjectDataFile = _dataService.ProjectDataFile
            };

            var crafts = getCraftingStepQUery.Execute();
            App.Current.Dispatcher.Invoke(() =>
            {
                LoadSteps(steps);

                TemplateCollection.Clear();
                foreach (var template in templates)
                {
                    TemplateCollection.Add(template);
                }
                if (TemplateCollection.Count > 0)
                    SelectedTemplate = TemplateCollection[0];

                ScrollTo(row);

                LoadCrafting(crafts);
            });
        }

        partial void OnSelectedTemplateChanged(string? value)
        {
            LoadTemplateSteps(value);
        }

        public ObservableCollectionEx<StepModel> StepCollection { get; set; } = [];

        public StepModel? SelectedStep =>
            SelectedStepIndex >= 0 && SelectedStepIndex < StepCollection.Count
                ? StepCollection[SelectedStepIndex]
                : null;

        [ObservableProperty]
        public partial int SelectedStepIndex { get; set; } = -1;

        private CancellationTokenSource? _selectedStepIndexUpdateCancellation;

        async partial void OnSelectedStepIndexChanged(int value)
        {
            _selectedStepIndexUpdateCancellation?.Cancel();
            _selectedStepIndexUpdateCancellation?.Dispose();

            var cancellationSource = new CancellationTokenSource();
            _selectedStepIndexUpdateCancellation = cancellationSource;

            try
            {
                await Task.Delay(100, cancellationSource.Token);
                await UpdateSettingCommand.Execute(_dataService.ProjectDataFile, SettingConstants.SelectedRow, value.ToString());
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                if (ReferenceEquals(_selectedStepIndexUpdateCancellation, cancellationSource))
                {
                    _selectedStepIndexUpdateCancellation = null;
                    cancellationSource.Dispose();
                }
            }
        }

        public ObservableCollectionEx<CraftingModel> CraftingCollection { get; set; } = [];

        public CraftingModel? SelectedCraftStep =>
            SelectedCraftStepIndex >= 0 && SelectedCraftStepIndex < CraftingCollection.Count
                ? CraftingCollection[SelectedCraftStepIndex]
                : null;

        [ObservableProperty]
        public partial int SelectedCraftStepIndex { get; set; } = -1;

        public ObservableCollectionEx<StepModel> TemplateStepCollection { get; set; } = [];

        public StepModel? SelectedTemplateStep =>
            SelectedTemplateStepIndex >= 0 && SelectedTemplateStepIndex < TemplateStepCollection.Count
                ? TemplateStepCollection[SelectedTemplateStepIndex]
                : null;

        [ObservableProperty]
        public partial int SelectedTemplateStepIndex { get; set; } = -1;

        public ObservableCollection<string> TemplateCollection { get; set; } = [];

        [ObservableProperty]
        public partial string? SelectedTemplate { get; set; }

        [ObservableProperty]
        public partial int X { get; set; }

        [ObservableProperty]
        public partial int Y { get; set; }

        [ObservableProperty]
        public partial int Offset { get; set; }

        [ObservableProperty]
        public partial int Multipler { get; set; } = 1;

        partial void OnMultiplerChanged(int value)
        {
            if (value < 1)
            {
                Multipler = 1;
            }
        }

        [ObservableProperty]
        public partial int Iterator { get; set; }

        [ObservableProperty]
        public partial TemplateDirectionType TemplateDirection { get; set; }

        public ObservableCollection<TemplateDirectionType> TemplateDirections { get; set; } =
        [
            TemplateDirectionType.Normal,
            TemplateDirectionType.Left,
            TemplateDirectionType.Reverse,
            TemplateDirectionType.Right,
        ];

        public Action? StepsChangeStarted;
        public Action? StepsChangeCompleted;

        public Action? ScrollToSelectedStep;

        public void ScrollTo(int line)
        {
            if (line < 1 || line > StepCollection.Count)
            {
                return;
            }
            SelectedStepIndex = line - 1;
            ScrollToSelectedStep?.Invoke();
        }

        public void LoadCraft()
        {
            if (!_dataService.IsProjectDataLoaded)
            {
                App.Current.Dispatcher.Invoke(() => LoadCrafting([]));
                return;
            }
            var getCraftingStepQUery = new GetCraftingStepQuery()
            {
                ProjectDataFile = _dataService.ProjectDataFile
            };
            var crafts = getCraftingStepQUery.Execute();

            var currentItem = SelectedCraftStep?.Id ?? Guid.Empty;
            App.Current.Dispatcher.Invoke(() =>
            {
                LoadCrafting(crafts);
                if (currentItem != Guid.Empty)
                {
                    var selectedCraftStep = CraftingCollection.FirstOrDefault(x => x.Id == currentItem);
                    if (selectedCraftStep is not null)
                        SelectedCraftStepIndex = CraftingCollection.IndexOf(selectedCraftStep);
                }
            });
        }

        public void LoadTemplateSteps(string? templateName = "")
        {
            if (string.IsNullOrEmpty(templateName))
            {
                templateName = SelectedTemplate ?? "";
            }

            if (!_dataService.IsProjectDataLoaded || string.IsNullOrEmpty(templateName))
            {
                App.Current.Dispatcher.Invoke(() => LoadSteps([], true));
                return;
            }

            var getStepsQuery = new GetStepsQuery()
            {
                Name = templateName,
                ProjectDataFile = _dataService.ProjectDataFile!,
            };

            var steps = getStepsQuery.Execute();

            App.Current.Dispatcher.Invoke(() => LoadSteps(steps, true));
        }

        public void AddTemplate(string templateName)
        {
            if (string.IsNullOrEmpty(templateName))
            {
                return;
            }
            if (!TemplateCollection.Contains(templateName))
            {
                TemplateCollection.Add(templateName);
                SelectedTemplate = templateName;
            }
        }

        public void RemoveTemplate(string templateName)
        {
            if (string.IsNullOrEmpty(templateName))
            {
                return;
            }
            TemplateCollection.Remove(templateName);
            if (SelectedTemplate == templateName)
            {
                SelectedTemplate = TemplateCollection.Count > 0 ? TemplateCollection[0] : null;
            }

            using var context = new ProjectDbContext(_dataService.ProjectDataFile!);
            context.ExecuteNonQuery("DELETE FROM Steps WHERE Name = $name", new SqliteParameter("$name", templateName));
        }

        private void LoadCrafting(List<Step> steps)
        {
            var collection = CraftingCollection;

            collection.SupressNotifications();
            if (steps.Count < collection.Count)
            {
                for (int i = 0; i < steps.Count; i++)
                {
                    collection[i].FromEntity(steps[i]);
                }
                while (collection.Count > steps.Count)
                {
                    collection.RemoveAt(collection.Count - 1);
                }
            }
            else if (steps.Count > collection.Count)
            {
                for (int i = 0; i < collection.Count; i++)
                {
                    collection[i].FromEntity(steps[i]);
                }
                for (int i = collection.Count; i < steps.Count; i++)
                {
                    CraftingModel model = new();
                    model.FromEntity(steps[i]);
                    collection.Add(model);
                }
            }
            else
            {
                for (int i = 0; i < steps.Count; i++)
                {
                    collection[i].FromEntity(steps[i]);
                }
            }
            collection.ResumeNotifications();
        }

        private void LoadSteps(List<Step> steps, bool template = false)
        {
            var collection = template ? TemplateStepCollection : StepCollection;
            collection.SupressNotifications();
            if (!template)
            {
                StepsChangeStarted?.Invoke();
            }
            if (steps.Count < collection.Count)
            {
                for (int i = 0; i < steps.Count; i++)
                {
                    collection[i].FromEntity(steps[i]);
                }
                while (collection.Count > steps.Count)
                {
                    collection.RemoveAt(collection.Count - 1);
                }
            }
            else if (steps.Count > collection.Count)
            {
                for (int i = 0; i < collection.Count; i++)
                {
                    collection[i].FromEntity(steps[i]);
                }
                for (int i = collection.Count; i < steps.Count; i++)
                {
                    StepModel model = new();
                    model.FromEntity(steps[i]);
                    collection.Add(model);
                }
            }
            else
            {
                for (int i = 0; i < steps.Count; i++)
                {
                    collection[i].FromEntity(steps[i]);
                }
            }

            if (!template)
            {
                StepsChangeCompleted?.Invoke();
            }
            collection.ResumeNotifications();
        }

        public void ApplyTemplateModifier(List<Step> steps)
        {
            if (Iterator == 0)
            {
                Iterator = 1;
            }

            var xOffset = X * Iterator;
            var yOffset = Y * Iterator;

            foreach (var step in steps)
            {
                if (step.Type.ContainFlag(ParameterFlag.Amount))
                {
                    step.Amount = step.Amount * Multipler + Offset;
                }
                if (step.Type.ContainFlag(ParameterFlag.Point))
                {
                    var (newX, newY) = Transform(step.X + xOffset, step.Y + yOffset, TemplateDirection);
                    step.X = newX;
                    step.Y = newY;
                }

                if (step.Type.ContainFlag(ParameterFlag.Orientation) && step.Orientation.HasValue)
                {
                    step.Orientation = Transform(step.Orientation.Value, TemplateDirection);
                }
            }
            Iterator++;
        }

        private static (double x, double y) Transform(double x, double y, TemplateDirectionType dir)
        {
            return dir switch
            {
                TemplateDirectionType.Normal => (x, y),
                TemplateDirectionType.Left => (y, -x),
                TemplateDirectionType.Reverse => (-x, -y),
                TemplateDirectionType.Right => (-y, x),
                _ => (x, y),
            };
        }

        private static OrientationType Transform(OrientationType o, TemplateDirectionType dir)
        {
            return dir switch
            {
                TemplateDirectionType.Normal => o,
                TemplateDirectionType.Left => (OrientationType)(((int)o + 3) % 4),
                TemplateDirectionType.Reverse => (OrientationType)(((int)o + 2) % 4),
                TemplateDirectionType.Right => (OrientationType)(((int)o + 1) % 4),
                _ => o,
            };
        }
    }
}