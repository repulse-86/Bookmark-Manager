using Bookmark_Manager.Common;
using SQLite;

namespace Bookmark_Manager.Data
{
    public class Category : ObservableObject
    {
        private string _id = string.Empty;
        private string _name = string.Empty;

        [PrimaryKey]
        public string Id
        {
            get { return _id; }
            set { SetProperty(ref _id, value, "Id"); }
        }

        public string Name
        {
            get { return _name; }
            set { SetProperty(ref _name, value, "Name"); }
        }
    }
}
