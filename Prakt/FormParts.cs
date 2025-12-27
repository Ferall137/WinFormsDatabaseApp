using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsDatabaseApp
{
    public class FormParts : Form
    {
        int requestId;
        DataGridView dgv;
        ComboBox cbParts;
        NumericUpDown numQuantity;
        Button btnAdd;

        public FormParts(int requestId)
        {
            this.requestId = requestId;
            InitUI();
            LoadPartsList();
            LoadRequestParts();
        }

        private void InitUI()
        {
            Text = "Комплектующие";
            Size = new Size(400, 400);

            dgv = new DataGridView() { Location = new Point(10, 10), Width = 360, Height = 250, 
            ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            cbParts = new ComboBox() { Location = new Point(10, 270), Width = 200 };
            numQuantity = new NumericUpDown() { Location = new Point(220, 270), Width = 60, Minimum = 1, Maximum = 100 };
            btnAdd = new Button() { Text = "Добавить", Location = new Point(290, 270), Width = 80 };
            btnAdd.Click += BtnAdd_Click;

            Controls.AddRange(new Control[] { dgv, cbParts, numQuantity, btnAdd });
        }

        private void LoadPartsList()
        {
            SqlCommand cmd = new SqlCommand("SELECT Id, PartName FROM Parts", DataBase.getConnection());
            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            cbParts.DataSource = dt;
            cbParts.DisplayMember = "PartName";
            cbParts.ValueMember = "Id";
        }

        private void LoadRequestParts()
        {
            SqlCommand cmd = new SqlCommand(@"
                SELECT p.PartName AS [Комплектующее], rp.Quantity AS [Количество], rp.OrderDate AS [Дата заказа]
                FROM RequestParts rp
                JOIN Parts p ON rp.PartId = p.Id
                WHERE rp.RequestId=@rid", DataBase.getConnection());
            cmd.Parameters.AddWithValue("@rid", requestId);

            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            dgv.DataSource = dt;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (cbParts.SelectedIndex == -1) return;

            SqlCommand cmd = new SqlCommand(@"
                INSERT INTO RequestParts (RequestId, PartId, Quantity)
                VALUES (@rid, @pid, @qty)", DataBase.getConnection());
            cmd.Parameters.AddWithValue("@rid", requestId);
            cmd.Parameters.AddWithValue("@pid", cbParts.SelectedValue);
            cmd.Parameters.AddWithValue("@qty", numQuantity.Value);

            DataBase.OpenSQL();
            cmd.ExecuteNonQuery();
            DataBase.closeSQL();

            LoadRequestParts();
        }
    }
}
