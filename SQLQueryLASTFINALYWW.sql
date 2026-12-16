
    CREATE DATABASE PayrollDBSD;
    GO

    USE PayrollDBSD;
    GO

    -- 1. Роли пользователей
    CREATE TABLE Roles
    (
        RoleID INT IDENTITY(1,1) PRIMARY KEY,
        RoleName NVARCHAR(50) NOT NULL UNIQUE
    );

    INSERT INTO Roles (RoleName)
    VALUES
    (N'Бухгалтер'),
    (N'Главный бухгалтер');

    -- 2. Пользователи системы
    CREATE TABLE Users
    (
        UserID INT IDENTITY(1,1) PRIMARY KEY,
        Login NVARCHAR(50) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(255) NOT NULL,
        RoleID INT NOT NULL,

        FOREIGN KEY (RoleID)
            REFERENCES Roles(RoleID)
    );

    -- 3. Должности сотрудников
    CREATE TABLE Positions
    (
        PositionID INT IDENTITY(1,1) PRIMARY KEY,
        PositionName NVARCHAR(100) NOT NULL UNIQUE
    );

    INSERT INTO Positions (PositionName)
    VALUES
    (N'Рабочий'),
    (N'Инженер'),
    (N'Оператор'),
    (N'Менеджер'),
    (N'Бухгалтер');

    -- 4. Формы оплаты труда
    CREATE TABLE PaymentTypes
    (
        PaymentTypeID INT IDENTITY(1,1) PRIMARY KEY,
        PaymentTypeName NVARCHAR(50) NOT NULL UNIQUE
    );

    INSERT INTO PaymentTypes (PaymentTypeName)
    VALUES
    (N'Повременная'),
    (N'Сдельная'),
    (N'Комбинированная');

    -- 5. Сотрудники
    CREATE TABLE Employees
    (
        EmployeeID INT IDENTITY(1,1) PRIMARY KEY,
        LastName NVARCHAR(50) NOT NULL,
        FirstName NVARCHAR(50) NOT NULL,
        MiddleName NVARCHAR(50) NULL,
        PositionID INT NOT NULL,
        PaymentTypeID INT NOT NULL,

        HourlyRate DECIMAL(12,2) NOT NULL DEFAULT 0,
        PieceRate DECIMAL(12,2) NOT NULL DEFAULT 0,

        HireDate DATE NOT NULL DEFAULT GETDATE(),
        IsActive BIT NOT NULL DEFAULT 1,

        FOREIGN KEY (PositionID)
            REFERENCES Positions(PositionID),

        FOREIGN KEY (PaymentTypeID)
            REFERENCES PaymentTypes(PaymentTypeID),

        CHECK (HourlyRate >= 0),
        CHECK (PieceRate >= 0)
    );

    -- 6. Табель рабочего времени
    CREATE TABLE Timesheets
    (
        TimesheetID INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeID INT NOT NULL,
        WorkDate DATE NOT NULL,
        HoursWorked DECIMAL(5,2) NOT NULL DEFAULT 0,
        OvertimeHours DECIMAL(5,2) NOT NULL DEFAULT 0,
        Comment NVARCHAR(250) NULL,

        FOREIGN KEY (EmployeeID)
            REFERENCES Employees(EmployeeID),

        CHECK (HoursWorked >= 0 AND HoursWorked <= 24),
        CHECK (OvertimeHours >= 0 AND OvertimeHours <= 24),

        UNIQUE (EmployeeID, WorkDate)
    );

    -- 7. Выполненные работы
    CREATE TABLE WorkRecords
    (
        WorkRecordID INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeID INT NOT NULL,
        WorkDate DATE NOT NULL,
        WorkDescription NVARCHAR(200) NOT NULL,
        Quantity DECIMAL(12,2) NOT NULL,
        UnitPrice DECIMAL(12,2) NOT NULL,

        FOREIGN KEY (EmployeeID)
            REFERENCES Employees(EmployeeID),

        CHECK (Quantity > 0),
        CHECK (UnitPrice >= 0)
    );

    -- 8. Начисление заработной платы
    CREATE TABLE Payroll
    (
        PayrollID INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeID INT NOT NULL,

        PeriodStart DATE NOT NULL,
        PeriodEnd DATE NOT NULL,

        HoursWorked DECIMAL(10,2) NOT NULL DEFAULT 0,
        OvertimeHours DECIMAL(10,2) NOT NULL DEFAULT 0,
        WorkAmount DECIMAL(12,2) NOT NULL DEFAULT 0,

        TimeSalary DECIMAL(12,2) NOT NULL DEFAULT 0,
        PieceSalary DECIMAL(12,2) NOT NULL DEFAULT 0,
        Bonus DECIMAL(12,2) NOT NULL DEFAULT 0,
        TotalSalary DECIMAL(12,2) NOT NULL DEFAULT 0,

        CalculatedBy INT NOT NULL,
        ApprovedBy INT NULL,

        CalculationDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        ApprovalDate DATETIME2 NULL,

        Status NVARCHAR(30) NOT NULL DEFAULT N'Черновик',

        FOREIGN KEY (EmployeeID)
            REFERENCES Employees(EmployeeID),

        FOREIGN KEY (CalculatedBy)
            REFERENCES Users(UserID),

        FOREIGN KEY (ApprovedBy)
            REFERENCES Users(UserID),

        CHECK (PeriodStart <= PeriodEnd),
        CHECK (HoursWorked >= 0),
        CHECK (OvertimeHours >= 0),
        CHECK (WorkAmount >= 0),
        CHECK (TimeSalary >= 0),
        CHECK (PieceSalary >= 0),
        CHECK (Bonus >= 0),
        CHECK (TotalSalary >= 0),

        CHECK (Status IN
        (N'Черновик', N'На проверке', N'Утверждено', N'Отклонено'))
    );
    GO


    -- Тест Убрать для ХЕШААА 
    INSERT INTO Users (Login, PasswordHash, RoleID)
    VALUES
    (N'accountant', N'123', 1),
    (N'chief', N'123', 2);
    GO




    CREATE TABLE EmployeePlans
    (
        PlanID INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeID INT NOT NULL,
        PlanMonth DATE NOT NULL,
        PlannedHours DECIMAL(10,2) NOT NULL DEFAULT 0,
        PlannedQuantity DECIMAL(12,2) NOT NULL DEFAULT 0,
        PlannedAmount DECIMAL(12,2) NOT NULL DEFAULT 0,
        PremiumPercent DECIMAL(5,2) NOT NULL DEFAULT 10,

        FOREIGN KEY (EmployeeID)
            REFERENCES Employees(EmployeeID),

        CHECK (PlannedHours >= 0),
        CHECK (PlannedQuantity >= 0),
        CHECK (PlannedAmount >= 0),
        CHECK (PremiumPercent >= 0 AND PremiumPercent <= 100),

        UNIQUE (EmployeeID, PlanMonth)
    );
    GO

    CREATE TABLE Advances
    (
        AdvanceID INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeID INT NOT NULL,
        AdvanceDate DATE NOT NULL DEFAULT GETDATE(),
        PeriodStart DATE NOT NULL,
        PeriodEnd DATE NOT NULL,
        Amount DECIMAL(12,2) NOT NULL,
        Comment NVARCHAR(250) NULL,

        FOREIGN KEY (EmployeeID)
            REFERENCES Employees(EmployeeID),

        CHECK (Amount > 0),
        CHECK (PeriodStart <= PeriodEnd)
    );
    GO

    ALTER TABLE Payroll ADD
        PlannedHours DECIMAL(10,2) NOT NULL DEFAULT 0,
        PlanCompletionPercent DECIMAL(5,2) NOT NULL DEFAULT 0,
        PremiumPercent DECIMAL(5,2) NOT NULL DEFAULT 0,
        AdvanceAmount DECIMAL(12,2) NOT NULL DEFAULT 0,
        TaxAmount DECIMAL(12,2) NOT NULL DEFAULT 0,
        NetSalary DECIMAL(12,2) NOT NULL DEFAULT 0;
    GO




    -- 1. Справочник графиков работы
    CREATE TABLE WorkSchedules
    (
        ScheduleID INT IDENTITY(1,1) PRIMARY KEY,
        ScheduleName NVARCHAR(100) NOT NULL UNIQUE,
        HoursPerDay DECIMAL(5,2) NOT NULL DEFAULT 8,
        WorkMonday BIT NOT NULL DEFAULT 1,
        WorkTuesday BIT NOT NULL DEFAULT 1,
        WorkWednesday BIT NOT NULL DEFAULT 1,
        WorkThursday BIT NOT NULL DEFAULT 1,
        WorkFriday BIT NOT NULL DEFAULT 1,
        WorkSaturday BIT NOT NULL DEFAULT 0,
        WorkSunday BIT NOT NULL DEFAULT 0,
        IsActive BIT NOT NULL DEFAULT 1,

        CHECK (HoursPerDay >= 0 AND HoursPerDay <= 24)
    );
    GO

    INSERT INTO WorkSchedules (ScheduleName, HoursPerDay)
    VALUES (N'Пятидневка, 8 часов', 8);
    GO

    -- 2. Добавляем график сотруднику
    ALTER TABLE Employees
    ADD ScheduleID INT NULL;
    GO

    ALTER TABLE Employees
    ADD CONSTRAINT FK_Employees_WorkSchedules
    FOREIGN KEY (ScheduleID)
    REFERENCES WorkSchedules(ScheduleID);
    GO

    -- Назначаем стандартную пятидневку существующим сотрудникам
    UPDATE Employees
    SET ScheduleID = 1
    WHERE ScheduleID IS NULL;
    GO

    ALTER TABLE Employees
    ALTER COLUMN ScheduleID INT NOT NULL;
    GO

    -- 3. Производственный календарь
    CREATE TABLE ProductionCalendar
    (
        CalendarID INT IDENTITY(1,1) PRIMARY KEY,
        CalendarDate DATE NOT NULL UNIQUE,
        IsWorkingDay BIT NOT NULL,
        WorkHours DECIMAL(5,2) NOT NULL DEFAULT 0,
        CalendarComment NVARCHAR(200) NULL,

        CHECK (WorkHours >= 0 AND WorkHours <= 24)
    );
    GO




    -- Генерируем все даты 2026 года
    DECLARE @Date DATE = '20260101';

    WHILE @Date <= '20261231'
    BEGIN
        INSERT INTO ProductionCalendar
        (
            CalendarDate,
            IsWorkingDay,
            WorkHours,
            CalendarComment
        )
        VALUES
        (
            @Date,
            CASE
                WHEN DATEPART(WEEKDAY, @Date) IN (1, 7) THEN 0
                ELSE 1
            END,
            CASE
                WHEN DATEPART(WEEKDAY, @Date) IN (1, 7) THEN 0
                ELSE 8
            END,
            NULL
        );

        SET @Date = DATEADD(DAY, 1, @Date);
    END;
    GO

    -- Новогодние праздники: 1-8 января
    UPDATE ProductionCalendar
    SET IsWorkingDay = 0,
        WorkHours = 0,
        CalendarComment = N'Новогодние праздники'
    WHERE CalendarDate BETWEEN '20260101' AND '20260108';
    GO

    -- Перенесённый рабочий день с 3 января
    UPDATE ProductionCalendar
    SET IsWorkingDay = 1,
        WorkHours = 8,
        CalendarComment = N'Рабочий день в связи с переносом выходного'
    WHERE CalendarDate = '20260109';
    GO

    -- Праздничные дни
    UPDATE ProductionCalendar
    SET IsWorkingDay = 0,
        WorkHours = 0,
        CalendarComment = N'Праздничный день'
    WHERE CalendarDate IN
    (
        '20260223',
        '20260308',
        '20260501',
        '20260509',
        '20260612',
        '20261104'
    );
    GO

    -- Перенесённые выходные
    UPDATE ProductionCalendar
    SET IsWorkingDay = 0,
        WorkHours = 0,
        CalendarComment = N'Перенесённый выходной'
    WHERE CalendarDate IN
    (
        '20260309',
        '20260511',
        '20261231'
    );
    GO

    -- Сокращённые рабочие дни
    UPDATE ProductionCalendar
    SET WorkHours = 7,
        CalendarComment = N'Предпраздничный сокращённый день'
    WHERE CalendarDate IN
    (
        '20260430',
        '20260508',
        '20260611',
        '20261103'
    );
    GO



    ALTER TABLE Timesheets
    ADD IsConfirmed BIT NOT NULL
        CONSTRAINT DF_Timesheets_IsConfirmed DEFAULT 0;
    GO


    ALTER TABLE Positions
    ADD MonthlySalary DECIMAL(12,2) NOT NULL
        CONSTRAINT DF_Positions_MonthlySalary DEFAULT 0;
    GO


    UPDATE Positions
    SET MonthlySalary = CASE PositionName
        WHEN N'Рабочий' THEN 40000
        WHEN N'Инженер' THEN 60000
        WHEN N'Оператор' THEN 45000
        WHEN N'Менеджер' THEN 65000
        WHEN N'Бухгалтер' THEN 55000
        ELSE 0
    END;
    GO




    ALTER TABLE Payroll
    ADD PositionSalary DECIMAL(12,2) NOT NULL DEFAULT 0;
    GO


    USE PayrollDBSD;
