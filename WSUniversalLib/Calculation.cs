using System;

namespace WSUniversalLib
{
    /// <summary>
    /// Предоставляет расчёты закупочного объёма товаров.
    /// </summary>
    public class Calculation
    {
        /// <summary>
        /// Рассчитывает целое количество условных единиц закупки с учётом скидки,
        /// коэффициента категории и страхового запаса поставщика.
        /// </summary>
        /// <param name="categoryId">Идентификатор категории товара: 1, 2 или 3.</param>
        /// <param name="supplierId">Идентификатор поставщика: 1 или 2.</param>
        /// <param name="count">Количество товара, необходимое для заказа.</param>
        /// <param name="price">Базовая цена единицы товара.</param>
        /// <param name="discount">Скидка в процентах от 0 до 100.</param>
        /// <returns>Количество условных единиц закупки или -1 при некорректных данных.</returns>
        public int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)
        {
            if (count <= 0 || price <= 0 || float.IsNaN(price) || float.IsInfinity(price) ||
                float.IsNaN(discount) || float.IsInfinity(discount) || discount < 0 || discount > 100)
            {
                return -1;
            }

            double categoryCoefficient;
            switch (categoryId)
            {
                case 1:
                    categoryCoefficient = 1.15;
                    break;
                case 2:
                    categoryCoefficient = 1.4;
                    break;
                case 3:
                    categoryCoefficient = 2.05;
                    break;
                default:
                    return -1;
            }

            double reserveRate;
            switch (supplierId)
            {
                case 1:
                    reserveRate = 0.003;
                    break;
                case 2:
                    reserveRate = 0.0012;
                    break;
                default:
                    return -1;
            }

            double discountedPrice = price * (1.0 - discount / 100.0);
            double baseQuantity = count * discountedPrice * categoryCoefficient;
            double result = Math.Ceiling(baseQuantity / (1.0 - reserveRate));

            if (double.IsNaN(result) || double.IsInfinity(result) || result > int.MaxValue)
            {
                return -1;
            }

            return (int)result;
        }
    }
}
