using Bookmark_Manager.Common;
using Bookmark_Manager.Data;
using System.Threading.Tasks;

namespace Bookmark_Manager.ViewModels
{
    public sealed class AddCategoryViewModel : ObservableObject
    {
        private readonly CategoryStore categoryStore;

        private string editingCategoryId;
        private string categoryName = string.Empty;
        private bool isEditing;

        public AddCategoryViewModel(CategoryStore categoryStore)
        {
            this.categoryStore = categoryStore;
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

        public void Load(string categoryId)
        {
            var category = string.IsNullOrEmpty(categoryId)
                ? null
                : categoryStore.FindById(categoryId);

            if (category != null)
            {
                editingCategoryId = categoryId;
                IsEditing = true;
                CategoryName = category.Name;
            }
            else
            {
                editingCategoryId = null;
                IsEditing = false;
                CategoryName = string.Empty;
            }
        }

        public async Task<bool> SaveAsync()
        {
            string categoryName = CategoryName;
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(editingCategoryId))
            {
                await categoryStore.UpdateAsync(editingCategoryId, categoryName);
            }
            else
            {
                await categoryStore.AddAsync(categoryName);
            }

            return true;
        }
    }
}
