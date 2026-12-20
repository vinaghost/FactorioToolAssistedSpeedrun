using System.Globalization;
using System.Windows.Data;

using FactorioToolAssistedSpeedrun.Enums;

namespace FactorioToolAssistedSpeedrun.Misc.Conventers
{
    public class StepToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not StepType stepType)
            {
                throw new ArgumentException("Value must be of type StepType", nameof(value));
            }

            return stepType switch
            {
                StepType.Build => "Cyan",
                StepType.Stop => "Red",
                StepType.Craft => "LightGray",
                StepType.Walk => "Lime",
                StepType.Save => "Orange",
                StepType.Tech => "LightSkyBlue",
                StepType.Speed or StepType.Pause or StepType.KeepCrafting or StepType.KeepOnPath or StepType.KeepWalking or StepType.NeverIdle => "Yellow",
                _ => "White",
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}