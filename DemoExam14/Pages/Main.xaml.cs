using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DemoExam14.Elements;
using DemoExam14.Models;


namespace DemoExam14.Pages
{
    /// <summary>
    /// Логика взаимодействия для Main.xaml
    /// </summary>
    public partial class Main : Page
    {
        public Main()
        {
            InitializeComponent();
            MatchhLoad();
        }
        public void MatchhLoad()
        {
            spItems.Children.Clear();
            var statusmatch = MainWindow.connection.StatusMatches.ToDictionary(x => x.Id, x => x.Name);
            foreach (Matchh m in MainWindow.connection.Matches.ToList())
            {
                string statusmatchName = statusmatch.ContainsKey(m.IdStatusMatch) ? statusmatch[m.IdStatusMatch] : "Не указан";
                spItems.Children.Add(new Item(m, this, statusmatchName));
            }
        }

        private void Add(object sender, RoutedEventArgs e) =>
            MainWindow.Init.frame.Navigate(new Add());
    }
}
