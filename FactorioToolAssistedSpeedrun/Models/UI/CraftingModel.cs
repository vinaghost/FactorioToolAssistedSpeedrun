using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.DependencyInjection;

using FactorioToolAssistedSpeedrun.Commands.Steps;
using FactorioToolAssistedSpeedrun.Entities;
using FactorioToolAssistedSpeedrun.Enums;
using FactorioToolAssistedSpeedrun.Services;

namespace FactorioToolAssistedSpeedrun.Models.UI
{
    public partial class CraftingModel : ObservableObject
    {
        private static readonly ICommandStack _commandStack = Ioc.Default.GetRequiredService<ICommandStack>();
        private static readonly IDataService _dataService = Ioc.Default.GetRequiredService<IDataService>();
        public Guid Id { get; set; }

        private bool _loaded = false;
        private bool _lock = false;

        [ObservableProperty]
        private StepType _type;

        [ObservableProperty]
        private int _location;

        [ObservableProperty]
        private string _item = "";

        partial void OnItemChanged(string? oldValue, string newValue)
        {
            if (!_loaded || _lock) return;
            if (!Type.ContainFlag(ParameterFlag.Item))
            {
                Item = "";
                return;
            }

            var isValidItem = Type == StepType.Tech
                ? _dataService.GameData.Technologies.ContainsKey(newValue)
                : Type == StepType.Recipe
                    ? _dataService.GameData.Recipes.ContainsKey(newValue)
                    : _dataService.GameData.Items.ContainsKey(newValue);
            if (!isValidItem)
            {
                Item = oldValue ?? "";
                return;
            }

            _lock = true;

            var command = _commandStack.Push<UpdateStepPropertyCommand<string, string>>();
            command?.Setup(new("", Id, oldValue ?? "", newValue,
                str => str,
                model => model.Item,
                step => step.Item));
            command?.Commit(true);

            _lock = false;
        }

        [ObservableProperty]
        private string _amount = "";

        partial void OnAmountChanged(string? oldValue, string newValue)
        {
            if (!_loaded || _lock) return;
            if (newValue == "All") newValue = "0";
            if (!Type.ContainFlag(ParameterFlag.Amount))
            {
                Amount = "";
                return;
            }

            if (!double.TryParse(newValue, out var value))
            {
                Amount = oldValue ?? "";
                return;
            }

            if (value == 0)
            {
                Amount = "All";
                return;
            }

            if (value < 0)
            {
                Amount = oldValue ?? "";
                return;
            }

            _lock = true;

            var command = _commandStack.Push<UpdateStepPropertyCommand<string, int>>();
            command?.Setup(new("", Id, oldValue ?? "", newValue,
                str => int.Parse(str),
                model => model.Amount,
                step => step.Amount));
            command?.Commit(true);

            _lock = false;
        }

        [ObservableProperty]
        private string _comment = "";

        partial void OnCommentChanged(string? oldValue, string newValue)
        {
            if (!_loaded || _lock) return;

            _lock = true;

            var command = _commandStack.Push<UpdateStepPropertyCommand<string, string>>();
            command?.Setup(new("", Id, oldValue ?? "", newValue,
                str => str,
                model => model.Comment,
                step => step.Comment));
            command?.Commit(true);

            _lock = false;
        }

        [ObservableProperty]
        private bool _isSkip;

        partial void OnIsSkipChanged(bool oldValue, bool newValue)
        {
            if (!_loaded || _lock) return;

            _lock = true;

            var command = _commandStack.Push<UpdateStepPropertyCommand<bool, bool>>();
            command?.Setup(new("", Id, oldValue, newValue,
                str => str,
                model => model.IsSkip,
                step => step.IsSkip));
            command?.Commit(true);

            _lock = false;
        }

        [ObservableProperty]
        private string _color = "";

        public void FromEntity(Step step)
        {
            _loaded = false;

            Id = step.Id;
            Type = step.Type;
            Location = step.Location;

            Item = step.Item;
            Comment = step.Comment;
            Color = step.Color;
            IsSkip = step.IsSkip;
            if (step.Type.ContainFlag(ParameterFlag.Amount))
            {
                if (step.Amount < 1)
                {
                    Amount = "All";
                }
                else
                {
                    Amount = $"{step.Amount}";
                }
            }
            else
            {
                Amount = "";
            }
            _loaded = true;
        }

        public Step ToEntity()
        {
            var step = new Step
            {
                Id = Id,
                Name = "",
                Location = Location,
                Type = Type,
                Item = Item,
                Color = Color,
                Comment = Comment,
                IsSkip = IsSkip
            };

            if (Type.ContainFlag(ParameterFlag.Amount))
            {
                if (Amount == "All")
                {
                    step.Amount = 0;
                }
                else
                {
                    step.Amount = int.Parse(Amount);
                }
            }
            return step;
        }
    }
}