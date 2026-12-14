using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using SQLite;

namespace Bookmark_Manager.Data
{
    public sealed class CategoryStore
    {
        private readonly BookmarkStore bookmarkStore;

        public static CategoryStore Instance { get; } = new CategoryStore(BookmarkStore.Instance);

        public ObservableCollection<Category> Categories { get; } = new ObservableCollection<Category>();

        private CategoryStore(BookmarkStore bookmarkStore)
        {
            this.bookmarkStore = bookmarkStore;
        }

        public async Task LoadAsync()
        {
            var connection = await BookmarkDatabase.Instance.GetConnectionAsync();
            var storedCategories = await connection.Table<Category>().ToListAsync();

            Categories.Clear();
            foreach (var category in storedCategories)
            {
                Categories.Add(category);
            }
        }

        public Category FindById(string categoryId)
        {
            return Categories.FirstOrDefault(c => c.Id == categoryId);
        }

        public Category FindByName(string categoryName)
        {
            return Categories.FirstOrDefault(c => c.Name == categoryName);
        }

        public async Task AddAsync(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                return;
            }

            var category = new Category
            {
                Id = Guid.NewGuid().ToString(),
                Name = categoryName.Trim()
            };

            var connection = await BookmarkDatabase.Instance.GetConnectionAsync();
            await connection.InsertAsync(category);

            Categories.Add(category);
        }

        public async Task UpdateAsync(string categoryId, string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                return;
            }

            var category = FindById(categoryId);
            if (category == null)
            {
                return;
            }

            category.Name = categoryName.Trim();

            var connection = await BookmarkDatabase.Instance.GetConnectionAsync();
            await connection.UpdateAsync(category);
        }

        public async Task DeleteAsync(string categoryId)
        {
            var category = FindById(categoryId);
            if (category == null)
            {
                return;
            }

            var connection = await BookmarkDatabase.Instance.GetConnectionAsync();

            // One transaction: either both the bookmarks are uncategorized and
            // the category is deleted, or neither happens.
            await connection.RunInTransactionAsync(tx =>
            {
                tx.Execute("UPDATE Bookmark SET CategoryId = '' WHERE CategoryId = ?", categoryId);
                tx.Delete<Category>(categoryId);
            });

            bookmarkStore.ApplyCategoryCleared(categoryId);
            Categories.Remove(category);
        }
    }
}
