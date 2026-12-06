using Bookmark_Manager.Common;
using Bookmark_Manager.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Bookmark_Manager.ViewModels
{
    public sealed class AddCategoryViewModel : ObservableObject
    {
        private readonly BookmarkDataManager store;

        private string editCategoryId;
        private string categoryName = string.Empty;
        private bool isEditing;

        public AddCategoryViewModel(BookmarkDataManager store)
        {
            this.store = store;
        }

        public string CategoryName
        {
            get { return categoryName; }
            set { SetProperty(ref categoryName, value, "CategoryName"); }
        }

        public bool IsEditing
        {
            get { return isEditing; }
            private set { SetProperty(ref isEditing, value, "IsEditing"); }
        }

        public void Load(string id)
        {
            var category = string.IsNullOrEmpty(id)
                ? null
                : store.Categories.FirstOrDefault(c => c.Id == id);

            if (category != null)
            {
                editCategoryId = id;
                IsEditing = true;
                CategoryName = category.Name;
            }
            else
            {
                editCategoryId = null;
                IsEditing = false;
                CategoryName = string.Empty;
            }
        }

        public async Task<bool> SaveAsync()
        {
            string name = CategoryName;
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(editCategoryId))
            {
                await store.UpdateCategoryAsync(editCategoryId, name);
            }
            else
            {
                await store.AddCategoryAsync(name);
            }

            return true;
        }
    }
}
