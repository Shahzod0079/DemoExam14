using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using DemoExam14.Models;
using DemoExam14.Pages;

namespace DemoExam14.Elements
{
    /// <summary>
    /// Логика взаимодействия для Item.xaml
    /// </summary>
    public partial class Item : UserControl
    {
        public Matchh matchh;
        public Main main;

        public Item(Matchh matchh, Main main, string statusmatchName)
        {
            InitializeComponent();
            this.matchh = matchh;
            this.main = main;

            lName.Content = $"Наименование: {matchh.Name}";
            lDate.Content = $"Дата игры: {matchh.Date}";
            lComands.Content = $"Команда соперников: {matchh.Comands}";
            lStatusMatch.Content = $"Статус игры: {statusmatchName}";
        }



        private void Update(object sender, RoutedEventArgs e) =>
            MainWindow.Init.frame.Navigate(new Add(matchh));

        private void Delete(object sender, RoutedEventArgs e)
        {
            if(MessageBox.Show("Вы уверены что хотите удаить запись?", "Уведомление",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                MainWindow.connection.Matches.Remove(matchh);
                MainWindow.connection.SaveChanges();
                main.spItems.Children.Remove(this);
            }
        }
    }
    }

