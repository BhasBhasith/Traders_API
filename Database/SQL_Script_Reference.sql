-- Company Master Database Schema Reference
-- This file is for reference only. Use Entity Framework Migrations for actual database creation.

-- Create Database (if needed)
-- CREATE DATABASE CompanyMasterDB;
-- GO

-- USE CompanyMasterDB;
-- GO

-- Companies Table
CREATE TABLE [dbo].[Companies] (
    [CompanyId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [CompanyName] NVARCHAR(200) NOT NULL,
    [CompanyLogo] NVARCHAR(500) NULL,
    [CompanySeal] NVARCHAR(500) NULL,
    [CompanyPhoneNumber] NVARCHAR(20) NULL,
    [CompanyEmailId] NVARCHAR(100) NULL,
    [SupportEmail] NVARCHAR(100) NULL,
    [BillingEmail] NVARCHAR(100) NULL,
    [CompanyAddress] NVARCHAR(500) NULL,
    [Pincode] NVARCHAR(10) NULL,
    [Website] NVARCHAR(200) NULL,
    [GSTNumber] NVARCHAR(15) NULL,
    [PANNumber] NVARCHAR(10) NULL,
    [BankName] NVARCHAR(100) NULL,
    [BankAccountNumber] NVARCHAR(50) NULL,
    [IFSCCode] NVARCHAR(11) NULL,
    [BranchName] NVARCHAR(100) NULL,
    [AuthorizedSignatoryName] NVARCHAR(100) NULL,
    [AuthorizedSignatureImage] NVARCHAR(500) NULL,
    [CreatedDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedDate] DATETIME2 NULL,
    [IsActive] BIT NOT NULL DEFAULT 1
);
GO

-- Create Indexes for better search performance
CREATE INDEX IX_Companies_CompanyName ON [dbo].[Companies]([CompanyName]);
CREATE INDEX IX_Companies_GSTNumber ON [dbo].[Companies]([GSTNumber]);
CREATE INDEX IX_Companies_PANNumber ON [dbo].[Companies]([PANNumber]);
CREATE INDEX IX_Companies_IsActive ON [dbo].[Companies]([IsActive]);
GO

-- Sample Insert Query (for testing)
/*
INSERT INTO [dbo].[Companies] 
    ([CompanyName], [CompanyPhoneNumber], [CompanyEmailId], [CompanyAddress], [GSTNumber], [PANNumber], [IsActive], [CreatedDate])
VALUES 
    ('Sample Company Ltd.', '1234567890', 'info@samplecompany.com', '123 Main Street, City', '29ABCDE1234F1Z5', 'ABCDE1234F', 1, GETUTCDATE());
GO
*/
