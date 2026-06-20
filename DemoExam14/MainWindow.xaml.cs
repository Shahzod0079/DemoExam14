using System.Data.Common;
using System.Text;
using System.Windows;
using DbConnection = DemoExam14.Classes.Dbconnection;
using DemoExam14.Pages;

namespace DemoExam14
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static DbConnection connection = new DbConnection();
        public static MainWindow Init;

        public MainWindow()
        {
            InitializeComponent();
            Init = this;
            frame.Navigate(new Main());
        }
    }
}