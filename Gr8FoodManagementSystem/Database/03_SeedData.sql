IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = N'System Admin')
    INSERT INTO Roles (RoleName) VALUES (N'System Admin');

IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = N'Manager')
    INSERT INTO Roles (RoleName) VALUES (N'Manager');

IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = N'Chef')
    INSERT INTO Roles (RoleName) VALUES (N'Chef');

IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = N'Customer')
    INSERT INTO Roles (RoleName) VALUES (N'Customer');

IF NOT EXISTS (SELECT 1 FROM Categories WHERE CategoryName = N'Breakfast')
    INSERT INTO Categories (CategoryName) VALUES (N'Breakfast');

IF NOT EXISTS (SELECT 1 FROM Categories WHERE CategoryName = N'Lunch')
    INSERT INTO Categories (CategoryName) VALUES (N'Lunch');

IF NOT EXISTS (SELECT 1 FROM Categories WHERE CategoryName = N'Dinner')
    INSERT INTO Categories (CategoryName) VALUES (N'Dinner');

IF NOT EXISTS (SELECT 1 FROM Categories WHERE CategoryName = N'Snacks')
    INSERT INTO Categories (CategoryName) VALUES (N'Snacks');

IF NOT EXISTS (SELECT 1 FROM Categories WHERE CategoryName = N'Drinks')
    INSERT INTO Categories (CategoryName) VALUES (N'Drinks');

IF NOT EXISTS (SELECT 1 FROM Users WHERE LoginId = N'admin')
BEGIN
    INSERT INTO Users (RoleId, LoginId, [Password], IsActive, CreatedAt)
    VALUES ((SELECT RoleId FROM Roles WHERE RoleName = N'System Admin'), N'admin', N'admin123', 1, GETDATE());
END;

IF NOT EXISTS (SELECT 1 FROM Users WHERE LoginId = N'manager')
BEGIN
    INSERT INTO Users (RoleId, LoginId, [Password], IsActive, CreatedAt)
    VALUES ((SELECT RoleId FROM Roles WHERE RoleName = N'Manager'), N'manager', N'manager123', 1, GETDATE());
END;

IF NOT EXISTS (SELECT 1 FROM Users WHERE LoginId = N'chef')
BEGIN
    INSERT INTO Users (RoleId, LoginId, [Password], IsActive, CreatedAt)
    VALUES ((SELECT RoleId FROM Roles WHERE RoleName = N'Chef'), N'chef', N'chef123', 1, GETDATE());
END;

IF NOT EXISTS (SELECT 1 FROM Users WHERE LoginId = N'customer')
BEGIN
    INSERT INTO Users (RoleId, LoginId, [Password], IsActive, CreatedAt)
    VALUES ((SELECT RoleId FROM Roles WHERE RoleName = N'Customer'), N'customer', N'customer123', 1, GETDATE());
END;

IF NOT EXISTS (SELECT 1 FROM UserProfiles WHERE UserId = (SELECT UserId FROM Users WHERE LoginId = N'admin'))
BEGIN
    INSERT INTO UserProfiles (UserId, FullName, Email, Phone, Address, WalletBalance)
    VALUES ((SELECT UserId FROM Users WHERE LoginId = N'admin'), N'Admin User', N'admin@gr8food.edu', N'0101001001', N'Campus Admin Office', 0);
END;

IF NOT EXISTS (SELECT 1 FROM UserProfiles WHERE UserId = (SELECT UserId FROM Users WHERE LoginId = N'manager'))
BEGIN
    INSERT INTO UserProfiles (UserId, FullName, Email, Phone, Address, WalletBalance)
    VALUES ((SELECT UserId FROM Users WHERE LoginId = N'manager'), N'Manager User', N'manager@gr8food.edu', N'0101001002', N'Campus Management Office', 0);
END;

IF NOT EXISTS (SELECT 1 FROM UserProfiles WHERE UserId = (SELECT UserId FROM Users WHERE LoginId = N'chef'))
BEGIN
    INSERT INTO UserProfiles (UserId, FullName, Email, Phone, Address, WalletBalance)
    VALUES ((SELECT UserId FROM Users WHERE LoginId = N'chef'), N'Chef User', N'chef@gr8food.edu', N'0101001003', N'Kitchen Department', 0);
END;

