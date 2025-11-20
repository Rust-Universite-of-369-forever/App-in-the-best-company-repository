using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Common;
using System.Configuration;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Threading.Tasks;
using Экзамен_Учет_сотрудников.Data;
using Экзамен_Учет_сотрудников.Model;
using Экзамен_Учет_сотрудников.Repositories;
<<<<<<< HEAD
using System.Diagnostics;
=======
>>>>>>> b1e5904b3872746e4a9cd2ae01de0bc8bb22c831
namespace Экзамен_Учет_сотрудников
{
    public partial class Form1 : Form
    {
        private EmployeeRepository _repository;
        public Form1()
        {
            InitializeComponent();
            _repository = new EmployeeRepository();
            LoadData();
        }
<<<<<<< HEAD

=======
        
>>>>>>> b1e5904b3872746e4a9cd2ae01de0bc8bb22c831
        private void LoadData(string sortBy = "LastName")
        {
            try
            {
                var employees = _repository.GetAllEmployees(sortBy);
                EmployeesDataGrid.DataSource = employees;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            SortComboBox.Items.Add("По фамилии");
            SortComboBox.Items.Add("По имени");
            SortComboBox.Items.Add("По должности");
            SortComboBox.Items.Add("По отделу");
            SortComboBox.Items.Add("По зарплате");
            SortComboBox.Items.Add("По дате приема");
            SortComboBox.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var dialog = new EmployeeEditForm();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _repository.AddEmployee(dialog.Employe);
                    LoadData();
                    MessageBox.Show("Сотрудник успешно добавлен", "Успех",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка добавления сотрудника: {ex.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BackupButton_Click(object sender, EventArgs e)
        {
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "CSV files (*.csv)|*.csv";
                saveDialog.FileName = $"employees_backup_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _repository.BackupToCsv(saveDialog.FileName);
                        MessageBox.Show($"Резервная копия успешно создана: {saveDialog.FileName}",
                                      "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка создания резервной копии: {ex.Message}",
                                      "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
<<<<<<< HEAD

=======
    
>>>>>>> b1e5904b3872746e4a9cd2ae01de0bc8bb22c831
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sortBy = "LastName";

            switch (SortComboBox.SelectedIndex)
            {
                case 0: sortBy = "LastName"; break;
                case 1: sortBy = "FirstName"; break;
                case 2: sortBy = "Position"; break;
                case 3: sortBy = "Department"; break;
                case 4: sortBy = "Salary"; break;
                case 5: sortBy = "HireDate"; break;
            }

            LoadData(sortBy);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void EditButton_Click_1(object sender, EventArgs e)
        {
            if (EmployeesDataGrid.SelectedRows.Count > 0)
            {
                var employee = EmployeesDataGrid.SelectedRows[0].DataBoundItem
                    as Employe;
                if (employee != null)
                {
                    var dialog = new EmployeeEditForm(employee);
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            _repository.UpdateEmployee(dialog.Employe);
                            LoadData();
                            MessageBox.Show("Данные сотрудника обновлены", "Успех",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка обновления сотрудника: {ex.Message}", "Ошибка",
                                          MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для редактирования", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DeleteButton_Click_1(object sender, EventArgs e)
        {
            if (EmployeesDataGrid.SelectedRows.Count > 0)
            {
                var employee = EmployeesDataGrid.SelectedRows[0].DataBoundItem as Employe;
                if (employee != null)
                {
                    var result = MessageBox.Show(
                        $"Вы уверены, что хотите удалить сотрудника {employee.FirstName} {employee.LastName}?",
                        "Подтверждение удаления",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            _repository.DeleteEmployee(employee.EmployeeID);
                            LoadData();
                            MessageBox.Show("Сотрудник успешно удален", "Успех",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка удаления сотрудника: {ex.Message}", "Ошибка",
                                          MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void RefreshButton_Click_1(object sender, EventArgs e)
        {
            LoadData();
        }

        private void BackupButton_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "CSV files (*.csv)|*.csv";
                    saveDialog.FileName = $"employees_backup_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                    saveDialog.DefaultExt = "csv";
                    saveDialog.AddExtension = true;

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        _repository.BackupToCsv(saveDialog.FileName);

                        MessageBox.Show($"Резервная копия успешно создана!\nФайл: {saveDialog.FileName}",
                                      "Успех",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании резервной копии: {ex.Message}",
                              "Ошибка",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }
        private void SearchEmployees()
        {
            try
            {
                string searchText = SearchTextBox.Text.Trim();

                if (string.IsNullOrEmpty(searchText))
                {
                    LoadData();
                }
                else
                {
                    var employees = _repository.SearchEmployeesByName(searchText);
                    EmployeesDataGrid.DataSource = employees;

                    if (employees.Count == 0)
                    {
                        MessageBox.Show($"Сотрудники по запросу '{searchText}' не найдены",
                                      "Результаты поиска",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            SearchEmployees();
        }
<<<<<<< HEAD

        public void OpenWord()
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "winword",
                    UseShellExecute = true,
                    Verb = "open"
                });
            }
            catch (Win32Exception)
            {
                MessageBox.Show("Microsoft Word не установлен на этом компьютере");
            }
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            OpenWord();
        }
    }

=======
    }
>>>>>>> b1e5904b3872746e4a9cd2ae01de0bc8bb22c831
}

