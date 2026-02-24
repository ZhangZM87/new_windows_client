using System.Collections.ObjectModel;

namespace CustomControlLibrary.ViewModel
{
    internal class PhotoCopyListViewModel
    {
        public ObservableCollection<PhotoCopyItemViewModel> Items { get; } = new ObservableCollection<PhotoCopyItemViewModel>();

        public void AddItem(PhotoCopyItemViewModel item)
        {
            Items.Add(item);
        }

    }
}