GO

ALTER TABLE Positions ADD
    DefaultHourlyRate DECIMAL(12,2) NOT NULL
        CONSTRAINT DF_Positions_HourlyRate DEFAULT 0,

    DefaultPieceRate DECIMAL(12,2) NOT NULL
        CONSTRAINT DF_Positions_PieceRate DEFAULT 0,

    DefaultPlannedHours DECIMAL(10,2) NOT NULL
        CONSTRAINT DF_Positions_PlannedHours DEFAULT 160,

    DefaultPlannedQuantity DECIMAL(12,2) NOT NULL
        CONSTRAINT DF_Positions_PlannedQuantity DEFAULT 0,

    DefaultPremiumPercent DECIMAL(5,2) NOT NULL
        CONSTRAINT DF_Positions_PremiumPercent DEFAULT 10;
GO


UPDATE Positions
SET
    DefaultHourlyRate = CASE PositionName
        WHEN N'Рабочий' THEN 250
        WHEN N'Инженер' THEN 375
        WHEN N'Оператор' THEN 280
        WHEN N'Менеджер' THEN 400
        WHEN N'Бухгалтер' THEN 340
        ELSE 0
    END,

    DefaultPieceRate = CASE PositionName
        WHEN N'Рабочий' THEN 100
        WHEN N'Инженер' THEN 150
        WHEN N'Оператор' THEN 80
        ELSE 0
    END,

    DefaultPlannedHours = 160,

    DefaultPlannedQuantity = CASE PositionName
        WHEN N'Рабочий' THEN 400
        WHEN N'Инженер' THEN 100
        WHEN N'Оператор' THEN 600
        ELSE 0
    END,

    DefaultPremiumPercent = CASE PositionName
        WHEN N'Рабочий' THEN 10
        WHEN N'Инженер' THEN 15
        WHEN N'Оператор' THEN 10
        WHEN N'Менеджер' THEN 15
        WHEN N'Бухгалтер' THEN 10
        ELSE 10
    END;
