USE IceRinkDb;
GO

CREATE OR ALTER FUNCTION dbo.fn_RentalTotal (@RentalId INT)
RETURNS DECIMAL(10,2)
AS
BEGIN
    DECLARE @Total DECIMAL(10,2) = 0;

    SELECT @Total = ISNULL(s.TicketPrice, 0) + ISNULL(SUM(ri.Quantity * ri.UnitPrice), 0)
    FROM Rentals r
    JOIN Sessions s ON s.Id = r.SessionId
    LEFT JOIN RentalItems ri ON ri.RentalId = r.Id
    WHERE r.Id = @RentalId
    GROUP BY s.TicketPrice;

    RETURN @Total;
END;
GO
CREATE OR ALTER VIEW dbo.vw_RentalSummary
AS
SELECT
    r.Id AS RentalId,
    c.FirstName + N' ' + c.LastName AS CustomerName,
    s.Title AS SessionTitle,
    s.StartTime,
    r.Status,
    r.TotalAmount
FROM Rentals r
JOIN Customers c ON c.Id = r.CustomerId
JOIN Sessions s ON s.Id = r.SessionId;
GO

CREATE OR ALTER TRIGGER dbo.trg_Rentals_StatusAudit
ON dbo.Rentals
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO RentalStatusLogs (RentalId, OldStatus, NewStatus)
    SELECT i.Id, d.Status, i.Status
    FROM inserted i
    JOIN deleted d ON d.Id = i.Id
    WHERE i.Status <> d.Status;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_CreateRental
    @CustomerId INT,
    @SessionId INT,
    @SkateItemId INT,
    @Quantity INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Sessions WHERE Id = @SessionId AND SoldTickets < Capacity)
    BEGIN
        RAISERROR(N'Brak wolnych miejsc na sesji.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM SkateItems WHERE Id = @SkateItemId AND AvailableQty >= @Quantity)
    BEGIN
        RAISERROR(N'Za mało sprzętu.', 16, 1);
        RETURN;
    END

    DECLARE @Rate DECIMAL(10,2) = (SELECT HourlyRate FROM SkateItems WHERE Id = @SkateItemId);
    DECLARE @Ticket DECIMAL(10,2) = (SELECT TicketPrice FROM Sessions WHERE Id = @SessionId);

    INSERT INTO Rentals (CustomerId, SessionId, Status, TotalAmount)
    VALUES (@CustomerId, @SessionId, N'Open', @Ticket + (@Rate * @Quantity));

    DECLARE @NewRentalId INT = SCOPE_IDENTITY();

    INSERT INTO RentalItems (RentalId, SkateItemId, Quantity, UnitPrice)
    VALUES (@NewRentalId, @SkateItemId, @Quantity, @Rate);

    UPDATE Sessions SET SoldTickets = SoldTickets + 1 WHERE Id = @SessionId;
    UPDATE SkateItems SET AvailableQty = AvailableQty - @Quantity WHERE Id = @SkateItemId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_CloseRental
    @RentalId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Rentals WHERE Id = @RentalId AND Status = N'Open')
    BEGIN
        RAISERROR(N'Wypożyczenie nie jest otwarte.', 16, 1);
        RETURN;
    END

    UPDATE si
    SET si.AvailableQty = si.AvailableQty + ri.Quantity
    FROM SkateItems si
    JOIN RentalItems ri ON ri.SkateItemId = si.Id
    WHERE ri.RentalId = @RentalId;

    UPDATE Rentals
    SET Status = N'Closed',
        TotalAmount = dbo.fn_RentalTotal(@RentalId)
    WHERE Id = @RentalId;
END;
GO