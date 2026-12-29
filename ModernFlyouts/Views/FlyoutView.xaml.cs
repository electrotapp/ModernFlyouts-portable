using ModernFlyouts.Controls;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace ModernFlyouts.Views
{
    public partial class FlyoutView : UserControl
    {
        #region Properties

        #region FlyoutHelper

        public static readonly DependencyProperty FlyoutHelperProperty =
            DependencyProperty.Register(
                nameof(FlyoutHelper),
                typeof(FlyoutHelperBase),
                typeof(FlyoutView),
                new PropertyMetadata(null, OnFlyoutHelperPropertyChanged));

        public FlyoutHelperBase FlyoutHelper
        {
            get => (FlyoutHelperBase)GetValue(FlyoutHelperProperty);
            set => SetValue(FlyoutHelperProperty, value);
        }

        private static void OnFlyoutHelperPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FlyoutView flyoutView)
            {
                bool switchingHelper = e.OldValue != null && e.NewValue != null && !ReferenceEquals(e.OldValue, e.NewValue);
                if (switchingHelper)
                {
                    flyoutView.PrimaryContentHost.IsCrossFadeEnabled = false;
                    flyoutView.SecondaryContentHost.IsCrossFadeEnabled = false;
                }

                flyoutView.DataContext = e.NewValue;

                if (switchingHelper)
                {
                    flyoutView.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() =>
                    {
                        flyoutView.PrimaryContentHost.IsCrossFadeEnabled = true;
                        flyoutView.SecondaryContentHost.IsCrossFadeEnabled = true;
                    }));
                }
            }
        }

        #endregion

        #region FlyoutTopBar

        public static readonly DependencyProperty FlyoutTopBarProperty =
            DependencyProperty.Register(
                nameof(FlyoutTopBar),
                typeof(FlyoutTopBar),
                typeof(FlyoutView),
                new PropertyMetadata(null, OnFlyoutTopBarPropertyChanged));

        public FlyoutTopBar FlyoutTopBar
        {
            get => (FlyoutTopBar)GetValue(FlyoutTopBarProperty);
            set => SetValue(FlyoutTopBarProperty, value);
        }

        private static void OnFlyoutTopBarPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FlyoutView flyoutView)
            {
                flyoutView.TopBarHost.Content = e.NewValue;
            }
        }

        #endregion

        #endregion

        public FlyoutView()
        {
            InitializeComponent();
        }
    }
}
