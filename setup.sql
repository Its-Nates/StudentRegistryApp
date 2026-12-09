CREATE DATABASE StudentRegistryDB;
GO

USE StudentRegistryDB;
GO

CREATE TABLE Students (
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Course NVARCHAR(20) NOT NULL,
    YearLevel INT NOT NULL CHECK (YearLevel BETWEEN 1 AND 4)
);
GO

-- Synthetic initial data
INSERT INTO Students (FullName, Course, YearLevel) VALUES 
('Juan Dela Cruz', 'BSIT', 2),
('Maria Santos', 'BSCS', 3),
('Patrick O''Brien', 'BSIT', 1);
GO