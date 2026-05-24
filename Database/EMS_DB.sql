create database EMS_DB


create table Departments(
DepartmentId int primary key Identity(1,1),
DepartmentName VARCHAR(100) not null,
CreatedDate  datetime default getdate()
)

create table Roles
(
	RoleId int primary key identity(1,1),
	RoleName varchar(100) not null,
	CreatedDate  datetime default getdate()
)

CREATE TABLE Employees
(
    EmployeeId INT PRIMARY KEY IDENTITY(1,1),

    FirstName VARCHAR(100) NOT NULL,

    LastName VARCHAR(100) NULL,

    Email VARCHAR(150) UNIQUE NOT NULL,

    PhoneNumber VARCHAR(20) NULL,

    Salary DECIMAL(18,2) NOT NULL,

    Gender VARCHAR(10) NULL,

    DateOfBirth DATE NULL,

    JoiningDate DATETIME DEFAULT GETDATE(),

    DepartmentId INT,

    RoleId INT,

    IsActive BIT DEFAULT 1,

    CreatedDate DATETIME DEFAULT GETDATE(),

    UpdatedDate DATETIME NULL,

    FOREIGN KEY (DepartmentId)
    REFERENCES Departments(DepartmentId),

    FOREIGN KEY (RoleId)
    REFERENCES Roles(RoleId)
)

INSERT INTO Departments (DepartmentName)
VALUES
('HR'),
('IT'),
('Finance'),
('Admin')

INSERT INTO Roles (RoleName)
VALUES
('Manager'),
('Developer'),
('Tester'),
('HR Executive')

select * from Departments
select * from Roles

create procedure [dbo].[InsertingEmployee]
(
    @FirstName VARCHAR(100),
    @LastName VARCHAR(100),
    @Email VARCHAR(150),
    @PhoneNumber VARCHAR(20),
    @Salary DECIMAL(18,2),
    @Gender VARCHAR(10),
    @DateOfBirth DATE,
    @DepartmentId INT,
    @RoleId INT
)
As
Begin 
    Insert into Employees(FirstName,LastName,Email,PhoneNumber,Salary,Gender,DateOfBirth,JoiningDate,DepartmentId,RoleId,IsActive,CreatedDate) values
    (
        @FirstName,
        @LastName,
        @Email,
        @PhoneNumber,
        @Salary,
        @Gender,
        @DateOfBirth,
        GETDATE(),
        @DepartmentId,
        @RoleId,
        1,
        GETDATE()      
    )
END

sp_helptext '[dbo].[InsertingEmployee]'

select * from Employees

create procedure [dbo].[getEmployeeById]
(
    @EmployeeId int
) AS
Begin 
Select  EmployeeId,
        FirstName,
        LastName,
        Email,
        PhoneNumber,
        Salary,
        Gender,
        DateOfBirth,
        DepartmentId,
        RoleId
from Employees Where EmployeeId=@EmployeeId
END
