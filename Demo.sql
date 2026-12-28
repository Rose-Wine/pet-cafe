INSERT INTO MenuItems VALUES
(1,'Capuchino',5500,'coffee'),(2,'Hambargar',12000,'bread and toast'),(3,'Sandwitch',8500,'bread and toast'),
(4,'Latte',4000,'coffee'),(5,'Mocha',3800,'coffee'),(7,'Muffin',5000,'snack'),(8,'Mint Chocolate',5600,'iced'),
(9,'Matcha Cream',6200,'iced'),(13,'Strawberry Paw-Smoothie',8700,'iced'),(14,'Franch Fries',9000,'snack'),
(15,'Mini Croissant',4000,'bread and toast'),(16,'Honey Bun Waffles',3500,'snack'),(17,'Pizza',20000,'snack');
INSERT INTO customers VALUES (1,'Alex','000-0001','alex@example.com'),(2,'Maya','000-0002','maya@example.com'),(3,'Kai','000-0003','kai@example.com');
INSERT INTO pets VALUES (1,'Mochi','Cat','Shorthair','Healthy',1),(2,'Bean','Dog','Beagle','Resting',0),(3,'Cocoa','Rabbit','Mini Lop','Healthy',1);
INSERT INTO orders(CustomerID,TotalAmount) VALUES (1,13000),(2,8700);
INSERT INTO OrderDetails(OrderID,MenuItemID,Quantity,Subtotal) VALUES (1,4,2,8000),(1,7,1,5000),(2,13,1,8700);
INSERT INTO reservations(CustomerID,ReservationDate,ReservationTime,TableNumber,PetSession) VALUES (3,date('now','localtime','+1 day'),'14:30:00',2,1);
