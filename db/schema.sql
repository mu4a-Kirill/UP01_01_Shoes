-- UP02_01_ShoesDB: создание и заполнение базы данных магазина обуви.
-- Скрипт можно выполнить в существующей пустой базе или повторить для пересоздания таблиц.
-- Некорректная дата 30.02.2025 в заказе № 7 исправлена на 28.02.2025.
USE [master];
GO
IF DB_ID(N'UP02_01_ShoesDB') IS NULL
BEGIN
    CREATE DATABASE [UP02_01_ShoesDB];
END;
GO
USE [UP02_01_ShoesDB];
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Удаление старых таблиц позволяет безопасно повторить скрипт.
DROP TABLE IF EXISTS [dbo].[OrderItems];
DROP TABLE IF EXISTS [dbo].[Orders];
DROP TABLE IF EXISTS [dbo].[Products];
DROP TABLE IF EXISTS [dbo].[Users];
DROP TABLE IF EXISTS [dbo].[PickupPoints];
DROP TABLE IF EXISTS [dbo].[OrderStatuses];
DROP TABLE IF EXISTS [dbo].[Categories];
DROP TABLE IF EXISTS [dbo].[Manufacturers];
DROP TABLE IF EXISTS [dbo].[Suppliers];
DROP TABLE IF EXISTS [dbo].[Units];
DROP TABLE IF EXISTS [dbo].[Roles];

CREATE TABLE [dbo].[Categories]
(
        [CategoryID] int IDENTITY(1,1) NOT NULL,
        [CategoryName] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryID]),
        CONSTRAINT [UQ_Categories_CategoryName] UNIQUE ([CategoryName])
);

CREATE TABLE [dbo].[Manufacturers]
(
        [ManufacturerID] int IDENTITY(1,1) NOT NULL,
        [ManufacturerName] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_Manufacturers] PRIMARY KEY ([ManufacturerID]),
        CONSTRAINT [UQ_Manufacturers_ManufacturerName] UNIQUE ([ManufacturerName])
);

CREATE TABLE [dbo].[Suppliers]
(
        [SupplierID] int IDENTITY(1,1) NOT NULL,
        [SupplierName] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_Suppliers] PRIMARY KEY ([SupplierID]),
        CONSTRAINT [UQ_Suppliers_SupplierName] UNIQUE ([SupplierName])
);

CREATE TABLE [dbo].[Units]
(
        [UnitID] int IDENTITY(1,1) NOT NULL,
        [UnitName] nvarchar(30) NOT NULL,
        CONSTRAINT [PK_Units] PRIMARY KEY ([UnitID]),
        CONSTRAINT [UQ_Units_UnitName] UNIQUE ([UnitName])
);

CREATE TABLE [dbo].[Roles]
(
        [RoleID] int IDENTITY(1,1) NOT NULL,
        [RoleName] nvarchar(50) NOT NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([RoleID]),
        CONSTRAINT [UQ_Roles_RoleName] UNIQUE ([RoleName])
);

CREATE TABLE [dbo].[OrderStatuses]
(
        [OrderStatusID] int IDENTITY(1,1) NOT NULL,
        [StatusName] nvarchar(50) NOT NULL,
        CONSTRAINT [PK_OrderStatuses] PRIMARY KEY ([OrderStatusID]),
        CONSTRAINT [UQ_OrderStatuses_StatusName] UNIQUE ([StatusName])
);

CREATE TABLE [dbo].[PickupPoints]
(
        [PickupPointID] int IDENTITY(1,1) NOT NULL,
        [Address] nvarchar(300) NOT NULL,
        CONSTRAINT [PK_PickupPoints] PRIMARY KEY ([PickupPointID]),
        CONSTRAINT [UQ_PickupPoints_Address] UNIQUE ([Address])
);

CREATE TABLE [dbo].[Users]
(
        [UserID] int IDENTITY(1,1) NOT NULL,
        [RoleID] int NOT NULL,
        [FullName] nvarchar(150) NOT NULL,
        [Login] nvarchar(100) NOT NULL,
        [Password] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([UserID]),
        CONSTRAINT [UQ_Users_Login] UNIQUE ([Login]),
        CONSTRAINT [FK_Users_Roles] FOREIGN KEY ([RoleID]) REFERENCES [dbo].[Roles] ([RoleID])
);

