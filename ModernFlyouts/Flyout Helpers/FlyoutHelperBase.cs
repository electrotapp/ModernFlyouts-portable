using CommunityToolkit.Mvvm.ComponentModel;
using ModernFlyouts.UI;
using System.Windows;
using System.Windows.Controls;

namespace ModernFlyouts
{
    public abstract class FlyoutHelperBase : ObservableObject
    {
        public event ShowFlyoutEventHandler ShowFlyoutRequested;

        public delegate void ShowFlyoutEventHandler(FlyoutHelperBase sender);

        #region Properties

        private FrameworkElement primaryContent;

        public FrameworkElement PrimaryContent
        {
            get => primaryContent;
            set => SetProperty(ref primaryContent, value);
        }

        private FrameworkElement secondaryContent;

        public FrameworkElement SecondaryContent
        {
            get => secondaryContent;
            set => SetProperty(ref secondaryContent, value);
        }

        private bool primaryContentVisible = true;

        public bool PrimaryContentVisible
        {
            get => primaryContentVisible;
            set => SetProperty(ref primaryContentVisible, value);
        }

        private bool secondaryContentVisible;

        public bool SecondaryContentVisible
        {
            get => secondaryContentVisible;
            set => SetProperty(ref secondaryContentVisible, value);
        }

        public bool AlwaysHandleDefaultFlyout { get; protected set; }

        private bool isEnabled = true;

        public bool IsEnabled
        {
            get => isEnabled;
            set
            {
                if (SetProperty(ref isEnabled, value))
                {
                    OnIsEnabledChanged();
                }
            }
        }

        private double flyoutScale = 1.0;

        public double FlyoutScale
        {
            get => flyoutScale;
            set
            {
                if (SetProperty(ref flyoutScale, value))
                {
                    FlyoutShadowMargin = UIManager.GetFlyoutShadowMargin(UIManager.FlyoutShadowDepth * value);
                }
            }
        }

        private Thickness flyoutShadowMargin = UIManager.FlyoutShadowMargin;

        public Thickness FlyoutShadowMargin
        {
            get => flyoutShadowMargin;
            private set => SetProperty(ref flyoutShadowMargin, value);
        }

        private double primaryContentWidth = UIManager.FlyoutWidth;

        public double PrimaryContentWidth
        {
            get => primaryContentWidth;
            set => SetProperty(ref primaryContentWidth, value);
        }

        private Orientation contentStackOrientation = Orientation.Vertical;

        public Orientation ContentStackOrientation
        {
            get => contentStackOrientation;
            set => SetProperty(ref contentStackOrientation, value);
        }

        #endregion

        private void OnIsEnabledChanged()
        {
            if (isEnabled)
            {
                OnEnabled();
            }
            else
            {
                OnDisabled();
            }
        }

        protected virtual void OnEnabled()
        {
        }

        protected virtual void OnDisabled()
        {
            if (FlyoutHandler.Instance.OnScreenFlyoutView.FlyoutHelper == this)
            {
                FlyoutHandler.Instance.OnScreenFlyoutWindow.IsOpen = false;
            }
        }

        public virtual bool CanHandleNativeOnScreenFlyout(FlyoutTriggerData triggerData)
        {
            return false;
        }

        public virtual void ShowPreview()
        {
            RequestShowFlyout();
        }

        protected void RequestShowFlyout()
        {
            ShowFlyoutRequested?.Invoke(this);
        }
    }
}
