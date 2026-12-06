using Bookmark_Manager.Common;
using Bookmark_Manager.Data;
using Bookmark_Manager.ViewModels;
using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;

namespace Bookmark_Manager
{
    public sealed partial class AddBookmarkPage : Page
    {
        private readonly NavigationHelper navigationHelper;
        private readonly AddBookmarkViewModel viewModel;

        public AddBookmarkPage()
        {
            this.InitializeComponent();

            this.viewModel = new AddBookmarkViewModel(BookmarkStore.Instance, CategoryStore.Instance);
            this.DataContext = this.viewModel;

            this.navigationHelper = new NavigationHelper(this);
        }

        public NavigationHelper NavigationHelper
        {
            get { return this.navigationHelper; }
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            this.navigationHelper.OnNavigatedTo(e);

            this.viewModel.Load(e.Parameter as string);
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            this.navigationHelper.OnNavigatedFrom(e);
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!await this.viewModel.SaveAsync())
            {
                return;
            }

            if (this.Frame.CanGoBack)
            {
                this.Frame.GoBack();
            }
        }
    }
}
