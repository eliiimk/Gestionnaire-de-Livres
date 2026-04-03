using GestionnaireLivresWPF.ViewModels;

namespace GestionnaireLivresWPF
{
    public partial class MainWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = new MainViewModel();
        }
    }
}