IF NOT EXISTS (SELECT 1 FROM UserProfiles WHERE UserId = (SELECT UserId FROM Users WHERE LoginId = N'customer'))
BEGIN
    INSERT INTO UserProfiles (UserId, FullName, Email, Phone, Address, WalletBalance)
    VALUES ((SELECT UserId FROM Users WHERE LoginId = N'customer'), N'Customer User', N'customer@gr8food.edu', N'0101001004', N'University Hostel', 448.00);
END;

IF NOT EXISTS (SELECT 1 FROM MenuItems WHERE ItemName = N'Classic Pancakes')
BEGIN
    INSERT INTO MenuItems (CategoryId, ItemName, [Description], Price, IsAvailable)
    VALUES ((SELECT CategoryId FROM Categories WHERE CategoryName = N'Breakfast'), N'Classic Pancakes', N'Fresh pancakes served with syrup.', 12.00, 1);
END;

IF NOT EXISTS (SELECT 1 FROM MenuItems WHERE ItemName = N'Cheese Omelette')
BEGIN
    INSERT INTO MenuItems (CategoryId, ItemName, [Description], Price, IsAvailable)
    VALUES ((SELECT CategoryId FROM Categories WHERE CategoryName = N'Breakfast'), N'Cheese Omelette', N'Egg omelette with melted cheese.', 10.00, 1);
END;

IF NOT EXISTS (SELECT 1 FROM MenuItems WHERE ItemName = N'Chicken Rice')
BEGIN
    INSERT INTO MenuItems (CategoryId, ItemName, [Description], Price, IsAvailable)
    VALUES ((SELECT CategoryId FROM Categories WHERE CategoryName = N'Lunch'), N'Chicken Rice', N'Grilled chicken served with rice.', 15.00, 1);
END;

IF NOT EXISTS (SELECT 1 FROM MenuItems WHERE ItemName = N'Beef Burger')
BEGIN
    INSERT INTO MenuItems (CategoryId, ItemName, [Description], Price, IsAvailable)
    VALUES ((SELECT CategoryId FROM Categories WHERE CategoryName = N'Lunch'), N'Beef Burger', N'Burger with beef patty and fries.', 14.00, 1);
END;

IF NOT EXISTS (SELECT 1 FROM MenuItems WHERE ItemName = N'Grilled Salmon')
BEGIN
    INSERT INTO MenuItems (CategoryId, ItemName, [Description], Price, IsAvailable)
    VALUES ((SELECT CategoryId FROM Categories WHERE CategoryName = N'Dinner'), N'Grilled Salmon', N'Salmon fillet with vegetables.', 22.00, 1);
END;

IF NOT EXISTS (SELECT 1 FROM MenuItems WHERE ItemName = N'Pasta Alfredo')
BEGIN
    INSERT INTO MenuItems (CategoryId, ItemName, [Description], Price, IsAvailable)
    VALUES ((SELECT CategoryId FROM Categories WHERE CategoryName = N'Dinner'), N'Pasta Alfredo', N'Creamy pasta with mushroom sauce.', 18.00, 1);
END;

IF NOT EXISTS (SELECT 1 FROM MenuItems WHERE ItemName = N'French Fries')
BEGIN
    INSERT INTO MenuItems (CategoryId, ItemName, [Description], Price, IsAvailable)
    VALUES ((SELECT CategoryId FROM Categories WHERE CategoryName = N'Snacks'), N'French Fries', N'Crispy fries with sauce.', 6.00, 1);
END;

IF NOT EXISTS (SELECT 1 FROM MenuItems WHERE ItemName = N'Club Sandwich')
BEGIN
    INSERT INTO MenuItems (CategoryId, ItemName, [Description], Price, IsAvailable)
    VALUES ((SELECT CategoryId FROM Categories WHERE CategoryName = N'Snacks'), N'Club Sandwich', N'Toasted sandwich with chicken and vegetables.', 9.00, 1);
END;

IF NOT EXISTS (SELECT 1 FROM MenuItems WHERE ItemName = N'Orange Juice')
BEGIN
    INSERT INTO MenuItems (CategoryId, ItemName, [Description], Price, IsAvailable)
    VALUES ((SELECT CategoryId FROM Categories WHERE CategoryName = N'Drinks'), N'Orange Juice', N'Freshly served orange juice.', 5.00, 1);
END;

