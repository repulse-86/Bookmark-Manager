using Bookmark_Manager.Common;
using Bookmark_Manager.Data;
using Bookmark_Manager.ViewModels;
using System;
using System.Linq;
using Windows.System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Navigation;

namespace Bookmark_Manager
{
    public sealed partial class PivotPage : Page
    {
        private readonly NavigationHelper navigationHelper;
        private readonly PivotViewModel viewModel;

        public PivotPage()
        {
            this.InitializeComponent();

            this.viewModel = new PivotViewModel(BookmarkDataManager.Instance);
            this.DataContext = this.viewModel;

            this.NavigationCacheMode = NavigationCacheMode.Required;

            this.navigationHelper = new NavigationHelper(this);
            this.navigationHelper.LoadState += this.NavigationHelper_LoadState;
            this.navigationHelper.SaveState += this.NavigationHelper_SaveState;
        }

        public NavigationHelper NavigationHelper
        {
            get { return this.navigationHelper; }
        }

        private async void NavigationHelper_LoadState(object sender, LoadStateEventArgs e)
        {
            await this.viewModel.LoadAsync();

            SetSelectionMode(false);

            SetGridItemSizes();
        }

        private void NavigationHelper_SaveState(object sender, SaveStateEventArgs e)
        {

        }

        private void SetSelectionMode(bool isMultiple)
        {
            if (isMultiple)
            {
                BookmarksGridView.SelectionMode = ListViewSelectionMode.Multiple;
                BookmarksGridView.IsItemClickEnabled = false;
            }
            else
            {
                if (BookmarksGridView.SelectionMode == ListViewSelectionMode.Multiple)
                {
                    BookmarksGridView.SelectedItems.Clear();
                }
                BookmarksGridView.SelectionMode = ListViewSelectionMode.None;
                BookmarksGridView.IsItemClickEnabled = true;
            }

            this.viewModel.IsSelectionMode = isMultiple;
            this.viewModel.HasSelection = isMultiple && BookmarksGridView.SelectedItems.Count > 0;
        }

        private async void BookmarksGridView_ItemClick(object sender, ItemClickEventArgs e)
        {
            var bookmark = e.ClickedItem as Bookmark;
            if (bookmark != null && !string.IsNullOrWhiteSpace(bookmark.Url))
            {
                try
                {
                    var uri = new Uri(bookmark.Url);
                    await Launcher.LaunchUriAsync(uri);
                }
                catch (Exception)
                {

                }
            }
        }

        private void BookmarksGridView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.viewModel.HasSelection = BookmarksGridView.SelectedItems.Count > 0;
        }

        private void CategoriesGridView_ItemClick(object sender, ItemClickEventArgs e)
        {
            var category = e.ClickedItem as Category;
            if (category != null)
            {
                Frame.Navigate(typeof(CategoryBookmarksPage), category.Id);
            }
        }

