using Avalonia.Controls;

namespace ParticleSystem
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void tbGraviton1_ValueChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (sender is Slider slider)
                particleCanvas.SetGraviton1Power((int)slider.Value);
        }

        private void tbGraviton2_ValueChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (sender is Slider slider)
                particleCanvas.SetGraviton2Power((int)slider.Value);
        }

        private void tbSpreading_ValueChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (sender is Slider slider)
                particleCanvas.SetSpreading((int)slider.Value);
        }

        private void tbRadius_ValueChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (sender is Slider slider)
                particleCanvas.SetRadius((float)slider.Value);
        }

        private void tbRotationSpeed_ValueChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (sender is Slider slider)
                particleCanvas.SetRotationSpeed((float)slider.Value);
        }

        private void tbParticlesPerTick_ValueChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (sender is Slider slider)
                particleCanvas.SetParticlesPerTick((int)slider.Value);
        }
    }
}
