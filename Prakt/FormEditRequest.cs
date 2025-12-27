using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsDatabaseApp
{
    public class FormEditRequest : Form
    {
        private int requestId;
        TextBox txtClient, txtPhone, txtModel, txtProblem;
        ComboBox cbType, cbStatus, cbResponsible;
        Button btnSave, btnComments, btnParts;

        public FormEditRequest(int requestId)
        {
            this.requestId = requestId;
            InitUI();
            LoadTypes();
            LoadStatuses();
            LoadUsers();
            LoadRequestData();
        }

        private void InitUI()
        {
            Text = "Редактирование заявки";
            Size = new Size(400, 500);

            Label l1 = new Label() { Text = "ФИО клиента", Location = new Point(10, 15) };
            txtClient = new TextBox() { Location = new Point(10, 35), Width = 350 };

            Label l2 = new Label() { Text = "Телефон", Location = new Point(10, 65) };
            txtPhone = new TextBox() { Location = new Point(10, 85), Width = 350 };

            Label l3 = new Label() { Text = "Тип оборудования", Location = new Point(10, 120) };
            cbType = new ComboBox() { Location = new Point(10, 145), Width = 350 };

            Label l4 = new Label() { Text = "Модель", Location = new Point(10, 180) };
            txtModel = new TextBox() { Location = new Point(10, 205), Width = 350 };

            Label l5 = new Label() { Text = "Описание проблемы", Location = new Point(10, 235) };
            txtProblem = new TextBox() { Location = new Point(10, 270), Width = 350, Height = 50, Multiline = true };

            Label l6 = new Label() { Text = "Статус", Location = new Point(10, 330) };
            cbStatus = new ComboBox() { Location = new Point(10, 360), Width = 350 };

            Label l7 = new Label() { Text = "Ответственный", Location = new Point(10, 390) };
            cbResponsible = new ComboBox() { Location = new Point(10, 415), Width = 350 };

            btnSave = new Button() { Text = "Сохранить", Location = new Point(10, 440), Width = 100 };
            btnSave.Click += BtnSave_Click;

            // Кнопка комментариев
            btnComments = new Button() { Text = "Комментарии", Location = new Point(120, 440), Width = 100 };
            btnComments.Click += BtnComments_Click;

            // Кнопка комплектующих
            btnParts = new Button() { Text = "Комплектующие", Location = new Point(230, 440), Width = 120 };
            btnParts.Click += BtnParts_Click;

            Controls.AddRange(new Control[] { l1, txtClient, l2, txtPhone, l3, cbType, l4, txtModel,
                l5, txtProblem, l6, cbStatus, l7, cbResponsible, btnSave, btnComments, btnParts });
        }

        private void LoadTypes()
        {
            SqlCommand cmd = new SqlCommand("SELECT Id, TypeName FROM EquipmentTypes", DataBase.getConnection());
            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            cbType.DataSource = dt;
            cbType.DisplayMember = "TypeName";
            cbType.ValueMember = "Id";
        }
        private void LoadStatuses()
        {
            SqlCommand cmd = new SqlCommand("SELECT Id, StatusName FROM RequestStatus", DataBase.getConnection());
            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            cbStatus.DataSource = dt;
            cbStatus.DisplayMember = "StatusName";
            cbStatus.ValueMember = "Id";
        }
        private void LoadUsers()
        {
            SqlCommand cmd = new SqlCommand("SELECT Id, Login FROM UserList", DataBase.getConnection());
            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            cbResponsible.DataSource = dt;
            cbResponsible.DisplayMember = "Login";
            cbResponsible.ValueMember = "Id";
        }
        private void LoadRequestData()
        {
            SqlCommand cmd = new SqlCommand(@"
                SELECT ClientName, ClientPhone, EquipmentTypeId, EquipmentModel, ProblemDescription, StatusId, ResponsibleUserId
                FROM Requests
                WHERE Id=@id", DataBase.getConnection());
            cmd.Parameters.AddWithValue("@id", requestId);

            DataBase.OpenSQL();
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                txtClient.Text = reader["ClientName"].ToString();
                txtPhone.Text = reader["ClientPhone"].ToString();
                txtModel.Text = reader["EquipmentModel"].ToString();
                txtProblem.Text = reader["ProblemDescription"].ToString();
                cbType.SelectedValue = reader["EquipmentTypeId"];
                cbStatus.SelectedValue = reader["StatusId"];
                cbResponsible.SelectedValue = reader["ResponsibleUserId"];
            }
            reader.Close();
            DataBase.closeSQL();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClient.Text) || string.IsNullOrWhiteSpace(txtPhone.Text) || cbType.SelectedIndex == -1)
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            SqlCommand cmd = new SqlCommand(@"
                UPDATE Requests
                SET ClientName=@client, ClientPhone=@phone, EquipmentTypeId=@type,
                    EquipmentModel=@model, ProblemDescription=@problem,
                    StatusId=@status, ResponsibleUserId=@user
                WHERE Id=@id", DataBase.getConnection());

            cmd.Parameters.AddWithValue("@client", txtClient.Text);
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@type", cbType.SelectedValue);
            cmd.Parameters.AddWithValue("@model", txtModel.Text);
            cmd.Parameters.AddWithValue("@problem", txtProblem.Text);
            cmd.Parameters.AddWithValue("@status", cbStatus.SelectedValue);
            cmd.Parameters.AddWithValue("@user", cbResponsible.SelectedValue);
            cmd.Parameters.AddWithValue("@id", requestId);

            DataBase.OpenSQL();
            cmd.ExecuteNonQuery();
            DataBase.closeSQL();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnComments_Click(object sender, EventArgs e)
        {
            FormComments commentsForm = new FormComments(requestId);
            commentsForm.ShowDialog();
        }

        private void BtnParts_Click(object sender, EventArgs e)
        {
            FormParts partsForm = new FormParts(requestId);
            partsForm.ShowDialog();
        }
    }
}