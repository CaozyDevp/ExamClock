using ExamClock.ViewModels;
using System;
using System.Windows;
using System.Windows.Threading;

namespace ExamClock.Views
{
    /// <summary>
    /// ControlConfigWindow.xaml 的交互逻辑
    /// </summary>
    public partial class ControlConfigWindow : Window
    {
        public ControlConfigWindow()
        {
            InitializeComponent();
            (this.DataContext as ControlConfigViewModel).CloseWindow += () =>
            {
                DialogResult = false;
            };
        }
    }
}