CREATE TABLE [dbo].[Products]
(
        [ProductID] int IDENTITY(1,1) NOT NULL,
        [Article] nvarchar(20) NOT NULL,
        [ProductName] nvarchar(300) NOT NULL,
        [UnitID] int NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [SupplierID] int NOT NULL,
        [ManufacturerID] int NOT NULL,
        [CategoryID] int NOT NULL,
        [Discount] decimal(5,2) NOT NULL,
        [StockQuantity] int NOT NULL,
        [Description] nvarchar(max) NULL,
        [PhotoPath] nvarchar(260) NULL,
        CONSTRAINT [PK_Products] PRIMARY KEY ([ProductID]),
        CONSTRAINT [UQ_Products_Article] UNIQUE ([Article]),
        CONSTRAINT [CK_Products_Price] CHECK ([Price] >= 0),
        CONSTRAINT [CK_Products_Discount] CHECK ([Discount] >= 0 AND [Discount] <= 100),
        CONSTRAINT [CK_Products_StockQuantity] CHECK ([StockQuantity] >= 0),
        CONSTRAINT [FK_Products_Units] FOREIGN KEY ([UnitID]) REFERENCES [dbo].[Units] ([UnitID]),
        CONSTRAINT [FK_Products_Suppliers] FOREIGN KEY ([SupplierID]) REFERENCES [dbo].[Suppliers] ([SupplierID]),
        CONSTRAINT [FK_Products_Manufacturers] FOREIGN KEY ([ManufacturerID]) REFERENCES [dbo].[Manufacturers] ([ManufacturerID]),
        CONSTRAINT [FK_Products_Categories] FOREIGN KEY ([CategoryID]) REFERENCES [dbo].[Categories] ([CategoryID])
);

CREATE TABLE [dbo].[Orders]
(
        [OrderID] int IDENTITY(1,1) NOT NULL,
        [UserID] int NOT NULL,
        [PickupPointID] int NOT NULL,
        [ReceiptCode] nvarchar(20) NOT NULL,
        [OrderStatusID] int NOT NULL,
        [OrderDate] date NOT NULL,
        [DeliveryDate] date NOT NULL,
        CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderID]),
        CONSTRAINT [CK_Orders_DeliveryDate] CHECK ([DeliveryDate] >= [OrderDate]),
        CONSTRAINT [FK_Orders_Users] FOREIGN KEY ([UserID]) REFERENCES [dbo].[Users] ([UserID]),
        CONSTRAINT [FK_Orders_PickupPoints] FOREIGN KEY ([PickupPointID]) REFERENCES [dbo].[PickupPoints] ([PickupPointID]),
        CONSTRAINT [FK_Orders_OrderStatuses] FOREIGN KEY ([OrderStatusID]) REFERENCES [dbo].[OrderStatuses] ([OrderStatusID])
);

CREATE TABLE [dbo].[OrderItems]
(
        [OrderItemID] int IDENTITY(1,1) NOT NULL,
        [OrderID] int NOT NULL,
        [ProductID] int NOT NULL,
        [Quantity] int NOT NULL,
        CONSTRAINT [PK_OrderItems] PRIMARY KEY ([OrderItemID]),
        CONSTRAINT [UQ_OrderItems_Order_Product] UNIQUE ([OrderID], [ProductID]),
        CONSTRAINT [CK_OrderItems_Quantity] CHECK ([Quantity] > 0),
        CONSTRAINT [FK_OrderItems_Orders] FOREIGN KEY ([OrderID]) REFERENCES [dbo].[Orders] ([OrderID]) ON DELETE CASCADE,
        CONSTRAINT [FK_OrderItems_Products] FOREIGN KEY ([ProductID]) REFERENCES [dbo].[Products] ([ProductID])
);

SET IDENTITY_INSERT [dbo].[Roles] ON;
INSERT INTO [dbo].[Roles] ([RoleID], [RoleName])
VALUES
    (1, N'Администратор'),
    (2, N'Менеджер'),
    (3, N'Авторизированный клиент');
SET IDENTITY_INSERT [dbo].[Roles] OFF;

SET IDENTITY_INSERT [dbo].[Units] ON;
INSERT INTO [dbo].[Units] ([UnitID], [UnitName])
VALUES
    (1, N'шт.');
