using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

using FactorioToolAssistedSpeedrun.Entities;
using FactorioToolAssistedSpeedrun.Enums;
using FactorioToolAssistedSpeedrun.Models.UI;
using FactorioToolAssistedSpeedrun.Services;

using Microsoft.Data.Sqlite;

namespace FactorioToolAssistedSpeedrun.Commands.Steps;

public record FixStepCommandParameters(string Name, List<Step> Steps, FixType FixType, double NewValue) : CommandParameters(Name);

public class FixStepCommand : Command<FixStepCommandParameters>
{
    public FixStepCommand(IDataService dataService, PanelService panelService)
        : base(dataService, panelService)
    {
    }

    public override void DatabaseCommit(ProjectDbContext context)
    {
        var (name, steps, fixType, newValue) = Parameters;
        if (steps.Count == 0) return;

        if (fixType == FixType.FixX)
        {
            UpdateStepsInDatabase(context, name, steps, "X", newValue);
        }
        else if (fixType == FixType.FixY)
        {
            UpdateStepsInDatabase(context, name, steps, "Y", newValue);
        }
        else if (fixType == FixType.FixAmount)
        {
            UpdateStepsInDatabase(context, name, steps, "Amount", newValue);
        }
    }

    private static void UpdateStepsInDatabase(ProjectDbContext context, string name, List<Step> steps, string columnName, double newValue)
    {
        context.RunInTransaction(() =>
        {
            foreach (var step in steps)
            {
                context.ExecuteNonQuery(
                    $"UPDATE Steps SET {columnName} = $newValue WHERE Name = $name AND Id = $id",
                    new SqliteParameter("$newValue", newValue),
                    new SqliteParameter("$name", name),
                    new SqliteParameter("$id", step.Id.ToString().ToUpperInvariant()));
            }
        });
    }

    public override void UICommit(ObservableCollection<StepModel> collection)
    {
        var (_, steps, fixType, newValue) = Parameters;
        if (steps.Count == 0) return;

        foreach (var step in steps)
        {
            var stepModel = collection.FirstOrDefault(s => s.Id == step.Id);
            if (stepModel != null)
            {
                stepModel.Lock();
                if (fixType == FixType.FixX)
                {
                    stepModel.X = $"{newValue:F2}";
                }
                else if (fixType == FixType.FixY)
                {
                    stepModel.Y = $"{newValue:F2}";
                }
                else if (fixType == FixType.FixAmount)
                {
                    if (newValue < 1)
                    {
                        stepModel.Amount = "All";
                    }
                    else
                    {
                        stepModel.Amount = $"{newValue}";
                    }
                }
                stepModel.Unlock();
            }
        }
    }

    public override void DatabaseRollback(ProjectDbContext context)
    {
        var (name, steps, fixType, _) = Parameters;
        if (steps.Count == 0) return;

        if (fixType == FixType.FixX)
        {
            RestoreStepsInDatabase(context, name, steps, "X");
        }
        else if (fixType == FixType.FixY)
        {
            RestoreStepsInDatabase(context, name, steps, "Y");
        }
        else if (fixType == FixType.FixAmount)
        {
            RestoreStepsInDatabase(context, name, steps, "Amount");
        }
    }

    private static void RestoreStepsInDatabase(ProjectDbContext context, string name, List<Step> steps, string columnName)
    {
        context.RunInTransaction(() =>
        {
            foreach (var step in steps)
            {
                context.ExecuteNonQuery(
                    $"UPDATE Steps SET {columnName} = $originalValue WHERE Name = $name AND Id = $id",
                    new SqliteParameter("$originalValue", columnName switch
                    {
                        "X" => step.X,
                        "Y" => step.Y,
                        "Amount" => step.Amount,
                        _ => throw new InvalidOperationException($"Invalid column name: {columnName}")
                    }),
                    new SqliteParameter("$name", name),
                    new SqliteParameter("$id", step.Id.ToString().ToUpperInvariant()));
            }
        });
    }

    public override void UIRollback(ObservableCollection<StepModel> collection)
    {
        var (_, steps, fixType, _) = Parameters;
        if (steps.Count == 0) return;

        foreach (var step in steps)
        {
            var stepModel = collection.FirstOrDefault(s => s.Id == step.Id);
            if (stepModel != null)
            {
                stepModel.Lock();
                if (fixType == FixType.FixX)
                {
                    stepModel.X = $"{step.X:F2}";
                }
                else if (fixType == FixType.FixY)
                {
                    stepModel.Y = $"{step.Y:F2}";
                }
                else if (fixType == FixType.FixAmount)
                {
                    if (step.Amount < 1)
                    {
                        stepModel.Amount = "All";
                    }
                    else
                    {
                        stepModel.Amount = $"{step.Amount}";
                    }
                }
                stepModel.Unlock();
            }
        }
    }
}