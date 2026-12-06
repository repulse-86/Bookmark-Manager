using Bookmark_Manager.Common;
using Bookmark_Manager.ViewModels;
using System;
using Windows.System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;

namespace Bookmark_Manager
{
    public sealed partial class AboutPage : Page
    {
        private readonly NavigationHelper navigationHelper;

        public AboutPage()
        {
            this.InitializeComponent();

            this.DataContext = new AboutViewModel();

            this.navigationHelper = new NavigationHelper(this);
        }

        public NavigationHelper NavigationHelper
        {
            get { return this.navigationHelper; }
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            this.navigationHelper.OnNavigatedTo(e);
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            this.navigationHelper.OnNavigatedFrom(e);
        }

        private async void SupportButton_Click(object sender, RoutedEventArgs e)
        {
            var uri = new Uri("https://ko-fi.com/nextcall");
            await Launcher.LaunchUriAsync(uri);
        }
    }
}