        private void AddBookmarkButton_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AddBookmarkPage));
        }

        private void AddCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AddCategoryPage));
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(SearchBookmarksPage));
        }

        private void AboutButton_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AboutPage));
        }

        private void AddToCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            this.viewModel.IsOverlayVisible = true;
        }

        private void CancelSelectionButton_Click(object sender, RoutedEventArgs e)
        {
            SetSelectionMode(false);
        }

        private async void FullScreenCategoriesListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            var targetCategory = e.ClickedItem as Category;
            if (targetCategory != null)
            {
                var selectedBookmarks = BookmarksGridView.SelectedItems.Cast<Bookmark>().ToList();
                foreach (var bookmark in selectedBookmarks)
                {
                    bookmark.CategoryId = targetCategory.Id;
                }

                await BookmarkDataManager.Instance.SaveAsync();

                this.viewModel.IsOverlayVisible = false;

                SetSelectionMode(false);
            }
        }

        #region Long-press Context Menu Support

        private void BookmarkGrid_Holding(object sender, HoldingRoutedEventArgs e)
        {
            if (e.HoldingState == Windows.UI.Input.HoldingState.Started)
            {
                ShowContextMenu(sender as FrameworkElement);
            }
        }

        private void ShowContextMenu(FrameworkElement element)
        {
            if (element == null) return;
            var bookmark = element.DataContext as Bookmark;
            if (bookmark == null) return;

            var menu = new MenuFlyout();

            var editItem = new MenuFlyoutItem { Text = "edit" };
            editItem.Click += (s, args) =>
            {
                Frame.Navigate(typeof(AddBookmarkPage), bookmark.Id);
            };

            var deleteItem = new MenuFlyoutItem { Text = "delete" };
            deleteItem.Click += async (s, args) =>
            {
                BookmarkDataManager.Instance.Bookmarks.Remove(bookmark);
                await BookmarkDataManager.Instance.SaveAsync();
            };

            var selectItem = new MenuFlyoutItem { Text = "select" };
            selectItem.Click += (s, args) =>
            {
                SetSelectionMode(true);
                BookmarksGridView.SelectedItems.Add(bookmark);
            };

            menu.Items.Add(editItem);
            menu.Items.Add(deleteItem);
            menu.Items.Add(selectItem);

            menu.ShowAt(element);
        }

        private void CategoryGrid_Holding(object sender, HoldingRoutedEventArgs e)
        {
            if (e.HoldingState == Windows.UI.Input.HoldingState.Started)
            {
                ShowCategoryContextMenu(sender as FrameworkElement);
            }
        }

        private void ShowCategoryContextMenu(FrameworkElement element)
        {
            if (element == null) return;
            var category = element.DataContext as Category;
            if (category == null) return;

            var menu = new MenuFlyout();

            var editItem = new MenuFlyoutItem { Text = "edit" };
            editItem.Click += (s, args) =>
            {
                Frame.Navigate(typeof(AddCategoryPage), category.Id);
            };

            var deleteItem = new MenuFlyoutItem { Text = "delete" };
            deleteItem.Click += async (s, args) =>
            {
                await BookmarkDataManager.Instance.DeleteCategoryAsync(category.Id);
            };

            menu.Items.Add(editItem);
            menu.Items.Add(deleteItem);

            menu.ShowAt(element);
        }

        #endregion

        #region Screen sizing calculations

        private void Grid_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            SetGridItemSizes();
        }

        private void SetGridItemSizes()
        {
            SetGridViewItemSize(BookmarksGridView);
            SetGridViewItemSize(CategoriesGridView);
        }

        private void SetGridViewItemSize(GridView gridView)
        {
            if (gridView == null) return;
            var wrapGrid = gridView.ItemsPanelRoot as ItemsWrapGrid;
            if (wrapGrid != null)
            {
                double availableWidth = gridView.ActualWidth;
                if (availableWidth == 0)
                {
                    availableWidth = Window.Current.Bounds.Width - 38; // fallback
                }
                double itemSize = Math.Floor((availableWidth - 12) / 3.0);
                if (itemSize > 0)
                {
                    wrapGrid.ItemWidth = itemSize;
                    wrapGrid.ItemHeight = itemSize;
                }
            }
        }

        #endregion

        #region NavigationHelper registration and Hardware BackPressed Handling

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            this.navigationHelper.OnNavigatedTo(e);
            Windows.Phone.UI.Input.HardwareButtons.BackPressed += HardwareButtons_BackPressed;
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            this.navigationHelper.OnNavigatedFrom(e);
            Windows.Phone.UI.Input.HardwareButtons.BackPressed -= HardwareButtons_BackPressed;
        }

        private void HardwareButtons_BackPressed(object sender, Windows.Phone.UI.Input.BackPressedEventArgs e)
        {
            if (this.viewModel.IsOverlayVisible)
            {
                this.viewModel.IsOverlayVisible = false;
                e.Handled = true; // Prevent the app from exiting
            }
            else if (BookmarksGridView.SelectionMode == ListViewSelectionMode.Multiple)
            {
                // When multi-selecting, clicking back deselects everything and exits selection mode
                SetSelectionMode(false);
                e.Handled = true; // Handled, prevent exiting the app
            }
        }

        #endregion
    }
}
