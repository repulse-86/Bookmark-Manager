using Bookmark_Manager.Common;
using Bookmark_Manager.Data;
using System.Threading.Tasks;

namespace Bookmark_Manager.ViewModels
{
    public sealed class AddCategoryViewModel : ObservableObject
    {
        private readonly CategoryStore categoryStore;

        private string editCategoryId;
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

        public void Load(string id)
        {
            var category = string.IsNullOrEmpty(id)
                ? null
                : categoryStore.FindById(id);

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
                await categoryStore.UpdateAsync(editCategoryId, name);
            }
            else
            {
                await categoryStore.AddAsync(name);
            }

            return true;
        }
    }
}