IF NOT EXISTS (SELECT 1 FROM MenuItems WHERE ItemName = N'Iced Coffee')
BEGIN
    INSERT INTO MenuItems (CategoryId, ItemName, [Description], Price, IsAvailable)
    VALUES ((SELECT CategoryId FROM Categories WHERE CategoryName = N'Drinks'), N'Iced Coffee', N'Cold coffee served with ice.', 7.00, 1);
END;

DECLARE @CustomerId INT = (SELECT UserId FROM Users WHERE LoginId = N'customer');
DECLARE @ChefId INT = (SELECT UserId FROM Users WHERE LoginId = N'chef');
DECLARE @ManagerId INT = (SELECT UserId FROM Users WHERE LoginId = N'manager');
DECLARE @Order1Id INT;
DECLARE @Order2Id INT;
DECLARE @Order3Id INT;

IF NOT EXISTS (
    SELECT 1
    FROM Orders
    WHERE CustomerUserId = @CustomerId
      AND OrderDate = '2026-04-01T08:30:00'
      AND TotalAmount = 35.00)
BEGIN
    INSERT INTO Orders (CustomerUserId, AssignedChefUserId, Status, TotalAmount, OrderDate, LastUpdated)
    VALUES (@CustomerId, @ChefId, N'Completed', 35.00, '2026-04-01T08:30:00', '2026-04-01T09:00:00');
END;

SET @Order1Id = (
    SELECT TOP 1 OrderId
    FROM Orders
    WHERE CustomerUserId = @CustomerId
      AND OrderDate = '2026-04-01T08:30:00'
      AND TotalAmount = 35.00
    ORDER BY OrderId DESC);

IF NOT EXISTS (
    SELECT 1
    FROM OrderItems
    WHERE OrderId = @Order1Id
      AND MenuItemId = (SELECT MenuItemId FROM MenuItems WHERE ItemName = N'Chicken Rice'))
BEGIN
    INSERT INTO OrderItems (OrderId, MenuItemId, Quantity, UnitPrice, LineTotal)
    VALUES (@Order1Id, (SELECT MenuItemId FROM MenuItems WHERE ItemName = N'Chicken Rice'), 2, 15.00, 30.00);
END;

IF NOT EXISTS (
    SELECT 1
    FROM OrderItems
    WHERE OrderId = @Order1Id
      AND MenuItemId = (SELECT MenuItemId FROM MenuItems WHERE ItemName = N'Orange Juice'))
BEGIN
    INSERT INTO OrderItems (OrderId, MenuItemId, Quantity, UnitPrice, LineTotal)
    VALUES (@Order1Id, (SELECT MenuItemId FROM MenuItems WHERE ItemName = N'Orange Juice'), 1, 5.00, 5.00);
END;

IF NOT EXISTS (
    SELECT 1
    FROM Orders
    WHERE CustomerUserId = @CustomerId
      AND OrderDate = '2026-04-10T12:15:00'
      AND TotalAmount = 17.00)
BEGIN
    INSERT INTO Orders (CustomerUserId, AssignedChefUserId, Status, TotalAmount, OrderDate, LastUpdated)
    VALUES (@CustomerId, NULL, N'Pending', 17.00, '2026-04-10T12:15:00', '2026-04-10T12:15:00');
END;

SET @Order2Id = (
    SELECT TOP 1 OrderId
    FROM Orders
    WHERE CustomerUserId = @CustomerId
      AND OrderDate = '2026-04-10T12:15:00'
      AND TotalAmount = 17.00
    ORDER BY OrderId DESC);

IF NOT EXISTS (
    SELECT 1
    FROM OrderItems
    WHERE OrderId = @Order2Id
      AND MenuItemId = (SELECT MenuItemId FROM MenuItems WHERE ItemName = N'Cheese Omelette'))
BEGIN
    INSERT INTO OrderItems (OrderId, MenuItemId, Quantity, UnitPrice, LineTotal)
    VALUES (@Order2Id, (SELECT MenuItemId FROM MenuItems WHERE ItemName = N'Cheese Omelette'), 1, 10.00, 10.00);
END;

IF NOT EXISTS (
    SELECT 1
    FROM OrderItems
    WHERE OrderId = @Order2Id
      AND MenuItemId = (SELECT MenuItemId FROM MenuItems WHERE ItemName = N'Iced Coffee'))
