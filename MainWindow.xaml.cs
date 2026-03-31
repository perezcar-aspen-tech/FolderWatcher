namespace FolderWatcher
{
  public partial class MainWindow
  {
    public MainWindow()
    {
      InitializeComponent();
      DataContext = new MainViewModel();
      Closing += MainWindow_Closing;
    }

    private void MainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
      if (DataContext is MainViewModel vm)
        vm.Dispose();
    }
  }
}
