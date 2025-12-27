using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;

using System.Windows.Forms;

namespace WinFormsDatabaseApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SettingWindows();
        }

        private void SettingWindows()
        {
            textBox1.Text = "Введите Логин";
            textBox2.Text = "Введите Пароль";
            textBox1.ForeColor = Color.Gray;
            textBox2.ForeColor = Color.Gray;
            button1.Text = "Подтвердить";
            label1.Text = "Пропустить";
            label1.ForeColor = Color.Blue;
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
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                textBox2.ForeColor = Color.Gray;
                textBox2.Text = "Введите Пароль";
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM [UserList] WHERE [Login] = @lg AND [Password] = @ps",
                DataBase.getConnection());

            cmd.Parameters.Add("@lg", SqlDbType.NVarChar).Value = textBox1.Text;
            cmd.Parameters.Add("@ps", SqlDbType.NVarChar).Value = textBox2.Text;

            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable dt = new DataTable();

            adapter.SelectCommand = cmd;
            adapter.Fill(dt);

            DataBase.OpenSQL();
            SqlDataReader dr = cmd.ExecuteReader();
            dr.Read();
            User.id = Convert.ToInt32(dr[0]);
            DataBase.closeSQL();

            if (dt.Rows.Count > 0)
            {
                Form3 f3 = new Form3();
                f3.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Логин и пароль введены не верно");
                textBox1.Text = "Введите Логин";
                textBox2.Text = "Введите Пароль";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.ShowDialog();
        }
    }
}
