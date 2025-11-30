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
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Translator.Models;

namespace Translator.Pages
{
    /// <summary>
    /// Логика взаимодействия для StatisticsPage.xaml
    /// </summary>
    public partial class StatisticsPage : Page
    {
        public StatisticsPage()
        {
            InitializeComponent();
        }

        private void CheckUser_Click(object sender, RoutedEventArgs e)
        {
            string User = tbUser.Text.Trim();
            using (var context = new TranslatorDBEntities1())
            {
                var FindUser = context.Users.Where(u => u.UserName == User).FirstOrDefault();
                if (FindUser != null)
                {
                    TrueTr.Visibility = Visibility.Visible;
                    FalseTr.Visibility = Visibility.Visible;
                    Uspeh.Text = FindUser.TrueWords.ToString();
                    Oshib.Text = FindUser.FalseWords.ToString();
                }
                else
                {
                    MessageBox.Show("Пользователь не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
        }
    }
}
