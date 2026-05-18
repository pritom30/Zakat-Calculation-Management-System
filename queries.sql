/*
  Zakat Calculation & Management System
  SQL Server database setup file

  Use this file in SQL Server Management Studio (SSMS):
  1. Open SSMS
  2. Create/Open database named Project
  3. Open this file
  4. Execute
*/

CREATE DATABASE Project;
GO

USE Project;
GO

-- Drop tables if they already exist
IF OBJECT_ID('dbo.RECEIPTS', 'U') IS NOT NULL DROP TABLE dbo.RECEIPTS;
IF OBJECT_ID('dbo.DONATION_SPLITS', 'U') IS NOT NULL DROP TABLE dbo.DONATION_SPLITS;
IF OBJECT_ID('dbo.DONATIONS', 'U') IS NOT NULL DROP TABLE dbo.DONATIONS;
IF OBJECT_ID('dbo.ZAKAT_CALCULATIONS', 'U') IS NOT NULL DROP TABLE dbo.ZAKAT_CALCULATIONS;
IF OBJECT_ID('dbo.METAL_PRICES', 'U') IS NOT NULL DROP TABLE dbo.METAL_PRICES;
IF OBJECT_ID('dbo.ORGANIZATIONS', 'U') IS NOT NULL DROP TABLE dbo.ORGANIZATIONS;
IF OBJECT_ID('dbo.USERS', 'U') IS NOT NULL DROP TABLE dbo.USERS;
GO

-- USERS table
CREATE TABLE dbo.USERS
(
    user_id INT IDENTITY(1,1) PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(50) NOT NULL,
    contact_no VARCHAR(20),
    role VARCHAR(20) DEFAULT 'donor',
    is_active BIT DEFAULT 1,
    created_at DATETIME DEFAULT GETDATE()
);
GO

-- ORGANIZATIONS table
CREATE TABLE dbo.ORGANIZATIONS
(
    org_id INT IDENTITY(1,1) PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    description VARCHAR(255),
    category VARCHAR(50),
    contact_email VARCHAR(100),
    contact_phone VARCHAR(20),
    bank_details TEXT,
    is_active BIT DEFAULT 1,
    is_verified BIT DEFAULT 0,
    created_at DATETIME DEFAULT GETDATE()
);
GO

-- METAL_PRICES table
CREATE TABLE dbo.METAL_PRICES
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    GoldPrice DECIMAL(18,2) NOT NULL,
    SilverPrice DECIMAL(18,2) NOT NULL,
    LastUpdated DATETIME DEFAULT GETDATE()
);
GO

-- ZAKAT_CALCULATIONS table
CREATE TABLE dbo.ZAKAT_CALCULATIONS
(
    calc_id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT,
    cash_savings DECIMAL(18,2) DEFAULT 0,
    bank_balance DECIMAL(18,2) DEFAULT 0,
    gold_silver_value DECIMAL(18,2) DEFAULT 0,
    stocks_value DECIMAL(18,2) DEFAULT 0,
    business_inventory DECIMAL(18,2) DEFAULT 0,
    receivables DECIMAL(18,2) DEFAULT 0,
    rental_income DECIMAL(18,2) DEFAULT 0,
    debts DECIMAL(18,2) DEFAULT 0,
    loans_payable DECIMAL(18,2) DEFAULT 0,
    bills_due DECIMAL(18,2) DEFAULT 0,
    total_assets DECIMAL(18,2) DEFAULT 0,
    total_liabilities DECIMAL(18,2) DEFAULT 0,
    zakatable_amount DECIMAL(18,2) DEFAULT 0,
    zakat_due DECIMAL(18,2) DEFAULT 0,
    nisab_at_time DECIMAL(18,2) DEFAULT 0,
    calculated_at DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_ZAKAT_CALCULATIONS_USERS
        FOREIGN KEY (user_id) REFERENCES dbo.USERS(user_id)
);
GO

-- DONATIONS table
CREATE TABLE dbo.DONATIONS
(
    donation_id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT,
    calc_id INT NULL,
    total_amount DECIMAL(18,2) NOT NULL,
    payment_method VARCHAR(50),
    payment_status VARCHAR(50) DEFAULT 'Completed',
    transaction_ref VARCHAR(100),
    donated_at DATETIME DEFAULT GETDATE(),
    sender_number VARCHAR(20),
    trx_id VARCHAR(100),
    CONSTRAINT FK_DONATIONS_USERS
        FOREIGN KEY (user_id) REFERENCES dbo.USERS(user_id),
    CONSTRAINT FK_DONATIONS_ZAKAT_CALCULATIONS
        FOREIGN KEY (calc_id) REFERENCES dbo.ZAKAT_CALCULATIONS(calc_id)
);
GO

-- DONATION_SPLITS table
CREATE TABLE dbo.DONATION_SPLITS
(
    split_id INT IDENTITY(1,1) PRIMARY KEY,
    donation_id INT,
    org_id INT,
    amount DECIMAL(15,2) NOT NULL,
    percentage DECIMAL(5,2) NOT NULL,
    CONSTRAINT FK_DONATION_SPLITS_DONATIONS
        FOREIGN KEY (donation_id) REFERENCES dbo.DONATIONS(donation_id) ON DELETE CASCADE,
    CONSTRAINT FK_DONATION_SPLITS_ORGANIZATIONS
        FOREIGN KEY (org_id) REFERENCES dbo.ORGANIZATIONS(org_id)
);
GO

