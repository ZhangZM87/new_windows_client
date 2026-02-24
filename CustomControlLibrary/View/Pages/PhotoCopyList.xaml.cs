using CustomControlLibrary.ViewModel;
using System.Collections.Generic;
using System.Windows.Controls;

namespace CustomControlLibrary.View.Pages
{
    /// <summary>
    /// PhotoCopyList.xaml 的交互逻辑
    /// </summary>
    public partial class PhotoCopyList : Page
    {
        private PhotoCopyListViewModel PhotoCopyListView = new PhotoCopyListViewModel();
        public PhotoCopyList()
        {
            InitializeComponent();
            this.DataContext = PhotoCopyListView;
        }

        public void Register(List<PhotoCopyItemViewModel> items)
        {
            items.ForEach(PhotoCopyListView.AddItem);
        }
    }
}
