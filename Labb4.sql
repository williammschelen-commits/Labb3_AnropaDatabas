USE master;
GO

DROP DATABASE IF EXISTS SchoolDB;
GO

CREATE DATABASE SchoolDB;
GO

USE SchoolDB;
GO

ALTER DATABASE SchoolDB
COLLATE Finnish_Swedish_100_CI_AS;

CREATE TABLE JobTitle (
JobTitleId INT Identity(1, 1) PRIMARY KEY,
JobTitleName NVARCHAR(100) NOT NULL
);

CREATE TABLE Courses (
CourseId INT Identity(1, 1) PRIMARY KEY,
CourseName NVARCHAR(100) NOT NULL,
IsActive BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE Departments (
DepartmentId INT Identity(1, 1) PRIMARY KEY,
DepartmentName NVARCHAR(100) NOT NULL
);

CREATE TABLE Employee (
EmployeeId INT Identity(1, 1) PRIMARY KEY,
FirstName NVARCHAR(100) NOT NULL,
LastName NVARCHAR(100) NOT NULL,
PersonalNumber VARCHAR(12) NOT NULL,
Email NVARCHAR(100) NOT NULL,
JobTitleId INT NOT NULL,
DepartmentId INT NOT NULL,
HireDate DATE NOT NULL,
MonthlySalary DECIMAL(10, 2) NOT NULL,

CONSTRAINT FK_Employee_JobTitle
FOREIGN KEY (JobTitleId)
REFERENCES JobTitle(JobTitleId),

CONSTRAINT FK_Employee_Departments
FOREIGN KEY (DepartmentId)
REFERENCES Departments(DepartmentId),

CONSTRAINT CK_Employee_MonthlySalary
CHECK (MonthlySalary >= 0)
);
GO

CREATE TABLE Classes (
ClassId INT Identity(1, 1) PRIMARY KEY,
ClassName NVARCHAR(100) NOT NULL,
MentorId INT NOT NULL,

CONSTRAINT FK_Classes_Employee
FOREIGN KEY (MentorId)
REFERENCES Employee(EmployeeId)
);
GO

CREATE TABLE Student (
StudentId INT Identity(1, 1) PRIMARY KEY,
FirstName NVARCHAR(100) NOT NULL,
LastName NVARCHAR(100) NOT NULL,
PersonalNumber VARCHAR(12) NOT NULL,
Email nvarchar(100) NOT NULL,
ClassId INT NOT NULL,

CONSTRAINT FK_Student_Classes
FOREIGN KEY (ClassId)
REFERENCES Classes(ClassId)
);
GO

CREATE TABLE StudentCourses (
StudentCourseId INT Identity(1, 1) PRIMARY KEY,
StudentId INT NOT NULL,
CourseId INT NOT NULL,
IsOngoing BIT NOT NULL DEFAULT 1,

CONSTRAINT UQ_StudentCourses
UNIQUE (StudentId, CourseId),

CONSTRAINT FK_StudentCourses_Student
FOREIGN KEY (StudentId)
REFERENCES Student(StudentId),

CONSTRAINT FK_StudentCourses_Courses
FOREIGN KEY (CourseId)
REFERENCES Courses(CourseId)
);
GO

CREATE TABLE Grades (
GradeId INT Identity(1, 1) PRIMARY KEY,
StudentCourseId INT NOT NULL,
EmployeeId INT NOT NULL,
Grade NVARCHAR(2) NOT NULL,
GradeDate DATE NOT NULL,

CONSTRAINT CK_Grades_Grade
CHECK (Grade IN ('A', 'B', 'C', 'D', 'E', 'F')),

CONSTRAINT UQ_Grades_StudentCourses
UNIQUE (StudentCourseId),

CONSTRAINT FK_Grades_StudentCourses
FOREIGN KEY (StudentCourseId)
REFERENCES StudentCourses(StudentCourseId),

CONSTRAINT FK_Grades_Employee
FOREIGN KEY (EmployeeId)
REFERENCES Employee(EmployeeId)
);
GO

INSERT INTO JobTitle (JobTitleName)
VALUES
('Teacher'),
('Administrator'),
('Principal'),
('IT Technician'),
('School Counselor'),
('Librarian');

INSERT INTO Courses (CourseName)
VALUES
('Mathematics 1'),
('English 6'),
('Programming 1'),
('Mathematics 2'),
('English 7'),
('Programming 2'),
('Physics 1'),
('Web Development');

INSERT INTO Departments (DepartmentName)
VALUES
('Administration'),
('Mathematics'),
('Science'),
('Languages'),
('Programming');

INSERT INTO Employee
(FirstName, LastName, PersonalNumber, Email, JobTitleId, DepartmentId, HireDate, MonthlySalary)
VALUES
-- Principal
('William', 'Schelen', '200702130000', 'william.schelen@school.com', 3, 1, '2018-08-01', 65000),

-- Administrator
('Maria', 'Björnson', '198011250000', 'maria.björnson@school.com', 2, 1, '2019-03-15', 36000),

-- Teachers
('Vincent', 'Skog', '200205150000', 'vincent.skog@school.com', 1, 2, '2022-08-15', 41000),
('Björn', 'Björnman', '200306160000', 'bjorn.bjornman@school.com', 1, 5, '2023-01-10', 42500),
('Anders', 'Larsson', '198505120000', 'anders.larsson@school.com', 1, 2, '2016-08-01', 45500),
('Sofia', 'Andersson', '199003150000', 'sofia.andersson@school.com', 1, 4, '2017-02-01', 44000),
('Erik', 'Johansson', '198709220000', 'erik.johansson@school.com', 1, 3, '2015-08-15', 46500),
('Emma', 'Karlsson', '199211080000', 'emma.karlsson@school.com', 1, 5, '2020-01-10', 42000),

-- Administrator
('Oscar', 'Nilsson', '198402170000', 'oscar.nilsson@school.com', 2, 1, '2014-06-01', 38000),

-- Principal
('Anna', 'Eriksson', '197905250000', 'anna.eriksson@school.com', 3, 1, '2012-08-01', 68000),

-- Teachers
('Lucas', 'Persson', '199506140000', 'lucas.persson@school.com', 1, 2, '2021-08-15', 40500),
('Elin', 'Gustafsson', '199108190000', 'elin.gustafsson@school.com', 1, 4, '2018-01-10', 43500),

-- IT Technician
('David', 'Pettersson', '198612030000', 'david.pettersson@school.com', 4, 5, '2019-05-01', 39000),

-- School Counselor
('Maja', 'Lindberg', '199404110000', 'maja.lindberg@school.com', 5, 1, '2022-02-01', 40000);

INSERT INTO Classes (ClassName, MentorId)
VALUES
('TE23A', 3),
('TE24A', 3),
('TE25A', 4),
('TE26A', 4),
('TE27A', 5),
('TE27B', 7),
('TE28A', 8),
('TE28B', 9),
('SA23A', 10),
('SA24A', 11),
('EK23A', 12),
('EK24A', 13);

INSERT INTO Student (FirstName, LastName, PersonalNumber, Email, ClassId)
VALUES
('Gustav', 'Berg', '200801010000', 'gustav.berg@school.com', 4),
('Fredrik', 'Fredrikson', '200902020000', 'fredrik.fredrikson@school.com', 3),
('Vilmer', 'Vilmerson', '201003030000', 'vilmer.vilmerson@school.com', 2),
('Ben', 'Benson', '201104040000', 'ben.benson@school.com', 1),
('Jeff', 'Jeffson', '201104040000', 'jeff.jeffson@school.com', 1),

('Alexander', 'Holm', '201002010000', 'alexander.holm@school.com', 5),
('Wilma', 'Lind', '201003020000', 'wilma.lind@school.com', 5),
('Elias', 'Bergström', '201004030000', 'elias.bergstrom@school.com', 5),
('Alice', 'Lund', '201005040000', 'alice.lund@school.com', 5),

('Noah', 'Ekström', '201006050000', 'noah.ekstrom@school.com', 6),
('Ella', 'Svensson', '201007060000', 'ella.svensson@school.com', 6),
('Hugo', 'Lindgren', '201008070000', 'hugo.lindgren@school.com', 6),
('Astrid', 'Björk', '201009080000', 'astrid.bjork@school.com', 6),

('Liam', 'Hansen', '201010090000', 'liam.hansen@school.com', 7),
('Olivia', 'Norberg', '201011100000', 'olivia.norberg@school.com', 7),
('William', 'Åberg', '201012110000', 'william.aberg@school.com', 7),
('Ebba', 'Wallin', '201101120000', 'ebba.wallin@school.com', 7),

('Leo', 'Dahl', '201102130000', 'leo.dahl@school.com', 8),
('Freja', 'Holmberg', '201103140000', 'freja.holmberg@school.com', 8),
('Albin', 'Nyström', '201104150000', 'albin.nystrom@school.com', 8),
('Saga', 'Eklund', '201105160000', 'saga.eklund@school.com', 8),

('Milo', 'Ström', '201106170000', 'milo.strom@school.com', 9),
('Nora', 'Bergman', '201107180000', 'nora.bergman@school.com', 9),
('Axel', 'Löfgren', '201108190000', 'axel.lofgren@school.com', 10),
('Ida', 'Sandberg', '201109200000', 'ida.sandberg@school.com', 11);

INSERT INTO StudentCourses(StudentId, CourseId)
VALUES
(1, 3),
(1, 2),
(2, 3),
(3, 2),
(4, 1),

(6, 1),
(6, 3),
(6, 4),
(7, 2),
(7, 3),
(8, 1),
(8, 5),
(9, 2),
(9, 4),
(10, 1),

(10, 3),
(11, 2),
(11, 5),
(12, 1),
(12, 4),
(13, 3),
(13, 5),
(14, 1),
(14, 2),
(15, 4),

(15, 5),
(16, 1),
(16, 3),
(17, 2),
(17, 4),
(18, 3),
(18, 5),
(19, 1),
(19, 2),
(20, 4),

(20, 5),
(21, 1),
(21, 3),
(22, 2),
(22, 5),
(23, 3),
(23, 4),
(24, 1),
(24, 5),
(25, 2);

INSERT INTO Grades (StudentCourseId, EmployeeId, Grade, GradeDate)
VALUES
(1, 3, 'A', '2026-12-01'),
(2, 4, 'A', '2026-11-25'),
(3, 3, 'C', '2026-11-15'),
(4, 3, 'E', '2026-09-20'),
(5, 3, 'F', '2026-06-10'),

(6, 3, 'A', '2026-12-02'),
(7, 5, 'B', '2026-12-03'),
(8, 3, 'C', '2026-11-20'),
(9, 4, 'A', '2026-11-15'),
(10, 5, 'D', '2026-10-25'),

(11, 3, 'B', '2026-12-01'),
(12, 4, 'A', '2026-11-28'),
(13, 5, 'C', '2026-11-18'),
(14, 3, 'E', '2026-10-15'),
(15, 4, 'B', '2026-09-20'),

(16, 5, 'A', '2026-12-05'),
(17, 3, 'C', '2026-12-04'),
(18, 4, 'D', '2026-11-22'),
(19, 5, 'B', '2026-11-10'),
(20, 3, 'A', '2026-10-30'),

(21, 4, 'C', '2026-12-06'),
(22, 5, 'B', '2026-12-03'),
(23, 3, 'A', '2026-11-25'),
(24, 4, 'E', '2026-11-12'),
(25, 5, 'D', '2026-10-18'),

(26, 3, 'B', '2026-12-07'),
(27, 4, 'A', '2026-12-05'),
(28, 5, 'C', '2026-11-30'),
(29, 3, 'D', '2026-11-19'),
(30, 4, 'B', '2026-10-22'),

(31, 5, 'A', '2026-12-08'),
(32, 3, 'C', '2026-12-06'),
(33, 4, 'B', '2026-11-27'),
(34, 5, 'E', '2026-11-15'),
(35, 3, 'A', '2026-10-12'),

(36, 4, 'B', '2026-12-09'),
(37, 5, 'C', '2026-12-07'),
(38, 3, 'A', '2026-11-29'),
(39, 4, 'D', '2026-11-17'),
(40, 5, 'B', '2026-10-20'),

(41, 3, 'A', '2026-12-09');

-- get all teachers
SELECT
Employee.EmployeeId,
Employee.FirstName,
Employee.LastName,
Employee.Email,
JobTitle.JobTitleName
FROM Employee
INNER JOIN JobTitle
ON Employee.JobTitleId = JobTitle.JobTitleId
WHERE JobTitle.JobTitleName = 'Teacher';

-- students sorted by last name, also show their class and mentor name
SELECT
Student.StudentId,
Student.FirstName,
Student.LastName,
Student.Email,
Classes.ClassName,
Employee.FirstName AS MentorFirstName,
Employee.LastName AS MentorLastName
FROM Student
INNER JOIN Classes
ON Student.ClassId = Classes.ClassId
INNER JOIN Employee
ON Classes.MentorId = Employee.EmployeeId
ORDER BY Student.LastName;

-- get all students in a certain class
SELECT
Student.StudentId,
Student.FirstName,
Student.LastName,
Classes.ClassName
FROM Student
INNER JOIN Classes
ON Student.ClassId = Classes.ClassId
WHERE Classes.ClassName = 'TE23A';

-- get all grades set within the last 30 days
SELECT *
FROM Grades
WHERE GradeDate >= DATEADD(DAY, -30, GETDATE());