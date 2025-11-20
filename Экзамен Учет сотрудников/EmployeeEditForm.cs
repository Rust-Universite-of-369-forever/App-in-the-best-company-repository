using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Экзамен_Учет_сотрудников.Model;

namespace Экзамен_Учет_сотрудников
{
    public partial class EmployeeEditForm : Form
    {
        public Employe Employe { get; set; }
        public EmployeeEditForm()
        {
            InitializeComponent();
            this.Employe = new Employe
            {
                HireDate = DateTime.Now,
            };
            InitializeDataBindings();
        }
        public EmployeeEditForm(Employe employee)
        {
            InitializeComponent();
            this.Employe = employee;
            InitializeDataBindings();
        }
        private void InitializeDataBindings()
        {
            FirstNameTextBox.DataBindings.Add("Text", Employe, "FirstName", false, DataSourceUpdateMode.OnPropertyChanged);
            LastNameTextBox.DataBindings.Add("Text", Employe, "LastName", false, DataSourceUpdateMode.OnPropertyChanged);
            PositionTextBox.DataBindings.Add("Text", Employe, "Position", false, DataSourceUpdateMode.OnPropertyChanged);
            DepartmentTextBox.DataBindings.Add("Text", Employe, "Department", false, DataSourceUpdateMode.OnPropertyChanged);
            SalaryTextBox.DataBindings.Add("Text", Employe, "Salary", true, DataSourceUpdateMode.OnPropertyChanged, "0");
            HireDatePicker.DataBindings.Add("Value", Employe, "HireDate", false, DataSourceUpdateMode.OnPropertyChanged);
            EmailTextBox.DataBindings.Add("Text", Employe, "Email", false, DataSourceUpdateMode.OnPropertyChanged);
        }
        private void EmployeeEditForm_Load(object sender, EventArgs e)
        {

        }

        private void FirstNameTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
            {
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(Employe.FirstName))
            {
                MessageBox.Show("Поле 'Имя' обязательно для заполнения", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                FirstNameTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(Employe.LastName))
            {
                MessageBox.Show("Поле 'Фамилия' обязательно для заполнения", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                LastNameTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(Employe.Position))
            {
                MessageBox.Show("Поле 'Должность' обязательно для заполнения", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                PositionTextBox.Focus();
                return false;
            }

     
            if (Employe.Salary <= 0)
            {
                MessageBox.Show("Зарплата должна быть положительным числом", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                SalaryTextBox.Focus();
                return false;
            }

            if (Employe.HireDate > DateTime.Today)
            {
                MessageBox.Show("Дата приема не может быть в будущем", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                HireDatePicker.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(Employe.Email) && !IsValidEmail(Employe.Email))
            {
                MessageBox.Show("Укажите корректный email адрес", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                EmailTextBox.Focus();
                return false;
            }

            return true;
        }
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
