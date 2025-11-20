-- Подключитесь к (localdb)\MSSQLLocalDB

-- Создайте базу, если не существует
IF NOT EXISTS(SELECT * FROM sys.databases WHERE name = 'CompanyDB')
BEGIN
    CREATE DATABASE CompanyDB;
END
GO

USE CompanyDB;
GO

-- Создайте таблицу
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Employees' and xtype='U')
BEGIN
    CREATE TABLE Employees (
        EmployeeID INT IDENTITY(1,1) PRIMARY KEY,
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL,
        Position NVARCHAR(50) NOT NULL,
        Department NVARCHAR(50),
        Salary DECIMAL(10,2) NOT NULL,
        HireDate DATE NOT NULL,
        Email NVARCHAR(100)
    );
    
    -- Добавьте тестовые данные
    INSERT INTO Employees (FirstName, LastName, Position, Department, Salary, HireDate, Email) VALUES
    ('Иван', 'Петров', 'Разработчик', 'IT', 150000, '2022-01-15', 'i.petrov@company.com'),
    ('Мария', 'Сидорова', 'Менеджер проектов', 'IT', 130000, '2021-03-20', 'm.sidorova@company.com'),
    ('Алексей', 'Козлов', 'Аналитик', 'Бизнес-анализ', 120000, '2023-06-10', 'a.kozlov@company.com'),
    ('Ольга', 'Николаева', 'Дизайнер', 'UX/UI', 110000, '2022-11-05', 'o.nikolaeva@company.com'),
    ('Дмитрий', 'Васильев', 'Тестировщик', 'QA', 90000, '2023-02-28', 'd.vasilev@company.com');
END
GO