-- RECEIPTS table
CREATE TABLE dbo.RECEIPTS
(
    receipt_id INT IDENTITY(1,1) PRIMARY KEY,
    donation_id INT UNIQUE,
    transaction_id VARCHAR(100) UNIQUE,
    issued_at DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_RECEIPTS_DONATIONS
        FOREIGN KEY (donation_id) REFERENCES dbo.DONATIONS(donation_id) ON DELETE CASCADE
);
GO

-- Sample users
INSERT INTO dbo.USERS (username, password, contact_no, role, is_active)
VALUES
('abc', '123', '0101', 'admin', 1),
('def', '123', '0202', 'admin', 1),
('jasy', '123', '0303234', 'donor', 1),
('jkl', '123', '0404', 'donor', 1),
('galib', 'abc', '09090', 'admin', 1),
('xhjcvb', 'xhcjv', '786', 'admin', 1),
('urmi', '123', '09876', 'donor', 1);
GO

-- Sample organizations
INSERT INTO dbo.ORGANIZATIONS (name, description, category, contact_email, contact_phone, bank_details, is_active, is_verified)
VALUES
('Dhaka Poverty Alleviation', 'Supports poor families in Dhaka', 'Poor', NULL, '+8802111', 'Bank Asia, Acct 10122', 1, 1),
('Global Relief Network', 'Relief and emergency donation support', 'Poor', NULL, '+8807123', 'HSBC, IBAN 6822', 1, 1),
('Chittagong Food Bank', 'Food support for needy people', 'Needy', NULL, '+8803122', 'UCB, Acct 30344', 1, 1),
('Shelter for All', 'Shelter and housing support', 'Needy', NULL, '+1212555', 'Chase, Acct 40455', 1, 1),
('Central Zakat BD', 'Zakat collection and distribution', 'Administration', NULL, '+8802333', 'Sonali Bank, Acct 50566', 1, 1),
('Regional Zakat Collectors', 'Regional zakat collection office', 'Administration', NULL, '+8803444', 'Agrani Bank, Acct 60677', 1, 0),
('New Muslim Support Center', 'Support for new Muslims', 'Reconciling Hearts', NULL, '+8804566', 'City Bank, Acct 76789', 1, 1),
('Interfaith Harmony Initiative', 'Community harmony initiative', 'Reconciling Hearts', NULL, '+8801666', 'EBL, Acct 89099', 1, 0),
('Migrant Worker Legal Aid', 'Legal support for migrant workers', 'Freeing Captives', NULL, '+8801777', 'Prime Bank, Acct 90911', 1, 1),
('Human Rights Watch BD', 'Human rights support organization', 'Freeing Captives', NULL, '+8801888', 'Standard Chartered, Acct 11122', 1, 1),
('Debt Relief Foundation', 'Support for debtors', 'Debtors', NULL, '+8801999', 'Jamuna Bank, Acct 22233', 1, 1),
('Farmers Cooperative Fund', 'Support for farmers and debt relief', 'Debtors', NULL, '+8801000', 'Krishi Bank, Acct 33344', 1, 1),
('Islamic Education Trust', 'Islamic education and charity', 'Path of Allah', NULL, '+8801211', 'Islami Bank, Acct 44455', 1, 1),
('Masjid Construction Fund', 'Masjid construction support', 'Path of Allah', NULL, '+8801311', 'Al-Arafah Bank, Acct 55566', 1, 1),
('Traveler Assistance Dhaka', 'Assistance for travelers', 'Wayfarers', NULL, '+8801411', 'Dutch Bangla, Acct 66677', 1, 1),
('Refugee Transit Home', 'Refugee and traveler support', 'Wayfarers', NULL, '+8801511', 'Mutual Trust Bank, Acct 77788', 1, 0);
GO

-- Current metal prices
INSERT INTO dbo.METAL_PRICES (GoldPrice, SilverPrice)
VALUES (20980.00, 317.00);
GO

-- Useful select queries for testing
SELECT * FROM dbo.USERS;
SELECT * FROM dbo.ORGANIZATIONS;
SELECT * FROM dbo.METAL_PRICES;
SELECT * FROM dbo.ZAKAT_CALCULATIONS;
SELECT * FROM dbo.DONATIONS;
SELECT * FROM dbo.DONATION_SPLITS;
SELECT * FROM dbo.RECEIPTS;
GO

-- Example: show donation receipt details
SELECT
    r.receipt_id,
    r.transaction_id,
    r.issued_at,
    d.total_amount,
    d.payment_method,
    u.username AS donor_name
FROM dbo.RECEIPTS r
INNER JOIN dbo.DONATIONS d ON r.donation_id = d.donation_id
INNER JOIN dbo.USERS u ON d.user_id = u.user_id;
GO

-- Example: show organization-wise donation split summary
SELECT
    o.name AS organization_name,
    o.category,
    SUM(ds.amount) AS total_received,
    COUNT(ds.split_id) AS donation_count
FROM dbo.DONATION_SPLITS ds
INNER JOIN dbo.ORGANIZATIONS o ON ds.org_id = o.org_id
GROUP BY o.name, o.category
ORDER BY total_received DESC;
GO
