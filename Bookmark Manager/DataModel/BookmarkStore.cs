using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using SQLite;

namespace Bookmark_Manager.Data
{
    public sealed class BookmarkStore
    {
        public static BookmarkStore Instance { get; } = new BookmarkStore();

        public ObservableCollection<Bookmark> Bookmarks { get; } = new ObservableCollection<Bookmark>();

        private BookmarkStore()
        {
        }

        public async Task LoadAsync(IEnumerable<Category> categories)
        {
            var connection = await BookmarkDatabase.Instance.GetConnectionAsync();
            var storedBookmarks = await connection.Table<Bookmark>().ToListAsync();

            Bookmarks.Clear();
            foreach (var bookmark in storedBookmarks)
            {
                Bookmarks.Add(bookmark);
            }

            // Sample bookmarks only when the table is still empty.
            if (Bookmarks.Count == 0)
            {
                await SeedDefaultsAsync(categories);
            }
        }

        private async Task SeedDefaultsAsync(IEnumerable<Category> categories)
        {
            var availableCategories = categories == null
                ? new List<Category>()
                : categories.ToList();

            var tech = availableCategories.FirstOrDefault(c => c.Name == "Tech");
            var news = availableCategories.FirstOrDefault(c => c.Name == "News");
            var social = availableCategories.FirstOrDefault(c => c.Name == "Social");

            var seedEntries = new[]
            {
                new { Url = "https://discord.com", Category = social },
                new { Url = "https://www.bbc.com", Category = news },
                new { Url = "https://www.youtube.com", Category = tech },
                new { Url = "https://github.com", Category = tech },
                new { Url = "https://www.wikipedia.org", Category = news }
            };

            var seededBookmarks = new List<Bookmark>();
            foreach (var entry in seedEntries)
            {
                var preview = await ParseLinkPreviewAsync(entry.Url);
                seededBookmarks.Add(new Bookmark
                {
                    Id = Guid.NewGuid().ToString(),
                    Url = entry.Url,
                    Title = !string.IsNullOrWhiteSpace(preview.Title) ? preview.Title : entry.Url,
                    ImageUrl = preview.ImageUrl,
                    Snippet = preview.Snippet,
                    CategoryId = entry.Category != null ? entry.Category.Id : string.Empty
                });
            }

            var connection = await BookmarkDatabase.Instance.GetConnectionAsync();
            await connection.InsertAllAsync(seededBookmarks);

            foreach (var bookmark in seededBookmarks)
            {
                Bookmarks.Add(bookmark);
            }
        }

        public Bookmark FindById(string bookmarkId)
        {
            return Bookmarks.FirstOrDefault(b => b.Id == bookmarkId);
        }

        public async Task AddAsync(string url, string categoryId)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return;
            }

            string normalizedUrl = NormalizeUrl(url);

            var bookmark = new Bookmark
            {
                Id = Guid.NewGuid().ToString(),
                Url = normalizedUrl,
                CategoryId = categoryId
            };

            var preview = await ParseLinkPreviewAsync(normalizedUrl);
            bookmark.Title = !string.IsNullOrWhiteSpace(preview.Title) ? preview.Title : GetHostName(normalizedUrl);
            bookmark.ImageUrl = preview.ImageUrl;
            bookmark.Snippet = preview.Snippet;

            var connection = await BookmarkDatabase.Instance.GetConnectionAsync();
            await connection.InsertAsync(bookmark);

