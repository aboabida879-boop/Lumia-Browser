using System;
using Windows.UI.Core;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Navigation;

namespace LumiaLiteBrowser
{
    public sealed partial class MainPage : Page
    {
        private const string HomeUrl = "https://mbasic.facebook.com";
        private const string MobileUserAgent = "Mozilla/5.0 (Linux; Android 11; Mobile) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/115.0.0.0 Mobile Safari/537.36";

        public MainPage()
        {
            this.InitializeComponent();
            SystemNavigationManager.GetForCurrentView().BackRequested += OnSystemBackRequested;
            NavigateTo(HomeUrl);
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            UpdateNavigationButtons();
        }

        private void OnSystemBackRequested(object sender, BackRequestedEventArgs e)
        {
            if (BrowserView != null && BrowserView.CanGoBack)
            {
                e.Handled = true;
                BrowserView.GoBack();
            }
        }

        private void NavigateTo(string rawInput)
        {
            if (string.IsNullOrWhiteSpace(rawInput))
            {
                return;
            }

            string target = rawInput.Trim();
            if (!target.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !target.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                if (target.Contains(".") && !target.Contains(" "))
                {
                    target = "https://" + target;
                }
                else
                {
                    target = "https://mbasic.facebook.com/search/top/?q=" + Uri.EscapeDataString(target);
                }
            }

            if (Uri.TryCreate(target, UriKind.Absolute, out Uri uri))
            {
                UrlBox.Text = uri.ToString();
                LoadProgress.IsIndeterminate = true;
                LoadProgress.Visibility = Visibility.Visible;
                BrowserView.Navigate(uri);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e) { if (BrowserView.CanGoBack) BrowserView.GoBack(); }
        private void ForwardButton_Click(object sender, RoutedEventArgs e) { if (BrowserView.CanGoForward) BrowserView.GoForward(); }
        private void GoButton_Click(object sender, RoutedEventArgs e) { NavigateTo(UrlBox.Text); }
        private void HomeButton_Click(object sender, RoutedEventArgs e) { NavigateTo(HomeUrl); }

        private void UrlBox_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Enter)
            {
                e.Handled = true;
                NavigateTo(UrlBox.Text);
            }
        }

        private async void BrowserView_NavigationStarting(WebView sender, WebViewNavigationStartingEventArgs args)
        {
            if (args.Uri != null)
            {
                UrlBox.Text = args.Uri.ToString();
            }

            LoadProgress.IsIndeterminate = true;
            LoadProgress.Visibility = Visibility.Visible;

            string jsUa = "try { Object.defineProperty(navigator, 'userAgent', { get: function () { return '" + MobileUserAgent + "'; } }); } catch (e) {}";
            await BrowserView.InvokeScriptAsync("eval", new[] { jsUa });
        }

        private async void BrowserView_NavigationCompleted(WebView sender, WebViewNavigationCompletedEventArgs args)
        {
            LoadProgress.IsIndeterminate = false;
            LoadProgress.Visibility = Visibility.Collapsed;

            if (args.Uri != null)
            {
                UrlBox.Text = args.Uri.ToString();
            }

            string jsLiteEnhancement = @"
                (function() {
                    var style = document.createElement('style');
                    style.textContent = 'body { max-width: 100% !important; overflow-x: hidden !important; } img, video { max-width: 100% !important; height: auto !important; }';
                    if (document.head) { document.head.appendChild(style); }
                })();
            ";
            try
            {
                await BrowserView.InvokeScriptAsync("eval", new[] { jsLiteEnhancement });
            }
            catch
            {
            }

            UpdateNavigationButtons();
        }

        private void BrowserView_NewWindowRequested(WebView sender, WebViewNewWindowRequestedEventArgs args)
        {
            args.Handled = true;
            if (args.Uri != null)
            {
                NavigateTo(args.Uri.ToString());
            }
        }

        private void UpdateNavigationButtons()
        {
            if (BackButton != null) BackButton.IsEnabled = BrowserView != null && BrowserView.CanGoBack;
            if (ForwardButton != null) ForwardButton.IsEnabled = BrowserView != null && BrowserView.CanGoForward;
            SystemNavigationManager.GetForCurrentView().AppViewBackButtonVisibility =
                (BrowserView != null && BrowserView.CanGoBack)
                    ? AppViewBackButtonVisibility.Visible
                    : AppViewBackButtonVisibility.Collapsed;
        }
    }
}
