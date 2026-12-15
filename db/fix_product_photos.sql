-- Исправление соответствия фотографий и описаний товаров.
USE [UP02_01_ShoesDB];
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
UPDATE [dbo].[Products] SET [PhotoPath] = N'images/10.jpg' WHERE [Article] = N'А112Т4';
UPDATE [dbo].[Products] SET [PhotoPath] = N'images/5.jpg' WHERE [Article] = N'F635R4';
UPDATE [dbo].[Products] SET [PhotoPath] = N'images/8.jpg' WHERE [Article] = N'H782T5';
UPDATE [dbo].[Products] SET [PhotoPath] = N'images/7.jpg' WHERE [Article] = N'G783F5';
UPDATE [dbo].[Products] SET [PhotoPath] = N'images/9.jpg' WHERE [Article] = N'J384T6';
UPDATE [dbo].[Products] SET [PhotoPath] = N'images/3.jpg' WHERE [Article] = N'D572U8';
UPDATE [dbo].[Products] SET [PhotoPath] = N'images/4.jpg' WHERE [Article] = N'F572H7';
UPDATE [dbo].[Products] SET [PhotoPath] = N'images/2.jpg' WHERE [Article] = N'D329H3';
UPDATE [dbo].[Products] SET [PhotoPath] = N'images/1.jpg' WHERE [Article] = N'B320R5';
UPDATE [dbo].[Products] SET [PhotoPath] = N'images/6.jpg' WHERE [Article] = N'G432E4';
COMMIT TRANSACTION;
GO
SELECT [Article], [ProductName], [PhotoPath]
FROM [dbo].[Products]
WHERE [Article] IN (N'А112Т4', N'F635R4', N'H782T5', N'G783F5', N'J384T6', N'D572U8', N'F572H7', N'D329H3', N'B320R5', N'G432E4')
ORDER BY [ProductID];
GO
