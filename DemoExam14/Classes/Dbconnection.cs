using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Media3D;
using DemoExam14.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoExam14.Classes
{
    public class Dbconnection : DbContext
    {
        public DbSet<Matchh> Matches {  get; set; }
        public DbSet<StatusMatch> StatusMatches { get; set; }

        public Dbconnection()
        {
            try
            {
                Database.EnsureCreated();
                Matches.Load();
                StatusMatches.Load();

            }
            catch(Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                "server=127.0.0.1;port=3307;uid=root;pwd=;database=DemoExam14",
                new MySqlServerVersion(new Version(8, 0, 11)));
        }
    }
}
