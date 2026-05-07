select * from sys.databases;

CREATE DATABASE DEMO_DB;

USE DEMO_DB;

CREATE TABLE Students(
		ID int IDENTITY(1,1) PRIMARY KEY,
		Name VARCHAR(20),
		Age int);

INSERT INTO Students(Name, Age) VALUES 
		('VISHAL',220),
		('NANDESH', 20),
		('SHARAN', 10),
		('ANIRUDH', 2)

UPDATE Students SET name = 'Mahla' where id =  1;
DELETE FROM Students WHERE ID = ID

CREATE TABLE Employees (
	Id int IDENTITY(1,1),
	Name VARCHAR(20),
	Salary decimal(10,2))
drop table employees;

INSERT INTO Employees (Name, Salary) VALUES 
('vishal', 20000.23), 
('prattush', 30000), 
('nandeesh', 40000), 
('vipin', 400000)

SELECT SUM(Salary) FROM Employees;
select max(Salary) from employees;
select getdate();



SELECT DATENAME(YEAR, Cast(getdate() as VARCHAR));

SELECT FORMAT(GETDATE(), 'dd MMM yyyy');

CREATE TABLE StudentT2
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(100),
    CourseName VARCHAR(100)
);

INSERT INTO StudentT2 (Name, CourseName) VALUES
('Amit', 'Java'),
('Sneha', 'Java'),
('Karan', 'Python'),
('Meena', 'Python'),
('Rahul', 'C#'),
('Pooja', 'C#'),
('Arjun', 'SQL'),
('Neha', 'SQL');
drop table StudentT2
SELECT * FROM Employees

SELECT COUNT(*), CourseName FROM StudentT2 where CourseName = 'Java' group by CourseName;


CREATE DATABASE Players;
use Players;
 
 SELECT * FROM SYS.TABLES;

 CREATE TABLE tblUsers (
	UserName varchar(20) NOT NULL UNIQUE,
	Password varchar(20) NOT NULL
	);

	INSERT INTO tblUsers (UserName, Password) VALUES
('vishal01', 'pass123'),
('rohit02', 'rohit@123'),
('ankit03', 'ankit@456'),
('priya04', 'priya@789'),
('sneha05', 'sneha@111'),
('karan06', 'karan@222'),
('meena07', 'meena@333'),
('rahul08', 'rahul@444'),
('pooja09', 'pooja@555'),
('arjun10', 'arjun@666');