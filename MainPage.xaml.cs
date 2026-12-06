using System;
using System.Runtime.InteropServices;
using Windows.System;
using Windows.UI.Core;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;

namespace LumiaLiteBrowser
{
    public sealed partial class MainPage : Page
    {
        // دالة نظام لتغيير هوية المتصفح (User-Agent) لتجاوز رسائل حظر المتصفحات القديمة
        [DllImport("urlmon.dll", CharSet = CharSet.Ansi)]
        private static extern int UrlMkSetSessionOption(int dwOption, string pBuffer, int dwBufferLength, int dwReserved);
        const int URLMON_OPTION_USERAGENT = 0x10000001;

        private bool isLiteCssEnabled = true;

        public MainPage()
        {
            this.InitializeComponent();
            SetModernUserAgent();

            // ربط زر الرجوع الفعلي في هاتف Lumia
            SystemNavigationManager.GetForCurrentView().BackRequested += MainPage_BackRequested;

            // فتح فيسبوك الخفيف عند التشغيل
            NavigateTo("https://mbasic.facebook.com");
        }

        private void SetModernUserAgent()
        {
            try
            {
                string ua = "Mozilla/5.0 (Linux; Android 10; Mobile) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Mobile Safari/537.36";
                UrlMkSetSessionOption(URLMON_OPTION_USERAGENT, ua, ua.Length, 0);
            }
            catch { }
        }

        private void MainPage_BackRequested(object sender, BackRequestedEventArgs e)
        {
            if (MainWebView.CanGoBack)
            {
                e.Handled = true;
                MainWebView.GoBack();
            }
        }

        private void NavigateTo(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return;
            string url = input.Trim();

            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                if (url.Contains(".") && !url.Contains(" "))
                    url = "https://" + url;
                else
                    url = "https://www.google.com/search?q=" + Uri.EscapeDataString(url);
            }

            try
            {
                MainWebView.Navigate(new Uri(url));
            }
            catch { }
        }

        private void GoButton_Click(object sender, RoutedEventArgs e) => NavigateTo(UrlBox.Text);
        private void RefreshButton_Click(object sender, RoutedEventArgs e) => MainWebView.Refresh();
        private void BackButton_Click(object sender, RoutedEventArgs e) { if (MainWebView.CanGoBack) MainWebView.GoBack(); }
        private void HomeButton_Click(object sender, RoutedEventArgs e) => NavigateTo("https://mbasic.facebook.com");
        private void MessagesButton_Click(object sender, RoutedEventArgs e) => NavigateTo("https://mbasic.facebook.com/messages");
        private void NotifButton_Click(object sender, RoutedEventArgs e) => NavigateTo("https://mbasic.facebook.com/notifications.php");

        private void LiteModeButton_Click(object sender, RoutedEventArgs e)
        {
            isLiteCssEnabled = !isLiteCssEnabled;
            MainWebView.Refresh();
        }

        private void UrlBox_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == VirtualKey.Enter)
            {
                NavigateTo(UrlBox.Text);
            }
        }

        private void MainWebView_NavigationStarting(WebView sender, WebViewNavigationStartingEventArgs args)
        {
            LoadingBar.Visibility = Visibility.Visible;
            if (args.Uri != null)
                UrlBox.Text = args.Uri.ToString();
        }

        private async void MainWebView_NavigationCompleted(WebView sender, WebViewNavigationCompletedEventArgs args)
        {
            LoadingBar.Visibility = Visibility.Collapsed;

            // حقن تحسينات CSS لتحديث شكل mbasic وجعله مريحاً للمس
            if (isLiteCssEnabled && args.Uri != null && args.Uri.Host.Contains("facebook.com"))
            {
                string js = @"
                    var style = document.createElement('style');
                    style.innerHTML = 'body { font-family: sans-serif !important; font-size: 16px !important; background-color: #F0F2F5 !important; } input, button, a { border-radius: 6px !important; } img { max-width: 100% !important; height: auto !important; border-radius: 8px; }';
                    document.head.appendChild(style);
                ";
                try { await MainWebView.InvokeScriptAsync("eval", new string[] { js }); } catch { }
            }
        }

        // فتح النوافذ المنبثقة داخل نفس المتصفح لتوفير الرام
        private void MainWebView_NewWindowRequested(WebView sender, WebViewNewWindowRequestedEventArgs args)
        {
            args.Handled = true;
            MainWebView.Navigate(args.Uri);
        }
    }
}