SET IDENTITY_INSERT [dbo].[Units] OFF;

SET IDENTITY_INSERT [dbo].[Suppliers] ON;
INSERT INTO [dbo].[Suppliers] ([SupplierID], [SupplierName])
VALUES
    (1, N'Kari'),
    (2, N'Обувь для вас');
SET IDENTITY_INSERT [dbo].[Suppliers] OFF;

SET IDENTITY_INSERT [dbo].[Manufacturers] ON;
INSERT INTO [dbo].[Manufacturers] ([ManufacturerID], [ManufacturerName])
VALUES
    (1, N'Kari'),
    (2, N'Marco Tozzi'),
    (3, N'Рос'),
    (4, N'Rieker'),
    (5, N'Alessio Nesca'),
    (6, N'CROSBY');
SET IDENTITY_INSERT [dbo].[Manufacturers] OFF;

SET IDENTITY_INSERT [dbo].[Categories] ON;
INSERT INTO [dbo].[Categories] ([CategoryID], [CategoryName])
VALUES
    (1, N'Женская обувь'),
    (2, N'Мужская обувь');
SET IDENTITY_INSERT [dbo].[Categories] OFF;

SET IDENTITY_INSERT [dbo].[OrderStatuses] ON;
INSERT INTO [dbo].[OrderStatuses] ([OrderStatusID], [StatusName])
VALUES
    (1, N'Новый'),
    (2, N'Завершен');
SET IDENTITY_INSERT [dbo].[OrderStatuses] OFF;

SET IDENTITY_INSERT [dbo].[PickupPoints] ON;
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address])
VALUES
    (1, N'420151, г. Лесной, ул. Вишневая, 32'),
    (2, N'125061, г. Лесной, ул. Подгорная, 8'),
    (3, N'630370, г. Лесной, ул. Шоссейная, 24'),
    (4, N'400562, г. Лесной, ул. Зеленая, 32'),
    (5, N'614510, г. Лесной, ул. Маяковского, 47'),
    (6, N'410542, г. Лесной, ул. Светлая, 46'),
    (7, N'620839, г. Лесной, ул. Цветочная, 8'),
    (8, N'443890, г. Лесной, ул. Коммунистическая, 1'),
    (9, N'603379, г. Лесной, ул. Спортивная, 46'),
    (10, N'603721, г. Лесной, ул. Гоголя, 41'),
    (11, N'410172, г. Лесной, ул. Северная, 13'),
    (12, N'614611, г. Лесной, ул. Молодежная, 50'),
    (13, N'454311, г.Лесной, ул. Новая, 19'),
    (14, N'660007, г.Лесной, ул. Октябрьская, 19'),
    (15, N'603036, г. Лесной, ул. Садовая, 4'),
    (16, N'394060, г.Лесной, ул. Фрунзе, 43'),
    (17, N'410661, г. Лесной, ул. Школьная, 50'),
    (18, N'625590, г. Лесной, ул. Коммунистическая, 20'),
    (19, N'625683, г. Лесной, ул. 8 Марта'),
    (20, N'450983, г.Лесной, ул. Комсомольская, 26'),
    (21, N'394782, г. Лесной, ул. Чехова, 3'),
    (22, N'603002, г. Лесной, ул. Дзержинского, 28'),
    (23, N'450558, г. Лесной, ул. Набережная, 30'),
    (24, N'344288, г. Лесной, ул. Чехова, 1'),
    (25, N'614164, г.Лесной,  ул. Степная, 30'),
    (26, N'394242, г. Лесной, ул. Коммунистическая, 43'),
    (27, N'660540, г. Лесной, ул. Солнечная, 25'),
    (28, N'125837, г. Лесной, ул. Шоссейная, 40'),
    (29, N'125703, г. Лесной, ул. Партизанская, 49'),
    (30, N'625283, г. Лесной, ул. Победы, 46'),
    (31, N'614753, г. Лесной, ул. Полевая, 35'),
    (32, N'426030, г. Лесной, ул. Маяковского, 44'),
    (33, N'450375, г. Лесной ул. Клубная, 44'),
    (34, N'625560, г. Лесной, ул. Некрасова, 12'),
    (35, N'630201, г. Лесной, ул. Комсомольская, 17'),
    (36, N'190949, г. Лесной, ул. Мичурина, 26');
