using System.Windows.Controls;

using CommunityToolkit.Mvvm.DependencyInjection;

using FactorioToolAssistedSpeedrun.ViewModels;

namespace FactorioToolAssistedSpeedrun.Views
{
    /// <summary>
    /// Interaction logic for StepTypePanel.xaml
    /// </summary>
    public partial class StepTypePanel : UserControl
    {
        public StepTypePanel()
        {
            InitializeComponent();
            DataContext = Ioc.Default.GetRequiredService<StepTypePanelViewModel>();
        }
    }
}