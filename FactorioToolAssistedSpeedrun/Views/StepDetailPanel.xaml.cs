using System.Windows.Controls;

using CommunityToolkit.Mvvm.DependencyInjection;

using FactorioToolAssistedSpeedrun.ViewModels;

namespace FactorioToolAssistedSpeedrun.Views
{
    /// <summary>
    /// Interaction logic for StepDetailPanel.xaml
    /// </summary>
    public partial class StepDetailPanel : UserControl
    {
        public StepDetailPanel()
        {
            InitializeComponent();
            DataContext = Ioc.Default.GetRequiredService<StepDetailPanelViewModel>();
        }
    }
}