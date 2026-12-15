using System.Linq;

namespace UP01_01_Shoes
{
    /// <summary>
    /// Дополняет сущность заказа свойствами для интерфейса.
    /// </summary>
    public partial class Order
    {
        /// <summary>
        /// Артикулы и количество товаров в заказе.
        /// </summary>
        public string ArticlesText
        {
            get
            {
                if (OrderItems == null || !OrderItems.Any())
                    return "Нет товаров";

                return string.Join("; ", OrderItems.Select(item =>
                    $"{item.Product.Article} — {item.Quantity} шт."));
            }
        }
    }
}
