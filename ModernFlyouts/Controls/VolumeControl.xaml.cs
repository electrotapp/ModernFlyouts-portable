using ModernFlyouts.UI;
using System.Windows;
using System.Windows.Controls;

namespace ModernFlyouts.Controls
{
    public partial class VolumeControl : UserControl
    {
        private Orientation currentOrientation = Orientation.Horizontal;
        private double verticalHeightScalePercent = 100.0;

        public VolumeControl()
        {
            InitializeComponent();
        }

        public void SetOrientation(Orientation orientation)
        {
            if (orientation == Orientation.Vertical)
            {
                SetVertical();
            }
            else
            {
                SetHorizontal();
            }
        }

        public void SetVerticalHeightScalePercent(double percent)
        {
            verticalHeightScalePercent = percent;
            if (currentOrientation == Orientation.Vertical)
            {
                RootGrid.Height = UIManager.DefaultSessionControlHeight * (percent / 100.0);
            }
        }

        private void SetHorizontal()
        {
            currentOrientation = Orientation.Horizontal;
            RootGrid.RowDefinitions.Clear();
            RootGrid.ColumnDefinitions.Clear();
            RootGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(48) });
            RootGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            RootGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(48) });
            RootGrid.Height = 48;
            RootGrid.MinWidth = 0;

            Grid.SetRow(VolumeButton, 0);
            Grid.SetColumn(VolumeButton, 0);
            VolumeButton.HorizontalAlignment = HorizontalAlignment.Stretch;
            VolumeButton.VerticalAlignment = VerticalAlignment.Top;

            Grid.SetRow(VolumeSlider, 0);
            Grid.SetColumn(VolumeSlider, 1);
            VolumeSlider.Orientation = Orientation.Horizontal;
            VolumeSlider.HorizontalAlignment = HorizontalAlignment.Stretch;
            VolumeSlider.VerticalAlignment = VerticalAlignment.Center;
            VolumeSlider.Margin = new Thickness(8, 0, 8, 0);

            Grid.SetRow(textVal, 0);
            Grid.SetColumn(textVal, 2);
            textVal.HorizontalAlignment = HorizontalAlignment.Center;
            textVal.VerticalAlignment = VerticalAlignment.Center;
            textVal.Margin = new Thickness(6);
            textVal.TextAlignment = TextAlignment.Left;
        }

        private void SetVertical()
        {
            currentOrientation = Orientation.Vertical;
            RootGrid.ColumnDefinitions.Clear();
            RootGrid.RowDefinitions.Clear();
            RootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            RootGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            RootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            RootGrid.Height = UIManager.DefaultSessionControlHeight * (verticalHeightScalePercent / 100.0);
            RootGrid.MinWidth = 72;

            Grid.SetColumn(VolumeButton, 0);
            Grid.SetRow(VolumeButton, 0);
            VolumeButton.HorizontalAlignment = HorizontalAlignment.Center;
            VolumeButton.VerticalAlignment = VerticalAlignment.Center;

            Grid.SetColumn(VolumeSlider, 0);
            Grid.SetRow(VolumeSlider, 1);
            VolumeSlider.Orientation = Orientation.Vertical;
            VolumeSlider.HorizontalAlignment = HorizontalAlignment.Center;
            VolumeSlider.VerticalAlignment = VerticalAlignment.Stretch;
            VolumeSlider.Margin = new Thickness(0, 8, 0, 8);

            Grid.SetColumn(textVal, 0);
            Grid.SetRow(textVal, 2);
            textVal.HorizontalAlignment = HorizontalAlignment.Center;
            textVal.VerticalAlignment = VerticalAlignment.Center;
            textVal.Margin = new Thickness(6);
            textVal.TextAlignment = TextAlignment.Center;
        }
    }
}