SET IDENTITY_INSERT [dbo].[PickupPoints] OFF;

SET IDENTITY_INSERT [dbo].[Users] ON;
INSERT INTO [dbo].[Users] ([UserID], [RoleID], [FullName], [Login], [Password])
VALUES
    (1, 1, N'Никифорова Весения Николаевна', N'94d5ous@gmail.com', N'uzWC67'),
    (2, 1, N'Сазонов Руслан Германович', N'uth4iz@mail.com', N'2L6KZG'),
    (3, 1, N'Одинцов Серафим Артёмович', N'yzls62@outlook.com', N'JlFRCZ'),
    (4, 2, N'Степанов Михаил Артёмович', N'1diph5e@tutanota.com', N'8ntwUp'),
    (5, 2, N'Ворсин Петр Евгеньевич', N'tjde7c@yahoo.com', N'YOyhfR'),
    (6, 2, N'Старикова Елена Павловна', N'wpmrc3do@tutanota.com', N'RSbvHv'),
    (7, 3, N'Михайлюк Анна Вячеславовна', N'5d4zbu@tutanota.com', N'rwVDh9'),
    (8, 3, N'Ситдикова Елена Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos'),
    (9, 3, N'Ворсин Петр Евгеньевич', N'1qz4kw@mail.com', N'gynQMT'),
    (10, 3, N'Старикова Елена Павловна', N'4np6se@mail.com', N'AtnDjr');
SET IDENTITY_INSERT [dbo].[Users] OFF;

