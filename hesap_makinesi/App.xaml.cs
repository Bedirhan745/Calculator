using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Hosting;
using Microsoft.Maui.Platform;

namespace hesap_makinesi
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Uygulamanın ana penceresini oluştur
            var window = new Window(new AppShell());

#if ANDROID
            //Android'de status bar rengini değiştir
            window.HandlerChanged += (s, e) =>
            {
                if (window.Handler?.PlatformView is Android.App.Activity activity)
                {
                    // Burada istediğin rengi HEX kodu ile verebilirsin
                    activity.Window?.SetStatusBarColor(Android.Graphics.Color.ParseColor("Black"));
                }
            };
#endif

            return window;
        }
    }
}
