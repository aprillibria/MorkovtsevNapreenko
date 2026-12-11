using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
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
using System.Windows.Shapes;

namespace demovibecode2027
{
    public partial class AdminWindow : Window
    {
        string connstr = "server=127.0.0.1; uid=root; pwd=root; database=vibe2";
        DataTable table;
        public AdminWindow()
        {
            InitializeComponent();
            LoadData();
        }
        void LoadData()
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connstr);
                conn.Open();

                MySqlDataAdapter adapter = new MySqlDataAdapter("SELECT id_users, login, password, isBlocked, is_admin FROM users", conn);
                table = new DataTable();
                adapter.Fill(table);

                usersGrid.ItemsSource = table.DefaultView;
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (usersGrid.SelectedItem == null)
            {
                MessageBox.Show("Заполните новую строку внизу и выберите её!");
                return;
            }
            DataRowView row = (DataRowView)usersGrid.SelectedItem;
            string login = row["login"].ToString();
            string password = row["password"].ToString();
            if (login == "" || password == "")
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }
            try
            {
                MySqlConnection conn = new MySqlConnection(connstr);
                conn.Open();
                MySqlCommand checkCmd = new MySqlCommand("SELECT COUNT(*) FROM users WHERE login = @login", conn);
                checkCmd.Parameters.AddWithValue("@login", login);
                long count = (long)checkCmd.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("Такой логин уже существует!");
                    conn.Close();
                    return;
                }
                string query = "INSERT INTO users (login, password, isBlocked, is_admin) VALUES (@login, @pass, @block, @admin)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@pass", password);
                cmd.Parameters.AddWithValue("@block", row["isBlocked"] == DBNull.Value ? 0 : row["isBlocked"]);
                cmd.Parameters.AddWithValue("@admin", row["is_admin"] == DBNull.Value ? 0 : row["is_admin"]);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Пользователь добавлен!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (usersGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите строку для изменения!");
                return;
            }
            DataRowView row = (DataRowView)usersGrid.SelectedItem;
            try
            {
                MySqlConnection conn = new MySqlConnection(connstr);
                conn.Open();
                string query = "UPDATE users SET login = @login, password = @pass, isBlocked = @block, is_admin = @admin WHERE id_users = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@login", row["login"]);
                cmd.Parameters.AddWithValue("@pass", row["password"]);
                cmd.Parameters.AddWithValue("@block", row["isBlocked"] == DBNull.Value ? 0 : row["isBlocked"]);
                cmd.Parameters.AddWithValue("@admin", row["is_admin"] == DBNull.Value ? 0 : row["is_admin"]);
                cmd.Parameters.AddWithValue("@id", row["id_users"]);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Данные обновлены!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (usersGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите строку для удаления!");
                return;
            }
            DataRowView row = (DataRowView)usersGrid.SelectedItem;
            try
            {
                MySqlConnection conn = new MySqlConnection(connstr);
                conn.Open();

                MySqlCommand cmd = new MySqlCommand("DELETE FROM users WHERE id_users = @id", conn);
                cmd.Parameters.AddWithValue("@id", row["id_users"]);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Пользователь удален!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}