SET IDENTITY_INSERT [dbo].[Products] ON;
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [StockQuantity], [Description], [PhotoPath])
VALUES
    (1, N'А112Т4', N'Ботинки', 1, CAST(4990.00 AS decimal(18,2)), 1, 1, 1, CAST(3.00 AS decimal(5,2)), 6, N'Женские Ботинки демисезонные kari', N'images/10.jpg'),
    (2, N'F635R4', N'Ботинки', 1, CAST(3244.00 AS decimal(18,2)), 2, 2, 1, CAST(2.00 AS decimal(5,2)), 13, N'Ботинки Marco Tozzi женские демисезонные, размер 39, цвет бежевый', N'images/5.jpg'),
    (3, N'H782T5', N'Туфли', 1, CAST(4499.00 AS decimal(18,2)), 1, 1, 2, CAST(4.00 AS decimal(5,2)), 5, N'Туфли kari мужские классика MYZ21AW-450A, размер 43, цвет: черный', N'images/8.jpg'),
    (4, N'G783F5', N'Ботинки', 1, CAST(5900.00 AS decimal(18,2)), 1, 3, 2, CAST(2.00 AS decimal(5,2)), 8, N'Мужские ботинки Рос-Обувь кожаные с натуральным мехом', N'images/7.jpg'),
    (5, N'J384T6', N'Ботинки', 1, CAST(3800.00 AS decimal(18,2)), 2, 4, 2, CAST(2.00 AS decimal(5,2)), 16, N'B3430/14 Полуботинки мужские Rieker', N'images/9.jpg'),
    (6, N'D572U8', N'Кроссовки', 1, CAST(4100.00 AS decimal(18,2)), 2, 3, 2, CAST(3.00 AS decimal(5,2)), 6, N'129615-4 Кроссовки мужские', N'images/3.jpg'),
    (7, N'F572H7', N'Туфли', 1, CAST(2700.00 AS decimal(18,2)), 1, 2, 1, CAST(2.00 AS decimal(5,2)), 14, N'Туфли Marco Tozzi женские летние, размер 39, цвет черный', N'images/4.jpg'),
    (8, N'D329H3', N'Полуботинки', 1, CAST(1890.00 AS decimal(18,2)), 2, 5, 1, CAST(4.00 AS decimal(5,2)), 4, N'Полуботинки Alessio Nesca женские 3-30797-47, размер 37, цвет: бордовый', N'images/2.jpg'),
    (9, N'B320R5', N'Туфли', 1, CAST(4300.00 AS decimal(18,2)), 1, 4, 1, CAST(2.00 AS decimal(5,2)), 6, N'Туфли Rieker женские демисезонные, размер 41, цвет коричневый', N'images/1.jpg'),
    (10, N'G432E4', N'Туфли', 1, CAST(2800.00 AS decimal(18,2)), 1, 1, 1, CAST(3.00 AS decimal(5,2)), 15, N'Туфли kari женские TR-YR-413017, размер 37, цвет: черный', N'images/6.jpg'),
    (11, N'S213E3', N'Полуботинки', 1, CAST(2156.00 AS decimal(18,2)), 2, 6, 2, CAST(3.00 AS decimal(5,2)), 6, N'407700/01-01 Полуботинки мужские CROSBY', NULL),
    (12, N'E482R4', N'Полуботинки', 1, CAST(1800.00 AS decimal(18,2)), 1, 1, 1, CAST(2.00 AS decimal(5,2)), 14, N'Полуботинки kari женские MYZ20S-149, размер 41, цвет: черный', NULL),
    (13, N'S634B5', N'Кеды', 1, CAST(5500.00 AS decimal(18,2)), 2, 6, 2, CAST(3.00 AS decimal(5,2)), 0, N'Кеды Caprice мужские демисезонные, размер 42, цвет черный', NULL),
    (14, N'K345R4', N'Полуботинки', 1, CAST(2100.00 AS decimal(18,2)), 2, 6, 2, CAST(2.00 AS decimal(5,2)), 3, N'407700/01-02 Полуботинки мужские CROSBY', NULL),
    (15, N'O754F4', N'Туфли', 1, CAST(5400.00 AS decimal(18,2)), 2, 4, 1, CAST(4.00 AS decimal(5,2)), 18, N'Туфли женские демисезонные Rieker артикул 55073-68/37', NULL),
    (16, N'G531F4', N'Ботинки', 1, CAST(6600.00 AS decimal(18,2)), 1, 1, 1, CAST(12.00 AS decimal(5,2)), 9, N'Ботинки женские зимние ROMER арт. 893167-01 Черный', NULL),
    (17, N'J542F5', N'Тапочки', 1, CAST(500.00 AS decimal(18,2)), 1, 1, 2, CAST(13.00 AS decimal(5,2)), 0, N'Тапочки мужские Арт.70701-55-67син р.41', NULL),
    (18, N'B431R5', N'Ботинки', 1, CAST(2700.00 AS decimal(18,2)), 2, 4, 2, CAST(2.00 AS decimal(5,2)), 5, N'Мужские кожаные ботинки/мужские ботинки', NULL),
    (19, N'P764G4', N'Туфли', 1, CAST(6800.00 AS decimal(18,2)), 1, 6, 1, CAST(15.00 AS decimal(5,2)), 15, N'Туфли женские, ARGO, размер 38', NULL),
    (20, N'C436G5', N'Ботинки', 1, CAST(10200.00 AS decimal(18,2)), 1, 5, 1, CAST(15.00 AS decimal(5,2)), 9, N'Ботинки женские, ARGO, размер 40', NULL),
    (21, N'F427R5', N'Ботинки', 1, CAST(11800.00 AS decimal(18,2)), 2, 4, 1, CAST(15.00 AS decimal(5,2)), 11, N'Ботинки на молнии с декоративной пряжкой FRAU', NULL),
    (22, N'N457T5', N'Полуботинки', 1, CAST(4600.00 AS decimal(18,2)), 1, 6, 1, CAST(3.00 AS decimal(5,2)), 13, N'Полуботинки Ботинки черные зимние, мех', NULL),
    (23, N'D364R4', N'Туфли', 1, CAST(12400.00 AS decimal(18,2)), 1, 1, 1, CAST(16.00 AS decimal(5,2)), 5, N'Туфли Luiza Belly женские Kate-lazo черные из натуральной замши', NULL),
    (24, N'S326R5', N'Тапочки', 1, CAST(9900.00 AS decimal(18,2)), 2, 6, 2, CAST(17.00 AS decimal(5,2)), 15, N'Мужские кожаные тапочки "Профиль С.Дали"', NULL),
    (25, N'L754R4', N'Полуботинки', 1, CAST(1700.00 AS decimal(18,2)), 1, 1, 1, CAST(2.00 AS decimal(5,2)), 7, N'Полуботинки kari женские WB2020SS-26, размер 38, цвет: черный', NULL),
    (26, N'M542T5', N'Кроссовки', 1, CAST(2800.00 AS decimal(18,2)), 2, 4, 2, CAST(18.00 AS decimal(5,2)), 3, N'Кроссовки мужские TOFA', NULL),
    (27, N'D268G5', N'Туфли', 1, CAST(4399.00 AS decimal(18,2)), 2, 4, 1, CAST(3.00 AS decimal(5,2)), 12, N'Туфли Rieker женские демисезонные, размер 36, цвет коричневый', NULL),
    (28, N'T324F5', N'Сапоги', 1, CAST(4699.00 AS decimal(18,2)), 1, 6, 1, CAST(2.00 AS decimal(5,2)), 5, N'Сапоги замша Цвет: синий', NULL),
    (29, N'K358H6', N'Тапочки', 1, CAST(599.00 AS decimal(18,2)), 1, 4, 2, CAST(20.00 AS decimal(5,2)), 2, N'Тапочки мужские син р.41', NULL),
    (30, N'H535R5', N'Ботинки', 1, CAST(2300.00 AS decimal(18,2)), 2, 4, 1, CAST(2.00 AS decimal(5,2)), 7, N'Женские Ботинки демисезонные', NULL);
