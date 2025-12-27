using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsDatabaseApp
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            SettingWindows();
        }

        private void SettingWindows()
        {
            textBox1.Text = "Введите Логин";
            textBox2.Text = "Введите Пароль";
            textBox3.Text = "Повторить Пароль";
            textBox1.ForeColor = Color.Gray;
            textBox2.ForeColor = Color.Gray;
            textBox3.ForeColor = Color.Gray;
            button1.Text = "Подтвердить";

            checkBox1.Text = "";
            checkBox1.Checked = true;
            textBox2.UseSystemPasswordChar = false;
            textBox3.UseSystemPasswordChar = false;
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "Введите Логин")
            {
                textBox1.Text = "";
                textBox1.ForeColor = Color.Black;
            }

        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.ForeColor = Color.Gray;
                textBox1.Text = "Введите Логин";
            }
        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            if (textBox2.Text == "Введите Пароль")
            {
                textBox2.Text = "";
                textBox2.ForeColor = Color.Black;
            }

            if (checkBox1.Checked == true)
            {
                textBox2.UseSystemPasswordChar = true;
            }
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                textBox2.ForeColor = Color.Gray;
                textBox2.Text = "Введите Пароль";

                textBox2.UseSystemPasswordChar = false;

            }
        }

        private void textBox3_Enter(object sender, EventArgs e)
        {
            if (textBox3.Text == "Повторить Пароль")
            {
                textBox3.Text = "";
                textBox3.ForeColor = Color.Black;
            }

            if (checkBox1.Checked == true)
            {
                textBox3.UseSystemPasswordChar = true;
            }
        }

        private void textBox3_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                textBox3.ForeColor = Color.Gray;
                textBox3.Text = "Повторить Пароль";
                textBox2.UseSystemPasswordChar = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Введите Логин" ||
               textBox2.Text == "Введите Пароль" ||
               textBox3.Text == "Повторить Пароль")
            {
                MessageBox.Show("Не все поля заполнены верно");
            }
            else if (textBox2.Text != textBox3.Text)
            {
                MessageBox.Show("Пароли не совпадают");
            }
            else
            {
                SqlCommand cmd1 = new SqlCommand("SELECT * FROM [UserList] WHERE [Login] = @lg", DataBase.getConnection());
                cmd1.Parameters.Add("lg", SqlDbType.NVarChar).Value = textBox1.Text;

                SqlDataAdapter adapter = new SqlDataAdapter();
                DataTable dt = new DataTable();

                adapter.SelectCommand = cmd1;
                adapter.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Данный логин уже зарегестрирован");
                    textBox1.Text = "Введите Логин";
                    textBox1.ForeColor = Color.Gray;
                }
                else
                {
                    SqlCommand cmd2 = new SqlCommand("INSERT INTO [UserList] ([Login], [Password], [Access]) " +
                        "VALUES (@lg, @ps, @ac) ", DataBase.getConnection());
                    cmd2.Parameters.Add("lg", SqlDbType.NVarChar).Value = textBox1.Text;
                    cmd2.Parameters.Add("ps", SqlDbType.NVarChar).Value = textBox2.Text;
                    cmd2.Parameters.Add("ac", SqlDbType.NVarChar).Value = "Guest";

                    DataBase.OpenSQL();
                    cmd2.ExecuteNonQuery();
                    DataBase.closeSQL();

                    SqlCommand cmd3 = new SqlCommand("SELECT * FROM [UserList] WHERE [Login] = @lg", DataBase.getConnection());
                    cmd3.Parameters.Add("lg", SqlDbType.NVarChar).Value = textBox1.Text;

                    DataBase.OpenSQL();
                    SqlDataReader dr = cmd3.ExecuteReader();
                    dr.Read();
                    int idUser = Convert.ToInt32(dr[0]);
                    DataBase.closeSQL();

                    MessageBox.Show("Пользователь зарегестрирован");
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.ShowDialog();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                textBox2.UseSystemPasswordChar = true;
                textBox3.UseSystemPasswordChar = true;
            }
            else
            {
                textBox2.UseSystemPasswordChar = false;
                textBox3.UseSystemPasswordChar = false;
            }
        }
    }
}