GO


-- ДЛЯ ДОП РАБОТЫ СПРАВОЧНИКИ


USE PayrollDBSD;
GO

-- 1. Создаём справочник видов работ
IF OBJECT_ID('dbo.WorkTypes', 'U') IS NULL
BEGIN
    CREATE TABLE WorkTypes
    (
        WorkTypeID INT IDENTITY(1,1) PRIMARY KEY,
        WorkTypeName NVARCHAR(200) NOT NULL UNIQUE,
        Description NVARCHAR(500) NULL
    );
END;
GO

-- 2. Добавляем связь со справочником в WorkRecords
IF COL_LENGTH('dbo.WorkRecords', 'WorkTypeID') IS NULL
BEGIN
    ALTER TABLE WorkRecords
    ADD WorkTypeID INT NULL;
END;
GO

-- 3. Добавляем поле дополнительного комментария
IF COL_LENGTH('dbo.WorkRecords', 'Comment') IS NULL
BEGIN
    ALTER TABLE WorkRecords
    ADD Comment NVARCHAR(250) NULL;
END;
GO

-- 4. Переносим существующие описания работ в справочник
INSERT INTO WorkTypes (WorkTypeName)
SELECT DISTINCT LTRIM(RTRIM(w.WorkDescription))
FROM WorkRecords w
WHERE NULLIF(LTRIM(RTRIM(w.WorkDescription)), '') IS NOT NULL
  AND NOT EXISTS
  (
      SELECT 1
      FROM WorkTypes wt
      WHERE wt.WorkTypeName = LTRIM(RTRIM(w.WorkDescription))
  );
GO

-- 5. Связываем старые записи с новыми видами работ
UPDATE w
SET w.WorkTypeID = wt.WorkTypeID
FROM WorkRecords w
INNER JOIN WorkTypes wt
    ON wt.WorkTypeName = LTRIM(RTRIM(w.WorkDescription))
WHERE w.WorkTypeID IS NULL;
GO

-- 6. Добавляем внешний ключ
IF NOT EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_WorkRecords_WorkTypes'
)
BEGIN
    ALTER TABLE WorkRecords
    ADD CONSTRAINT FK_WorkRecords_WorkTypes
    FOREIGN KEY (WorkTypeID)
    REFERENCES WorkTypes(WorkTypeID);
END;
GO

-- 7. Проверяем результат
SELECT * FROM WorkTypes ORDER BY WorkTypeName;

SELECT
    WorkRecordID,
    WorkDescription,
    WorkTypeID,
    Comment
FROM WorkRecords;
GO
