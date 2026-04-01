IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Assessments] (
    [QuizID] int NOT NULL IDENTITY,
    [CourseID] int NOT NULL,
    [QuestionData] nvarchar(max) NOT NULL,
    [AutomaticGradingLogic] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Assessments] PRIMARY KEY ([QuizID])
);

CREATE TABLE [Courses] (
    [CourseID] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [Category] nvarchar(max) NOT NULL,
    [InstructorID] int NOT NULL,
    [VideoURL] nvarchar(max) NOT NULL,
    [ResourcePath] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Courses] PRIMARY KEY ([CourseID])
);

CREATE TABLE [Enrollments] (
    [EnrollmentID] int NOT NULL IDENTITY,
    [UserID] int NOT NULL,
    [CourseID] int NOT NULL,
    [CompletionStatus] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Enrollments] PRIMARY KEY ([EnrollmentID])
);

CREATE TABLE [Users] (
    [UserID] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [Role] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserID])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260324215702_InitialCreate', N'10.0.5');

COMMIT;
GO

