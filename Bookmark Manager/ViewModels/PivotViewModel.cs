using Bookmark_Manager.Common;
using Bookmark_Manager.Data;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Bookmark_Manager.ViewModels
{
    public sealed class PivotViewModel : ObservableObject
    {
        private readonly BookmarkStore bookmarkStore;
        private readonly CategoryStore categoryStore;

        private bool isSelectionMode;
        private bool hasSelection;
        private bool isOverlayVisible;

        public PivotViewModel(BookmarkStore bookmarkStore, CategoryStore categoryStore)
        {
            this.bookmarkStore = bookmarkStore;
            this.categoryStore = categoryStore;
        }

        public ObservableCollection<Bookmark> Bookmarks
        {
            get { return bookmarkStore.Bookmarks; }
        }

        public ObservableCollection<Category> Categories
        {
            get { return categoryStore.Categories; }
        }

        public bool IsSelectionMode
        {
            get { return isSelectionMode; }
            set { SetProperty(ref isSelectionMode, value, "IsSelectionMode"); }
        }

        public bool HasSelection
        {
            get { return hasSelection; }
            set { SetProperty(ref hasSelection, value, "HasSelection"); }
        }

        public bool IsOverlayVisible
        {
            get { return isOverlayVisible; }
            set { SetProperty(ref isOverlayVisible, value, "IsOverlayVisible"); }
        }

        public async Task LoadAsync()
        {
            await categoryStore.LoadAsync();
            await bookmarkStore.LoadAsync(categoryStore.Categories);
        }

        public Task DeleteBookmarkAsync(Bookmark bookmark)
        {
            return bookmarkStore.DeleteAsync(bookmark);
        }

        public Task AssignCategoryAsync(IEnumerable<Bookmark> bookmarks, string categoryId)
        {
            return bookmarkStore.AssignCategoryAsync(bookmarks, categoryId);
        }

        public Task DeleteCategoryAsync(string categoryId)
        {
            return categoryStore.DeleteAsync(categoryId);
        }
    }
}
