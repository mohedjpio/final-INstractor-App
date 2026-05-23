-- ================================================================
-- Assignment 2 — Manual Insert Script (MySQL)
-- Run this in MySQL Workbench AFTER: dotnet ef database update
-- ================================================================

USE InstructorDB;

-- Departments
INSERT INTO Departments (Id, Name, Manager) VALUES
(1, 'Information Technology', 'Dr. Ahmed'),
(2, 'Computer Science',       'Dr. Sara');

-- Courses
INSERT INTO Courses (Id, Name, Degree, MinDegree, Hrs, DeptId) VALUES
(1, 'Windows Programming', 'A', 60, 3, 1),
(2, 'Database Systems',    'B', 55, 3, 1),
(3, 'Web Development',     'A', 60, 3, 2);

-- Instructors
INSERT INTO Instructors (Id, Name, Imag, Salary, Address, DeptId, CrsId) VALUES
(1, 'Dr. Radwa Rady',   NULL, 12000, 'Cairo',       1, 1),
(2, 'Eng. Mohamed Ali', NULL,  8000, 'Alexandria',  1, 2),
(3, 'Eng. Nour Hassan', NULL,  7500, 'Giza',        2, 3);

-- Trainees
INSERT INTO Trainees (Id, Name, Imag, Address, Grade, DeptId) VALUES
(1, 'Ahmed Sayed',    NULL, 'Cairo',       'A', 1),
(2, 'Mona Tarek',     NULL, 'Alexandria',  'B', 1),
(3, 'Khaled Ibrahim', NULL, 'Giza',        'A', 2);

-- CrsResults
INSERT INTO CrsResults (Id, Degree, CrsId, TraineeId) VALUES
(1, 'A',  1, 1),
(2, 'B+', 2, 2),
(3, 'A-', 3, 3);
