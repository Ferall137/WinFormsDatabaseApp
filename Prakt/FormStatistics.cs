using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsDatabaseApp
{
    public class FormStatistics : Form
    {
        Label lblCompleted;
        Label lblAvgTime;
        DataGridView dgvTypes;

        public FormStatistics()
        {
            InitUI();
            LoadStatistics();
        }

        private void InitUI()
        {
            Text = "Статистика работы";
            Size = new Size(500, 400);

            lblCompleted = new Label { Location = new Point(10, 15), AutoSize = true };
            lblAvgTime = new Label { Location = new Point(10, 40), AutoSize = true };

            dgvTypes = new DataGridView()
            {
                Location = new Point(10, 80),
                Size = new Size(460, 260),
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            Controls.Add(lblCompleted);
            Controls.Add(lblAvgTime);
            Controls.Add(dgvTypes);
        }

        private void LoadStatistics()
        {
            LoadCompletedCount();
            LoadAverageTime();
            LoadTypesStatistic();
        }  

        private void LoadCompletedCount()
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Requests WHERE StatusId = 3",
                DataBase.getConnection());

            DataBase.OpenSQL();
            int count = (int)cmd.ExecuteScalar();
            DataBase.closeSQL();

            lblCompleted.Text = $"Завершённых заявок: {count}";
        }

        private void LoadAverageTime()
        {
            SqlCommand cmd = new SqlCommand(@"
                SELECT AVG(DATEDIFF(day, CreateDate, CloseDate))
                FROM Requests
                WHERE StatusId = 3 AND CloseDate IS NOT NULL",
                DataBase.getConnection());

            DataBase.OpenSQL();
            object result = cmd.ExecuteScalar();
            DataBase.closeSQL();

            if (result != DBNull.Value)
                lblAvgTime.Text = $"Среднее время выполнения: {Convert.ToInt32(result)} дней";
            else
                lblAvgTime.Text = "Среднее время выполнения: нет данных";
        }

        private void LoadTypesStatistic()
        {
            SqlCommand cmd = new SqlCommand(@"
                SELECT et.TypeName AS 'Тип оборудования',
                       COUNT(*) AS 'Количество заявок'
                FROM Requests r
                JOIN EquipmentTypes et ON r.EquipmentTypeId = et.Id
                GROUP BY et.TypeName",
                DataBase.getConnection());

            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);

            dgvTypes.DataSource = dt;
        }
    }
}
