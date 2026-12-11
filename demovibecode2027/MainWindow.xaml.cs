using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using MySqlConnector;

namespace demovibecode2027
{
    public partial class MainWindow : Window
    {
        Image selected;
        public string connstr = "server=127.0.0.1; uid=root; pwd=root; database=vibe2";

        public MainWindow()
        {
            InitializeComponent();

            Image[] images = { img1, img2, img3, img4 };
            for (int i = 0; i < 4; i++)
            {
                images[i].Source = new BitmapImage(new Uri("pack://application:,,,/Images/" + (i + 1) + ".png"));
                images[i].Tag = i + 1;
            }

            Random rnd = new Random();
            for (int i = 0; i < 10; i++)
            {
                int a = rnd.Next(4);
                int b = rnd.Next(4);
                Swap(images[a], images[b]);
            }

            // если случайно собралась правильно, меняем две местами
            if (IsCorrect())
            {
                Swap(img1, img2);
            }
        }

        private void Image_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Image img = (Image)sender;

            if (selected == null)
            {
                selected = img;
                selected.Opacity = 0.5;
                return;
            }

            if (selected == img)
            {
                selected.Opacity = 1;
                selected = null;
                return;
            }

            Swap(selected, img);
            selected.Opacity = 1;
            selected = null;
        }

        private void Swap(Image a, Image b)
        {
            var source = a.Source;
            var tag = a.Tag;
            a.Source = b.Source;
            a.Tag = b.Tag;
            b.Source = source;
            b.Tag = tag;
        }

        private bool IsCorrect()
        {
            return (int)img1.Tag == 1 && (int)img2.Tag == 2 && (int)img3.Tag == 3 && (int)img4.Tag == 4;
        }

        private bool? CheckUser(string login, string password)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connstr))
                {
                    conn.Open();
                    string query = "SELECT is_admin FROM users WHERE login = @login AND password = @password LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", password);

                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            return Convert.ToBoolean(result);
                        }
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД: " + ex.Message);
                return false;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (!IsCorrect())
            {
                MessageBox.Show("Соберите картинку");
                return;
            }
            bool? isAdmin = CheckUser(loginBox.Text, passwordBox.Password);
            if (isAdmin == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }
            HomeWindow homeWindow = new HomeWindow(isAdmin.GetValueOrDefault());
            homeWindow.Show();
            this.Close();


            MessageBox.Show("Вход выполнен");
        }
    }
}