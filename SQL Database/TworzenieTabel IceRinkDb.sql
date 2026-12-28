CREATE DATABASE IceRinkDb;
GO
USE IceRinkDb;
GO

CREATE TABLE Customers
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(80) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Email NVARCHAR(120) NOT NULL UNIQUE
);
GO

CREATE TABLE Sessions
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,
    StartTime DATETIME2(0) NOT NULL,
    EndTime DATETIME2(0) NOT NULL,
    Capacity INT NOT NULL CHECK (Capacity > 0),
    SoldTickets INT NOT NULL DEFAULT 0,
    TicketPrice DECIMAL(10,2) NOT NULL CHECK (TicketPrice >= 0),

    CHECK (SoldTickets >= 0 AND SoldTickets <= Capacity),
    CHECK (EndTime > StartTime)
);
GO

CREATE TABLE SkateItems
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Code NVARCHAR(20) NOT NULL UNIQUE,
    Category NVARCHAR(50) NOT NULL,
    Size NVARCHAR(20) NOT NULL,
    HourlyRate DECIMAL(10,2) NOT NULL CHECK (HourlyRate >= 0),
    TotalQty INT NOT NULL CHECK (TotalQty >= 0),
    AvailableQty INT NOT NULL,

    CHECK (AvailableQty >= 0 AND AvailableQty <= TotalQty)
);
GO
CREATE TABLE Rentals
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL FOREIGN KEY REFERENCES Customers(Id),
    SessionId INT NOT NULL FOREIGN KEY REFERENCES Sessions(Id),
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    Status NVARCHAR(20) NOT NULL DEFAULT 'Open' CHECK (Status IN ('Open', 'Closed', 'Cancelled')),
    TotalAmount DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (TotalAmount >= 0)
);

GO

CREATE TABLE RentalItems
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RentalId INT NOT NULL FOREIGN KEY REFERENCES Rentals(Id) ON DELETE CASCADE,
    SkateItemId INT NOT NULL FOREIGN KEY REFERENCES SkateItems(Id),
    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(10,2) NOT NULL CHECK (UnitPrice >= 0),
    UNIQUE (RentalId, SkateItemId)
);

GO

CREATE TABLE RentalStatusLogs
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RentalId INT NOT NULL FOREIGN KEY REFERENCES Rentals(Id) ON DELETE CASCADE,
    OldStatus NVARCHAR(20) NULL,
    NewStatus NVARCHAR(20) NOT NULL,
    ChangedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME()
);

GO