using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsDatabaseApp
{
    public class FormComments : Form
    {
        int requestId;
        DataGridView dgv;
        TextBox txtComment;
        Button btnAdd;

        public FormComments(int requestId)
        {
            this.requestId = requestId;
            InitUI();
            LoadComments();
        }

        private void InitUI()
        {
            Text = "Комментарии";
            Size = new Size(400, 400);

            dgv = new DataGridView() { Location = new Point(10, 10), Width = 360, Height = 250, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            txtComment = new TextBox() { Location = new Point(10, 270), Width = 260, Height = 50, Multiline = true };
            btnAdd = new Button() { Text = "Добавить", Location = new Point(280, 270), Width = 90 };
            btnAdd.Click += BtnAdd_Click;

            Controls.AddRange(new Control[] { dgv, txtComment, btnAdd });
        }

        private void LoadComments()
        {
            SqlCommand cmd = new SqlCommand(@"
                SELECT c.Id, u.Login AS [Пользователь], c.CommentText AS [Комментарий], c.CommentDate AS [Дата]
                FROM RequestComments c
                JOIN UserList u ON c.UserId = u.Id
                WHERE c.RequestId=@rid
                ORDER BY c.CommentDate", DataBase.getConnection());
            cmd.Parameters.AddWithValue("@rid", requestId);

            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            dgv.DataSource = dt;
            if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].Visible = false;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtComment.Text))
            {
                MessageBox.Show("Введите текст комментария");
                return;
            }

            SqlCommand cmd = new SqlCommand(@"
                INSERT INTO RequestComments (RequestId, UserId, CommentText)
                VALUES (@rid, @uid, @text)", DataBase.getConnection());
            cmd.Parameters.AddWithValue("@rid", requestId);
            cmd.Parameters.AddWithValue("@uid", User.id);
            cmd.Parameters.AddWithValue("@text", txtComment.Text);

            DataBase.OpenSQL();
            cmd.ExecuteNonQuery();
            DataBase.closeSQL();

            txtComment.Clear();
            LoadComments();
        }
    }
}
