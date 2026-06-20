using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Converters;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DemoExam14.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace DemoExam14.Pages
{
    /// <summary>
    /// Логика взаимодействия для Add.xaml
    /// </summary>
    public partial class Add : Page
    {
        public Matchh matchh = null;

        public Add(Matchh matchh = null)
        {
            InitializeComponent();
            this.matchh = matchh;

            var statusMatch = MainWindow.connection.StatusMatches.ToList();
           foreach(StatusMatch statusMatch1 in statusMatch)
            {
                cbStatusMatch.Items.Add(statusMatch1.Name);
            }

           if(matchh != null)
            {
                tName.Text = matchh.Name;
                tDate.SelectedDate = matchh.Date;
                tComands.Text = matchh.Comands;

                int index = statusMatch.FindIndex(x => x.Id == matchh.IdStatusMatch);
                if(index != null)
                {
                    cbStatusMatch.SelectedIndex = index;
                } 

            }
        }

        private void Back(object sender, RoutedEventArgs e) =>
            MainWindow.Init.frame.Navigate(new Main());

        private void Save(object sender, RoutedEventArgs e)
        {
            try {
                if (string.IsNullOrEmpty(tName.Text))
                {
                    MessageBox.Show("Введите наимнование");
                    return;
                }
                if (tDate.SelectedDate == null)
                {
                    MessageBox.Show("Выберите дату игры");
                    return;
                }
                if (string.IsNullOrEmpty(tComands.Text))
                {
                    MessageBox.Show("Введите команды соперников");
                    return;
                }
                if (cbStatusMatch.SelectedIndex == -1)
                {
                    MessageBox.Show("Выберите статус игры");
                    return;
                }

                if (matchh == null)
                {
                    matchh = new Matchh();
                    MainWindow.connection.Matches.Add(matchh);
                }
                matchh.Name = tName.Text;
                matchh.Date = tDate.SelectedDate.Value;
                matchh.Comands = tComands.Text;

                var selectedStatus = MainWindow.connection.StatusMatches.ToList()
                    [cbStatusMatch.SelectedIndex];
                matchh.IdStatusMatch = selectedStatus.Id;

                MainWindow.connection.SaveChanges();
                MessageBox.Show("Данные сохранены");
                Back(null, null);
            }
            catch(Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
            
        }
    }
}
