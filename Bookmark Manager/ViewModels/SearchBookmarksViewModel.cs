using Bookmark_Manager.Common;
using Bookmark_Manager.Data;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Bookmark_Manager.ViewModels
{
    public sealed class SearchBookmarksViewModel : ObservableObject
    {
        private readonly BookmarkStore bookmarkStore;

        private string currentQuery = string.Empty;

        public ObservableCollection<Bookmark> SearchResults { get; private set; } = new ObservableCollection<Bookmark>();

        public SearchBookmarksViewModel(BookmarkStore bookmarkStore)
        {
            this.bookmarkStore = bookmarkStore;
        }

        public void Search(string query)
        {
            currentQuery = query ?? string.Empty;
            SearchResults.Clear();

            string normalizedQuery = currentQuery.Trim().ToLower();
            if (normalizedQuery.Length == 0)
            {
                return;
            }

            var matchingBookmarks = bookmarkStore.Bookmarks.Where(b =>
                (!string.IsNullOrEmpty(b.Title) && b.Title.ToLower().Contains(normalizedQuery)) ||
                (!string.IsNullOrEmpty(b.Url) && b.Url.ToLower().Contains(normalizedQuery)) ||
                (!string.IsNullOrEmpty(b.Snippet) && b.Snippet.ToLower().Contains(normalizedQuery)));

            foreach (var bookmark in matchingBookmarks)
            {
                SearchResults.Add(bookmark);
            }
        }

        public async Task DeleteAsync(Bookmark bookmark)
        {
            await bookmarkStore.DeleteAsync(bookmark);
            Search(currentQuery);
        }
    }
}
