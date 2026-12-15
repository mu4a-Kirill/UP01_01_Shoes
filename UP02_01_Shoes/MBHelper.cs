using System.Windows;

namespace UP02_01_Shoes
{
    /// <summary>
    /// Предоставляет единые сообщения обратной связи.
    /// </summary>
    public static class MBHelper
    {
        /// <summary>
        /// Выводит информационное сообщение.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// Выводит предупреждение.
        /// </summary>
        /// <param name="message">Текст предупреждения.</param>
        public static void ShowWarning(string message)
        {
            MessageBox.Show(message, "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        /// <summary>
        /// Выводит сообщение об ошибке.
        /// </summary>
        /// <param name="message">Текст ошибки.</param>
        public static void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        /// <summary>
        /// Запрашивает подтверждение действия.
        /// </summary>
        /// <param name="message">Текст вопроса.</param>
        /// <returns>Результат выбора пользователя.</returns>
        public static MessageBoxResult Ask(string message)
        {
            return MessageBox.Show(message, "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
        }
    }
}
