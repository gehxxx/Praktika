CREATE DATABASE RepairServiceDB;
GO

USE RepairServiceDB;
GO

CREATE TABLE Roles
(
    RoleID INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);

INSERT INTO Roles (RoleName)
VALUES
(N'Администратор'),
(N'Пользователь');

CREATE TABLE Users
(
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Login NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    RoleID INT NOT NULL,

    FOREIGN KEY (RoleID) REFERENCES Roles(RoleID)
);

INSERT INTO Users (Login, Password, FullName, RoleID)
VALUES
('admin', 'admin123', N'Главный администратор', 1),
('ivan', '12345', N'Иван Иванов', 2),
('alex', 'qwerty', N'Алексей Петров', 2),
('dmitry', '54321', N'Дмитрий Смирнов', 2);

CREATE TABLE Clients
(
    ClientID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100),

    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

INSERT INTO Clients (UserID, FullName, Phone, Email)
VALUES
(2, N'Иван Иванов', '+79991234567', 'ivan@mail.ru'),
(3, N'Алексей Петров', '+79997654321', 'alex@mail.ru'),
(4, N'Дмитрий Смирнов', '+79995554433', 'dmitry@mail.ru'),
(NULL, N'Сергей Кузнецов', '+79991112233', 'sergey@mail.ru'),
(NULL, N'Андрей Соколов', '+79998887766', 'andrey@mail.ru');

CREATE TABLE RepairTypes
(
    RepairTypeID INT IDENTITY(1,1) PRIMARY KEY,
    TypeName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255),
    Price DECIMAL(10,2) NOT NULL
);

INSERT INTO RepairTypes (TypeName, Description, Price)
VALUES
(N'Диагностика', N'Проверка устройства и выявление неисправностей', 500),
(N'Замена комплектующих', N'Замена неисправных деталей устройства', 1500),
(N'Ремонт электроники', N'Ремонт электронных компонентов', 2500),
(N'Программный ремонт', N'Установка и настройка программного обеспечения', 1000),
(N'Комплексный ремонт', N'Полное обслуживание и ремонт устройства', 4000);

CREATE TABLE Appointments
(
    AppointmentID INT IDENTITY(1,1) PRIMARY KEY,
    ClientID INT NOT NULL,
    RepairTypeID INT NOT NULL,
    UserID INT NOT NULL,
    AppointmentDate DATETIME NOT NULL,
    Description NVARCHAR(500),
    Status NVARCHAR(30) NOT NULL DEFAULT N'Новая',

    FOREIGN KEY (ClientID) REFERENCES Clients(ClientID),
    FOREIGN KEY (RepairTypeID) REFERENCES RepairTypes(RepairTypeID),
    FOREIGN KEY (UserID) REFERENCES Users(UserID),

    CHECK (Status IN
    (
        N'Новая',
        N'Подтверждена',
        N'В работе',
        N'Завершена',
        N'Отменена'
    ))
);

INSERT INTO Appointments
(ClientID, RepairTypeID, UserID, AppointmentDate, Description, Status)
VALUES
(1, 1, 2, '2027-01-10T10:00:00', N'Необходимо проверить устройство', N'Новая'),
(2, 2, 3, '2027-01-11T12:00:00', N'Требуется замена комплектующих', N'Подтверждена'),
(3, 3, 4, '2027-01-12T14:00:00', N'Устройство не включается', N'В работе'),
(4, 4, 1, '2027-01-13T11:00:00', N'Переустановка операционной системы', N'Завершена'),
(5, 5, 1, '2027-01-14T15:00:00', N'Требуется комплексный ремонт', N'Отменена');

SELECT * FROM Roles;
SELECT * FROM Users;
SELECT * FROM Clients;
SELECT * FROM RepairTypes;
SELECT * FROM Appointments;

