using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsDatabaseApp
{
    public partial class Form3 : Form
    {
        DataGridView dgv;
        Button btnAdd;
        Button btnEdit;
        Button btnStats;

        public Form3()
        {
            InitializeComponent();
            SettingsWindows();
            LoadRequests();
        }

        private void SettingsWindows()
        {
            LoadUserFromBD();

            toolStripTextBox1.ReadOnly = true;
            toolStripTextBox1.Text = $"Пользователь: {User.Name} {User.Surname} ({User.Login})";

            dgv = new DataGridView();
            dgv.Dock = DockStyle.Fill;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Panel panelTop = new Panel();
            panelTop.Dock = DockStyle.Top;
            panelTop.Height = 40;

            btnAdd = new Button { Text = "Создать заявку", Location = new Point(10, 8) };
            btnEdit = new Button { Text = "Редактировать", Location = new Point(130, 8) };
            btnStats = new Button { Text = "Статистика", Location = new Point(260, 8) };

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnStats.Click += BtnStats_Click;

            panelTop.Controls.Add(btnAdd);
            panelTop.Controls.Add(btnEdit);
            panelTop.Controls.Add(btnStats);

            Controls.Add(dgv);
            Controls.Add(panelTop);

            if (User.Access != "admin" && User.Access != "manager")
            {
                btnEdit.Enabled = false;
                btnStats.Enabled = false;
            }
        }

        private void LoadRequests()
        {
            SqlCommand cmd = new SqlCommand(@"
                SELECT 
                    r.Id,
                    r.RequestNumber AS [№],
                    r.CreateDate AS [Дата],
                    et.TypeName AS [Тип оборудования],
                    r.EquipmentModel AS [Модель],
                    r.ClientName AS [Клиент],
                    r.ClientPhone AS [Телефон],
                    rs.StatusName AS [Статус],
                    u.Login AS [Ответственный]
                FROM Requests r
                JOIN EquipmentTypes et ON r.EquipmentTypeId = et.Id
                JOIN RequestStatus rs ON r.StatusId = rs.Id
                LEFT JOIN UserList u ON r.ResponsibleUserId = u.Id
            ", DataBase.getConnection());

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            dgv.DataSource = dt;
            dgv.Columns["Id"].Visible = false;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            FormCreateRequest f = new FormCreateRequest();
            f.ShowDialog();
            LoadRequests();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заявку");
                return;
            }

            int requestId = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
            FormEditRequest editForm = new FormEditRequest(requestId);

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadRequests();
            }
        }

        private void BtnStats_Click(object sender, EventArgs e)
        {
            FormStatistics statsForm = new FormStatistics();
            statsForm.ShowDialog();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            // Смена пользователя
            User.id = 0;
            User.Login = "";
            User.Access = "";
            User.Name = "";
            User.Surname = "";

            Form1 f1 = new Form1();
            f1.ShowDialog();
            Close();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoadUserFromBD()
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM [UserList] WHERE [Id] = @id",
                DataBase.getConnection());

            cmd.Parameters.AddWithValue("@id", User.id);

            DataBase.OpenSQL();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                User.Login = reader["Login"].ToString();
                User.Name = reader["Name"].ToString();
                User.Surname = reader["Surname"].ToString();
                User.Access = reader["Access"].ToString();
            }

            reader.Close();
            DataBase.closeSQL();
        }
    }
}