            Bookmarks.Add(bookmark);
        }

        public async Task UpdateAsync(string bookmarkId, string url, string categoryId)
        {
            var bookmark = FindById(bookmarkId);
            if (bookmark == null || string.IsNullOrWhiteSpace(url))
            {
                return;
            }

            string normalizedUrl = NormalizeUrl(url);

            bookmark.Url = normalizedUrl;
            bookmark.CategoryId = categoryId;

            var preview = await ParseLinkPreviewAsync(normalizedUrl);
            bookmark.Title = !string.IsNullOrWhiteSpace(preview.Title) ? preview.Title : GetHostName(normalizedUrl);
            bookmark.ImageUrl = preview.ImageUrl;
            bookmark.Snippet = preview.Snippet;

            var connection = await BookmarkDatabase.Instance.GetConnectionAsync();
            await connection.UpdateAsync(bookmark);
        }

        public async Task DeleteAsync(Bookmark bookmark)
        {
            if (bookmark == null)
            {
                return;
            }

            var connection = await BookmarkDatabase.Instance.GetConnectionAsync();
            await connection.DeleteAsync(bookmark);

            Bookmarks.Remove(bookmark);
        }

        /// <summary>
        /// Assigns all given bookmarks to a category in one transaction.
        /// </summary>
        public async Task AssignCategoryAsync(IEnumerable<Bookmark> bookmarks, string categoryId)
        {
            if (bookmarks == null)
            {
                return;
            }

            var bookmarksToUpdate = bookmarks.ToList();
            if (bookmarksToUpdate.Count == 0)
            {
                return;
            }

            // Update the cached objects on the calling (UI) thread so property
            // change notifications stay on the dispatcher.
            foreach (var bookmark in bookmarksToUpdate)
            {
                bookmark.CategoryId = categoryId;
            }

            var connection = await BookmarkDatabase.Instance.GetConnectionAsync();
            await connection.RunInTransactionAsync(tx =>
            {
                foreach (var bookmark in bookmarksToUpdate)
                {
                    tx.Update(bookmark);
                }
            });
        }

        /// <summary>
        /// Uncategorizes every bookmark that referenced the given category.
        /// The database rows are updated by the category store in the same
        /// transaction as the delete; this only refreshes the cached objects.
        /// </summary>
        internal void ApplyCategoryCleared(string categoryId)
        {
            foreach (var bookmark in Bookmarks)
            {
                if (bookmark.CategoryId == categoryId)
                {
                    bookmark.CategoryId = string.Empty;
                }
            }
        }

        private static string NormalizeUrl(string url)
        {
            string normalizedUrl = url.Trim();
            if (!normalizedUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !normalizedUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                normalizedUrl = "http://" + normalizedUrl;
            }
            return normalizedUrl;
        }

        private string GetHostName(string url)
        {
            try
            {
                var uri = new Uri(url);
                return uri.Host;
            }
            catch
            {
                return url;
            }
        }

        public async Task<ParsedPreview> ParseLinkPreviewAsync(string url)
        {
            var preview = new ParsedPreview();
            try
            {
                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(5);
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (compatible; BookmarkManager/1.0)");

                    var response = await client.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string html = await response.Content.ReadAsStringAsync();

                        var titleMatch = Regex.Match(html, @"<title[^>]*>(.*?)</title>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
                        if (titleMatch.Success)
                        {
                            preview.Title = WebDecode(titleMatch.Groups[1].Value.Trim());
                        }

                        var imageMatch = Regex.Match(html, @"<meta\s+[^>]*(?:property|name)=[""']og:image[""']\s+content=[""']([^""']+)[""']", RegexOptions.IgnoreCase);
                        if (!imageMatch.Success)
                        {
                            imageMatch = Regex.Match(html, @"<meta\s+[^>]*content=[""']([^""']+)[""']\s+(?:property|name)=[""']og:image[""']", RegexOptions.IgnoreCase);
                        }
                        if (imageMatch.Success)
                        {
                            string imageUrl = imageMatch.Groups[1].Value.Trim();
                            if (imageUrl.StartsWith("/"))
                            {
                                try
                                {
                                    var uri = new Uri(url);
                                    imageUrl = uri.Scheme + "://" + uri.Host + imageUrl;
                                }
                                catch { }
                            }
                            preview.ImageUrl = imageUrl;
                        }

                        var descMatch = Regex.Match(html, @"<meta\s+[^>]*(?:name|property)=[""'](?:description|og:description)[""']\s+content=[""']([^""']+)[""']", RegexOptions.IgnoreCase);
                        if (!descMatch.Success)
                        {
                            descMatch = Regex.Match(html, @"<meta\s+[^>]*content=[""']([^""']+)[""']\s+(?:name|property)=[""'](?:description|og:description)[""']", RegexOptions.IgnoreCase);
                        }
                        if (descMatch.Success)
                        {
                            string rawDescription = WebDecode(descMatch.Groups[1].Value.Trim());
                            preview.Snippet = ClampWords(rawDescription, 12);
                        }
                        else
                        {
                            preview.Snippet = ClampWords(preview.Title, 12);
                        }
                    }
                }
            }
            catch
            {
                // Ignore and return defaults/fallbacks on failure.
            }

            return preview;
        }

        private string WebDecode(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return input
                .Replace("&amp;", "&")
                .Replace("&lt;", "<")
                .Replace("&gt;", ">")
                .Replace("&quot;", "\"")
                .Replace("&apos;", "'")
                .Replace("&#39;", "'");
        }

        private string ClampWords(string input, int maxWords)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            var words = input.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length <= maxWords) return input;
            return string.Join(" ", words.Take(maxWords)) + "...";
        }
    }

    public class ParsedPreview
    {
        public string Title { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string Snippet { get; set; } = string.Empty;
    }
}
