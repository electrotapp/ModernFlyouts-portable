using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ModernFlyouts.Navigation
{
    public partial class LockKeysModulePage : Page
    {
        public LockKeysModulePage()
        {
            InitializeComponent();
        }

        private void LockKeysScaleSlider_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Slider slider)
            {
                e.Handled = true;
                slider.Value = 100;
                FlyoutHandler.Instance?.LockKeysFlyoutHelper?.ShowPreview();
            }
        }

        private void LockKeysScaleSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (sender is Slider slider && (slider.IsKeyboardFocusWithin || slider.IsMouseCaptureWithin))
            {
                FlyoutHandler.Instance?.LockKeysFlyoutHelper?.ShowPreview();
            }
        }
    }
}
