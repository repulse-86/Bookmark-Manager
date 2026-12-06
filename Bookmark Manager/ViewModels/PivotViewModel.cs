using Bookmark_Manager.Common;
using Bookmark_Manager.Data;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Bookmark_Manager.ViewModels
{
    public sealed class PivotViewModel : ObservableObject
    {
        private readonly BookmarkDataManager store;

        private bool isSelectionMode;
        private bool hasSelection;
        private bool isOverlayVisible;

        public PivotViewModel(BookmarkDataManager store)
        {
            this.store = store;
        }

        public ObservableCollection<Bookmark> Bookmarks
        {
            get { return store.Bookmarks; }
        }

        public ObservableCollection<Category> Categories
        {
            get { return store.Categories; }
        }

        public bool IsSelectionMode
        {
            get { return isSelectionMode; }
            set { SetProperty(ref isSelectionMode, value, "IsSelectionMode"); }
        }

        public bool HasSelection
        {
            get { return hasSelection; }
            set { SetProperty(ref hasSelection, value, "HasSelection"); }
        }

        public bool IsOverlayVisible
        {
            get { return isOverlayVisible; }
            set { SetProperty(ref isOverlayVisible, value, "IsOverlayVisible"); }
        }

        public Task LoadAsync()
        {
            return store.LoadAsync();
        }
    }
}