BEGIN
    INSERT INTO OrderItems (OrderId, MenuItemId, Quantity, UnitPrice, LineTotal)
    VALUES (@Order2Id, (SELECT MenuItemId FROM MenuItems WHERE ItemName = N'Iced Coffee'), 1, 7.00, 7.00);
END;

IF NOT EXISTS (
    SELECT 1
    FROM Orders
    WHERE CustomerUserId = @CustomerId
      AND OrderDate = '2026-04-11T16:00:00'
      AND TotalAmount = 11.00)
BEGIN
    INSERT INTO Orders (CustomerUserId, AssignedChefUserId, Status, TotalAmount, OrderDate, LastUpdated)
    VALUES (@CustomerId, NULL, N'Cancelled', 11.00, '2026-04-11T16:00:00', '2026-04-11T16:15:00');
END;

SET @Order3Id = (
    SELECT TOP 1 OrderId
    FROM Orders
    WHERE CustomerUserId = @CustomerId
      AND OrderDate = '2026-04-11T16:00:00'
      AND TotalAmount = 11.00
    ORDER BY OrderId DESC);

IF NOT EXISTS (
    SELECT 1
    FROM OrderItems
    WHERE OrderId = @Order3Id
      AND MenuItemId = (SELECT MenuItemId FROM MenuItems WHERE ItemName = N'French Fries'))
BEGIN
    INSERT INTO OrderItems (OrderId, MenuItemId, Quantity, UnitPrice, LineTotal)
    VALUES (@Order3Id, (SELECT MenuItemId FROM MenuItems WHERE ItemName = N'French Fries'), 1, 6.00, 6.00);
END;

IF NOT EXISTS (
    SELECT 1
    FROM OrderItems
    WHERE OrderId = @Order3Id
      AND MenuItemId = (SELECT MenuItemId FROM MenuItems WHERE ItemName = N'Orange Juice'))
BEGIN
    INSERT INTO OrderItems (OrderId, MenuItemId, Quantity, UnitPrice, LineTotal)
    VALUES (@Order3Id, (SELECT MenuItemId FROM MenuItems WHERE ItemName = N'Orange Juice'), 1, 5.00, 5.00);
END;

IF NOT EXISTS (
    SELECT 1
    FROM WalletTransactions
    WHERE CustomerUserId = @CustomerId
      AND TransactionType = N'TopUp'
      AND Amount = 500.00
      AND TransactionDate = '2026-04-01T08:00:00')
BEGIN
    INSERT INTO WalletTransactions (CustomerUserId, TransactionType, Amount, BalanceAfter, ReferenceOrderId, Notes, TransactionDate)
    VALUES (@CustomerId, N'TopUp', 500.00, 500.00, NULL, N'Initial sample top-up', '2026-04-01T08:00:00');
END;

IF NOT EXISTS (
    SELECT 1
    FROM WalletTransactions
    WHERE CustomerUserId = @CustomerId
      AND TransactionType = N'Payment'
      AND ReferenceOrderId = @Order1Id)
BEGIN
    INSERT INTO WalletTransactions (CustomerUserId, TransactionType, Amount, BalanceAfter, ReferenceOrderId, Notes, TransactionDate)
    VALUES (@CustomerId, N'Payment', 35.00, 465.00, @Order1Id, N'Completed order payment', '2026-04-01T08:30:00');
END;

IF NOT EXISTS (
    SELECT 1
    FROM WalletTransactions
    WHERE CustomerUserId = @CustomerId
      AND TransactionType = N'Payment'
      AND ReferenceOrderId = @Order2Id)
BEGIN
    INSERT INTO WalletTransactions (CustomerUserId, TransactionType, Amount, BalanceAfter, ReferenceOrderId, Notes, TransactionDate)
    VALUES (@CustomerId, N'Payment', 17.00, 448.00, @Order2Id, N'Pending order payment', '2026-04-10T12:15:00');
END;

IF NOT EXISTS (
    SELECT 1
    FROM Feedback
    WHERE OrderId = @Order1Id)
BEGIN
    INSERT INTO Feedback (OrderId, CustomerUserId, Comments, CreatedAt)
    VALUES (@Order1Id, @CustomerId, N'The lunch was fresh and served on time. Very satisfied with the meal.', '2026-04-01T09:30:00');
END;
