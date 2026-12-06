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

        public SearchBookmarksViewModel(BookmarkStore bookmarkStore)
        {
            this.bookmarkStore = bookmarkStore;
            this.SearchResults = new ObservableCollection<Bookmark>();
        }

        public ObservableCollection<Bookmark> SearchResults { get; private set; }

        public void Search(string query)
        {
            currentQuery = query ?? string.Empty;
            SearchResults.Clear();

            string normalized = currentQuery.Trim().ToLower();
            if (normalized.Length == 0)
            {
                return;
            }

            var results = bookmarkStore.Bookmarks.Where(b =>
                (!string.IsNullOrEmpty(b.Title) && b.Title.ToLower().Contains(normalized)) ||
                (!string.IsNullOrEmpty(b.Url) && b.Url.ToLower().Contains(normalized)) ||
                (!string.IsNullOrEmpty(b.Snippet) && b.Snippet.ToLower().Contains(normalized)));

            foreach (var bookmark in results)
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
