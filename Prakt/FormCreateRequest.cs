using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsDatabaseApp
{
    public partial class FormCreateRequest : Form
    {
        TextBox txtClient, txtPhone, txtModel, txtProblem;
        ComboBox cbType;
        Button btnSave;

        public FormCreateRequest()
        {
            InitUI();
            LoadTypes();
        }

        private void InitUI()
        {
            Text = "Создание заявки";
            Size = new Size(400, 360);

            Label l1 = new Label() { Text = "ФИО клиента", Location = new Point(10, 15) };
            txtClient = new TextBox() { Location = new Point(10, 35), Width = 350 };

            Label l2 = new Label() { Text = "Телефон", Location = new Point(10, 65) };
            txtPhone = new TextBox() { Location = new Point(10, 85), Width = 350 };

            Label l3 = new Label() { Text = "Тип оборудования", Location = new Point(10, 115) };
            cbType = new ComboBox() { Location = new Point(10, 140), Width = 350 }; 

            Label l4 = new Label() { Text = "Модель", Location = new Point(10, 170) };
            txtModel = new TextBox() { Location = new Point(10, 190), Width = 350 };

            Label l5 = new Label() { Text = "Описание проблемы", Location = new Point(10, 225) };
            txtProblem = new TextBox() { Location = new Point(10, 245), Width = 350, Height = 50, Multiline = true };

            btnSave = new Button() { Text = "Сохранить", Location = new Point(10, 305), Width = 100 };
            btnSave.Click += BtnSave_Click;

            Controls.AddRange(new Control[] { l1, txtClient, l2, txtPhone, l3, cbType, l4, txtModel, l5, txtProblem, btnSave });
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

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClient.Text) || string.IsNullOrWhiteSpace(txtPhone.Text) || cbType.SelectedIndex == -1)
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            SqlCommand cmd = new SqlCommand(@"
                INSERT INTO Requests
                (RequestNumber, EquipmentTypeId, EquipmentModel, ProblemDescription, ClientName, ClientPhone, StatusId, ResponsibleUserId)
                VALUES
                (@num, @type, @model, @problem, @client, @phone, 1, @user)",
                DataBase.getConnection());

            cmd.Parameters.AddWithValue("@num", Guid.NewGuid().ToString().Substring(0, 8));
            cmd.Parameters.AddWithValue("@type", cbType.SelectedValue);
            cmd.Parameters.AddWithValue("@model", txtModel.Text);
            cmd.Parameters.AddWithValue("@problem", txtProblem.Text);
            cmd.Parameters.AddWithValue("@client", txtClient.Text);
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@user", User.id);

            DataBase.OpenSQL();
            cmd.ExecuteNonQuery();
            DataBase.closeSQL();

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
