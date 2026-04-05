CREATE DATABASE IF NOT EXISTS DepartmentStoreManagementSystem;
USE DepartmentStoreManagementSystem;

-- Table for Users
CREATE TABLE tbl_User (
    UserID INT AUTO_INCREMENT PRIMARY KEY,
    FullName VARCHAR(150) NOT NULL,
    Username VARCHAR(50) NOT NULL UNIQUE,
    Email VARCHAR(150),
    Contact VARCHAR(50),
    Password VARCHAR(255) NOT NULL,
    UserType VARCHAR(50) NOT NULL
);

-- Table for Products
CREATE TABLE tbl_Product (
    Product_ID INT AUTO_INCREMENT PRIMARY KEY,
    Product_Name VARCHAR(150) NOT NULL,
    Category VARCHAR(100),
    Rate DECIMAL(18,2) DEFAULT 0,
    Quantity DECIMAL(18,2) DEFAULT 0
);

-- Table for Transactions
CREATE TABLE tbl_Transaction (
    Transaction_ID INT AUTO_INCREMENT PRIMARY KEY,
    TransactionType VARCHAR(50),
    SysUser VARCHAR(50),
    GrandTotal DECIMAL(18,2),
    TransactionDate DATETIME
);

-- Table for Transaction Details
CREATE TABLE tbl_TransactionDetails (
    TransactionDetail_ID INT AUTO_INCREMENT PRIMARY KEY,
    TransactionID INT, -- Note: This might be missing in original C# insert but is required relationally
    ProductID INT,
    Tax DECIMAL(18,2),
    Discount DECIMAL(18,2),
    Rate DECIMAL(18,2),
    Quantity DECIMAL(18,2),
    Total DECIMAL(18,2),
    FOREIGN KEY (ProductID) REFERENCES tbl_Product(Product_ID)
);

-- Insert Default Admin User
INSERT INTO tbl_User (FullName, Username, Email, Contact, Password, UserType) 
VALUES ('System Admin', 'admin', 'admin@example.com', '1234567890', 'admin', 'Admin');
