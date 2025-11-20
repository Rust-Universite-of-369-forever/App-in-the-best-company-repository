using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Экзамен_Учет_сотрудников.Data;
using Экзамен_Учет_сотрудников.Model;

namespace Экзамен_Учет_сотрудников.Repositories
{
    internal class EmployeeRepository
    {
        private string _providerName;

        public EmployeeRepository(string providerName = null)
        {
            _providerName = providerName;
        }

        public List<Employe> GetAllEmployees(string sortBy = "LastName")
        {
            var employees = new List<Employe>();

            using (var connection = ConnectionFactory.CreateConnection(_providerName))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    var allowedSortColumns = new[] { "EmployeeID", "FirstName", "LastName", "Position", "Department", "Salary", "HireDate", "Email" };
                    var safeSortBy = allowedSortColumns.Contains(sortBy) ? sortBy : "LastName";

                    command.CommandText = $"SELECT * FROM Employees ORDER BY {safeSortBy}";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            employees.Add(new Employe
                            {
                                EmployeeID = GetInt32(reader, "EmployeeID"),
                                FirstName = GetString(reader, "FirstName"),
                                LastName = GetString(reader, "LastName"),
                                Position = GetString(reader, "Position"),
                                Department = GetString(reader, "Department"),
                                Salary = GetDecimal(reader, "Salary"),
                                HireDate = GetDateTime(reader, "HireDate"),
                                Email = GetString(reader, "Email")
                            });
                        }
                    }
                }
            }

            return employees;
        }

        public void AddEmployee(Employe employee)
        {
            using (var connection = ConnectionFactory.CreateConnection(_providerName))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"INSERT INTO Employees 
                                          (FirstName, LastName, Position, Department, Salary, HireDate, Email) 
                                          VALUES (@FirstName, @LastName, @Position, @Department, @Salary, @HireDate, @Email)";

                    AddParameter(command, "@FirstName", employee.FirstName);
                    AddParameter(command, "@LastName", employee.LastName);
                    AddParameter(command, "@Position", employee.Position);
                    AddParameter(command, "@Department", employee.Department);
                    AddParameter(command, "@Salary", employee.Salary);
                    AddParameter(command, "@HireDate", employee.HireDate);
                    AddParameter(command, "@Email", employee.Email);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateEmployee(Employe employee)
        {
            using (var connection = ConnectionFactory.CreateConnection(_providerName))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"UPDATE Employees SET 
                                          FirstName = @FirstName, 
                                          LastName = @LastName, 
                                          Position = @Position, 
                                          Department = @Department, 
                                          Salary = @Salary, 
                                          HireDate = @HireDate, 
                                          Email = @Email 
                                          WHERE EmployeeID = @EmployeeID";

                    AddParameter(command, "@EmployeeID", employee.EmployeeID);
                    AddParameter(command, "@FirstName", employee.FirstName);
                    AddParameter(command, "@LastName", employee.LastName);
                    AddParameter(command, "@Position", employee.Position);
                    AddParameter(command, "@Department", employee.Department);
                    AddParameter(command, "@Salary", employee.Salary);
                    AddParameter(command, "@HireDate", employee.HireDate);
                    AddParameter(command, "@Email", employee.Email);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteEmployee(int employeeId)
        {
            using (var connection = ConnectionFactory.CreateConnection(_providerName))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "DELETE FROM Employees WHERE EmployeeID = @EmployeeID";
                    AddParameter(command, "@EmployeeID", employeeId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void BackupToCsv(string filePath)
        {
            var employees = GetAllEmployees();

            using (var writer = new System.IO.StreamWriter(filePath))
            {
                writer.WriteLine("EmployeeID;FirstName;LastName;Position;Department;Salary;HireDate;Email");

                foreach (var employee in employees) // данные
                {
                    writer.WriteLine($"{employee.EmployeeID};{employee.FirstName};{employee.LastName};{employee.Position};{employee.Department};{employee.Salary};{employee.HireDate:yyyy-MM-dd};{employee.Email}");
                }
            }
        }
        public List<Employe> SearchEmployeesByName(string searchText)
        {
            var employees = new List<Employe>();

            using (var connection = ConnectionFactory.CreateConnection())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT * FROM Employees WHERE FirstName LIKE @SearchText OR LastName LIKE @SearchText";

                    var parameter = command.CreateParameter();
                    parameter.ParameterName = "@SearchText";
                    parameter.Value = $"%{searchText}%";
                    command.Parameters.Add(parameter);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            employees.Add(new Employe
                            {
                                EmployeeID = GetInt32(reader, "EmployeeID"),
                                FirstName = GetString(reader, "FirstName"),
                                LastName = GetString(reader, "LastName"),
                                Position = GetString(reader, "Position"),
                                Department = GetString(reader, "Department"),
                                Salary = GetDecimal(reader, "Salary"),
                                HireDate = GetDateTime(reader, "HireDate"),
                                Email = GetString(reader, "Email")
                            });
                        }
                    }
                }
            }

            return employees;
        }

        private int GetInt32(IDataReader reader, string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? 0 : reader.GetInt32(ordinal);
        }

        private string GetString(IDataReader reader, string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
        }

        private decimal GetDecimal(IDataReader reader, string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? 0 : reader.GetDecimal(ordinal);
        }

        private DateTime GetDateTime(IDataReader reader, string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? DateTime.MinValue : reader.GetDateTime(ordinal);
        }

        private void AddParameter(IDbCommand command, string parameterName, object value)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = parameterName;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }
    }
}

