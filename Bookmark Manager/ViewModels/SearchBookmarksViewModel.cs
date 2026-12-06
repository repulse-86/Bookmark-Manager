using Bookmark_Manager.Common;
using Bookmark_Manager.Data;
using System.Collections.ObjectModel;
using System.Linq;

namespace Bookmark_Manager.ViewModels
{
    public sealed class SearchBookmarksViewModel : ObservableObject
    {
        private readonly BookmarkDataManager store;

        public SearchBookmarksViewModel(BookmarkDataManager store)
        {
            this.store = store;
            this.SearchResults = new ObservableCollection<Bookmark>();
        }

        public ObservableCollection<Bookmark> SearchResults { get; private set; }

        public void Search(string query)
        {
            SearchResults.Clear();

            query = (query ?? string.Empty).Trim().ToLower();
            if (query.Length == 0)
            {
                return;
            }

            var results = store.Bookmarks.Where(b =>
                (!string.IsNullOrEmpty(b.Title) && b.Title.ToLower().Contains(query)) ||
                (!string.IsNullOrEmpty(b.Url) && b.Url.ToLower().Contains(query)) ||
                (!string.IsNullOrEmpty(b.Snippet) && b.Snippet.ToLower().Contains(query)));

            foreach (var bookmark in results)
            {
                SearchResults.Add(bookmark);
            }
        }
    }
}
