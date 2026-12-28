CREATE TABLE customers(CustomerID INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Phone TEXT, email TEXT);
CREATE TABLE pets(PetId INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Type TEXT, Breed TEXT, HealthStatus TEXT, Availability BOOLEAN);
CREATE TABLE MenuItems(MenuItemID INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Price DECIMAL NOT NULL CHECK(Price>=0), Category TEXT);
CREATE TABLE orders(OrderID INTEGER PRIMARY KEY AUTOINCREMENT, CustomerID INTEGER NOT NULL REFERENCES customers, OrderDate DATETIME NOT NULL DEFAULT (datetime('now','localtime')), TotalAmount DECIMAL NOT NULL DEFAULT 0);
CREATE TABLE OrderDetails(OrderDetailID INTEGER PRIMARY KEY AUTOINCREMENT, OrderID INTEGER NOT NULL REFERENCES orders ON DELETE CASCADE, MenuItemID INTEGER NOT NULL REFERENCES MenuItems, Quantity INTEGER NOT NULL CHECK(Quantity>0), Subtotal DECIMAL NOT NULL);
CREATE TABLE reservations(ReservationID INTEGER PRIMARY KEY AUTOINCREMENT, CustomerID INTEGER NOT NULL REFERENCES customers, ReservationDate DATETIME NOT NULL, ReservationTime TEXT NOT NULL, TableNumber INTEGER NOT NULL, PetSession BOOLEAN);
CREATE INDEX order_items ON OrderDetails(OrderID);
CREATE INDEX orders_date ON orders(OrderDate);
CREATE VIEW Vw_O AS
SELECT m.MenuItemID,m.Name,d.OrderDetailID,d.Quantity,o.OrderID,o.OrderDate,o.TotalAmount,c.CustomerID,c.Name AS Expr1,
       round(1.0*d.Subtotal/d.Quantity,2) AS Price,d.Subtotal
FROM OrderDetails d JOIN MenuItems m USING(MenuItemID) JOIN orders o USING(OrderID) JOIN customers c USING(CustomerID);
CREATE VIEW Vw_Reservation AS
SELECT r.ReservationID,r.ReservationDate,c.CustomerID,c.Name,c.Phone,c.email,r.ReservationTime,r.TableNumber,r.PetSession
FROM reservations r JOIN customers c USING(CustomerID);
CREATE VIEW Vw_DailySaleReport AS
SELECT date(OrderDate) AS OrderDate,MenuItemID,Name,Price AS UnitPrice,sum(Quantity) AS TotalQuantity,round(sum(Subtotal),2) AS TotalSubtotal
FROM Vw_O GROUP BY date(OrderDate),MenuItemID,Name,Price;
PRAGMA user_version=1;
