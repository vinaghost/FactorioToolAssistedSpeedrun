using FactorioToolAssistedSpeedrun.Entities;
using FactorioToolAssistedSpeedrun.Enums;

using Microsoft.Data.Sqlite;

namespace FactorioToolAssistedSpeedrun.Queries
{
    public class GetCraftingStepQuery
    {
        public required string ProjectDataFile { get; init; }

        public List<Step> Execute()
        {
            using var context = new ProjectDbContext(ProjectDataFile);

            var stepTypes = new[] { StepType.Craft, StepType.Tech, StepType.Save }; // Add your desired types here

            // 1. Create parameter names like "$type0, $type1"
            var paramNames = stepTypes.Select((_, index) => $"$type{index}").ToArray();

            // 2. Create the corresponding SqliteParameter objects
            var parameters = stepTypes
                .Select((type, index) => new SqliteParameter($"$type{index}", StepTypeExtensions.ToString(type)))
                .ToArray();

            // 3. Build the query using the IN clause
            var sql = $"WHERE (Name IS NULL OR Name = '') AND Type IN ({string.Join(", ", paramNames)}) ORDER BY Location";

            return context.QuerySteps(sql, parameters);
        }
    }
}