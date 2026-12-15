using System;
using System.IO;

namespace UP01_01_Shoes
{
    /// <summary>
    /// Дополняет сущность товара вычисляемыми свойствами для интерфейса.
    /// </summary>
    public partial class Product
    {
        /// <summary>
        /// Полный путь к фотографии товара или изображению-заглушке.
        /// </summary>
        public string PhotoFullPath
        {
            get
            {
                string relativePath = string.IsNullOrWhiteSpace(PhotoPath)
                    ? "images/picture.png"
                    : PhotoPath;
                string fullPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    relativePath.Replace('/', Path.DirectorySeparatorChar));

                return File.Exists(fullPath)
                    ? fullPath
                    : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", "picture.png");
            }
        }

        /// <summary>
        /// Категория и наименование товара.
        /// </summary>
        public string DisplayTitle => $"{Category?.CategoryName} | {ProductName}";

        /// <summary>
        /// Итоговая цена с учётом скидки.
        /// </summary>
        public decimal FinalPrice => Math.Round(Price * (100 - Discount) / 100, 2);

        /// <summary>
        /// Признак наличия скидки.
        /// </summary>
        public bool HasDiscount => Discount > 0;

        /// <summary>
        /// Признак скидки больше 15 процентов.
        /// </summary>
        public bool HasLargeDiscount => Discount > 15;

        /// <summary>
        /// Признак отсутствия товара на складе.
        /// </summary>
        public bool IsOutOfStock => StockQuantity == 0;

        /// <summary>
        /// Текст всех доступных текстовых полей для поиска.
        /// </summary>
        public string SearchText => string.Join(
            " ",
            Article,
            ProductName,
            Category?.CategoryName,
            Description,
            Manufacturer?.ManufacturerName,
            Supplier?.SupplierName,
            Unit?.UnitName);
    }
}
