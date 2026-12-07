using System.Windows;

namespace G26W13WPFDataGrid;

public partial class MainWindow : Window {
    public MainWindow() {
        InitializeComponent();

        DataContext = new GundamViewModel(() => {
            var viewModel = new GundamDialogViewModel();
            var dialog = new GundamDlg(viewModel) { Owner = this };
            return dialog.ShowDialog() == true ? viewModel.Result : null;
        });
    }
}
