using Bookmark_Manager.Common;
using SQLite;

namespace Bookmark_Manager.Data
{
    public class Bookmark : ObservableObject
    {
        private string _id = string.Empty;
        private string _url = string.Empty;
        private string _title = string.Empty;
        private string _imageUrl = string.Empty;
        private string _snippet = string.Empty;
        private string _categoryId = string.Empty;

        [PrimaryKey]
        public string Id
        {
            get { return _id; }
            set { SetProperty(ref _id, value, "Id"); }
        }

        public string Url
        {
            get { return _url; }
            set { SetProperty(ref _url, value, "Url"); }
        }

        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value, "Title"); }
        }

        public string ImageUrl
        {
            get { return _imageUrl; }
            set
            {
                if (SetProperty(ref _imageUrl, value, "ImageUrl"))
                {
                    OnPropertyChanged("Thumbnail");
                }
            }
        }

        public string Snippet
        {
            get { return _snippet; }
            set { SetProperty(ref _snippet, value, "Snippet"); }
        }

        public string CategoryId
        {
            get { return _categoryId; }
            set { SetProperty(ref _categoryId, value, "CategoryId"); }
        }

        public string Thumbnail
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(ImageUrl))
                {
                    return ImageUrl;
                }
                return "";
            }
        }
    }
}
