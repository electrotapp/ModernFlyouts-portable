using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ModernFlyouts.Navigation
{
    public partial class AudioModulePage : Page
    {
        public AudioModulePage()
        {
            InitializeComponent();
        }

        private void VolumeScaleSlider_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            ResetScaleSlider(sender, e);
        }

        private void VolumeScaleSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            PreviewIfInteracting(sender);
        }

        private void VerticalHeightScaleSlider_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            ResetScaleSlider(sender, e);
        }

        private void VerticalHeightScaleSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            PreviewIfInteracting(sender);
        }

        private static void ResetScaleSlider(object sender, MouseButtonEventArgs e)
        {
            if (sender is Slider slider)
            {
                e.Handled = true;
                slider.Value = 100;
                FlyoutHandler.Instance?.AudioFlyoutHelper?.ShowPreview();
            }
        }

        private static void PreviewIfInteracting(object sender)
        {
            if (sender is Slider slider && (slider.IsKeyboardFocusWithin || slider.IsMouseCaptureWithin))
            {
                FlyoutHandler.Instance?.AudioFlyoutHelper?.ShowPreview();
            }
        }
    }
}
