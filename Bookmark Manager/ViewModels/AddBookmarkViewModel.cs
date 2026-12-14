using Bookmark_Manager.Common;
using Bookmark_Manager.Data;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Bookmark_Manager.ViewModels
{
    public sealed class AddBookmarkViewModel : ObservableObject
    {
        private readonly BookmarkStore bookmarkStore;
        private readonly CategoryStore categoryStore;

        private string editingBookmarkId;
        private string url = string.Empty;
        private Category selectedCategory;
        private bool isEditing;
        private bool isBusy;

        public AddBookmarkViewModel(BookmarkStore bookmarkStore, CategoryStore categoryStore)
        {
            this.bookmarkStore = bookmarkStore;
            this.categoryStore = categoryStore;
        }

        public ObservableCollection<Category> Categories
        {
            get { return categoryStore.Categories; }
        }

        public string Url
        {
            get { return url; }
            set { SetProperty(ref url, value, "Url"); }
        }

        public Category SelectedCategory
        {
            get { return selectedCategory; }
            set { SetProperty(ref selectedCategory, value, "SelectedCategory"); }
        }

        public bool IsEditing
        {
            get { return isEditing; }
            private set { SetProperty(ref isEditing, value, "IsEditing"); }
        }

        public bool IsBusy
        {
            get { return isBusy; }
            set
            {
                if (SetProperty(ref isBusy, value, "IsBusy"))
                {
                    OnPropertyChanged("IsInteractive");
                }
            }
        }

        public bool IsInteractive
        {
            get { return !isBusy; }
        }

        public void Load(string bookmarkId)
        {
            var bookmark = string.IsNullOrEmpty(bookmarkId)
                ? null
                : bookmarkStore.FindById(bookmarkId);

            if (bookmark != null)
            {
                editingBookmarkId = bookmarkId;
                IsEditing = true;
                Url = bookmark.Url;
                SelectedCategory = categoryStore.FindById(bookmark.CategoryId)
                    ?? categoryStore.Categories.FirstOrDefault();
            }
            else
            {
                editingBookmarkId = null;
                IsEditing = false;
                Url = string.Empty;
                SelectedCategory = categoryStore.Categories.FirstOrDefault();
            }
        }

        public async Task<bool> SaveAsync()
        {
            string targetUrl = Url;
            if (string.IsNullOrWhiteSpace(targetUrl))
            {
                return false;
            }

            string categoryId = SelectedCategory != null ? SelectedCategory.Id : string.Empty;

            IsBusy = true;

            try
            {
                if (!string.IsNullOrEmpty(editingBookmarkId))
                {
                    await bookmarkStore.UpdateAsync(editingBookmarkId, targetUrl, categoryId);
                }
                else
                {
                    await bookmarkStore.AddAsync(targetUrl, categoryId);
                }

                return true;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
