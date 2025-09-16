using System;
using System.Windows;

namespace lab_1
{
    public class WindowNavigator : IWindowNavigator
    {
        public void ShowWindow(Window window)
        {
            if (window == null) throw new ArgumentNullException(nameof(window));

            void ShowOrBringToFront()
            {
                if (!window.IsLoaded)
                {
                    window.Show(); 
                }
                else
                {
                    if (!window.IsVisible)
                        window.Show();
                }

                if (window.WindowState == WindowState.Minimized)
                    window.WindowState = WindowState.Normal;

                window.Activate();
                window.Topmost = true;   
                window.Topmost = false;
                window.Focus();
            }

            if (Application.Current?.Dispatcher?.CheckAccess() == true)
                ShowOrBringToFront();
            else
                Application.Current?.Dispatcher?.Invoke(ShowOrBringToFront);
        }
    }
}
