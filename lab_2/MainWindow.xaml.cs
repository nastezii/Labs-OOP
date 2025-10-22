using System.Windows;
using System.Windows.Input;

namespace lab_2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private MainWindowViewModel VM
        {
            get { return DataContext as MainWindowViewModel; }
        }

        private void DrawSurface_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (VM == null) return;
            System.Windows.Point p = e.GetPosition((IInputElement)sender);
            VM.Editor.BeginDraw(VM.SelectedTool, p.X, p.Y);
            ((IInputElement)sender).CaptureMouse();
        }

        private void DrawSurface_MouseMove(object sender, MouseEventArgs e)
        {
            if (VM == null || e.LeftButton != MouseButtonState.Pressed) return;
            System.Windows.Point p = e.GetPosition((IInputElement)sender);
            VM.Editor.UpdateDraw(VM.SelectedTool, p.X, p.Y);
        }

        private void DrawSurface_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (VM == null) return;
            VM.Editor.CommitDraw(VM.SelectedTool);
            ((IInputElement)sender).ReleaseMouseCapture();
        }
    }
}
