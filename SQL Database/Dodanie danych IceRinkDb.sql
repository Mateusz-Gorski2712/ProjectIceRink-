USE IceRinkDb;
GO

INSERT INTO Customers (FirstName, LastName, Phone, Email) VALUES
(N'Jan', N'Kowalski', N'600111222', N'jan.kowalski@test.pl'),
(N'Anna', N'Nowak', N'600222333', N'anna.nowak@test.pl'),
(N'Tomasz', N'Zieliński', N'600333444', N'tomasz.zielinski@test.pl'),
(N'Karolina', N'Wiśniewska', N'600444555', N'karolina.wisniewska@test.pl'),
(N'Michał', N'Wójcik', N'600555666', N'michal.wojcik@test.pl');

INSERT INTO Sessions (Title, StartTime, EndTime, Capacity, SoldTickets, TicketPrice) VALUES
(N'Ślizgawka poranna', '2026-12-29 10:00:00', '2026-12-29 11:30:00', 60, 0, 20.00),
(N'Ślizgawka popołudniowa', '2026-12-29 14:00:00', '2026-12-29 15:30:00', 80, 0, 22.00),
(N'Ślizgawka wieczorna', '2026-12-29 18:00:00', '2026-12-29 19:30:00', 80, 0, 25.00);

INSERT INTO SkateItems (Code, Category, Size, HourlyRate, TotalQty, AvailableQty) VALUES
(N'FIG-36', N'Łyżwy figurowe', N'36', 15.00, 8, 8),
(N'FIG-38', N'Łyżwy figurowe', N'38', 15.00, 12, 12),
(N'FIG-40', N'Łyżwy figurowe', N'40', 15.00, 10, 10),
(N'FIG-42', N'Łyżwy figurowe', N'42', 15.00, 6, 6),

(N'HOK-39', N'Łyżwy hokejowe', N'39', 18.00, 8, 8),
(N'HOK-41', N'Łyżwy hokejowe', N'41', 18.00, 12, 12),
(N'HOK-42', N'Łyżwy hokejowe', N'42', 18.00, 15, 15),
(N'HOK-44', N'Łyżwy hokejowe', N'44', 18.00, 10, 10),

(N'HLM-S', N'Kask', N'S', 8.00, 10, 10),
(N'HLM-M', N'Kask', N'M', 8.00, 15, 15),
(N'HLM-L', N'Kask', N'L', 8.00, 12, 12),

(N'PRO-S', N'Ochraniacze', N'S', 6.00, 10, 10),
(N'PRO-M', N'Ochraniacze', N'M', 6.00, 12, 12),
(N'PRO-L', N'Ochraniacze', N'L', 6.00, 10, 10),

(N'AID-PG', N'Pingwinek do nauki', N'UNI', 10.00, 6, 6);
