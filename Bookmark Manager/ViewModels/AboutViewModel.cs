namespace Bookmark_Manager.ViewModels
{
    public sealed class AboutViewModel
    {
        public string VersionNumber
        {
            get
            {
                var version = Windows.ApplicationModel.Package.Current.Id.Version;
                return $"{version.Major}.{version.Minor}.{version.Build}.{version.Revision}";
            }
        }
    }
}