SET IDENTITY_INSERT [dbo].[Products] OFF;

SET IDENTITY_INSERT [dbo].[Orders] ON;
INSERT INTO [dbo].[Orders] ([OrderID], [UserID], [PickupPointID], [ReceiptCode], [OrderStatusID], [OrderDate], [DeliveryDate])
VALUES
    (1, 4, 1, N'901', 2, CAST(N'2025-02-27' AS date), CAST(N'2025-04-20' AS date)),
    (2, 1, 11, N'902', 2, CAST(N'2022-09-28' AS date), CAST(N'2025-04-21' AS date)),
    (3, 2, 2, N'903', 2, CAST(N'2025-03-21' AS date), CAST(N'2025-04-22' AS date)),
    (4, 3, 11, N'904', 2, CAST(N'2025-02-20' AS date), CAST(N'2025-04-23' AS date)),
    (5, 4, 2, N'905', 2, CAST(N'2025-03-17' AS date), CAST(N'2025-04-24' AS date)),
    (6, 1, 15, N'906', 2, CAST(N'2025-03-01' AS date), CAST(N'2025-04-25' AS date)),
    (7, 2, 3, N'907', 2, CAST(N'2025-02-28' AS date), CAST(N'2025-04-26' AS date)),
    (8, 3, 19, N'908', 1, CAST(N'2025-03-31' AS date), CAST(N'2025-04-27' AS date)),
    (9, 4, 5, N'909', 1, CAST(N'2025-04-02' AS date), CAST(N'2025-04-28' AS date)),
    (10, 4, 19, N'910', 1, CAST(N'2025-04-03' AS date), CAST(N'2025-04-29' AS date));
SET IDENTITY_INSERT [dbo].[Orders] OFF;

SET IDENTITY_INSERT [dbo].[OrderItems] ON;
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity])
VALUES
    (1, 1, 1, 2),
    (2, 1, 2, 2),
    (3, 2, 3, 1),
    (4, 2, 4, 1),
    (5, 3, 5, 10),
    (6, 3, 6, 10),
    (7, 4, 7, 5),
    (8, 4, 8, 4),
    (9, 5, 1, 2),
    (10, 5, 2, 2),
    (11, 6, 3, 1),
    (12, 6, 4, 1),
    (13, 7, 5, 10),
    (14, 7, 6, 10),
    (15, 8, 7, 5),
    (16, 8, 8, 4),
    (17, 9, 9, 5),
    (18, 9, 10, 1),
    (19, 10, 11, 5),
    (20, 10, 12, 5);
SET IDENTITY_INSERT [dbo].[OrderItems] OFF;

COMMIT TRANSACTION;
GO
-- Контрольные количества записей после импорта.
SELECT N'Products' AS [TableName], COUNT(*) AS [RowCount] FROM [dbo].[Products]
UNION ALL SELECT N'Users', COUNT(*) FROM [dbo].[Users]
UNION ALL SELECT N'Orders', COUNT(*) FROM [dbo].[Orders]
UNION ALL SELECT N'OrderItems', COUNT(*) FROM [dbo].[OrderItems]
UNION ALL SELECT N'PickupPoints', COUNT(*) FROM [dbo].[PickupPoints];
GO
