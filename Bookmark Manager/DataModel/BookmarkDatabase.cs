using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using SQLite;
using Windows.Storage;

namespace Bookmark_Manager.Data
{
    internal sealed class BookmarkDatabase
    {
        private const string FileName = "bookmarks.db";

        public static BookmarkDatabase Instance { get; } = new BookmarkDatabase();

        private Task<SQLiteAsyncConnection> connectionTask;

        private BookmarkDatabase()
        {
        }

        public async Task<SQLiteAsyncConnection> GetConnectionAsync()
        {
            if (connectionTask == null)
            {
                connectionTask = OpenAsync();
            }

            try
            {
                return await connectionTask;
            }
            catch
            {
                connectionTask = null;
                throw;
            }
        }

        private async Task<SQLiteAsyncConnection> OpenAsync()
        {
            string path = Path.Combine(ApplicationData.Current.LocalFolder.Path, FileName);

            var connection = new SQLiteAsyncConnection(path);

            await connection.CreateTableAsync<Category>();
            await connection.CreateTableAsync<Bookmark>();
            
            if (await connection.Table<Category>().CountAsync() == 0)
            {
                await SeedDefaultCategoriesAsync(connection);
            }

            return connection;
        }

        private static Task<int> SeedDefaultCategoriesAsync(SQLiteAsyncConnection connection)
        {
            var categories = new List<Category>
            {
                new Category { Id = Guid.NewGuid().ToString(), Name = "Tech" },
                new Category { Id = Guid.NewGuid().ToString(), Name = "News" },
                new Category { Id = Guid.NewGuid().ToString(), Name = "Social" }
            };

            return connection.InsertAllAsync(categories);
        }
    }
}
