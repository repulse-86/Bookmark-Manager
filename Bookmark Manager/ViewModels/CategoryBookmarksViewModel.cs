using Bookmark_Manager.Common;
using Bookmark_Manager.Data;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Bookmark_Manager.ViewModels
{
    public sealed class CategoryBookmarksViewModel : ObservableObject
    {
        private readonly BookmarkStore bookmarkStore;
        private readonly CategoryStore categoryStore;

        private string categoryId;
        private string categoryTitle = "category";

        public CategoryBookmarksViewModel(BookmarkStore bookmarkStore, CategoryStore categoryStore)
        {
            this.bookmarkStore = bookmarkStore;
            this.categoryStore = categoryStore;
            this.Bookmarks = new ObservableCollection<Bookmark>();
        }

        public ObservableCollection<Bookmark> Bookmarks { get; private set; }

        public string CategoryTitle
        {
            get { return categoryTitle; }
            private set { SetProperty(ref categoryTitle, value, "CategoryTitle"); }
        }

        public void Load(string id)
        {
            categoryId = id;

            var category = string.IsNullOrEmpty(categoryId)
                ? null
                : categoryStore.FindById(categoryId);

            if (category == null)
            {
                CategoryTitle = "category";
                Bookmarks.Clear();
                return;
            }

            CategoryTitle = category.Name.ToLower();
            Refresh();
        }

        public void Refresh()
        {
            if (string.IsNullOrEmpty(categoryId))
            {
                return;
            }

            Bookmarks.Clear();
            foreach (var bookmark in bookmarkStore.Bookmarks.Where(b => b.CategoryId == categoryId))
            {
                Bookmarks.Add(bookmark);
            }
        }

        public async Task DeleteAsync(Bookmark bookmark)
        {
            await bookmarkStore.DeleteAsync(bookmark);
            Refresh();
        }
    }
}
