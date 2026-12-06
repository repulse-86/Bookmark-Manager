using Bookmark_Manager.Common;
using Bookmark_Manager.Data;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Bookmark_Manager.ViewModels
{
    public sealed class AddBookmarkViewModel : ObservableObject
    {
        private readonly BookmarkDataManager store;

        private string editBookmarkId;
        private string url = string.Empty;
        private Category selectedCategory;
        private bool isEditing;
        private bool isBusy;

        public AddBookmarkViewModel(BookmarkDataManager store)
        {
            this.store = store;
        }

        public ObservableCollection<Category> Categories
        {
            get { return store.Categories; }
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

        public void Load(string id)
        {
            var bookmark = string.IsNullOrEmpty(id)
                ? null
                : store.Bookmarks.FirstOrDefault(b => b.Id == id);

            if (bookmark != null)
            {
                editBookmarkId = id;
                IsEditing = true;
                Url = bookmark.Url;
                SelectedCategory = store.Categories.FirstOrDefault(c => c.Id == bookmark.CategoryId)
                    ?? store.Categories.FirstOrDefault();
            }
            else
            {
                editBookmarkId = null;
                IsEditing = false;
                Url = string.Empty;
                SelectedCategory = store.Categories.FirstOrDefault();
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
                if (!string.IsNullOrEmpty(editBookmarkId))
                {
                    await store.UpdateBookmarkAsync(editBookmarkId, targetUrl, categoryId);
                }
                else
                {
                    await store.AddBookmarkAsync(targetUrl, categoryId);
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
