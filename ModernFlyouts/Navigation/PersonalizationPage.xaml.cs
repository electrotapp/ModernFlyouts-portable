using ModernFlyouts.UI;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ModernFlyouts.Navigation
{
    public partial class PersonalizationPage : Page
    {
        private bool updatingAccentPicker;

        public PersonalizationPage()
        {
            InitializeComponent();
        }

        private void AccentPickerPopup_Opened(object sender, EventArgs e)
        {
            var ui = FlyoutHandler.Instance?.UIManager;
            if (ui != null)
            {
                SetPickerControls(ui.AccentColor);
            }
        }

        private void AccentHSVSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (updatingAccentPicker)
            {
                return;
            }

            var h = AccentHSlider.Value;
            var s = AccentSSlider.Value;
            var v = AccentVSlider.Value;
            var color = HsvToColor(h, s, v);

            updatingAccentPicker = true;
            AccentHText.Text = $"{Math.Round(h):0}°";
            AccentSText.Text = $"{Math.Round(s):0}%";
            AccentVText.Text = $"{Math.Round(v):0}%";
            AccentHexBox.Text = UIManager.ColorToHex(color);
            AccentPreviewSwatch.Background = new SolidColorBrush(color);
            updatingAccentPicker = false;

            var ui = FlyoutHandler.Instance?.UIManager;
            if (ui != null)
            {
                ui.CustomAccentColor = color;
            }
        }

        private void AccentHexBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (updatingAccentPicker || AccentHexBox.Text.Length != 7)
            {
                return;
            }

            var color = UIManager.ParseColor(AccentHexBox.Text);
            if (color.HasValue)
            {
                SetPickerControls(color.Value, updateHex: false);
                var ui = FlyoutHandler.Instance?.UIManager;
                if (ui != null)
                {
                    ui.CustomAccentColor = color.Value;
                }
            }
        }

        private void AccentPresetButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string hex)
            {
                var color = UIManager.ParseColor(hex);
                if (color.HasValue)
                {
                    ApplyPickerColor(color.Value);
                }
            }
        }

        private void UseSystemAccentButton_Click(object sender, RoutedEventArgs e)
        {
            var ui = FlyoutHandler.Instance?.UIManager;
            if (ui == null)
            {
                return;
            }

            ui.CustomAccentColor = null;
            SetPickerControls(ui.AccentColor);
        }

        private void ApplyPickerColor(Color color)
        {
            SetPickerControls(color);
            var ui = FlyoutHandler.Instance?.UIManager;
            if (ui != null)
            {
                ui.CustomAccentColor = color;
            }
        }

        private void SetPickerControls(Color color, bool updateHex = true)
        {
            ColorToHsv(color, out double hue, out double saturation, out double value);
            int h = Math.Clamp((int)Math.Round(hue), 0, 360);
            int s = Math.Clamp((int)Math.Round(saturation), 0, 100);
            int v = Math.Clamp((int)Math.Round(value), 0, 100);

            updatingAccentPicker = true;
            AccentHSlider.Value = h;
            AccentSSlider.Value = s;
            AccentVSlider.Value = v;
            AccentHText.Text = $"{h}°";
            AccentSText.Text = $"{s}%";
            AccentVText.Text = $"{v}%";
            AccentPreviewSwatch.Background = new SolidColorBrush(color);
            if (updateHex)
            {
                AccentHexBox.Text = UIManager.ColorToHex(color);
            }
            updatingAccentPicker = false;
        }

        private static void ColorToHsv(Color color, out double hue, out double saturation, out double value)
        {
            double r = color.R / 255.0;
            double g = color.G / 255.0;
            double b = color.B / 255.0;

            double max = Math.Max(r, Math.Max(g, b));
            double min = Math.Min(r, Math.Min(g, b));
            double delta = max - min;

            if (delta == 0)
            {
                hue = 0;
            }
            else if (max == r)
            {
                hue = 60 * (((g - b) / delta) % 6);
            }
            else if (max == g)
            {
                hue = 60 * (((b - r) / delta) + 2);
            }
            else
            {
                hue = 60 * (((r - g) / delta) + 4);
            }

            if (hue < 0)
            {
                hue += 360;
            }

            saturation = max == 0 ? 0 : delta / max * 100;
            value = max * 100;
        }

        private static Color HsvToColor(double hue, double saturation, double value)
        {
            hue = ((hue % 360) + 360) % 360;
            saturation = Math.Clamp(saturation, 0, 100) / 100.0;
            value = Math.Clamp(value, 0, 100) / 100.0;

            double c = value * saturation;
            double x = c * (1 - Math.Abs((hue / 60.0) % 2 - 1));
            double m = value - c;
            double r = 0;
            double g = 0;
            double b = 0;

            if (hue < 60)
            {
                r = c;
                g = x;
            }
            else if (hue < 120)
            {
                r = x;
                g = c;
            }
            else if (hue < 180)
            {
                g = c;
                b = x;
            }
            else if (hue < 240)
            {
                g = x;
                b = c;
            }
            else if (hue < 300)
            {
                r = x;
                b = c;
            }
            else
            {
                r = c;
                b = x;
            }

            return Color.FromRgb(
                (byte)Math.Round((r + m) * 255),
                (byte)Math.Round((g + m) * 255),
                (byte)Math.Round((b + m) * 255));
        }
    }
}
