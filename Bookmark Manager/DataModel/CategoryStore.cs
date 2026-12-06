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
            var stored = await connection.Table<Category>().ToListAsync();

            Categories.Clear();
            foreach (var category in stored)
            {
                Categories.Add(category);
            }
        }

        public Category FindById(string id)
        {
            return Categories.FirstOrDefault(c => c.Id == id);
        }

        public Category FindByName(string name)
        {
            return Categories.FirstOrDefault(c => c.Name == name);
        }

        public async Task AddAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            var category = new Category
            {
                Id = Guid.NewGuid().ToString(),
                Name = name.Trim()
            };

            var connection = await BookmarkDatabase.Instance.GetConnectionAsync();
            await connection.InsertAsync(category);

            Categories.Add(category);
        }

        public async Task UpdateAsync(string id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            var category = FindById(id);
            if (category == null)
            {
                return;
            }

            category.Name = name.Trim();

            var connection = await BookmarkDatabase.Instance.GetConnectionAsync();
            await connection.UpdateAsync(category);
        }

        public async Task DeleteAsync(string id)
        {
            var category = FindById(id);
            if (category == null)
            {
                return;
            }

            var connection = await BookmarkDatabase.Instance.GetConnectionAsync();

            // One transaction: either both the bookmarks are uncategorized and
            // the category is deleted, or neither happens.
            await connection.RunInTransactionAsync(tx =>
            {
                tx.Execute("UPDATE Bookmark SET CategoryId = '' WHERE CategoryId = ?", id);
                tx.Delete<Category>(id);
            });

            bookmarkStore.ApplyCategoryCleared(id);
            Categories.Remove(category);
        }
    }
}
