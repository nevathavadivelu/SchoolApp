IF DB_ID('SchoolDb') IS NULL CREATE DATABASE SchoolDb;
GO
USE SchoolDb;
GO
CREATE TABLE Users (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Name         NVARCHAR(100) NOT NULL,
    DateOfBirth  DATE          NOT NULL,
    Designation  NVARCHAR(10)  NOT NULL CHECK (Designation IN ('Teacher','Student')),
    Email        NVARCHAR(200) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(200) NOT NULL
);
CREATE TABLE Courses (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Title       NVARCHAR(150) NOT NULL,
    Description NVARCHAR(500) NULL,
    Credits     INT           NOT NULL CHECK (Credits > 0)
);
INSERT INTO Courses (Title, Description, Credits) VALUES
 ('Mathematics', 'Algebra and calculus basics', 4),
 ('Physics', 'Mechanics and thermodynamics', 3),
 ('Computer Science', 'Programming fundamentals', 4);
GO
