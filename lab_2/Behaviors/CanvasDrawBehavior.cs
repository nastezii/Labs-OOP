using System.Windows;
using System.Windows.Input;

namespace lab_2
{
    public static class CanvasDrawBehavior
    {
        public static readonly DependencyProperty EditorProperty =
            DependencyProperty.RegisterAttached("Editor", typeof(EditorViewModel), typeof(CanvasDrawBehavior),
                new PropertyMetadata(null, OnHook));

        public static EditorViewModel GetEditor(DependencyObject o) { return (EditorViewModel)o.GetValue(EditorProperty); }

        public static readonly DependencyProperty SelectedToolProperty =
            DependencyProperty.RegisterAttached("SelectedTool", typeof(ShapesEnum), typeof(CanvasDrawBehavior),
                new PropertyMetadata(ShapesEnum.Point));

        public static ShapesEnum GetSelectedTool(DependencyObject o) { return (ShapesEnum)o.GetValue(SelectedToolProperty); }

        private static void OnHook(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            FrameworkElement fe = d as FrameworkElement;
            if (fe == null) return;

            fe.MouseLeftButtonDown -= OnDown;
            fe.MouseMove -= OnMove;
            fe.MouseLeftButtonUp -= OnUp;

            if (e.NewValue != null)
            {
                fe.MouseLeftButtonDown += OnDown;
                fe.MouseMove += OnMove;
                fe.MouseLeftButtonUp += OnUp;
            }
        }
        private static void OnDown(object sender, MouseButtonEventArgs e)
        {
            FrameworkElement fe = (FrameworkElement)sender;
            EditorViewModel ed = GetEditor(fe);
            if (ed == null) return;

            System.Windows.Point pos = e.GetPosition(fe);
            ed.BeginDraw(GetSelectedTool(fe), pos.X, pos.Y);
            fe.CaptureMouse();
        }

        private static void OnMove(object sender, MouseEventArgs e)
        {
            FrameworkElement fe = (FrameworkElement)sender;
            EditorViewModel ed = GetEditor(fe);
            if (ed == null || e.LeftButton != MouseButtonState.Pressed) return;

            System.Windows.Point pos = e.GetPosition(fe);
            ed.UpdateDraw(GetSelectedTool(fe), pos.X, pos.Y);
        }

        private static void OnUp(object sender, MouseButtonEventArgs e)
        {
            FrameworkElement fe = (FrameworkElement)sender;
            EditorViewModel ed = GetEditor(fe);
            if (ed == null) return;

            ed.CommitDraw(GetSelectedTool(fe));
            fe.ReleaseMouseCapture();
        }
    }
}
